namespace MusicTool
{
    internal class ModelArtist
    {
        public int Id_artist { get; set; }
        public string Lastname { get; set; }
        public string Firstname { get; set; }

        private int? age;
        public int? Age
        {
            get => age;
            set => age = value;
        }

        public ModelArtist(int id_artist = 0, string lastname = "", string firstname = "", int? age = null)
        {
            Id_artist = id_artist;
            Lastname = lastname;
            Firstname = firstname;
            Age = age;
        }
    }
}
