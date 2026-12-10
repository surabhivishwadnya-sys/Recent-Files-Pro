using RecentFilesPro.Helpers;
using RecentFilesPro.Models;
using RecentFilesPro.Services;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;



namespace RecentFilesPro.ViewModels
{

    public class MainViewModel : INotifyPropertyChanged
    {


        private readonly FileScannerService scanner;

        private readonly IconExtractorService iconService;

        private readonly DatabaseService database;



        private CancellationTokenSource? cancellation;



        // Stores currently displayed files

        public ObservableCollection<FileItem> Files { get; set; }
            = new ObservableCollection<FileItem>();



        // Stores complete scanned data

        private List<FileItem> allFiles =
            new List<FileItem>();



        private string selectedCategory = "All";




        // Used to prevent unnecessary UI refresh

        private bool isRefreshing = false;






        // ================= STATISTICS =================



        private int totalFiles;


        public int TotalFiles
        {
            get => totalFiles;

            set
            {
                totalFiles = value;

                OnPropertyChanged(
                    nameof(TotalFiles));
            }
        }





        private int documentCount;


        public int DocumentCount
        {
            get => documentCount;

            set
            {
                documentCount = value;

                OnPropertyChanged(
                    nameof(DocumentCount));
            }
        }





        private int cdrCount;


        public int CdrCount
        {
            get => cdrCount;

            set
            {
                cdrCount = value;

                OnPropertyChanged(
                    nameof(CdrCount));
            }
        }





        private int psdCount;


        public int PsdCount
        {
            get => psdCount;

            set
            {
                psdCount = value;

                OnPropertyChanged(
                    nameof(PsdCount));
            }
        }

        // ================= DRIVE =================


        public string[] Drives { get; } =
        {
            "C:",
            "D:",
            "E:",
            "All Drives"
        };



        public int[] DaysOptions { get; } =
        {
            1,
            7,
            15,
            30,
            90
        };





        // Always start with D drive

        private string selectedDrive = "D:";


        public string SelectedDrive
        {
            get => selectedDrive;

            set
            {
                if (selectedDrive != value)
                {
                    selectedDrive = value;

                    OnPropertyChanged(
                        nameof(SelectedDrive));


                    // Manual drive change only

                    if (!isRefreshing)
                    {
                        _ = LoadDriveCacheAndRefresh();
                    }

                }
            }
        }





        // Always start with 15 days

        private int selectedDays = 15;


        public int SelectedDays
        {
            get => selectedDays;

            set
            {
                if (selectedDays != value)
                {
                    selectedDays = value;

                    OnPropertyChanged(
                        nameof(SelectedDays));


                    // Manual days change only

                    if (!isRefreshing)
                    {
                        _ = LoadDriveCacheAndRefresh();
                    }

                }
            }
        }







        // ================= STATUS =================


        private string status = "Ready";


        public string Status
        {
            get => status;

            set
            {
                status = value;

                OnPropertyChanged(
                    nameof(Status));
            }
        }







        // ================= SEARCH =================


        private string searchText = "";


        public string SearchText
        {
            get => searchText;

            set
            {

                searchText = value;


                if (string.IsNullOrWhiteSpace(searchText))
                {
                    FilterCategory(
                        selectedCategory);
                }

                else
                {
                    FilterFiles();
                }



                OnPropertyChanged(
                    nameof(SearchText));

            }

        }

        // ================= COMMANDS =================


        public ICommand ScanCommand { get; }


        public ICommand ShowAllCommand { get; }


        public ICommand ShowDocumentsCommand { get; }


        public ICommand ShowCdrCommand { get; }


        public ICommand ShowPsdCommand { get; }





        // ================= CONSTRUCTOR =================


