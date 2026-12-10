using RecentFilesPro.ViewModels;
using RecentFilesPro.Models;
using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;




namespace RecentFilesPro.Views
{
    public partial class FavoritesWindow : Window
    {

        private readonly FavoritesViewModel viewModel;



        public FavoritesWindow()
        {
            InitializeComponent();

            viewModel = new FavoritesViewModel();

            DataContext = viewModel;

            Loaded += FavoritesWindow_Loaded;
        }






        private void FavoritesWindow_Closed(
            object? sender,
            EventArgs e)
        {

            if (System.Windows.Application.Current.MainWindow
                is MainWindow main)
            {

                if (main.DataContext
                    is MainViewModel vm)
                {
                   
                }

            }

        }







        private void FavoritesWindow_Loaded(
            object sender,
            RoutedEventArgs e)
        {
            SetPosition();
        }






        private void SetPosition()
        {
            var area = SystemParameters.WorkArea;


            Left = area.Right - Width - 20;


            Top = area.Bottom - Height - 20;
        }







        private void FavoritesWindow_DragEnter(
    object sender,
    System.Windows.DragEventArgs e)
        {
            if (e.Data.GetDataPresent(
                System.Windows.DataFormats.FileDrop))
            {
                e.Effects =
                    System.Windows.DragDropEffects.Copy;
            }
            else
            {
                e.Effects =
                    System.Windows.DragDropEffects.None;
            }

            e.Handled = true;
        }




        private void FavoritesWindow_Drop(
            object sender,
            System.Windows.DragEventArgs e)
        {

            if (e.Data.GetData(
                System.Windows.DataFormats.FileDrop)
                is string[] files)
            {

                foreach (string file in files)
                {

                    viewModel.AddFavorite(file);

                }

            }

        }







        







        private void Favorite_DoubleClick(
            object sender,
            System.Windows.Input.MouseButtonEventArgs e)
        {

            if (sender is System.Windows.Controls.ListView list &&
                list.SelectedItem is FavoriteItem item)
            {

                OpenItem(item);

            }

        }







        private void OpenItem(FavoriteItem item)
        {

            try
            {

                if (item.IsFolder)
                {

                    Process.Start(
                        "explorer.exe",
                        item.FullPath);

                }
                else
                {

                    Process.Start(
                        new ProcessStartInfo
                        {
                            FileName = item.FullPath,
                            UseShellExecute = true
                        });

                }

            }
            catch
            {

            }

        }








        private FavoriteItem? GetSelectedFavorite(object sender)
        {
            if (sender is MenuItem menu)
            {
                return menu.DataContext as FavoriteItem;
            }

            return null;
        }







        private void OpenFavorite_Click(
            object sender,
            RoutedEventArgs e)
        {

            var item = GetSelectedFavorite(sender);


            if (item != null)
            {
                OpenItem(item);
            }

        }







        private void OpenLocation_Click(
    object sender,
    RoutedEventArgs e)
        {
            try
            {
                if (sender is System.Windows.Controls.Button button)
                {
                    if (button.DataContext is FavoriteItem item)
                    {
                        if (File.Exists(item.FullPath))
                        {
                            Process.Start(
                                new ProcessStartInfo
                                {
                                    FileName = "explorer.exe",
                                    Arguments = $"/select,\"{item.FullPath}\"",
                                    UseShellExecute = true
                                });
                        }
                        else if (Directory.Exists(item.FullPath))
                        {
                            Process.Start(
                                new ProcessStartInfo
                                {
                                    FileName = item.FullPath,
                                    UseShellExecute = true
                                });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(ex.Message);
            }
        }







        
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Pin_Click(object sender, RoutedEventArgs e)
        {
            if (sender is MenuItem menu &&
               menu.CommandParameter is FavoriteItem item)
            {
                viewModel.PinFavorite(item);
            }
        }



        private void Unpin_Click(object sender, RoutedEventArgs e)
        {
            if (sender is MenuItem menu &&
               menu.CommandParameter is FavoriteItem item)
            {
                viewModel.UnpinFavorite(item);
            }
        }



        private void RemoveFavorite_Click(
    object sender,
    RoutedEventArgs e)
        {
            if (sender is MenuItem menu &&
               menu.CommandParameter is FavoriteItem item)
            {
                viewModel.RemoveFavoriteItem(item);
            }
        }


    }
}