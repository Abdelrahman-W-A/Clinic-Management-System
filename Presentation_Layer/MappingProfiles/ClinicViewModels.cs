using AutoMapper;
using Presentation_Layer.ViewModels;
using Application_Layer.DTOs.ClinicDTOs;

namespace Presentation_Layer.MappingProfiles
{
    public class ClinicViewModels : Profile
    {
        public ClinicViewModels()
        {
            CreateMap<ClinicDetailsDTO, ClinicInformationViewModel>().ForMember(c => c.WorkingHours, opt => opt.MapFrom(x => x.ClinicWorkingHours)).ReverseMap();
        }
    }
}
