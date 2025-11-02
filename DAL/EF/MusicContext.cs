using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.EF
{
    public class MusicContext:DbContext
    {
        public MusicContext() : base("name=MusicContext")
        {
            // Optional: You can control how EF handles database changes
            // e.g. Disable initializer to prevent data loss during dev
            Database.SetInitializer<MusicContext>(null);
        }
        public DbSet<Artist> Artists { get; set; }
        public DbSet<Album> Albums { get; set; }
        public DbSet<Song> Songs { get; set; }
        public DbSet<Playlist> Playlists { get; set; }
        public DbSet<PlaylistSong> PlaylistSongs { get; set; }
    }
}
