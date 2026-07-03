using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EmployeeHierarchy.Persistence.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using EmployeeHierarchyContext = EmployeeHierarchy.Persistence.Context.EmployeeHierarchy;


namespace EmployeeHierarchy.Api.Infrastructure.Behaviors
{
    public class UserTransactionBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> 
        where TRequest : IRequest<TResponse>
    {
        private readonly ILogger<UserTransactionBehaviour<TRequest, TResponse>> _logger;
        private readonly EmployeeHierarchyContext _dbContext;


        public UserTransactionBehaviour(EmployeeHierarchyContext dbContext,
            ILogger<UserTransactionBehaviour<TRequest, TResponse>> logger)
        {
            _dbContext = dbContext ?? throw new ArgumentException(nameof(dbContext));

            _logger = logger ?? throw new ArgumentException(nameof(ILogger));
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            TResponse response = default!;

            try
            {
                var strategy = _dbContext.Database.CreateExecutionStrategy();
                await strategy.ExecuteAsync(async () =>
                {
                    _logger.LogInformation($"Begin transaction {typeof(TRequest).Name}");

                    await _dbContext.BeginTransactionAsync();

                    response = await next();

                    await _dbContext.CommitTransactionAsync();

                    _logger.LogInformation($"Committed transaction {typeof(TRequest).Name}");


                });

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogInformation($"Error during transaction {ex.Message}");
                if (ex.InnerException != null)
                {
                    _logger.LogError(ex.InnerException, "Inner exception during transaction: {InnerMessage}", ex.InnerException.Message);
                }
                _logger.LogError(ex, "Unhandled exception during transaction for {RequestName}", typeof(TRequest).Name);

                _logger.LogInformation($"Rollback transaction executing {typeof(TRequest).Name}");

                _dbContext.RollbackTransaction();
                throw;
            }
        }
    }
}
