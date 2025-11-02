namespace DAL.Migrations
{
    using DAL.EF.Tables;
    using System;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<DAL.EF.MusicContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(DAL.EF.MusicContext context)
        {
            // ------------- ARTISTS -------------
            context.Artists.AddOrUpdate(
                a => a.Name,
                new Artist { Name = "Ed Sheeran", Country = "UK" },
                new Artist { Name = "Adele", Country = "UK" },
                new Artist { Name = "Taylor Swift", Country = "USA" },
                new Artist { Name = "Arijit Singh", Country = "India" }
            );
            context.SaveChanges();

            // ------------- ALBUMS -------------
            var edId = context.Artists.First(a => a.Name == "Ed Sheeran").Id;
            var adeleId = context.Artists.First(a => a.Name == "Adele").Id;
            var taylorId = context.Artists.First(a => a.Name == "Taylor Swift").Id;
            var arijitId = context.Artists.First(a => a.Name == "Arijit Singh").Id;

            context.Albums.AddOrUpdate(
                a => a.Title,
                new Album { Title = "Divide", ArtistId = edId, ReleaseDate = new DateTime(2017, 3, 3) },
                new Album { Title = "25", ArtistId = adeleId, ReleaseDate = new DateTime(2015, 11, 20) },
                new Album { Title = "1989", ArtistId = taylorId, ReleaseDate = new DateTime(2014, 10, 27) },
                new Album { Title = "Tum Hi Ho", ArtistId = arijitId, ReleaseDate = new DateTime(2013, 4, 10) }
            );
            context.SaveChanges();

            // ------------- SONGS -------------
            var divideId = context.Albums.First(a => a.Title == "Divide").Id;
            var album25Id = context.Albums.First(a => a.Title == "25").Id;
            var album1989Id = context.Albums.First(a => a.Title == "1989").Id;
            var tumHiHoId = context.Albums.First(a => a.Title == "Tum Hi Ho").Id;

            context.Songs.AddOrUpdate(
                s => s.Title,
                // Ed Sheeran
                new Song { Title = "Shape of You", Genre = "Pop", Duration = 3.53, PlayCount = 120, AlbumId = divideId },
                new Song { Title = "Perfect", Genre = "Pop", Duration = 4.23, PlayCount = 95, AlbumId = divideId },
                // Adele
                new Song { Title = "Hello", Genre = "Soul", Duration = 4.55, PlayCount = 80, AlbumId = album25Id },
                new Song { Title = "Send My Love", Genre = "Pop", Duration = 3.43, PlayCount = 60, AlbumId = album25Id },
                // Taylor Swift
                new Song { Title = "Blank Space", Genre = "Pop", Duration = 3.51, PlayCount = 110, AlbumId = album1989Id },
                new Song { Title = "Style", Genre = "Pop", Duration = 3.51, PlayCount = 85, AlbumId = album1989Id },
                // Arijit Singh
                new Song { Title = "Tum Hi Ho", Genre = "Romantic", Duration = 4.22, PlayCount = 150, AlbumId = tumHiHoId },
                new Song { Title = "Chahun Main Ya Naa", Genre = "Romantic", Duration = 4.08, PlayCount = 90, AlbumId = tumHiHoId }
            );
            context.SaveChanges();

            // ------------- PLAYLISTS -------------
            context.Playlists.AddOrUpdate(
                p => p.Name,
                new Playlist { Name = "Morning Vibes", Description = "Calm and refreshing songs" },
                new Playlist { Name = "Workout Beats", Description = "High energy music" },
                new Playlist { Name = "Romantic Mix", Description = "Love songs for every mood" }
            );
            context.SaveChanges();

            // ------------- PLAYLIST-SONG RELATIONS -------------
            var morningId = context.Playlists.First(p => p.Name == "Morning Vibes").Id;
            var workoutId = context.Playlists.First(p => p.Name == "Workout Beats").Id;
            var romanticId = context.Playlists.First(p => p.Name == "Romantic Mix").Id;

            var songs = context.Songs.ToList();

            // Assign songs manually to playlists
            context.PlaylistSongs.AddOrUpdate(
                ps => new { ps.PlaylistId, ps.SongId },
                new PlaylistSong { PlaylistId = morningId, SongId = songs.First(s => s.Title == "Shape of You").Id },
                new PlaylistSong { PlaylistId = morningId, SongId = songs.First(s => s.Title == "Perfect").Id },
                new PlaylistSong { PlaylistId = workoutId, SongId = songs.First(s => s.Title == "Style").Id },
                new PlaylistSong { PlaylistId = workoutId, SongId = songs.First(s => s.Title == "Blank Space").Id },
                new PlaylistSong { PlaylistId = romanticId, SongId = songs.First(s => s.Title == "Tum Hi Ho").Id },
                new PlaylistSong { PlaylistId = romanticId, SongId = songs.First(s => s.Title == "Chahun Main Ya Naa").Id }
            );

            context.SaveChanges();
        }
    }
}
