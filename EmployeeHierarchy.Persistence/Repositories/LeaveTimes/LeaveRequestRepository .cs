using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Perago.SharedKernel.Abstraction.Domain;
using ERP.EmployeeHierarchy.Domain.LeaveTimes;
using System.Collections.Generic;
using System.Linq;

namespace EmployeeHierarchy.Persistence.Repositories.LeaveTimes
{
    public class LeaveRequestRepository : ILeaveRequestRepository
    {
        private readonly Context.EmployeeHierarchy _context;

        public IUnitOfWork UnitOfWork
        {
            get { return _context; }
        }

        public LeaveRequestRepository(Context.EmployeeHierarchy context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public LeaveRequest Add(LeaveRequest leaveRequest)
        {
            return _context.LeaveRequests.Add(leaveRequest).Entity;
        }

        public void Update(LeaveRequest leaveRequest)
        {
            _context.Entry(leaveRequest).State = EntityState.Modified;
        }

        public async Task<bool> Delete(Guid id)
        {
            var leaveRequest = await _context.LeaveRequests.FindAsync(id);
            _context.LeaveRequests.Remove(leaveRequest);
            return true;
        }

        public async Task<LeaveRequest?> GetAsync(Guid id)
        {
            var leaveRequest = await _context.LeaveRequests.FindAsync(id);
            if (leaveRequest == null)
                return null;

            await _context.Entry(leaveRequest)
                .Collection(i => i.Approvals)
                .LoadAsync();

            return leaveRequest;
        }

        public async Task<LeaveRequest?> GetByApprovalIdAsync(Guid approvalId)
        {
            var approval = await _context.LeaveApprovals.FindAsync(approvalId);
            if (approval == null)
                return null;

            return await GetAsync(approval.LeaveRequestId);
        }

        public async Task<List<LeaveRequest>> GetByPositionAsync(Guid positionId)
        {
            var leaveRequests = await _context.LeaveRequests
                .Where(lr => lr.PositionId == positionId)
                .OrderByDescending(lr => lr.Timestamp)
                .ToListAsync();
            
            return leaveRequests;
        }

        public async Task<List<LeaveRequest>> GetByStatusAsync(string status)
        {
            var leaveRequests = await _context.LeaveRequests
                .Where(lr => lr.Status == status)
                .OrderByDescending(lr => lr.Timestamp)
                .ToListAsync();
            
            return leaveRequests;
        }
    }
}