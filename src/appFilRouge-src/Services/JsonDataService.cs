///ETML
///Author      : Kentin Fankhauser
///Date        : 20.11.2026
///Description : Storage service: reads and writes the ingredients and meals in a JSON file

using appFilRouge.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace appFilRouge.Services
{
    /// <summary>
    /// Stores the ingredients and meals in a JSON file (data.json) on the device.
    /// Data is kept in memory after the first read, and every method takes _lock
    /// so only one operation at a time can read or change it.
    /// </summary>
    public class JsonDataService : IDataService
    {
        // Shape of data.json
        private class Store
        {
            public List<Ingredient> Ingredients { get; set; } = new();
            public List<Meal> Meals { get; set; } = new();
        }

        // Readable file while you debug
        private static readonly JsonSerializerOptions Options = new()
        {
            WriteIndented = true
        };

        // Where the file lives on the device
        private readonly string _path =
            Path.Combine(FileSystem.AppDataDirectory, "data.json");

        // Allows only one operation at a time on the data
        private readonly SemaphoreSlim _lock = new(1, 1);

        // In-memory cache, null until the first load
        private Store? _store;

        /// <summary>
        /// Returns the data, read from data.json the first time, then from the memory cache.
        /// A corrupted file is backed up (.bak) and replaced by empty data.
        /// Must be called under _lock.
        /// </summary>
        /// <returns>The ingredients and meals</returns>
        private async Task<Store> LoadAsync()
        {
            if (_store is not null) return _store;
            if (File.Exists(_path))
            {
                try
                {
                    var json = await File.ReadAllTextAsync(_path);
                    _store = JsonSerializer.Deserialize<Store>(json);
                }
                catch (JsonException)
                {
                    // Use of System.Diagnostics.Debug.WriteLine for the message to appear on IOS or Android
                    System.Diagnostics.Debug.WriteLine("Corrupted File: The Json file seems to have an issue !");

                    // Backup of the corrupted file
                    File.Copy(_path, _path + ".bak", overwrite: true);
                }
            }

            _store ??= new Store();
            return _store;
        }

        /// <summary>
        /// Writes the data to data.json. The content is first written to a temporary file,
        /// then renamed: if the app stops during the write, data.json is not left half written.
        /// Must be called under _lock.
        /// </summary>
        private async Task SaveAsync()
        {
            // Transforms _store object to Json string
            string content = JsonSerializer.Serialize(_store!, Options);

            // Temporary file path
            string tmp = _path + ".tmp";

            // Write the content to the tmp file
            await File.WriteAllTextAsync(tmp, content);

            // Renames data.json.tmp to data.json & overwrite : true because data.json already exsits
            File.Move(tmp, _path, overwrite: true);
        }

        /// <summary>
        /// Reads every ingredient
        /// </summary>
        /// <returns>The ingredients sorted by name</returns>
        public async Task<List<Ingredient>> GetIngredientsAsync()
        {
            //Only one operation at a time; finally always releases the lock, even after an error
            await _lock.WaitAsync();
            try
            {
                var s = await LoadAsync();
                return s.Ingredients.OrderBy(i => i.Name).ToList();
            }
            finally { _lock.Release(); }
        }

        /// <summary>
        /// Adds a new ingredient, or replaces the existing one with the same Id (edition)
        /// </summary>
        /// <param name="ingredient">Ingredient to save</param>
        public async Task SaveIngredientAsync(Ingredient ingredient)
        {
            await _lock.WaitAsync();
            try
            {
                var s = await LoadAsync();
                //Same Id found = edition (replace), not found = new ingredient (add)
                var index = s.Ingredients.FindIndex(i => i.Id == ingredient.Id);
                if (index >= 0)
                {
                    s.Ingredients[index] = ingredient;
                }
                else { s.Ingredients.Add(ingredient); }
                await SaveAsync();
            }
            finally { _lock.Release(); }
        }

        /// <summary>
        /// Deletes an ingredient, unless it is used in a meal
        /// </summary>
        /// <param name="id">Id of the ingredient to delete</param>
        /// <returns>true = deleted, false = refused (ingredient used in a meal)</returns>
        public async Task<bool> DeleteIngredientAsync(Guid id)
        {
            await _lock.WaitAsync();
            try
            {
                var s = await LoadAsync();

                // Check if any meals has in its items the id corresponding to the ingredient to be deleted
                bool inUse = s.Meals.Any(m => m.Items.Any(item => item.IngredientId == id));

                // If ingredient is used then refuse to delete
                if (inUse) { return false; }
                s.Ingredients.RemoveAll(i => i.Id == id);
                await SaveAsync();
                return true;
            }
            finally { _lock.Release(); }
        }

        /// <summary>
        /// Adds a new meal, or replaces the existing one with the same Id (edition)
        /// </summary>
        /// <param name="meal">Meal to save</param>
        public async Task SaveMealAsync(Meal meal)
        {
            await _lock.WaitAsync();
            try
            {
                var s = await LoadAsync();
                //Same Id found = edition (replace), not found = new meal (add)
                var index = s.Meals.FindIndex(i => i.Id == meal.Id);
                if (index >= 0)
                {
                    s.Meals[index] = meal;
                }
                else { s.Meals.Add(meal); }
                await SaveAsync();
            }
            finally { _lock.Release(); }
        }
        /// <summary>
        /// Deletes a meal
        /// </summary>
        /// <param name="id">Id of the meal to delete</param>
        public async Task DeleteMealAsync(Guid id)
        {
            await _lock.WaitAsync();
            try
            {
                var s = await LoadAsync();
                s.Meals.RemoveAll(i => i.Id == id);
                await SaveAsync();
            }
            finally { _lock.Release(); }
        }
        /// <summary>
        /// Finds the meals that use an ingredient (used for the refused delete message)
        /// </summary>
        /// <param name="ingredientId">Id of the ingredient</param>
        /// <returns>The meals using it, sorted by name (empty list = unused)</returns>
        public async Task<List<Meal>> GetMealsUsingIngredientAsync(Guid ingredientId)
        {
            await _lock.WaitAsync();
            try
            {
                var s = await LoadAsync();
                return s.Meals
                .Where(m => m.Items.Any(item => item.IngredientId == ingredientId))
                .OrderBy(m => m.Name)
                .ToList();
            }
            finally { _lock.Release(); }
        }

        /// <summary>
        /// Reads every meal and reconnects their items to the ingredients, so the totals are correct
        /// </summary>
        /// <returns>The meals sorted by name</returns>
        public async Task<List<Meal>> GetMealsAsync()
        {
            await _lock.WaitAsync();
            try
            {
                var s = await LoadAsync();
                //Ingredient is not saved in the JSON: reconnects each item to its ingredient for the totals
                LinkIngredients(s);
                return s.Meals.OrderBy(m => m.Name).ToList();
            }
            finally { _lock.Release(); }
        }

        /// <summary>
        /// Reconnects each MealItem to its Ingredient using IngredientId, because Ingredient
        /// is [JsonIgnore] and is null after loading. Without it, the meal totals would be 0.
        /// Must be called under _lock (it does not take the lock itself, to avoid a deadlock
        /// with the calling method that already holds it).
        /// </summary>
        /// <param name="s">Loaded data whose meals are linked to their ingredients</param>
        private static void LinkIngredients(Store s)
        {
            foreach (var meal in s.Meals)
            {
                foreach (var item in meal.Items)
                {
                    //null if the ingredient doesn't exist anymore: the item then counts for 0 (see MealItem)
                    Ingredient? found = s.Ingredients.FirstOrDefault(i => i.Id == item.IngredientId);
                    item.Ingredient = found;
                }
            }
        }
    }
}