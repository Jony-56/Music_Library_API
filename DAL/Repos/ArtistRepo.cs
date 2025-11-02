using DAL.EF.Tables;
using DAL.Interfaces;
using System.Collections.Generic;

namespace DAL.Repos
{
    public class ArtistRepo : Repo, IRepo<Artist, int, Artist>
    {
        public List<Artist> GetAll()
        {
            var list = new List<Artist>();
            foreach (var artist in db.Artists)
            {
                list.Add(artist);
            }
            return list;
        }

        public Artist Get(int id)
        {
            foreach (var artist in db.Artists)
            {
                if (artist.Id == id) return artist;
            }
            return null;
        }

        public Artist Create(Artist obj)
        {
            db.Artists.Add(obj);
            db.SaveChanges();
            return obj;
        }

        public Artist Update(Artist obj)
        {
            var existing = Get(obj.Id);
            if (existing != null)
            {
                existing.Name = obj.Name;
                existing.Country = obj.Country;
                db.SaveChanges();
            }
            return existing;
        }

        public Artist Delete(int id)
        {
            var artist = Get(id);
            if (artist != null)
            {
                db.Artists.Remove(artist);
                db.SaveChanges();
            }
            return artist;
        }
    }
}
