using EmployeeHierarchy.Domain.ActivityLog;
using EmployeeHierarchy.Domain.Departments;
using EmployeeHierarchy.Domain.Positions;
using EmployeeHierarchy.Domain.Users;
using EmployeeHierarchy.Persistence.Configurations.ActivityLog;
using EmployeeHierarchy.Persistence.Configurations.Departments;
using EmployeeHierarchy.Persistence.Configurations.LeaveTimes;
using EmployeeHierarchy.Persistence.Configurations.Positions;
using EmployeeHierarchy.Persistence.Configurations.Users;
using ERP.EmployeeHierarchy.Domain.LeaveTimes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Perago.SharedKernel.Abstraction.Domain;

namespace EmployeeHierarchy.Persistence.Context
{
    public class EmployeeHierarchy : DbContext, IUnitOfWork
    {
        public const string DEFAULT_SCHEMA = "employee_hierarchy";

        public DbSet<Department> Departments { get; set; }
        public DbSet<ActivityLog> ActivityLogs { get; set; }
        public DbSet<Position> Positions { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<LeaveRequest> LeaveRequests { get; set; }
        public DbSet<LeaveApproval> LeaveApprovals { get; set; }
        

        public IDbConnection Connection => this.Database.GetDbConnection();

        private readonly IMediator _mediator;
        private IDbContextTransaction _currentTransaction;
        public IDbContextTransaction GetCurrentTransaction => _currentTransaction;

        public EmployeeHierarchy(DbContextOptions<EmployeeHierarchy> options) : base(options) { }

        public EmployeeHierarchy(DbContextOptions<EmployeeHierarchy> options, IMediator mediator) : base(options)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new DepartmentConfiguration());
            modelBuilder.ApplyConfiguration(new ActivityLogConfiguration());
            modelBuilder.ApplyConfiguration(new PositionConfiguration());
            modelBuilder.ApplyConfiguration(new UserConfiguration());
            modelBuilder.ApplyConfiguration(new LeaveRequestConfiguration());
            modelBuilder.ApplyConfiguration(new LeaveApprovalConfiguration());

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(EmployeeHierarchy).Assembly);
        }

        public async Task<int> SaveEntitiesAsync(string? userId = null, CancellationToken cancellationToken = default)
        {
            // Dispatch Domain Events collection. 
            // Choices:
            // A) Right BEFORE committing data (EF SaveChanges) into the DB will make a single transaction including  
            // side effects from the domain event handlers which are using the same DbContext with "InstancePerLifetimeScope" or "scoped" lifetime
            // B) Right AFTER committing data (EF SaveChanges) into the DB will make multiple transactions. 
            // You will need to handle eventual consistency and compensatory actions in case of failures in any of the Handlers. 
            if (_mediator != null)
                await _mediator.DispatchDomainEventsAsync(this);

            // After executing this line all the changes (from the Command Handler and Domain Event Handlers) 
            // performed throught the DbContext will be commited
            return await base.SaveChangesAsync();
        }

        public async Task<int> SaveChangesAsync(string? userId = null, CancellationToken cancellationToken = default)
        {
            return await base.SaveChangesAsync();
        }

        public int SaveChanges(string? userId = null)
        {
            return base.SaveChanges();
        }

        public async Task BeginTransactionAsync()
        {
            _currentTransaction = _currentTransaction ?? await Database.BeginTransactionAsync(System.Data.IsolationLevel.ReadCommitted);
        }

        public async Task CommitTransactionAsync()
        {
            try
            {
                await SaveChangesAsync();
                _currentTransaction?.Commit();
            }
            catch
            {
                RollbackTransaction();
                throw;
            }
            finally
            {
                if (_currentTransaction != null)
                {
                    _currentTransaction.Dispose();
                    _currentTransaction = null;
                }
            }
        }

        public void RollbackTransaction()
        {
            try
            {
                _currentTransaction?.Rollback();
            }
            finally
            {
                if (_currentTransaction != null)
                {
                    _currentTransaction.Dispose();
                    _currentTransaction = null;
                }
            }
        }

        public int SaveEntitiesSync(string? userid = null, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}