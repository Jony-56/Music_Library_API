using DAL.EF.Tables;
using DAL.Interfaces;
using System.Collections.Generic;

namespace DAL.Repos
{
    public class PlaylistRepo : Repo, IRepo<Playlist, int, Playlist>
    {
        public List<Playlist> GetAll()
        {
            var list = new List<Playlist>();
            foreach (var playlist in db.Playlists)
            {
                list.Add(playlist);
            }
            return list;
        }

        public Playlist Get(int id)
        {
            foreach (var playlist in db.Playlists)
            {
                if (playlist.Id == id) return playlist;
            }
            return null;
        }

        public Playlist Create(Playlist obj)
        {
            db.Playlists.Add(obj);
            db.SaveChanges();
            return obj;
        }

        public Playlist Update(Playlist obj)
        {
            var existing = Get(obj.Id);
            if (existing != null)
            {
                existing.Name = obj.Name;
                existing.Description = obj.Description;
                db.SaveChanges();
            }
            return existing;
        }

        public Playlist Delete(int id)
        {
            var playlist = Get(id);
            if (playlist != null)
            {
                db.Playlists.Remove(playlist);
                db.SaveChanges();
            }
            return playlist;
        }
    }
}
