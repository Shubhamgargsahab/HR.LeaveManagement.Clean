using HR.LeaveManagement.Application.Contracts.Persistence;
using HR.LeaveManagement.Domain;
using HR.LeaveManagement.Persistence.DatabaseContext;
using Microsoft.EntityFrameworkCore;

namespace HR.LeaveManagement.Persistence.Repositories
{
    public class LeaveRequestRepository : GenericRepository<LeaveRequest>, ILeaveRequestRepository
    {
        public LeaveRequestRepository(HRDatabaseContext context) : base(context)
        {
        }

        public async Task<List<LeaveRequest>> GetLeaveRequestsWithDetails()
        {
           var leaveRequests = await _context.LeaveRequests
                .Include(lr => lr.LeaveType)
                .ToListAsync();
            return leaveRequests;
        }

        public async Task<List<LeaveRequest>> GetLeaveRequestsWithDetails(string userId)
        {
           var leaveRequests = await _context.LeaveRequests
                .Where(lr => lr.RequestingEmployeeId == userId) // Filter by userId
                .Include(lr => lr.LeaveType) // Include LeaveType details means by applying inner join for LeaveType table to get the related data
                .ToListAsync();
            return leaveRequests;
        }

        public async Task<LeaveRequest> GetLeaveRequestWithDetails(int id)
        {
           var leaveRequests = await _context.LeaveRequests
                .Include(lr => lr.LeaveType) // Include LeaveType details means by applying inner join for LeaveType table to get the related data
                .FirstOrDefaultAsync(lr => lr.Id == id); // Filter by id
            return leaveRequests;
        }
    }
}