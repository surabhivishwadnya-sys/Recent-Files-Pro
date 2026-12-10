using System;
using System.ComponentModel;
using System.Windows.Media;

namespace RecentFilesPro.Models
{
    public class FileItem : INotifyPropertyChanged
    {

        public string Name { get; set; } = "";

        public string FullPath { get; set; } = "";

        public string Extension { get; set; } = "";

        public string FileType { get; set; } = "";

        public DateTime DateModified { get; set; }

        public bool IsFolder { get; set; }


        private ImageSource? icon;

        public ImageSource? Icon
        {
            get => icon;

            set
            {
                icon = value;
                OnPropertyChanged(nameof(Icon));
            }
        }



        private bool isFavorite;

        public bool IsFavorite
        {
            get => isFavorite;

            set
            {
                if (isFavorite != value)
                {
                    isFavorite = value;

                    FavoriteIcon =
                        isFavorite ? "★" : "⭐";

                    OnPropertyChanged(nameof(IsFavorite));
                }
            }
        }



        private string favoriteIcon = "⭐";

        public string FavoriteIcon
        {
            get => favoriteIcon;

            set
            {
                favoriteIcon = value;

                OnPropertyChanged(nameof(FavoriteIcon));
            }
        }



        public string DisplayDate
        {
            get
            {
                return DateModified.ToString("dd MMM yyyy");
            }
        }



        public event PropertyChangedEventHandler?
            PropertyChanged;



        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(name));
        }

    }
}