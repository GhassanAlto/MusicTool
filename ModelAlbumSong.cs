using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicTool
{
    internal class ModelAlbumSong
    {
        public int Id_album { get; set; }
        public int Id_song { get; set; }
        public ModelAlbumSong(int id_album = 0, int id_song = 0)
        {
            Id_album = id_album;
            Id_song = id_song;
        }
    }
}
