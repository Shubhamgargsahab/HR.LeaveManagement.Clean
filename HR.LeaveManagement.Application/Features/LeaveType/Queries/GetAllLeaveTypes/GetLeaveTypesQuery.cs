using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Features.LeaveType.Queries.GetAllLeaveTypes;

//here IRequest is inherited from namespace called using MediatR;
//instead of sending data back to LeaveType Domain model class we use LeaveTypeDto because it is more optimized to read operation.
//public class GetLeaveTypesQuery : IRequest<List<LeaveTypeDto>>
//{}

//here records is more optimized for read operations and it is immutable.
public record GetLeaveTypesQuery : IRequest<List<LeaveTypeDto>>;
