using RecentFilesPro.ViewModels;
using System;
using System.Diagnostics;
using System.Windows;


namespace RecentFilesPro.Views
{
    public partial class MainWindow : Window
    {

        public MainWindow()
        {
            InitializeComponent();

            DataContext = new MainViewModel();

            Loaded += MainWindow_Loaded;
        }



        private void MainWindow_Loaded(
            object sender,
            RoutedEventArgs e)
        {
            SetPosition();
        }



        private void SetPosition()
        {

            var area =
                SystemParameters.WorkArea;


            Left =
                area.Right - Width - 20;


            Top =
                area.Bottom - Height - 20;

        }





        private void FilesList_MouseDoubleClick(
            object sender,
            System.Windows.Input.MouseButtonEventArgs e)
        {

            if (sender is System.Windows.Controls.ListView list &&
               list.SelectedItem is RecentFilesPro.Models.FileItem item)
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
                catch (OperationCanceledException)
                {
                    return;
                }
                catch
                {
                }

            }

        }







        private void TotalCard_Click(
            object sender,
            System.Windows.Input.MouseButtonEventArgs e)
        {

            if (DataContext is MainViewModel vm)
            {
                vm.ShowAllCommand?.Execute(null);
            }

        }






        private void DocumentCard_Click(
            object sender,
            System.Windows.Input.MouseButtonEventArgs e)
        {

            if (DataContext is MainViewModel vm)
            {
                vm.ShowDocumentsCommand?.Execute(null);
            }

        }







        private void CdrCard_Click(
            object sender,
            System.Windows.Input.MouseButtonEventArgs e)
        {

            if (DataContext is MainViewModel vm)
            {
                vm.ShowCdrCommand?.Execute(null);
            }

        }







        private void PsdCard_Click(
            object sender,
            System.Windows.Input.MouseButtonEventArgs e)
        {

            if (DataContext is MainViewModel vm)
            {
                vm.ShowPsdCommand?.Execute(null);
            }

        }







        private void Favorites_Click(
            object sender,
            RoutedEventArgs e)
        {

            FavoritesWindow window =
                new FavoritesWindow();

            window.Show();

        }








        private void OpenLocation_Click(
    object sender,
    RoutedEventArgs e)
        {

            if (sender is System.Windows.Controls.Button button &&
               button.DataContext is RecentFilesPro.Models.FileItem item)
            {

                try
                {

                    if (System.IO.File.Exists(item.FullPath))
                    {

                        Process.Start(
                            new ProcessStartInfo
                            {
                                FileName = "explorer.exe",
                                Arguments =
                                $"/select,\"{item.FullPath}\"",
                                UseShellExecute = true
                            });

                    }

                    else if (System.IO.Directory.Exists(item.FullPath))
                    {

                        Process.Start(
                            new ProcessStartInfo
                            {
                                FileName = item.FullPath,
                                UseShellExecute = true
                            });

                    }

                }
                catch (Exception ex)
                {

                    System.Windows.MessageBox.Show(ex.Message);

                }

            }

        }
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

    }
}