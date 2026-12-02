using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using appFilRouge.Models;
using appFilRouge.Services;

namespace appFilRouge.ViewModels
{
    public partial class NewIngredientViewModel : ObservableObject, IQueryAttributable
    {
        private readonly IDataService _data;

        [ObservableProperty] private string name = string.Empty;
        [ObservableProperty] private string calories = string.Empty;
        [ObservableProperty] private string proteins = string.Empty;
        private Ingredient? _editing; // null = creating, not null = editing
        [ObservableProperty] private string pageTitle;

        public NewIngredientViewModel(IDataService data) => _data = data;

        private void ApplyPageVersion()
        {
            if (_editing is null)
            {
                pageTitle = "New Ingredient";
            }
            else
            {
                pageTitle = "Edit Ingredient";
            }
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            // 1. validate the name
            string cleanName = name.Trim();

            if (!(name.Trim().Length >= 2))
            {
                await Shell.Current.DisplayAlert("Invalid input", "Name must have at least 2 characters.", "OK");
                return;
            }

            // 2. parse the numbers
            if (!double.TryParse(calories.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var kcal) ||
                !double.TryParse(proteins.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var protein))
            {
                await Shell.Current.DisplayAlert("Invalid input", "None integer number should be written only with ',' or '.' !", "OK");
                return;
            }

            // 3. reject negatives
            if (kcal < 0 || protein < 0)
            {
                await Shell.Current.DisplayAlert("Invalid input", "Calories and Proteins cannot be negative !", "OK");
                return;
            }

            // 4. build the Ingredient, save it
            if (_editing is null)
            {
                var ingredient = new Ingredient { Name = cleanName, CaloriesPer100g = kcal, ProteinsPer100g = protein };
                await _data.SaveIngredientAsync(ingredient);
            }
            else
            {
                _editing.Name = cleanName;
                _editing.CaloriesPer100g = kcal;
                _editing.ProteinsPer100g = protein;
                await _data.SaveIngredientAsync(_editing);
            }

            await Shell.Current.GoToAsync("..");
        }

        [RelayCommand]
        private Task CancelAsync() => Shell.Current.GoToAsync("..");

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            ApplyPageVersion();
            if (query.TryGetValue("item", out var value) && value is Ingredient ingredient)
            {
                _editing = ingredient;
                Name = ingredient.Name;
                Calories = Convert.ToString(ingredient.CaloriesPer100g, CultureInfo.InvariantCulture);
                Proteins = Convert.ToString(ingredient.ProteinsPer100g, CultureInfo.InvariantCulture);
            }
        }
    }
}