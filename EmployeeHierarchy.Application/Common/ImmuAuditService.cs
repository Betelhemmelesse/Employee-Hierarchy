using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using ImmuDB;
using ImmuDB.Exceptions;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ActivityLogEntity = EmployeeHierarchy.Domain.ActivityLog.ActivityLog;

namespace EmployeeHierarchy.Application.Common
{
    /// <summary>
    /// Stores a SHA-256 hash per activity log entry in immudb for tamper detection.
    /// Postgres remains the source of truth; if immudb is unavailable we log a warning
    /// and continue on writes (see StoreHashAsync). On reads, VerifyAsync returns true
    /// when the ledger is down so callers can flag rows as unverified/tampered.
    /// </summary>
    public class ImmuAuditService : IImmuAuditService
    {
        private readonly ImmuClient? _client;
        private readonly ILogger<ImmuAuditService> _logger;

        public ImmuAuditService(ImmuDbConnectionHolder connectionHolder, ILogger<ImmuAuditService> logger)
        {
            _client = connectionHolder.Client;
            _logger = logger;
        }

        public async Task StoreHashAsync(ActivityLogEntity activityLog)
        {
            if (_client == null)
            {
                _logger.LogWarning(
                    "ImmuDB client is not connected; activity log {LogId} was persisted to Postgres but hash was not stored in immudb.",
                    activityLog.Id);
                return;
            }

            try
            {
                var hash = ComputeHash(activityLog);
                var key = GetKey(activityLog.Id);
                await _client.VerifiedSet(key, hash);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex,
                    "Failed to store tamper-evidence hash in immudb for activity log {LogId}. Postgres row is authoritative.",
                    activityLog.Id);
            }
        }

        public async Task<bool> VerifyAsync(ActivityLogEntity currentPostgresRow)
        {
            if (_client == null)
            {
                _logger.LogWarning(
                    "ImmuDB ledger is unavailable; cannot verify activity log {LogId}. Flagging as tampered for API callers.",
                    currentPostgresRow.Id);
                return true;
            }

            try
            {
                var key = GetKey(currentPostgresRow.Id);
                var currentHash = ComputeHash(currentPostgresRow);
                var entry = await _client.VerifiedGet(key);
                var storedHash = entry.Value;

                if (storedHash == null || storedHash.Length != currentHash.Length)
                {
                    _logger.LogWarning(
                        "Hash mismatch for activity log {LogId}: stored hash length differs from recomputed Postgres hash.",
                        currentPostgresRow.Id);
                    return true;
                }

                for (var i = 0; i < currentHash.Length; i++)
                {
                    if (storedHash[i] != currentHash[i])
                    {
                        _logger.LogWarning(
                            "Hash mismatch for activity log {LogId}: Postgres row content does not match immudb record.",
                            currentPostgresRow.Id);
                        return true;
                    }
                }

                return false;
            }
            catch (VerificationException ex)
            {
                _logger.LogWarning(ex,
                    "ImmuDB cryptographic verification failed for activity log {LogId}; treating as tampered.",
                    currentPostgresRow.Id);
                return true;
            }
            catch (Exception ex) when (ex.Message.Contains("key not found", StringComparison.OrdinalIgnoreCase)
                                       || ex.Message.Contains("not found", StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning(ex,
                    "No immudb hash found for activity log {LogId}; treating as tampered.",
                    currentPostgresRow.Id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex,
                    "ImmuDB verification call failed for activity log {LogId}; treating as tampered.",
                    currentPostgresRow.Id);
                return true;
            }
        }

        internal static byte[] ComputeHash(ActivityLogEntity log)
        {
            var canonical = BuildCanonicalPayload(log);
            return SHA256.HashData(Encoding.UTF8.GetBytes(canonical));
        }

        internal static string BuildCanonicalPayload(ActivityLogEntity log)
        {
            var additionalData = NormalizeAdditionalData(log.AdditionalData);
            var snapshotObject = NormalizeJObject(log.SnapshotObject);
            var createdAt = FormatCreatedAt(log.CreatedAt);
            return string.Join("|",
                log.Id.ToString("D"),
                log.Title ?? string.Empty,
                log.Message ?? string.Empty,
                log.Type ?? string.Empty,
                log.ObjectId.ToString("D"),
                log.ObjectType ?? string.Empty,
                log.UserId.ToString("D"),
                log.UserName ?? string.Empty,
                additionalData,
                createdAt,
                snapshotObject);
        }

        private static string NormalizeJObject(JObject? obj)
        {
            if (obj == null || !obj.HasValues)
                return "null";

            var canonical = (JObject)CanonicalizeToken(obj);
            return canonical.ToString(Formatting.None);
        }

        private static string NormalizeAdditionalData(JObject? additionalData)
        {
            if (additionalData == null || !additionalData.HasValues)
                return "null";

            var canonical = (JObject)CanonicalizeToken(additionalData);
            return canonical.ToString(Formatting.None);
        }

        private static JToken CanonicalizeToken(JToken token)
        {
            return token.Type switch
            {
                JTokenType.Object => CanonicalizeObject((JObject)token),
                JTokenType.Array => CanonicalizeArray((JArray)token),
                _ => token.DeepClone()
            };
        }

        private static JObject CanonicalizeObject(JObject obj)
        {
            var canonical = new JObject();
            foreach (var property in obj.Properties().OrderBy(p => p.Name, StringComparer.Ordinal))
                canonical[property.Name] = CanonicalizeToken(property.Value);

            return canonical;
        }

        private static JArray CanonicalizeArray(JArray array)
        {
            var canonical = new JArray();
            foreach (var item in array)
                canonical.Add(CanonicalizeToken(item));

            return canonical;
        }

        private static string FormatCreatedAt(DateTime createdAt)
        {
            var utc = createdAt.Kind switch
            {
                DateTimeKind.Utc => createdAt,
                DateTimeKind.Local => createdAt.ToUniversalTime(),
                _ => DateTime.SpecifyKind(createdAt, DateTimeKind.Utc)
            };
            var truncated = new DateTime(
                utc.Ticks - (utc.Ticks % TimeSpan.TicksPerMillisecond),
                DateTimeKind.Utc);
            return truncated.ToString("O");
        }

        private static string GetKey(Guid logId) => $"activitylog:{logId:D}";
    }
}
