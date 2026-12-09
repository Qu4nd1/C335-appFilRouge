///ETML
///Author      : Kentin Fankhauser
///Date        : 13.11.2026
///Description : Code-behind of the ingredient form: creation and edition of an ingredient with input validation, shake to clear/restore the fields

using appFilRouge.Models;
using appFilRouge.Services;
using System.Globalization;

namespace appFilRouge;

/// <summary>
/// Form used to create a new ingredient or to edit an existing one.
/// Implements IQueryAttributable to receive the ingredient to edit through Shell navigation.
/// Shaking the phone clears the fields, a second shake puts the values back.
/// </summary>
public partial class NewIngredient : ContentPage, IQueryAttributable
{
    private readonly IDataService _data;
    //Values saved by a shake before clearing the fields, used to restore them
    //_wasCleared tells if the next shake must restore (true) or clear (false)
    private string? _savedName;
    private string? _savedCalories;
    private string? _savedProteins;
    private bool _wasCleared;

    private Ingredient? _editing; // null = creating, not null = editing
    /// <summary>
    /// Creates the page in creation mode (edit mode is set later by ApplyQueryAttributes)
    /// </summary>
    /// <param name="data">Data access service used to save the ingredient</param>
    public NewIngredient(IDataService data)
    {
        InitializeComponent();
        _data = data;
        ApplyPageVersion();
    }
    /// <summary>
    /// Goes back to the previous page without saving (".." = previous page in Shell)
    /// </summary>
    private async void OnCancelClicked(object sender, EventArgs e) => await Shell.Current.GoToAsync("..");
    /// <summary>
    /// Validates the fields, then creates or updates the ingredient and goes back to the list.
    /// Shows an alert and stays on the page if a value is invalid.
    /// </summary>
    private async void OnSaveClicked(object sender, EventArgs e)
    {
        //An Entry that was never typed in returns null, "" avoids a NullReferenceException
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
        //',' is replaced by '.' and InvariantCulture is used so "2,5" and "2.5" are both
        //accepted, whatever the language of the phone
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
        //Edit mode reuses the received object: it keeps its Id, so the service updates it
        //instead of adding a new ingredient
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

    /// <summary>
    /// Sets the title and header texts according to the mode (creation or edition)
    /// </summary>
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

    /// <summary>
    /// Called by Shell when the page is opened with navigation parameters (MainPage.OnEditTapped).
    /// Switches to edit mode and pre-fills the fields with the received ingredient.
    /// </summary>
    /// <param name="query">Navigation parameters, the ingredient is under the "item" key</param>
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {

        if (query.TryGetValue("item", out var value) && value is Ingredient ingredient)
        {
            _editing = ingredient;
            NameEntry.Text = ingredient.Name;
            //InvariantCulture writes "2.5", the same format accepted by OnSaveClicked
            CaloriesEntry.Text = Convert.ToString(ingredient.CaloriesPer100g, CultureInfo.InvariantCulture);
            ProteinsEntry.Text = Convert.ToString(ingredient.ProteinsPer100g, CultureInfo.InvariantCulture);
        }
        ApplyPageVersion();
    }

    /// <summary>
    /// Saves the current values, then empties the fields (first shake)
    /// </summary>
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

    /// <summary>
    /// Restores the values saved by ClearForm (second shake)
    /// </summary>
    private void FillForm()
    {
        NameEntry.Text = _savedName;
        CaloriesEntry.Text = _savedCalories;
        ProteinsEntry.Text = _savedProteins;

        _wasCleared = false;
    }

    /// <summary>
    /// Alternates between clearing and restoring the form on each shake
    /// </summary>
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

    /// <summary>
    /// Starts listening to the accelerometer when the page is shown
    /// </summary>
    protected override void OnAppearing()
    {
        base.OnAppearing();

        //No accelerometer (Windows, some emulators): the shake feature is skipped
        if (!Accelerometer.Default.IsSupported) return;

        //SensorSpeed.Game gives frequent readings, needed to detect a shake reliably
        Accelerometer.Default.ShakeDetected += OnShakeDetected;

        if (!Accelerometer.Default.IsMonitoring)
            Accelerometer.Default.Start(SensorSpeed.Game);
    }

    /// <summary>
    /// Stops the accelerometer when leaving the page: saves battery and avoids
    /// subscribing OnShakeDetected twice the next time the page opens
    /// </summary>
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
