using AutoMapper;
using BLL.DTOs;
using DAL;
using DAL.EF.Tables;
using System.Collections.Generic;

namespace BLL.Services
{
    public class AlbumServices
    {
        private static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Album, AlbumDTO>()
                   .ForMember(dest => dest.ArtistName, opt => opt.MapFrom(src => src.Artist.Name))
                   .ReverseMap();
            });
            return new Mapper(config);
        }

        public static List<AlbumDTO> GetAll()
        {
            var data = DataAccessFactory.AlbumData().GetAll();
            return GetMapper().Map<List<AlbumDTO>>(data);
        }

        public static AlbumDTO Get(int id)
        {
            var data = DataAccessFactory.AlbumData().Get(id);
            return GetMapper().Map<AlbumDTO>(data);
        }

        public static AlbumDTO Create(AlbumDTO dto)
        {
            var entity = GetMapper().Map<Album>(dto);
            var created = DataAccessFactory.AlbumData().Create(entity);
            return GetMapper().Map<AlbumDTO>(created);
        }

        public static AlbumDTO Update(AlbumDTO dto)
        {
            var entity = GetMapper().Map<Album>(dto);
            var updated = DataAccessFactory.AlbumData().Update(entity);
            return GetMapper().Map<AlbumDTO>(updated);
        }

        public static AlbumDTO Delete(int id)
        {
            var deleted = DataAccessFactory.AlbumData().Delete(id);
            return GetMapper().Map<AlbumDTO>(deleted);
        }
    }
}
