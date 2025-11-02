using DAL.EF;
using DAL.EF.Tables;
using DAL.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace DAL.Repos
{
    public class PlaylistSongRepo : Repo, IRepo<PlaylistSong, int, PlaylistSong>
    {
        public PlaylistSong Create(PlaylistSong obj)
        {
            db.PlaylistSongs.Add(obj);
            db.SaveChanges();
            return obj;
        }

        public PlaylistSong Delete(int id)
        {
            var data = db.PlaylistSongs.Find(id);
            if (data != null)
            {
                db.PlaylistSongs.Remove(data);
                db.SaveChanges();
            }
            return data;
        }

        public PlaylistSong Get(int id)
        {
            return db.PlaylistSongs.Find(id);
        }

        public List<PlaylistSong> GetAll()
        {
            return db.PlaylistSongs.ToList();
        }

        public PlaylistSong Update(PlaylistSong obj)
        {
            var data = db.PlaylistSongs.Find(obj.Id);
            if (data == null) return null;
            db.Entry(data).CurrentValues.SetValues(obj);
            db.SaveChanges();
            return data;
        }
    }
}
