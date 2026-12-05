using appFilRouge.Models;
using appFilRouge.Services;
using System.Globalization;

namespace appFilRouge;

public partial class NewIngredient : ContentPage, IQueryAttributable
{
    private readonly IDataService _data;
    
    private Ingredient? _editing; // null = creating, not null = editing
    public NewIngredient(IDataService data)
	{
		InitializeComponent();
        _data = data;
        ApplyPageVersion();
    }
    private async void OnCancelClicked(object sender, EventArgs e) => await Shell.Current.GoToAsync("..");
    private async void OnSaveClicked(object sender, EventArgs e)
    {
        string name = NameEntry.Text ?? "";
        string calories = CaloriesEntry.Text ?? "";
        string proteins = ProteinsEntry.Text ?? "";

        // 1. validate the name
        string cleanName = name.Trim();

        if (cleanName.Length < 2)
        {
            await DisplayAlert("Invalid input", "Name must have at least 2 characters.", "OK");
            return;
        }

        // 2. parse the numbers
        if (!double.TryParse(calories.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var kcal) ||
            !double.TryParse(proteins.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var protein))
        {
            await DisplayAlert("Invalid input", "None integer number should be written only with ',' or '.' !", "OK");
            return;
        }

        // 3. reject negatives
        if (kcal < 0 || protein < 0)
        {
            await DisplayAlert("Invalid input", "Calories and Proteins cannot be negative !", "OK");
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

    private void ApplyPageVersion()
    {
        if (_editing is null)
        {
            Title = "New Ingredient";
            HeaderLabel.Text = "NEW ELEMENT";
            SubtitleLabel.Text = "Add an ingredient";
        }
        else
        {
            Title = "Edit Ingredient";
            HeaderLabel.Text = "EDIT ELEMENT"; 
            SubtitleLabel.Text = "Edit the ingredient";

        }
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        
        if (query.TryGetValue("item", out var value) && value is Ingredient ingredient)
        {
            _editing = ingredient;
            NameEntry.Text = ingredient.Name;
            CaloriesEntry.Text = Convert.ToString(ingredient.CaloriesPer100g, CultureInfo.InvariantCulture);
            ProteinsEntry.Text = Convert.ToString(ingredient.ProteinsPer100g, CultureInfo.InvariantCulture);
        }
        ApplyPageVersion();
    }

}