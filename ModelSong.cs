
using System;

namespace MusicTool
{
    internal class ModelSong
    {
        public int Id { get; set; }
        public int ArtistId { get; set; }
        public string Songtitle { get; set; }
        public DateTime? Release { get; set; }

        // Neue Eigenschaft für formatiertes Datum
        public string ReleaseDateFormatted
        {
            get
            {
                return Release.HasValue ? Release.Value.ToString("dd.MMM.yy") : "Kein Veröffentlichungsdatum";
            }
        }
        public ModelSong(int id_song, int fk_artist, string songtitle, DateTime? release)
        {
            Id = id_song;
            ArtistId = fk_artist;
            Songtitle = songtitle;
            Release = release;
        }
    }
}
