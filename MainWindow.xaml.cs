using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;


namespace MusicTool
{

    public partial class MainWindow : Window
    {        
        // ObservableCollections für die Anzeige von Künstlern, Songs und Alben in den ListViews
        ObservableCollection<ModelArtist> artistList = new ObservableCollection<ModelArtist>();
        ObservableCollection<ModelSong> songList = new ObservableCollection<ModelSong>();
        ObservableCollection<ModelAlbum> albumList = new ObservableCollection<ModelAlbum>();

        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = this;
            SetHoverEffect(MainGrid, Colors.Gold, Colors.Transparent);
            ToolTips();         // Tooltips für Buttons und ListViews setzen
            HideEverything();
        }

        // Event-Handler für Button-Klicks
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            tb_Info.Text = "";
            try
            {
                var button = sender as Button;
                if (button == null) return;

                switch (button.Content.ToString())
                {
                    case "speichern":
                        Submit();      
                        break;

                    case "Artists anzeigen":
                        ShowArtists();
                        HideEverything();
                        BtnAddArtist.Visibility = Visibility.Visible;
                        ListViewArtists.Visibility = Visibility.Visible;
                        break;

                    case "Songs anzeigen":
                        ShowSongs();
                        HideEverything();
                        ListViewSongs.Visibility = Visibility.Visible;
                        BtnShowAlbums.Visibility = Visibility.Visible;
                        ArtistSelectedButtons.Visibility = Visibility.Visible;
                        break;

                    case "Albums anzeigen":
                        ShowAlbums();
                        HideEverything();
                        ListViewAlbums.Visibility = Visibility.Visible;
                        BtnShowSongs.Visibility = Visibility.Visible;
                        ArtistSelectedButtons.Visibility = Visibility.Visible;
                        break;

                    case "Artist hinzufügen":
                    case "Artist umbenennen":
                        if (button.Content.ToString() == "Artist hinzufügen")
                        {
                            ListViewArtists.SelectedItem = null;
                        }
                        HideEverything();
                        tb_Header.Text = string.Empty;
                        ArtistField.Visibility = Visibility.Visible;
                        BtnEingabe.Visibility = Visibility.Visible;
                        break;

                    case "Song hinzufügen":
                    case "Song umbenennen":
                        if (button.Content.ToString() == "Song hinzufügen")
                        {
                            ListViewSongs.SelectedItem = null;
                        }
                        HideEverything();
                        tb_Header.Text = string.Empty;
                        SongField.Visibility = Visibility.Visible;
                        BtnEingabe.Visibility = Visibility.Visible;
                        break;

                    case "Album hinzufügen":
                    case "Album umbenennen":
                        if (button.Content.ToString() == "Album hinzufügen")
                        {
                            ListViewAlbums.SelectedItem = null;
                        }
                        HideEverything();
                        tb_Header.Text = string.Empty;
                        AlbumField.Visibility = Visibility.Visible;
                        BtnEingabe.Visibility = Visibility.Visible; 
                        break;


                    case "Artist löschen":
                        MessageBoxResult result = MessageBox.Show("Wollen Sie wirklich den Künstler löschen?", "Frage", MessageBoxButton.YesNo, MessageBoxImage.Question);

                        if (result == MessageBoxResult.Yes)
                        {
                            DeleteArtist();
                            HideEverything();
                            BtnAddArtist.Visibility = Visibility.Visible;
                            ListViewArtists.Visibility = Visibility.Visible;
                        }
                        break;

                    case "Song löschen":
                        result = MessageBox.Show("Wollen Sie wirklich den Song löschen?", "Frage", MessageBoxButton.YesNo, MessageBoxImage.Question);
                        if (result == MessageBoxResult.Yes)
                        {
                            DeleteSong();
                            HideEverything();
                            ListViewSongs.Visibility = Visibility.Visible;
                            BtnShowAlbums.Visibility = Visibility.Visible;
                            ArtistSelectedButtons.Visibility = Visibility.Visible;
                        }
                        break;

                    case "Album löschen":
                        result = MessageBox.Show("Wollen Sie wirklich den Song Album?", "Frage", MessageBoxButton.YesNo, MessageBoxImage.Question);
                        if (result == MessageBoxResult.Yes)
                        {
                            DeleteAlbum();
                            HideEverything();
                            ListViewAlbums.Visibility = Visibility.Visible;
                            BtnShowSongs.Visibility = Visibility.Visible;
                            ArtistSelectedButtons.Visibility = Visibility.Visible;
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                tb_Info.Text = ex.Message;
            }
        }

        // Funktion zum Verarbeiten von Benutzereingaben (Hinzufügen/Ändern von Künstlern, Songs, Alben)
        private void Submit()
        {
            if (ArtistField.Visibility == Visibility.Visible)
            {
                if (string.IsNullOrEmpty(tb_Lastname.Text) || string.IsNullOrEmpty(tb_Firstname.Text))
                {
                    tb_Info.Text = "* Pflichtfeld";
                    return;
                }
                else
                {
                    AddOrUpdateArtist();
                    HideEverything();
                    ShowArtists();
                    ListViewArtists.Visibility = Visibility.Visible;
                }
            }

            else if (SongField.Visibility == Visibility.Visible)
            {
                if (ListViewArtists.SelectedIndex == -1 || string.IsNullOrWhiteSpace(tb_Songtitel.Text))
                {
                    tb_Info.Text = "* Pflichtfeld";
                    return;
                }
                else
                {
                    AddOrUpdateSong();
                    HideEverything();
                    ShowSongs();
                    ListViewSongs.Visibility = Visibility.Visible;
                    ArtistSelectedButtons.Visibility = Visibility.Visible;
                    BtnShowAlbums.Visibility = Visibility.Visible;
                }
            }

            else if (AlbumField.Visibility == Visibility.Visible)
            {
                if (ListViewArtists.SelectedIndex == -1 || string.IsNullOrWhiteSpace(tb_Albumtitel.Text))
                {
                    tb_Info.Text = "* Pflichtfeld";
                    return;
                }
                else
                {
                    AddOrUpdateAlbum();
                    HideEverything();
                    ShowAlbums();
                    ListViewAlbums.Visibility = Visibility.Visible;
                    ArtistSelectedButtons.Visibility = Visibility.Visible;
                    BtnShowSongs.Visibility = Visibility.Visible;
                }
            }

        }

        #region Funktionen zum Hinzufügen oder Umbenennen von Künstlern, Songs oder Alben.
        private void AddOrUpdateArtist()
        {
            tb_Header.Text = "";

            if (ListViewArtists.SelectedItem != null)
            {
                RenameArtist();
            }
            else
            {
                AddArtist();
            }
        }

        private void AddOrUpdateSong()
        {
            tb_Header.Text = "";

            if (ListViewSongs.SelectedItem != null) RenameSong();
            
            else AddSong();
        }
        
        private void AddOrUpdateAlbum()
        {
            tb_Header.Text = "";

            if (ListViewAlbums.SelectedItem != null) RenameAlbum();

            else AddAlbum();
        }
        #endregion

        #region Aktionsmethoden
        private void ShowArtists()
        {
            artistList.Clear();

            try
            {
                using (MusicDatenbankEntities db = new MusicDatenbankEntities())
                {
                    var artists = db.Artists.ToList();

                    foreach (var artist in artists)
                    {
                        artistList.Add(new ModelArtist(artist.id_artist, artist.lastname, artist.firstname, artist.age ?? 0));
                    }
                    tb_Header.Text = "Folgende " + artistList.Count + " Künstler sind in der Datenbank gespeichert";
                    ListViewArtists.ItemsSource = artistList;
                }
            }
            catch (Exception ex)
            {
                tb_Info.Text = ex.Message;
            }
            ListViewArtists.SelectedItem = null;
        }

        private void ShowSongs()
        {
            songList.Clear();

            var selectedArtist = ListViewArtists.SelectedItem as ModelArtist;
            if (selectedArtist == null)
            {
                tb_Info.Text = "Bitte einen Artist auswählen.";
                return;
            }

            try
            {
                using (MusicDatenbankEntities db = new MusicDatenbankEntities())
                {
                    var list = db.Songs.Where(x => x.fk_artist == selectedArtist.Id_artist).ToList();

                    foreach (var item in list)
                    {
                        //songList.Add(new ModelSong(song.id_song, song.fk_artist, song.songtitle, song.release));
                        ModelSong song = new ModelSong(item.id_song, item.fk_artist, item.songtitle,item.release);
                        songList.Add(song);
                    }
                    ListViewSongs.ItemsSource = songList;
                    tb_Header.Text = "Songs von " + selectedArtist.Firstname + " " + selectedArtist.Lastname;
                }
            }
            catch (Exception ex)
            {
                tb_Info.Text = ex.Message;
            }
            ListViewSongs.SelectedItem = null;
        }

        private void ShowAlbums()
        {
            albumList.Clear();

            var selectedArtist = ListViewArtists.SelectedItem as ModelArtist;
            if (selectedArtist == null)
            {
                tb_Info.Text = "Bitte einen Artist auswählen.";
                return;
            }

            try
            {
                using (MusicDatenbankEntities db = new MusicDatenbankEntities())
                {
                    var list = db.Albums.Where(x => x.fk_artist == selectedArtist.Id_artist).ToList();

                    foreach (var item in list)
                    {
                        ModelAlbum album = new ModelAlbum(item.id_album, item.fk_artist, item.albumtitle,item.release);
                        albumList.Add(album);

                    }
                    ListViewAlbums.ItemsSource = albumList;
                    tb_Header.Text = "Albums von " + selectedArtist.Firstname + " " + selectedArtist.Lastname;
                }
            }
            catch (Exception ex)
            {
                tb_Info.Text = ex.Message;
            }
            ListViewAlbums.SelectedItem = null;
        }

        private void AddArtist()
        {
            try
            {
                using (MusicDatenbankEntities db = new MusicDatenbankEntities())
                {
                    var existingArtist = db.Artists.FirstOrDefault(x => x.lastname == tb_Lastname.Text && x.firstname == tb_Firstname.Text);
                    if (existingArtist != null)
                    {
                        tb_Info.Text = "Künstler existiert bereits in der Datenbank";
                        return;
                    }

                    var artist = new Artist();
                    artist.lastname = tb_Lastname.Text;
                    artist.firstname = tb_Firstname.Text;

                    if (int.TryParse(tb_Age.Text, out int age))
                    {
                        artist.age = age;
                    }
                    else
                    {
                        artist.age = null; // Assuming age is nullable in the Artist model
                    }

                    db.Artists.Add(artist);
                    db.SaveChanges();
                    tb_Info.Text = "Artist wurde erfolgreich hinzugefügt";
                }
            }
            catch (Exception ex)
            {
                tb_Info.Text = ex.Message;
            }
        }

        private void RenameArtist()
        {
            var selectedArtist = ListViewArtists.SelectedItem as ModelArtist;

            try
            {
                using (MusicDatenbankEntities db = new MusicDatenbankEntities())
                {
                    var artist = db.Artists.FirstOrDefault(x => x.id_artist == selectedArtist.Id_artist);
                    if (artist != null)
                    {
                        if (!string.IsNullOrEmpty(tb_Lastname.Text))
                            artist.lastname = tb_Lastname.Text;
                        if (!string.IsNullOrEmpty(tb_Firstname.Text))
                            artist.firstname = tb_Firstname.Text;
                        if(!string.IsNullOrEmpty(tb_Age.Text))
                            artist.age =Convert.ToInt32(tb_Age.Text);
                    }

                    db.SaveChanges();
                    tb_Info.Text = "Artist wurde erfolgreich umbenannt.";
                }
            }
            catch (Exception ex)
            {
                tb_Info.Text = ex.Message;
            }
        }

        private void AddSong()
        {
            try
            {
                using (MusicDatenbankEntities db = new MusicDatenbankEntities())
                {
                    // Check if song already exists for the artist
                    var selectedArtist = ListViewArtists.SelectedItem as ModelArtist;
                    var existingSong = db.Songs.FirstOrDefault(x => x.fk_artist == selectedArtist.Id_artist && x.songtitle == tb_Songtitel.Text);
                    if (existingSong != null)
                    {
                        tb_Info.Text = "Songtitel existiert bereits für diesen Künstler.";
                        return;
                    }

                    DateTime? releaseDate = null;
                    if (!string.IsNullOrEmpty(tb_ReleaseSong.Text))
                    {
                        if (DateTime.TryParse(tb_ReleaseSong.Text, out DateTime parsedDate))
                        {
                            releaseDate = parsedDate;
                        }
                    }
                    var song = new Song()
                    {
                        fk_artist = (ListViewArtists.SelectedItem as ModelArtist).Id_artist,
                        songtitle = tb_Songtitel.Text,
                        release = releaseDate
                    };

                    db.Songs.Add(song);
                    db.SaveChanges();
                    tb_Info.Text = "Song wurde erfolgreich hinzugefügt";
                }
            }
            catch (Exception ex)
            {
                tb_Info.Text = ex.Message;
            }
        }

        private void RenameSong()
        {
            var selectedSong = ListViewSongs.SelectedItem as ModelSong;
            try
            {
                using (MusicDatenbankEntities db = new MusicDatenbankEntities())
                {
                    var song = db.Songs.FirstOrDefault(x => x.id_song == selectedSong.Id);
                    if (song != null)
                    {
                        song.songtitle = tb_Songtitel.Text;
                        if(!string.IsNullOrEmpty(tb_ReleaseSong.Text))
                            song.release =Convert.ToDateTime(tb_ReleaseSong.Text);
                        
                        db.SaveChanges();
                        tb_Info.Text = "Song wurde erfolgreich umbenannt.";
                    }
                }
            }
            catch (Exception ex)
            {
                tb_Info.Text = ex.Message;
            }

            tb_Songtitel.Text = null;

            // Refresh song list after renaming
            ShowSongs();
        }

        private void AddAlbum()
        {
            var selectedArtist = ListViewArtists.SelectedItem as ModelArtist;

            try
            {
                using (MusicDatenbankEntities db = new MusicDatenbankEntities())
                {
                    // Check if album already exists for the artist
                    var existingAlbum = db.Albums.FirstOrDefault(x => x.fk_artist == selectedArtist.Id_artist && x.albumtitle == tb_Albumtitel.Text);
                    if (existingAlbum != null)
                    {
                        tb_Info.Text = "Albumtitel existiert bereits für diesen Künstler.";
                        return;
                    }

                    DateTime? releaseDate = null;
                    if (!string.IsNullOrEmpty(tb_ReleaseAlbum.Text))
                    {
                        if (DateTime.TryParse(tb_ReleaseAlbum.Text, out DateTime parsedDate))
                        {
                            releaseDate = parsedDate;
                        }
                    }

                    var album = new Album()
                    {
                        fk_artist = selectedArtist.Id_artist,
                        albumtitle = tb_Albumtitel.Text,
                        release = releaseDate
                    };

                    db.Albums.Add(album);
                    db.SaveChanges();
                    tb_Info.Text = "Album wurde erfolgreich hinzugefügt";
                }
            }
            catch (Exception ex)
            {
                tb_Info.Text = ex.Message;
            }
        }

        private void RenameAlbum()
        {
            var selectedAlbum = ListViewAlbums.SelectedItem as ModelAlbum;
            try
            {
                using (MusicDatenbankEntities db = new MusicDatenbankEntities())
                {
                    var album = db.Albums.FirstOrDefault(x => x.id_album == selectedAlbum.Id);
                    if (album != null)
                    {
                        album.albumtitle = tb_Albumtitel.Text;
                        if (!string.IsNullOrEmpty(tb_ReleaseAlbum.Text))
                            album.release = Convert.ToDateTime(tb_ReleaseAlbum.Text);
                        db.SaveChanges();
                        tb_Info.Text = "Album wurde erfolgreich umbenannt.";
                    }
                }
            }
            catch (Exception ex)
            {
                tb_Info.Text = ex.Message;
            }

            // Refresh album list after renaming
            ShowAlbums();
        }

        private void DeleteArtist()
        {
            var selectedArtist = ListViewArtists.SelectedItem as ModelArtist;
            if (selectedArtist == null)
            {
                tb_Info.Text = "Bitte einen Künstler auswählen.";
                return;
            }

            try
            {
                using (MusicDatenbankEntities db = new MusicDatenbankEntities())
                {
                    var artist = db.Artists.FirstOrDefault(x => x.id_artist == selectedArtist.Id_artist);
                    if (artist != null)
                    {
                        db.Artists.Remove(artist);
                        db.SaveChanges();
                        tb_Info.Text = "Künstler wurde erfolgreich gelöscht.";
                    }
                }
            }
            catch (Exception)
            {
                tb_Info.Text = "Der Künstler konnte nicht gelöscht werden\nLösche zuerst alle seine Songs und Alben";
            }

            // Refresh artist list after deletion
            ShowArtists();
        }

        private void DeleteSong()
        {
            var selectedSong = ListViewSongs.SelectedItem as ModelSong;
            if (selectedSong == null)
            {
                tb_Info.Text = "Bitte einen Song auswählen.";
                return;
            }

            try
            {
                using (MusicDatenbankEntities db = new MusicDatenbankEntities())
                {
                    var song = db.Songs.FirstOrDefault(x => x.id_song == selectedSong.Id);
                    if (song != null)
                    {
                        db.Songs.Remove(song);
                        db.SaveChanges();
                        tb_Info.Text = "Song wurde erfolgreich gelöscht.";
                    }
                }
            }
            catch (Exception ex)
            {
                tb_Info.Text = ex.Message;
            }

            // Refresh song list after deletion
            ShowSongs();
        }

        private void DeleteAlbum()
        {
            var selectedAlbum = ListViewAlbums.SelectedItem as ModelAlbum;
            if (selectedAlbum == null)
            {
                tb_Info.Text = "Bitte ein Album auswählen.";
                return;
            }

            try
            {
                using (MusicDatenbankEntities db = new MusicDatenbankEntities())
                {
                    var album = db.Albums.FirstOrDefault(x => x.id_album == selectedAlbum.Id);
                    if (album != null)
                    {
                        db.Albums.Remove(album);
                        db.SaveChanges();
                        tb_Info.Text = "Album wurde erfolgreich gelöscht.";
                    }
                }
            }
            catch (Exception ex)
            {
                tb_Info.Text = ex.Message;
            }

            // Refresh album list after deletion
            ShowAlbums();
        }
        #endregion 

        #region Auswahl geändert - Methoden
        private void ListViewArtists_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ListViewArtists.SelectedItem != null)
            {
                tb_Info.Text = "";
                ArtistSelectedButtons.Visibility = Visibility.Visible;
                BtnShowSongs.Visibility = Visibility.Visible;
                BtnShowAlbums.Visibility = Visibility.Visible;
            }
        }

        private void ListViewSongs_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ListViewSongs.SelectedItem != null)
            {
                tb_Info.Text = "";
                SongSelectedButtons.Visibility = Visibility.Visible;
            }
        }

        private void ListViewAlbums_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ListViewAlbums.SelectedItem != null)
            {
                tb_Info.Text = "";
                AlbumSelectedButtons.Visibility = Visibility.Visible;
            }
        }
        #endregion

        #region Sichtbarkeit, Effekte und Tooltips
        private void HideEverything()
        {
            ArtistSelectedButtons.Visibility = Visibility.Collapsed;
            AlbumSelectedButtons.Visibility = Visibility.Collapsed;
            SongSelectedButtons.Visibility = Visibility.Collapsed;

            ListViewArtists.Visibility    = Visibility.Collapsed;
            ListViewAlbums.Visibility    = Visibility.Collapsed;
            ListViewSongs.Visibility    = Visibility.Collapsed;

            BtnShowAlbums.Visibility   = Visibility.Collapsed;
            BtnShowSongs.Visibility   = Visibility.Collapsed;
            BtnEingabe.Visibility    = Visibility.Collapsed;

            ArtistField.Visibility   = Visibility.Collapsed;
            AlbumField.Visibility   = Visibility.Collapsed;
            SongField.Visibility   = Visibility.Collapsed;

            #region Eingabefelder zurücksetzen
            tb_Lastname.Text      = string.Empty;
            tb_Firstname.Text     = string.Empty;
            tb_Age.Text           = string.Empty;
            tb_Songtitel.Text     = string.Empty;
            tb_ReleaseSong.Text   = string.Empty;
            tb_Albumtitel.Text    = string.Empty;
            tb_ReleaseAlbum.Text  = string.Empty;
            #endregion
        }

        private void SetHoverEffect(DependencyObject parent, Color hoverColor, Color defaultColor)
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);

                if (child is Button button)
                {
                    button.MouseEnter += (s, e) => button.Foreground = new SolidColorBrush(Colors.Black);
                    button.MouseLeave += (s, e) => button.Foreground = new SolidColorBrush(hoverColor);
                }
                else if (child is ListView textblock)
                {
                    textblock.MouseEnter += (s, e) => textblock.Foreground = new SolidColorBrush(Colors.Gold);
                    textblock.MouseLeave += (s, e) => textblock.Foreground = new SolidColorBrush(Colors.Aqua);
                }

                // Recursively call for child elements
                SetHoverEffect(child, hoverColor, defaultColor);
            }
        }

        private void ToolTips()
        {
            BtnShowArtist.ToolTip = "Zeigt die in der Datenbank gespeicherten Künstler in einer Liste an.";
            BtnAddArtist.ToolTip = "Einen neuen Künstler hinzuzufügen.";
            BtnShowSongs.ToolTip = "Zeigt die in der Datenbak gespeicherten Lieder vom ausgewählten Künstler an.";
            BtnShowAlbums.ToolTip = "Zeigt die in der Datenbak gespeicherten Alben vom ausgewählten Künstler an.";
            ListViewArtists.ToolTip = "Wähle einen Künstler aus, um weitere Optionen zu sehen.";
            ListViewSongs.ToolTip = "Wähle ein Lied aus, um weitere Optionen zu sehen.";
            ListViewAlbums.ToolTip = "Wähle einen Album aus, um weitere Optionen zu sehen."; 
        }
        #endregion
    }
}
