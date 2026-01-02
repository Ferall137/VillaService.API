using AutoMapper;
using System;
using VillaService.API.Models;
using VillaService.API.Models.Dto;

namespace VillaService.API.Mapping
{
    public class MappingConfig : Profile
    {
        public MappingConfig()
        {
            CreateMap<Villa, VillaDTO>();

            CreateMap<VillaCreateDTO, Villa>();
            CreateMap<VillaUpdateDTO, Villa>();
            CreateMap<Villa, VillaUpdateDTO>();
        }
    }
}
