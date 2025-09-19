using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Features.LeaveType.Commands.DeleteLeaveType;

//here id is mandatory to delete record
public class DeleteLeaveTypeCommand : IRequest<Unit>
{
    public int Id { get; set; }
}