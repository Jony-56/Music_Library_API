using DAL.EF.Tables;
using DAL.Interfaces;
using System.Collections.Generic;

namespace DAL.Repos
{
    public class AlbumRepo : Repo, IRepo<Album, int, Album>
    {
        public List<Album> GetAll()
        {
            var list = new List<Album>();
            foreach (var album in db.Albums)
            {
                list.Add(album);
            }
            return list;
        }

        public Album Get(int id)
        {
            foreach (var album in db.Albums)
            {
                if (album.Id == id) return album;
            }
            return null;
        }

        public Album Create(Album obj)
        {
            db.Albums.Add(obj);
            db.SaveChanges();
            return obj;
        }

        public Album Update(Album obj)
        {
            var existing = Get(obj.Id);
            if (existing != null)
            {
                existing.Title = obj.Title;
                existing.ReleaseDate = obj.ReleaseDate;
                existing.ArtistId = obj.ArtistId;
                db.SaveChanges();
            }
            return existing;
        }

        public Album Delete(int id)
        {
            var album = Get(id);
            if (album != null)
            {
                db.Albums.Remove(album);
                db.SaveChanges();
            }
            return album;
        }
    }
}