        public MainViewModel()
        {

            scanner =
                new FileScannerService();


            iconService =
                new IconExtractorService();


            database =
                new DatabaseService();




            ScanCommand =
                new RelayCommand(async x =>
                {
                    await ScanFiles();
                });




            ShowAllCommand =
                new RelayCommand(x =>
                {
                    selectedCategory = "All";

                    FilterCategory("All");
                });




            ShowDocumentsCommand =
                new RelayCommand(x =>
                {
                    selectedCategory = "Document";

                    FilterCategory("Document");
                });




            ShowCdrCommand =
                new RelayCommand(x =>
                {
                    selectedCategory = "CorelDraw";

                    FilterCategory("CorelDraw");
                });




            ShowPsdCommand =
                new RelayCommand(x =>
                {
                    selectedCategory = "Photoshop";

                    FilterCategory("Photoshop");
                });





            // Always startup with D: drive

            selectedDrive = "D:";

            selectedDays = 15;



            // Load D cache instantly

            Task.Run(() =>
            {
                LoadFromDatabase();
            });


        }

        // ================= SCANNING =================


        private async Task ScanFiles(
            bool backgroundRefresh = false)
        {

            try
            {

                if (cancellation != null)
                {
                    cancellation.Cancel();
                }



                cancellation =
                    new CancellationTokenSource();



                var token =
                    cancellation.Token;




                if (!backgroundRefresh)
                {
                    Status =
                        "Scanning files...";
                }




                Progress<string> progress =
                    new Progress<string>(message =>
                    {
                        Status = message;
                    });





                var result =
                    await scanner.ScanAsync(
                        SelectedDrive,
                        SelectedDays,
                        progress,
                        token);





                if (token.IsCancellationRequested)
                    return;






                List<FileItem> newFiles =
                    result
                    .OrderByDescending(
                        x => x.DateModified)
                    .ToList();






                bool changed =
                    HasFilesChanged(
                        allFiles,
                        newFiles);






                // Update UI only if changed

                if (changed)
                {

                    allFiles =
                        newFiles;



                    CalculateStatistics();



                    App.Current.Dispatcher.Invoke(() =>
                    {

                        Files.Clear();



                        foreach (var file in allFiles)
                        {
                            Files.Add(file);
                        }


                    });

                }






                // Save cache silently

                await Task.Run(() =>
                {

                    database.SaveFiles(
                        allFiles,
                        SelectedDrive);


                });






                if (!backgroundRefresh)
                {

                    Status =
                        $"Scan completed : {Files.Count} files";

                }





                _ =
                LoadIconsAsync(token);



            }
            catch (Exception ex)
            {

                Status =
                    ex.Message;

            }

        }








        private bool HasFilesChanged(
            List<FileItem> oldFiles,
            List<FileItem> newFiles)
        {

            if (oldFiles.Count != newFiles.Count)
                return true;



            foreach (var file in newFiles)
            {

                var old =
                    oldFiles.FirstOrDefault(
                        x => x.FullPath ==
                        file.FullPath);



                if (old == null)
                    return true;



                if (old.DateModified !=
                   file.DateModified)
                    return true;

            }



            return false;

        }








        // ================= LOAD CACHE =================


        private void LoadFromDatabase()
        {

            try
            {

                // Always D drive cache

                var cachedFiles =
                    database.LoadFiles(
                        "D:");




                if (cachedFiles.Count > 0)
                {

                    allFiles =
                        cachedFiles
                        .OrderByDescending(
                            x => x.DateModified)
                        .ToList();




                    CalculateStatistics();




                    App.Current.Dispatcher.Invoke(() =>
                    {

                        Files.Clear();



                        foreach (var file in allFiles)
                        {
                            Files.Add(file);
                        }



                        Status =
                            $"Loaded {Files.Count} cached files";

                    });


                }
                else
                {

                    App.Current.Dispatcher.Invoke(async () =>
                    {
                        await ScanFiles();
                    });

                }





                // Silent refresh

                Task.Run(async () =>
                {

                    await ScanFiles(true);

                });


            }
            catch
            {

                App.Current.Dispatcher.Invoke(async () =>
                {
                    await ScanFiles();
                });

            }

        }

