using Microsoft.Data.Sqlite;
using RecentFilesPro.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace RecentFilesPro.Services
{
    public class DatabaseService
    {

        private readonly string databasePath;
        private readonly string connectionString;



        public DatabaseService()
        {

            string folder =
                Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.ApplicationData),
                    "RecentFilesPro");



            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);



            databasePath =
                Path.Combine(
                    folder,
                    "RecentFiles.db");



            connectionString =
                $"Data Source={databasePath}";



            CreateDatabase();

        }







        private void CreateDatabase()
        {

            using var connection =
                new SqliteConnection(connectionString);


            connection.Open();



            string sql =
            @"
            CREATE TABLE IF NOT EXISTS Files
            (
                FullPath TEXT PRIMARY KEY,
                Name TEXT,
                Extension TEXT,
                FileType TEXT,
                DateModified TEXT,
                IsFolder INTEGER,
                Drive TEXT
            );
            ";



            using var command =
                new SqliteCommand(
                    sql,
                    connection);



            command.ExecuteNonQuery();

        }








        public bool DatabaseExists()
        {
            return File.Exists(databasePath);
        }









        // SAVE CACHE FOR SELECTED DRIVE

        public void SaveFiles(
            List<FileItem> files,
            string drive)
        {


            using var connection =
                new SqliteConnection(connectionString);



            connection.Open();



            using var transaction =
                connection.BeginTransaction();



            try
            {


                // Delete old cache of same drive

                using (var delete =
                    new SqliteCommand(
                        "DELETE FROM Files WHERE Drive=@Drive",
                        connection,
                        transaction))
                {


                    delete.Parameters.AddWithValue(
                        "@Drive",
                        drive);



                    delete.ExecuteNonQuery();

                }






                string sql =
                @"
                INSERT OR REPLACE INTO Files
                (
                    FullPath,
                    Name,
                    Extension,
                    FileType,
                    DateModified,
                    IsFolder,
                    Drive
                )
                VALUES
                (
                    @FullPath,
                    @Name,
                    @Extension,
                    @FileType,
                    @DateModified,
                    @IsFolder,
                    @Drive
                );
                ";





                using var command =
                    new SqliteCommand(
                        sql,
                        connection,
                        transaction);





                foreach (var file in files)
                {


                    command.Parameters.Clear();



                    command.Parameters.AddWithValue(
                        "@FullPath",
                        file.FullPath);



                    command.Parameters.AddWithValue(
                        "@Name",
                        file.Name);



                    command.Parameters.AddWithValue(
                        "@Extension",
                        file.Extension);



                    command.Parameters.AddWithValue(
                        "@FileType",
                        file.FileType);



                    command.Parameters.AddWithValue(
                        "@DateModified",
                        file.DateModified.ToString("O"));



                    command.Parameters.AddWithValue(
                        "@IsFolder",
                        file.IsFolder ? 1 : 0);



                    command.Parameters.AddWithValue(
                        "@Drive",
                        drive);




                    command.ExecuteNonQuery();

                }





                transaction.Commit();


            }
            catch
            {

                transaction.Rollback();

                throw;

            }


        }









        // LOAD CACHE FOR SELECTED DRIVE

        public List<FileItem> LoadFiles(string drive)
        {

            List<FileItem> files =
                new();




            using var connection =
                new SqliteConnection(connectionString);



            connection.Open();





            string sql =
            @"
            SELECT
                FullPath,
                Name,
                Extension,
                FileType,
                DateModified,
                IsFolder

            FROM Files

            WHERE Drive=@Drive

            ORDER BY DateModified DESC;
            ";






            using var command =
                new SqliteCommand(
                    sql,
                    connection);





            command.Parameters.AddWithValue(
                "@Drive",
                drive);






            using var reader =
                command.ExecuteReader();







            while (reader.Read())
            {


                DateTime modified;



                DateTime.TryParse(
                    reader["DateModified"].ToString(),
                    null,
                    DateTimeStyles.RoundtripKind,
                    out modified);






                files.Add(new FileItem
                {

                    FullPath =
                        reader["FullPath"].ToString() ?? "",


                    Name =
                        reader["Name"].ToString() ?? "",


                    Extension =
                        reader["Extension"].ToString() ?? "",


                    FileType =
                        reader["FileType"].ToString() ?? "",


                    DateModified =
                        modified,


                    IsFolder =
                        Convert.ToInt32(
                            reader["IsFolder"]) == 1

                });


            }





            return files;

        }








        // CHECK WHETHER DRIVE CACHE EXISTS

        public bool HasCache(string drive)
        {

            using var connection =
                new SqliteConnection(connectionString);



            connection.Open();



            using var command =
                new SqliteCommand(
                    "SELECT COUNT(*) FROM Files WHERE Drive=@Drive",
                    connection);



            command.Parameters.AddWithValue(
                "@Drive",
                drive);



            long count =
                (long)command.ExecuteScalar();



            return count > 0;

        }



    }
}