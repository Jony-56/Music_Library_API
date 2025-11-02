using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.EF.Tables
{
    public class Song
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string Genre { get; set; }

        public double Duration { get; set; } // in minutes
        public int PlayCount { get; set; } = 0;

        // Foreign Key
        [ForeignKey("Album")]
        public int AlbumId { get; set; }

        // Navigation
        public virtual Album Album { get; set; }
    }
}
