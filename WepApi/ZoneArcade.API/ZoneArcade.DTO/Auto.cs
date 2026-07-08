using ZoneArcade.DAL.Models; 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZoneArcade.DTO
{
    public class Auto : AutoMapper.Profile
    {
        public Auto()
        {
            CreateMap<Categories, CategoryDTO>();

            CreateMap<CategoryDTO, Categories>();

        }
    }
}