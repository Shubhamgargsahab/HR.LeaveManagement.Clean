using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Features.LeaveType.Queries.GetAllLeaveTypes;

//This LeaveTypeDto DTO class only need to define the necessary for me to carry out the bahaviour.
// It is used to defin the exact field which i want to map only else if i not use this all fields data come into picture which is not required.
//for example LeaveType contains field like Id, Name, DefaultDays, StartDate, EndDate out of which I only want to map some column which i will
//Add in this Dto
public class LeaveTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int DefaultDays { get; set; }
}
