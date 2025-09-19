using AutoMapper;
using HR.LeaveManagement.Application.Contracts.Persistence;
using HR.LeaveManagement.Application.Exceptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Features.LeaveType.Queries.GetLeaveTypeDetails;

public class GetLeaveTypeDetailsQueryHandler : IRequestHandler<GetLeaveTypesDetailsQuery, LeaveTypeDetailsDto>
{
    private readonly IMapper _mapper;
    private readonly ILeaveTypeRepository _leaveTypeRepository;

    public GetLeaveTypeDetailsQueryHandler(IMapper mapper, ILeaveTypeRepository leaveTypeRepository)
    {
        _mapper = mapper;
        _leaveTypeRepository = leaveTypeRepository;
    }
    public async Task<LeaveTypeDetailsDto> Handle(GetLeaveTypesDetailsQuery request, CancellationToken cancellationToken)
    {
        //Query the database
        var leaveType = await _leaveTypeRepository.GetByIdAsync(request.Id);

        //verify that record exists
        if (leaveType == null)
        {
            throw new NotFoundException(nameof(LeaveType), request.Id);
        }

        //verify that record exists, to check the same we can also use the following line
        //var leaveTypes = await _leaveTypeRepository.GetByIdAsync(request.Id) ??
        //    throw new NotFoundException(nameof(LeaveType), request.Id);

        //convert data objects to Dto objects
        var data = _mapper.Map<LeaveTypeDetailsDto>(leaveType); // leaveType is nothing but a variable name given its just above line.

        //return Dto objects
        return data;
    }
}
