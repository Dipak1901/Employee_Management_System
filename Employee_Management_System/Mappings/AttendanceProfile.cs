using AutoMapper;
using Employee_Management_System.DTOs;
using Employee_Management_System.Models;

namespace Employee_Management_System.Mappings
{
    public class AttendanceProfile : Profile
    {
        public AttendanceProfile()
        {
            // Entity → DTO
            CreateMap<AttendanceRecord, AttendanceDto>()
                .ForMember(dest => dest.EmployeeName,
                           opt => opt.MapFrom(src => src.Employee != null
                               ? src.Employee.FirstName + " " + src.Employee.LastName
                               : string.Empty));

            // DTO → Entity
            CreateMap<CreateAttendanceDto, AttendanceRecord>();
            CreateMap<UpdateAttendanceDto, AttendanceRecord>();
        }
    }
}
