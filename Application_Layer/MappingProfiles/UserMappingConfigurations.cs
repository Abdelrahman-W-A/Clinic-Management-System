using Application_Layer.DTOs.UsersDTOs;
using AutoMapper;
using Domain_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application_Layer.MappingProfiles
{
    public class UserMappingConfigurations : Profile
    {
        public UserMappingConfigurations()
        {
            CreateMap<Users, UserDTO>();
        }
    }
}
