using AutoMapper;
using HR.LeaveManagement.Application.Features.LeaveType.Commands.CreateLeaveType;
using HR.LeaveManagement.Application.Features.LeaveType.Commands.UpdateLeaveType;
using HR.LeaveManagement.Application.Features.LeaveType.Queries.GetAllLeaveTypes;
using HR.LeaveManagement.Application.Features.LeaveType.Queries.GetLeaveTypeDetails;
using HR.LeaveManagement.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.MappingProfiles
{
    public class LeaveTypeProfiles : Profile
    {
        public LeaveTypeProfiles()
        {
            //here we are going to use AutoMapper to convert data from one to another type or complex type.
            CreateMap<LeaveTypeDto, LeaveType>().ReverseMap();

            // here i know i need to move from LeaveType  to LeaveTypeDetailsDto so i write it like but no idea for reversemap so i.e i did not reverse map it
            CreateMap<LeaveType, LeaveTypeDetailsDto>();

            CreateMap<CreateLeaveTypeCommand, LeaveType>();
            CreateMap<UpdateLeaveTypeCommand, LeaveType>();
        }
    }
}
