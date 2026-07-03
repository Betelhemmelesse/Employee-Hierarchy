using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Npgsql;
using EmployeeHierarchy.Application.ActivityLogs.Queries.Models;
using EmployeeHierarchy.Application.Common;
using Perago.SharedKernel.Abstraction.Application.Query;
using Perago.SharedKernel.Abstraction.Application.Query.Models;
using Perago.SharedKernel.Abstraction.Application.Query.Postgres;
using static Dapper.SqlMapper;
using Perago.SharedKernel.Abstraction.Application.Query.Postgress;
using EmployeeHierarchy.Application.Dapper;
using Newtonsoft.Json.Linq;

namespace EmployeeHierarchy.Application.ActivityLogs.Queries
{
    public class ActivityLogQueryPG : IActivityLogQuery
    {
        private readonly string _connectionString;
        private readonly IImmuAuditService _immuAuditService;
        private NpgsqlConnection Connection => new NpgsqlConnection(_connectionString);

        public ActivityLogQueryPG(string constr, IImmuAuditService immuAuditService)
        {
            _connectionString = !string.IsNullOrWhiteSpace(constr)
                ? constr
                : throw new ArgumentNullException(nameof(constr));
            _immuAuditService = immuAuditService ?? throw new ArgumentNullException(nameof(immuAuditService));
        }

        private sealed class ActivityLogRow
        {
            public Guid Id { get; set; }
            public string Title { get; set; } = string.Empty;
            public string Message { get; set; } = string.Empty;
            public string Type { get; set; } = string.Empty;
            public Guid ObjectId { get; set; }
            public string ObjectType { get; set; } = string.Empty;
            public Guid UserId { get; set; }
            public string UserName { get; set; } = string.Empty;
            public DateTime CreatedAt { get; set; }
            public string? AdditionalData { get; set; }
            public string? SnapshotObject { get; set; }
        }

        private static JObject? ParseJsonObject(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return null;
            return JObject.Parse(json);
        }

        private static ActivityLogSummary ToSummary(ActivityLogRow row)
        {
            return new ActivityLogSummary
            {
                Id = row.Id,
                Title = row.Title,
                Message = row.Message,
                Type = row.Type,
                ObjectId = row.ObjectId,
                ObjectType = row.ObjectType,
                UserId = row.UserId,
                UserName = row.UserName,
                CreatedAt = row.CreatedAt,
                AdditionalData = ParseJsonObject(row.AdditionalData),
                SnapshotObject = ParseJsonObject(row.SnapshotObject)
            };
        }

        public async Task<ActivityLogQueryModel> GetActivityLogAsync(string id)
        {
            DapperJsonTypeHandlers.EnsureRegistered();

            var query = new CollectionQuery();
            query.Filter.Add(new List<Filter> { new Filter { Field = "id", Operator = "=", Value = id } });

            var queryString = new QueryString("employee_hierarchy", "activity_logs", new ActivityLogQueryModel());
            var constructQuery = new PGParameterizedQueryAggregateConstructor(queryString);

            using var dbConnection = Connection;
            dbConnection.Open();

            DefaultTypeMap.MatchNamesWithUnderscores = true;
            var sql = constructQuery.Construct(query);

            var row = await dbConnection.QueryFirstOrDefaultAsync<ActivityLogRow>(sql.DataQuery, sql.DynamicParameters);
            if (row == null)
                return null!;

            var mapped = ToSummary(row);
            await ApplyTamperedFlagsAsync(new List<ActivityLogSummary> { mapped });
            return new ActivityLogQueryModel
            {
                Id = mapped.Id,
                Title = mapped.Title,
                Message = mapped.Message,
                Type = mapped.Type,
                ObjectId = mapped.ObjectId,
                ObjectType = mapped.ObjectType,
                UserId = mapped.UserId,
                UserName = mapped.UserName,
                CreatedAt = mapped.CreatedAt,
                AdditionalData = mapped.AdditionalData,
                SnapshotObject = mapped.SnapshotObject,
                Tampered = mapped.Tampered
            };
        }

        public async Task<CollectionDtoModel<ActivityLogSummary>> GetRecentActivitiesAsync(CollectionQuery query)
        {
            var result = new CollectionDtoModel<ActivityLogSummary>();
            var queryString = new QueryString("employee_hierarchy", "activity_logs", new ActivityLogSummary());
            var constructQuery = new PGParameterizedQueryAggregateConstructor(queryString);
            DapperJsonTypeHandlers.EnsureRegistered();

            using var dbConnection = Connection;
            dbConnection.Open();

            DefaultTypeMap.MatchNamesWithUnderscores = true;
            var sql = constructQuery.Construct(query);

            if (!query.Count)
            {
                var data = await dbConnection.QueryAsync<ActivityLogRow>(sql.DataQuery, sql.DynamicParameters);
                result.Items = data.Select(ToSummary).ToList();
                // Paging is applied by CollectionQuery in SQL (same as other entity queries in this codebase).
                await ApplyTamperedFlagsAsync(result.Items);
            }

            result.Total = await dbConnection.QueryFirstOrDefaultAsync<int>(sql.CountQuery, sql.DynamicParameters);
            return result;
        }

        /// <summary>
        /// Verifies each row against immudb before returning it. No result caching — every read re-checks.
        /// ImmuDB4Net 1.0.5 exposes GetAll for multi-key reads but not VerifiedGetAll; we parallelize
        /// per-row VerifiedGet calls instead. This is a known scaling limit if log volume grows large.
        /// </summary>
        private async Task ApplyTamperedFlagsAsync(IEnumerable<ActivityLogSummary> rows)
        {
            var rowList = rows?.ToList();
            if (rowList == null || rowList.Count == 0)
                return;

            var verifyTasks = rowList.Select(async row =>
            {
                var entity = ActivityLogSummary.ToDomainEntity(row);
                row.Tampered = await _immuAuditService.VerifyAsync(entity);
            });

            await Task.WhenAll(verifyTasks);
        }
    }
}
