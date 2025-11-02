using AutoMapper;
using BLL.DTOs;
using DAL;
using DAL.EF.Tables;
using System.Collections.Generic;

namespace BLL.Services
{
    public class SongServices
    {
        // 🔹 Configure AutoMapper
        private static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Song, SongDTO>()
                   .ForMember(dest => dest.AlbumTitle, opt => opt.MapFrom(src => src.Album.Title))
                   .ForMember(dest => dest.ArtistName, opt => opt.MapFrom(src => src.Album.Artist.Name))
                   .ReverseMap();
            });
            return new Mapper(config);
        }

        // ---------- CRUD ----------
        public static List<SongDTO> GetAll()
        {
            var data = DataAccessFactory.SongData().GetAll();
            return GetMapper().Map<List<SongDTO>>(data);
        }

        public static SongDTO Get(int id)
        {
            var data = DataAccessFactory.SongData().Get(id);
            return GetMapper().Map<SongDTO>(data);
        }

        public static SongDTO Create(SongDTO dto)
        {
            var entity = GetMapper().Map<Song>(dto);
            var created = DataAccessFactory.SongData().Create(entity);
            return GetMapper().Map<SongDTO>(created);
        }

        public static SongDTO Update(SongDTO dto)
        {
            var entity = GetMapper().Map<Song>(dto);
            var updated = DataAccessFactory.SongData().Update(entity);
            return GetMapper().Map<SongDTO>(updated);
        }

        public static SongDTO Delete(int id)
        {
            var deleted = DataAccessFactory.SongData().Delete(id);
            return GetMapper().Map<SongDTO>(deleted);
        }

        // ---------- EXTRA FEATURES ----------

        // 1️⃣ Get all songs by artist
        public static List<SongDTO> GetSongsByArtist(int artistId)
        {
            var allSongs = DataAccessFactory.SongData().GetAll();
            var result = new List<Song>();

            foreach (var song in allSongs)
            {
                if (song.Album != null && song.Album.ArtistId == artistId)
                {
                    result.Add(song);
                }
            }

            return GetMapper().Map<List<SongDTO>>(result);
        }

        // 2️⃣ Get songs by genre
        public static List<SongDTO> GetSongsByGenre(string genre)
        {
            var allSongs = DataAccessFactory.SongData().GetAll();
            var result = new List<Song>();

            foreach (var song in allSongs)
            {
                if (song.Genre != null && song.Genre.ToLower().Contains(genre.ToLower()))
                {
                    result.Add(song);
                }
            }

            return GetMapper().Map<List<SongDTO>>(result);
        }

        // 3️⃣ Get total duration by album
        public static double GetTotalDurationByAlbum(int albumId)
        {
            var allSongs = DataAccessFactory.SongData().GetAll();
            double total = 0;

            foreach (var song in allSongs)
            {
                if (song.AlbumId == albumId)
                {
                    total += song.Duration;
                }
            }

            return total;
        }

        // 4️⃣ Get top played songs
        public static List<SongDTO> GetTopPlayedSongs(int top = 5)
        {
            var songs = DataAccessFactory.SongData().GetAll();

            // Sort manually (no lambda)
            for (int i = 0; i < songs.Count - 1; i++)
            {
                for (int j = i + 1; j < songs.Count; j++)
                {
                    if (songs[j].PlayCount > songs[i].PlayCount)
                    {
                        var temp = songs[i];
                        songs[i] = songs[j];
                        songs[j] = temp;
                    }
                }
            }

            // Take top N
            var topSongs = new List<Song>();
            int count = 0;
            foreach (var song in songs)
            {
                if (count >= top) break;
                topSongs.Add(song);
                count++;
            }

            return GetMapper().Map<List<SongDTO>>(topSongs);
        }

        // 5️⃣ Increase play count (simulate "playing" a song)
        public static SongDTO IncreasePlayCount(int id)
        {
            var song = DataAccessFactory.SongData().Get(id);
            if (song == null)
                return null;

            song.PlayCount += 1;
            var updated = DataAccessFactory.SongData().Update(song);
            return GetMapper().Map<SongDTO>(updated);
        }
    }
}
