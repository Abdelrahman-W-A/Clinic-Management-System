using Application_Layer.DTOs.ClinicDTOs;
using AutoMapper;
using Domain_Layer.Entities;
using Presentation_Layer.ViewModels;

namespace Presentation_Layer.MappingProfiles
{
    public class ClinicViewModels : Profile
    {
        public ClinicViewModels()
        {
            CreateMap<ClinicDetailsDTO, ClinicInformationViewModel>().ForMember(c => c.WorkingHours, opt => opt.MapFrom(x => x.ClinicWorkingHours)).ReverseMap();

            // Working Hours Mapping
            CreateMap<ClinicWorkingHours, ClinicWorkingHoursViewModel>()
                .ReverseMap();

            // Clinic Details Mapping
            CreateMap<ClinicDetailsDTO, ClinicInformationViewModel>()
                .ForMember(
                    dest => dest.WorkingHours,
                    opt => opt.MapFrom(src => src.ClinicWorkingHours)
                );

            CreateMap<ClinicInformationViewModel, ClinicDetailsDTO>()
                .ForMember(
                    dest => dest.ClinicWorkingHours,
                    opt => opt.MapFrom(src => src.WorkingHours)
                );
        }
    }
}
