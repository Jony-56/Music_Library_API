using DAL.Interfaces;
using DAL.Repos;
using DAL.EF.Tables;

namespace DAL
{
    public class DataAccessFactory
    {
        public static IRepo<PlaylistSong, int, PlaylistSong> PlaylistSongData()
        {
            return new PlaylistSongRepo();
        }

        public static IRepo<Artist, int, Artist> ArtistData() { return new ArtistRepo(); }
        public static IRepo<Album, int, Album> AlbumData() { return new AlbumRepo(); }
        public static IRepo<Song, int, Song> SongData() { return new SongRepo(); }
        public static IRepo<Playlist, int, Playlist> PlaylistData() { return new PlaylistRepo(); }
    }
}
