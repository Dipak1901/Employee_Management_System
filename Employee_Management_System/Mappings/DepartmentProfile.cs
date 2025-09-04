using AutoMapper;
using Employee_Management_System.DTOs;
using Employee_Management_System.Models;

namespace Employee_Management_System.Mappings
{
    public class DepartmentProfile: Profile
    {
        public DepartmentProfile()
        {
            CreateMap<Department, DepartmentDto>()
           .ForMember(dest => dest.EmployeeCount,
                      opt => opt.MapFrom(src => src.Employees != null ? src.Employees.Count : 0));

            // DTO → Entity
            CreateMap<CreateDepartmentDto, Department>();
            CreateMap<UpdateDepartmentDto, Department>();
        }
    }
}
