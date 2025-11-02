namespace BLL.DTOs
{
    public class SongDTO
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Genre { get; set; }

        public double Duration { get; set; }   

        public int PlayCount { get; set; }

        public int AlbumId { get; set; }

        public string AlbumTitle { get; set; }

        public string ArtistName { get; set; }
    }
}
