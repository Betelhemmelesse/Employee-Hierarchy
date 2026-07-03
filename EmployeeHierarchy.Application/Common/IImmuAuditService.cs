using System.Threading.Tasks;
using ActivityLogEntity = EmployeeHierarchy.Domain.ActivityLog.ActivityLog;

namespace EmployeeHierarchy.Application.Common
{
    public interface IImmuAuditService
    {
        Task StoreHashAsync(ActivityLogEntity activityLog);

        /// <summary>
        /// Returns true when the Postgres row does not match the immudb hash, when immudb has no entry,
        /// or when immudb is unreachable (ledger-down is logged separately from hash-mismatch).
        /// </summary>
        Task<bool> VerifyAsync(ActivityLogEntity currentPostgresRow);
    }
}
