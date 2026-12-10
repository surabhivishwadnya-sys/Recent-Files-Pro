using System;
using System.ComponentModel;
using System.Text.Json.Serialization;
using System.Windows.Media;

namespace RecentFilesPro.Models
{
    public class FavoriteItem : INotifyPropertyChanged
    {


        public string Name { get; set; } = "";


        public string FullPath { get; set; } = "";


        public bool IsFolder { get; set; }




        public string Type
        {
            get
            {
                if (IsFolder)
                    return "Folder";


                return System.IO.Path
                    .GetExtension(FullPath)
                    .ToUpper();
            }
        }





        // IMPORTANT
        // Do not save icon in JSON

        [JsonIgnore]
        public ImageSource? Icon { get; set; }






        public event PropertyChangedEventHandler?
            PropertyChanged;



        private void OnPropertyChanged(
            string name)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(name));
        }
        private bool isPinned;

        public bool IsPinned
        {
            get => isPinned;
            set
            {
                isPinned = value;
                OnPropertyChanged(nameof(IsPinned));
            }
        }

    }
}