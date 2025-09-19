using AutoMapper;
using HR.LeaveManagement.Application.Contracts.Persistence;
using HR.LeaveManagement.Application.Exceptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Features.LeaveRequest.Commands.DeleteLeaveRequest
{
    public class DeleteLeaveRequestCommandHandler : IRequestHandler<DeleteLeaveRequestCommand>
    {
        private readonly ILeaveRequestRepository _leaveRequest;

        public DeleteLeaveRequestCommandHandler(ILeaveRequestRepository leaveRequest)
        {
            _leaveRequest = leaveRequest; 
        }
        public async Task<Unit> Handle(DeleteLeaveRequestCommand request, CancellationToken cancellationToken)
        {
            var leaveRequestToDelete = await _leaveRequest.GetByIdAsync(request.Id);
            if (leaveRequestToDelete == null)
                throw new NotFoundException(nameof(leaveRequestToDelete), request.Id);

            await _leaveRequest.DeleteAsync(leaveRequestToDelete);
            return Unit.Value;
        }
    }
}
