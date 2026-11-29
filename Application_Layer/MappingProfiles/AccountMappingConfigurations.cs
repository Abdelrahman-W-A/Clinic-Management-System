using Application_Layer.DTOs.AccountDTOs;
using AutoMapper;
using Domain_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.MappingProfiles
{
    public class AccountMappingConfigurations : Profile
    {
        public AccountMappingConfigurations()
        {
            CreateMap<CreateAccountDTO, Users>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.Password));
        }
    }
}
