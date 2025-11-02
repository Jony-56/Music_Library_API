using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.EF.Tables
{
    public class PlaylistSong
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Playlist")]
        public int PlaylistId { get; set; }

        [ForeignKey("Song")]
        public int SongId { get; set; }

        // Navigation
        public virtual Playlist Playlist { get; set; }
        public virtual Song Song { get; set; }
    }
}
