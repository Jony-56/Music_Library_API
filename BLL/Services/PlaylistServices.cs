using BLL.DTOs;
using DAL;
using DAL.EF.Tables;
using System.Collections.Generic;

namespace BLL.Services
{
    public class PlaylistServices
    {
        // ---------- BASIC CRUD ----------
        public static List<PlaylistDTO> GetAll()
        {
            var data = DataAccessFactory.PlaylistData().GetAll();
            var list = new List<PlaylistDTO>();

            foreach (var p in data)
            {
                list.Add(new PlaylistDTO
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description
                });
            }
            return list;
        }

        public static PlaylistDTO Get(int id)
        {
            var p = DataAccessFactory.PlaylistData().Get(id);
            if (p == null) return null;

            return new PlaylistDTO
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description
            };
        }

        public static PlaylistDTO Create(PlaylistDTO dto)
        {
            var playlist = new Playlist
            {
                Name = dto.Name,
                Description = dto.Description
            };
            var result = DataAccessFactory.PlaylistData().Create(playlist);
            dto.Id = result.Id;
            return dto;
        }

        public static PlaylistDTO Update(PlaylistDTO dto)
        {
            var playlist = new Playlist
            {
                Id = dto.Id,
                Name = dto.Name,
                Description = dto.Description
            };
            var result = DataAccessFactory.PlaylistData().Update(playlist);
            return result == null ? null : dto;
        }

        public static PlaylistDTO Delete(int id)
        {
            var result = DataAccessFactory.PlaylistData().Delete(id);
            if (result == null) return null;
            return new PlaylistDTO
            {
                Id = result.Id,
                Name = result.Name,
                Description = result.Description
            };
        }

        // ---------- REAL MANY-TO-MANY RELATIONS ----------

        // ✅ Get all songs in a playlist
        public static List<SongDTO> GetSongsInPlaylist(int playlistId)
        {
            var playlistSongs = DataAccessFactory.PlaylistSongData().GetAll();
            var songs = DataAccessFactory.SongData().GetAll();
            var list = new List<SongDTO>();

            foreach (var ps in playlistSongs)
            {
                if (ps.PlaylistId == playlistId)
                {
                    foreach (var s in songs)
                    {
                        if (s.Id == ps.SongId)
                        {
                            list.Add(new SongDTO
                            {
                                Id = s.Id,
                                Title = s.Title,
                                Genre = s.Genre,
                                Duration = s.Duration,
                                AlbumId = s.AlbumId,
                                PlayCount = s.PlayCount
                            });
                        }
                    }
                }
            }
            return list;
        }

        // ✅ Calculate total duration
        public static double GetPlaylistTotalDuration(int playlistId)
        {
            double total = 0;
            var songs = GetSongsInPlaylist(playlistId);
            foreach (var s in songs)
            {
                total += s.Duration;
            }
            return total;
        }

        // ✅ Add song to playlist
        public static string AddSongToPlaylist(int playlistId, int songId)
        {
            var playlist = DataAccessFactory.PlaylistData().Get(playlistId);
            var song = DataAccessFactory.SongData().Get(songId);

            if (playlist == null) return "❌ Playlist not found";
            if (song == null) return "❌ Song not found";

            var existingLinks = DataAccessFactory.PlaylistSongData().GetAll();
            foreach (var ps in existingLinks)
            {
                if (ps.PlaylistId == playlistId && ps.SongId == songId)
                {
                    return "⚠️ Song already exists in this playlist";
                }
            }

            var link = new PlaylistSong
            {
                PlaylistId = playlistId,
                SongId = songId
            };
            DataAccessFactory.PlaylistSongData().Create(link);
            return $"✅ Song '{song.Title}' added to playlist '{playlist.Name}'";
        }

        // ✅ Remove song from playlist
        public static string RemoveSongFromPlaylist(int playlistId, int songId)
        {
            var playlist = DataAccessFactory.PlaylistData().Get(playlistId);
            var song = DataAccessFactory.SongData().Get(songId);

            if (playlist == null) return "❌ Playlist not found";
            if (song == null) return "❌ Song not found";

            var playlistSongs = DataAccessFactory.PlaylistSongData().GetAll();
            PlaylistSong linkToRemove = null;

            foreach (var ps in playlistSongs)
            {
                if (ps.PlaylistId == playlistId && ps.SongId == songId)
                {
                    linkToRemove = ps;
                    break;
                }
            }

            if (linkToRemove == null)
                return "⚠️ This song is not in the specified playlist";

            DataAccessFactory.PlaylistSongData().Delete(linkToRemove.Id);
            return $"✅ Song '{song.Title}' removed from playlist '{playlist.Name}'";
        }

        // ✅ Create playlist with multiple songs
        public static string CreatePlaylistWithSongs(PlaylistCreateDTO dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Name))
                return "❌ Invalid playlist data";

            var playlist = new Playlist
            {
                Name = dto.Name,
                Description = dto.Description
            };

            var created = DataAccessFactory.PlaylistData().Create(playlist);
            if (created == null)
                return "❌ Failed to create playlist";

            int added = 0;
            if (dto.SongIds != null && dto.SongIds.Count > 0)
            {
                foreach (var id in dto.SongIds)
                {
                    var song = DataAccessFactory.SongData().Get(id);
                    if (song == null) continue;

                    var link = new PlaylistSong
                    {
                        PlaylistId = created.Id,
                        SongId = id
                    };
                    DataAccessFactory.PlaylistSongData().Create(link);
                    added++;
                }
            }

            return $"✅ Playlist '{dto.Name}' created with {added} song(s).";
        }
    }
}
