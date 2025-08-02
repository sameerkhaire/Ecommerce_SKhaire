using AutoMapper;
using CoreLayer.DTO;
using CoreLayer.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreLayer.Mapper
{
    public class ApplicationUserMappingProfile : Profile
    {
        public ApplicationUserMappingProfile()
        {
            CreateMap<ApplicationUser, AuthenticationResponse>().ForMember(dest => dest.UserId, o =>
            o.MapFrom(x => x.UserId))
            .ForMember(dest => dest.Email, o => o.MapFrom(x => x.Email)).
             ForMember(dest => dest.PersonName, o => o.MapFrom(x => x.PersonName)).
             ForMember(dest => dest.Gender, o => o.MapFrom(x => x.Gender)).
             ForMember(dest => dest.Token, o => o.Ignore()).
             ForMember(dest => dest.IsSuccss, o => o.Ignore());
        }
    }
}
