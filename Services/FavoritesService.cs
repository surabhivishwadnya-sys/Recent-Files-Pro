using RecentFilesPro.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;


namespace RecentFilesPro.Services
{
    public class FavoritesService
    {

        private readonly string filePath;



        public FavoritesService()
        {

            string folder =
                Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.ApplicationData),
                    "RecentFilesPro");


            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }



            filePath =
                Path.Combine(
                    folder,
                    "favorites.json");

        }







        public List<FavoriteItem> LoadFavorites()
        {

            try
            {

                if (!File.Exists(filePath))
                    return new List<FavoriteItem>();



                string json =
                    File.ReadAllText(filePath);



                return JsonSerializer
                    .Deserialize<List<FavoriteItem>>(json)
                    ?? new List<FavoriteItem>();

            }
            catch
            {

                return new List<FavoriteItem>();

            }

        }









        public void AddFavorite(
            FavoriteItem item)
        {

            var favorites =
                LoadFavorites();



            bool exists =
                favorites.Any(x =>
                    x.FullPath.Equals(
                        item.FullPath,
                        StringComparison.OrdinalIgnoreCase));



            if (!exists)
            {

                favorites.Add(item);


                SaveFavorites(favorites);

            }

        }









        public void RemoveFavorite(
            FavoriteItem item)
        {

            var favorites =
                LoadFavorites();



            var remove =
                favorites.FirstOrDefault(x =>
                    x.FullPath.Equals(
                        item.FullPath,
                        StringComparison.OrdinalIgnoreCase));



            if (remove != null)
            {

                favorites.Remove(remove);


                SaveFavorites(favorites);

            }

        }








        public void SaveFavorites(
    List<FavoriteItem> favorites)
        {

            string json =
                JsonSerializer.Serialize(
                    favorites,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });



            File.WriteAllText(
                filePath,
                json);

        }


    }
}