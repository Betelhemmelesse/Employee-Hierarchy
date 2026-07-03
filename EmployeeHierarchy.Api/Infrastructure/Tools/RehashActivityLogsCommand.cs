using System;
using System.Threading;
using System.Threading.Tasks;
using EmployeeHierarchy.Application.Common;
using EmployeeHierarchy.Persistence.Context;
using EmployeeHierarchyContext = EmployeeHierarchy.Persistence.Context.EmployeeHierarchy;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EmployeeHierarchy.Api.Infrastructure.Tools
{
    public class RehashActivityLogsCommand : IRequest<RehashActivityLogsResult>
    {
    }

    public class RehashActivityLogsResult
    {
        public int Total { get; set; }
        public int Succeeded { get; set; }
        public int Failed { get; set; }
    }

    public class RehashActivityLogsCommandHandler
        : IRequestHandler<RehashActivityLogsCommand, RehashActivityLogsResult>
    {
        private readonly EmployeeHierarchyContext _context;
        private readonly IImmuAuditService _immuAuditService;
        private readonly ILogger<RehashActivityLogsCommandHandler> _logger;

        public RehashActivityLogsCommandHandler(
            EmployeeHierarchyContext context,
            IImmuAuditService immuAuditService,
            ILogger<RehashActivityLogsCommandHandler> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _immuAuditService = immuAuditService ?? throw new ArgumentNullException(nameof(immuAuditService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<RehashActivityLogsResult> Handle(
            RehashActivityLogsCommand request,
            CancellationToken cancellationToken)
        {
            var logs = await _context.ActivityLogs.AsNoTracking().ToListAsync(cancellationToken);
            var result = new RehashActivityLogsResult { Total = logs.Count };

            foreach (var log in logs)
            {
                try
                {
                    await _immuAuditService.StoreHashAsync(log);
                    result.Succeeded++;
                }
                catch (Exception ex)
                {
                    result.Failed++;
                    _logger.LogWarning(ex, "Failed to rehash activity log {LogId}.", log.Id);
                }
            }

            return result;
        }
    }
}
