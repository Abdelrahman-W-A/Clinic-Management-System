using Application_Layer.DTOs.ClinicDTOs;
using AutoMapper;
using Domain_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.MappingProfiles
{
    internal class ClinicMapping : Profile
    {
        public ClinicMapping()
        {
            CreateMap<ClinicCreateOrUpdateDTO, Clinic>().ForMember(c => c.Id, opt => opt.Ignore()).ReverseMap();
            CreateMap<Clinic, ClinicDetailsDTO>().ReverseMap().ForMember(c => c.Id, opt => opt.Ignore());
        }
    }
}
