using RecentFilesPro.Models;

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace RecentFilesPro.Services
{
    public class FileScannerService
    {

        private readonly string[] ignoredFolders =
        {
            "Windows",
            "Program Files",
            "Program Files (x86)",
            "$Recycle.Bin",
            "System Volume Information",
            "node_modules",
            ".git",
            ".vs",
            "bin",
            "obj"
        };



        public async Task<List<FileItem>> ScanAsync(
            string drive,
            int days,
            IProgress<string>? progress,
            CancellationToken token)
        {

            return await Task.Run(() =>
            {

                ConcurrentBag<FileItem> files =
                    new ConcurrentBag<FileItem>();



                DateTime limit =
                    DateTime.Now.AddDays(-days);



                string path = drive;



                if (path.Length == 2 &&
                    path.EndsWith(":"))
                {
                    path += "\\";
                }



                progress?.Report(
                    $"Scanning {path}");



                ScanFolderParallel(
                    path,
                    limit,
                    files,
                    token,
                    progress);



                progress?.Report(
                    $"Found {files.Count} files");



                return files
                    .OrderByDescending(
                        x => x.DateModified)
                    .ToList();



            }, token);

        }







        private void ScanFolderParallel(
            string path,
            DateTime limit,
            ConcurrentBag<FileItem> files,
            CancellationToken token,
            IProgress<string>? progress)
        {

            if (token.IsCancellationRequested)
                return;



            try
            {

                DirectoryInfo dir =
                    new DirectoryInfo(path);



                if (ignoredFolders.Contains(
                    dir.Name,
                    StringComparer.OrdinalIgnoreCase))
                {
                    return;
                }





                // Scan files in current folder

                try
                {

                    foreach (FileInfo file in
                        dir.EnumerateFiles())
                    {

                        if (token.IsCancellationRequested)
                            return;



                        try
                        {

                            if (file.LastWriteTime < limit)
                                continue;



                            string ext =
                                file.Extension
                                .ToLower();



                            if (ext == ".exe" ||
                                ext == ".dll" ||
                                ext == ".pdb")
                            {
                                continue;
                            }





                            files.Add(
                                new FileItem
                                {

                                    Name =
                                        file.Name,


                                    FullPath =
                                        file.FullName,


                                    Extension =
                                        file.Extension,


                                    DateModified =
                                        file.LastWriteTime,


                                    FileType =
                                        GetFileType(ext)

                                });


                        }
                        catch (UnauthorizedAccessException)
                        {
                        }
                        catch (IOException)
                        {
                        }

                    }

                }
                catch (UnauthorizedAccessException)
                {
                }
                catch (IOException)
                {
                }





                // Get sub folders

                List<DirectoryInfo> folders =
                    new();



                try
                {

                    folders =
                        dir.EnumerateDirectories()
                        .ToList();

                }
                catch (UnauthorizedAccessException)
                {
                }
                catch (IOException)
                {
                }





                // Parallel folder scanning

                Parallel.ForEach(
                    folders,
                    new ParallelOptions
                    {
                        MaxDegreeOfParallelism =
                            Environment.ProcessorCount,

                        CancellationToken =
                            token
                    },

                    folder =>
                    {

                        ScanFolderParallel(
                            folder.FullName,
                            limit,
                            files,
                            token,
                            progress);

                    });


            }
            catch (UnauthorizedAccessException)
            {
            }
            catch (IOException)
            {
            }

        }







        private string GetFileType(
            string ext)
        {

            return ext switch
            {

                ".pdf" =>
                    "PDF",


                ".doc" or ".docx" =>
                    "Document",


                ".xls" or ".xlsx" =>
                    "Excel",


                ".ppt" or ".pptx" =>
                    "PowerPoint",


                ".jpg" or ".jpeg" or ".png" =>
                    "Image",


                ".psd" =>
                    "Photoshop",


                ".cdr" =>
                    "CorelDraw",


                ".mp4" or ".avi" =>
                    "Video",


                _ =>
                    "Other"

            };

        }

    }
}