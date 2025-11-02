using AutoMapper;
using BLL.DTOs;
using DAL;
using DAL.EF.Tables;
using System.Collections.Generic;

namespace BLL.Services
{
    public class ArtistServices
    {
        private static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Artist, ArtistDTO>().ReverseMap();
            });
            return new Mapper(config);
        }

        public static List<ArtistDTO> GetAll()
        {
            var data = DataAccessFactory.ArtistData().GetAll();
            return GetMapper().Map<List<ArtistDTO>>(data);
        }

        public static ArtistDTO Get(int id)
        {
            var data = DataAccessFactory.ArtistData().Get(id);
            return GetMapper().Map<ArtistDTO>(data);
        }

        public static ArtistDTO Create(ArtistDTO dto)
        {
            var entity = GetMapper().Map<Artist>(dto);
            var created = DataAccessFactory.ArtistData().Create(entity);
            return GetMapper().Map<ArtistDTO>(created);
        }

        public static ArtistDTO Update(ArtistDTO dto)
        {
            var entity = GetMapper().Map<Artist>(dto);
            var updated = DataAccessFactory.ArtistData().Update(entity);
            return GetMapper().Map<ArtistDTO>(updated);
        }

        public static ArtistDTO Delete(int id)
        {
            var deleted = DataAccessFactory.ArtistData().Delete(id);
            return GetMapper().Map<ArtistDTO>(deleted);
        }
    }
}