        // ================= ICON LOADING =================


        private async Task LoadIconsAsync(
            CancellationToken token)
        {

            await Task.Run(() =>
            {

                foreach (var file in allFiles)
                {

                    if (token.IsCancellationRequested)
                        break;


                    try
                    {

                        var icon =
                            iconService.GetIcon(
                                file.FullPath);



                        if (icon != null)
                        {

                            App.Current.Dispatcher.Invoke(() =>
                            {

                                file.Icon = icon;

                            });

                        }


                    }
                    catch
                    {

                    }

                }


            });

        }






        // ================= STATISTICS =================


        private void CalculateStatistics()
        {

            TotalFiles =
                allFiles.Count;



            DocumentCount =
                allFiles.Count(x =>
                    x.FileType == "Document"
                    ||
                    x.FileType == "Excel"
                    ||
                    x.FileType == "PowerPoint");



            CdrCount =
                allFiles.Count(x =>
                    x.FileType == "CorelDraw");



            PsdCount =
                allFiles.Count(x =>
                    x.FileType == "Photoshop");

        }







        // ================= CATEGORY FILTER =================


        private void FilterCategory(
            string category)
        {

            Files.Clear();



            IEnumerable<FileItem> filtered;



            if (category == "All")
            {
                filtered = allFiles;
            }


            else if (category == "Document")
            {

                filtered =
                    allFiles.Where(x =>
                        x.FileType == "Document"
                        ||
                        x.FileType == "Excel"
                        ||
                        x.FileType == "PowerPoint");

            }


            else
            {

                filtered =
                    allFiles.Where(x =>
                        x.FileType == category);

            }




            foreach (var file in filtered)
            {
                Files.Add(file);
            }



            Status =
                $"{Files.Count} files displayed";

        }







        // ================= SEARCH FILTER =================


        private void FilterFiles()
        {

            Files.Clear();



            foreach (var file in allFiles)
            {


                bool categoryMatch;


                if (selectedCategory == "All")
                {
                    categoryMatch = true;
                }


                else if (selectedCategory == "Document")
                {

                    categoryMatch =
                        file.FileType == "Document"
                        ||
                        file.FileType == "Excel"
                        ||
                        file.FileType == "PowerPoint";

                }


                else
                {

                    categoryMatch =
                        file.FileType ==
                        selectedCategory;

                }





                bool searchMatch =
                    file.Name.Contains(
                        SearchText,
                        StringComparison.OrdinalIgnoreCase)

                    ||

                    file.Extension.Contains(
                        SearchText,
                        StringComparison.OrdinalIgnoreCase)

                    ||

                    file.FullPath.Contains(
                        SearchText,
                        StringComparison.OrdinalIgnoreCase);





                if (categoryMatch && searchMatch)
                {
                    Files.Add(file);
                }


            }



            Status =
                $"{Files.Count} files found";

        }







        // ================= PROPERTY CHANGED =================


        public event PropertyChangedEventHandler?
            PropertyChanged;



        private void OnPropertyChanged(
            string propertyName)
        {

            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));

        }

        private async Task LoadDriveCacheAndRefresh()
        {

            try
            {

                var cachedFiles =
                    await Task.Run(() =>
                    {
                        return database.LoadFiles(
                            SelectedDrive);
                    });



                if (cachedFiles.Count > 0)
                {

                    allFiles =
                        cachedFiles
                        .OrderByDescending(
                            x => x.DateModified)
                        .ToList();



                    CalculateStatistics();



                    App.Current.Dispatcher.Invoke(() =>
                    {

                        Files.Clear();


                        foreach (var file in allFiles)
                        {
                            Files.Add(file);
                        }


                        Status =
                            $"Loaded {Files.Count} cached files";

                    });

                }



                // refresh silently

                await ScanFiles(true);


            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                Status = ex.Message;
            }

        }
    }
}