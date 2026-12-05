using appFilRouge.Models;
using appFilRouge.Services;
using System.Globalization;

namespace appFilRouge;

public partial class NewIngredient : ContentPage, IQueryAttributable
{
    private readonly IDataService _data;
    private string? _savedName;
    private string? _savedCalories;
    private string? _savedProteins;
    private bool _wasCleared;
    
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

    private void ClearForm()
    {
        _savedName = NameEntry.Text;
        NameEntry.Text = "";

        _savedCalories = CaloriesEntry.Text;
        CaloriesEntry.Text = "";

        _savedProteins = ProteinsEntry.Text;
        ProteinsEntry.Text = "";

        _wasCleared = true;
    }

    private void FillForm()
    {
        NameEntry.Text = _savedName;
        CaloriesEntry.Text = _savedCalories;
        ProteinsEntry.Text = _savedProteins;

        _wasCleared = false;
    }

    private void OnShakeDetected(object? sender, EventArgs e)
    {
        // Les évènements capteur arrivent sur un thread secondaire :
        // toute mise à jour de l'UI doit repasser par le thread principal !
        MainThread.BeginInvokeOnMainThread(() =>
        {
            if (_wasCleared) { FillForm(); }
            else { ClearForm(); }
        });
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (!Accelerometer.Default.IsSupported) return;

        Accelerometer.Default.ShakeDetected += OnShakeDetected;

        if (!Accelerometer.Default.IsMonitoring)
            Accelerometer.Default.Start(SensorSpeed.Game);
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        if (Accelerometer.Default.IsMonitoring)
        {
            Accelerometer.Default.Stop();
        }

        Accelerometer.Default.ShakeDetected -= OnShakeDetected;
    }
}
