using HR.LeaveManagement.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Domain
{
    public class LeaveAllocation : BaseEntity
    {
        //public int Id { get; set; }
        public int NumberOfDays { get; set; }
        public LeaveType? LeaveType { get; set; } // foreign key between LeaveAllocation and LeaveType
        public int LeaveTypeId { get; set; }
        public int Period { get; set; }
        public string EmployeeId { get; set; } = string.Empty; // foreign key between LeaveAllocation and Employee
    }
}