using RecentFilesPro.Helpers;
using RecentFilesPro.Models;
using RecentFilesPro.Services;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows.Input;

namespace RecentFilesPro.ViewModels
{
    public class FavoritesViewModel : INotifyPropertyChanged
    {

        private readonly FavoritesService service;
        private readonly IconExtractorService iconService;


        public ObservableCollection<FavoriteItem> Favorites { get; set; }

        private ObservableCollection<FavoriteItem> allFavorites;




        public ICommand RemoveCommand { get; }





        public FavoritesViewModel()
        {

            service = new FavoritesService();

            iconService = new IconExtractorService();



            var saved =
                service.LoadFavorites();



            foreach (var item in saved)
            {
                item.Icon =
                    iconService.GetIcon(
                        item.FullPath);
            }



            saved =
    saved
    .OrderByDescending(x => x.IsPinned)
    .ToList();


            allFavorites =
                new ObservableCollection<FavoriteItem>(
                    saved);


            Favorites =
                new ObservableCollection<FavoriteItem>(
                    saved);



            RemoveCommand =
                new RelayCommand(
                    RemoveFavorite);

        }







        private string searchText = "";

        public string SearchText
        {
            get => searchText;

            set
            {
                searchText = value;

                FilterFavorites();

                OnPropertyChanged(
                    nameof(SearchText));
            }
        }








        private void FilterFavorites()
        {

            Favorites.Clear();



            foreach (var item in allFavorites)
            {

                if (string.IsNullOrWhiteSpace(SearchText)
                    ||
                    item.Name.Contains(
                        SearchText,
                        StringComparison.OrdinalIgnoreCase)

                    ||
                    item.FullPath.Contains(
                        SearchText,
                        StringComparison.OrdinalIgnoreCase))
                {

                    Favorites.Add(item);

                }

            }

        }









        public void AddFavorite(string path)
        {

            if (allFavorites.Any(x =>
                x.FullPath.Equals(
                    path,
                    StringComparison.OrdinalIgnoreCase)))
            {
                return;
            }



            FavoriteItem item =
                new FavoriteItem
                {
                    FullPath = path,

                    Name =
                        Path.GetFileName(path),

                    IsFolder =
                        Directory.Exists(path)
                };



            item.Icon =
                iconService.GetIcon(
                    item.FullPath);



            service.AddFavorite(item);



            allFavorites.Add(item);

            Favorites.Add(item);

        }








        private void RemoveFavorite(object? parameter)
        {

            if (parameter is FavoriteItem item)
            {

                service.RemoveFavorite(item);



                allFavorites.Remove(item);



                Favorites.Remove(item);

            }

        }
        public void PinFavorite(FavoriteItem item)
        {
            item.IsPinned = true;

            SortFavorites();

            service.SaveFavorites(
                allFavorites.ToList());
        }



        public void UnpinFavorite(FavoriteItem item)
        {
            item.IsPinned = false;

            SortFavorites();

            service.SaveFavorites(
                allFavorites.ToList());
        }






        public event PropertyChangedEventHandler?
            PropertyChanged;



        private void OnPropertyChanged(string name)
        {

            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(name));

        }

        public void SortFavorites()
        {
            var sorted =
                allFavorites
                .OrderByDescending(x => x.IsPinned)
                .ToList();


            allFavorites.Clear();


            foreach (var item in sorted)
            {
                allFavorites.Add(item);
            }


            Favorites.Clear();


            foreach (var item in sorted)
            {
                Favorites.Add(item);
            }


            service.SaveFavorites(sorted);
        }

        public void RemoveFavoriteItem(FavoriteItem item)
        {
            RemoveFavorite(item);
        }
    }
}