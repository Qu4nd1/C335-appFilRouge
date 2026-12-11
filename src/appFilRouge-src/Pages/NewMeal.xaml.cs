using appFilRouge.Models;
using appFilRouge.Services;
using System.Collections.ObjectModel;

namespace appFilRouge;

public partial class NewMeal : ContentPage
{
    private Meal? _editing; // null = creating, not null = editing
    private List<Ingredient> _ingredients = new();
    private readonly ObservableCollection<MealItem> _mealItems = new();
    //Storage service injected by MauiProgram (dependency injection)
    private readonly IDataService _data;
    public NewMeal(IDataService data)
	{
		InitializeComponent();
        _data = data;
        MealItemsList.ItemsSource = _mealItems;
        ApplyPageVersion();
	}
    private void ApplyPageVersion()
    {
        if (_editing is null)
        {
            Title = "New Meal";
            HeaderLabel.Text = "NEW ELEMENT";
            SubtitleLabel.Text = "Add a meal";
        }
        else
        {
            Title = "Edit Meal";
            HeaderLabel.Text = "EDIT ELEMENT";
            SubtitleLabel.Text = "Edit a meal";

        }
    }
    private async Task LoadAsync()
    {
        _ingredients = await _data.GetIngredientsAsync();
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            await LoadAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Loading Error", "Impossible to load the ingredients", "OK");
            System.Diagnostics.Debug.WriteLine(ex.Message);
        }
    }
    private async void SaveButtonClicked(object sender, EventArgs e)
    {

    }
    private void RemoveButtonClicked(object sender, EventArgs e)
    {

    }
    private async void AddButtonClicked(object sender, EventArgs e)
    {

    }
    private async void UpdateTotal()
    {
        
        foreach (MealItem item in _mealItems)
        {
            
        }
    }
}