using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Lifetime;
using System.Text;
using System.Threading.Tasks;

namespace MusicTool
{
    internal class ModelAlbum
    {
        public int Id { get; set; }
        public int ArtistId { get; set; }
        public string AlbumTitle { get; set; }
        public DateTime? ReleaseDate { get; set; }

        // Neue Eigenschaft für formatiertes Datum
        public string ReleaseDateFormatted
        {
            get
            {
                return ReleaseDate.HasValue ? ReleaseDate.Value.ToString("dd.MMM.yy") : "Kein Veröffentlichungsdatum";
            }
        }
        public ModelAlbum(int id_album, int fk_artist, string albumtitle, DateTime? release)
        {
            Id = id_album;
            ArtistId = fk_artist;
            AlbumTitle = albumtitle;
            ReleaseDate = release;
        }
    }
}
