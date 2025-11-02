using DAL.EF.Tables;
using DAL.Interfaces;
using System.Collections.Generic;

namespace DAL.Repos
{
    public class SongRepo : Repo, IRepo<Song, int, Song>
    {
        public List<Song> GetAll()
        {
            var list = new List<Song>();
            foreach (var song in db.Songs)
            {
                list.Add(song);
            }
            return list;
        }

        public Song Get(int id)
        {
            foreach (var song in db.Songs)
            {
                if (song.Id == id) return song;
            }
            return null;
        }

        public Song Create(Song obj)
        {
            db.Songs.Add(obj);
            db.SaveChanges();
            return obj;
        }

        public Song Update(Song obj)
        {
            var existing = Get(obj.Id);
            if (existing != null)
            {
                existing.Title = obj.Title;
                existing.Genre = obj.Genre;
                existing.Duration = obj.Duration;
                existing.PlayCount = obj.PlayCount;
                existing.AlbumId = obj.AlbumId;
                db.SaveChanges();
            }
            return existing;
        }

        public Song Delete(int id)
        {
            var song = Get(id);
            if (song != null)
            {
                db.Songs.Remove(song);
                db.SaveChanges();
            }
            return song;
        }
    }
}
