using AutoMapper;
using ZoneArcade.DAL.Models;
using ZoneArcade.DTO;

namespace ZoneArcade.BLL
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Orders, OrderDTO>().ReverseMap();
        }
    }
}
