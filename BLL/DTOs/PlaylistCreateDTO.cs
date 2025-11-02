using System.Collections.Generic;

namespace BLL.DTOs
{
    public class PlaylistCreateDTO
    {
        public string Name { get; set; }
        public string Description { get; set; }

        // IDs of the songs you want to include
        public List<int> SongIds { get; set; }
    }
}
