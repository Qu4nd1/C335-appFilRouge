using appFilRouge.Models;
using appFilRouge.Services;
using System.Collections.ObjectModel;
namespace appFilRouge;


public partial class Meals : ContentPage
{
    //Storage service injected by MauiProgram (dependency injection)
    private readonly IDataService _data;

    private readonly ObservableCollection<Meal> _meals = new();
    /// <summary>
    /// Creates the page and links the list to the displayed collection
    /// </summary>
    /// <param name="data">Data access service used to read and delete meals</param>
    public Meals(IDataService data)
    {
        InitializeComponent();
        _data = data;
        MealsList.ItemsSource = _meals;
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
            await DisplayAlert("Erreur de chargement", "Impossible de charger les repas", "OK");
            System.Diagnostics.Debug.WriteLine(ex.Message);
        }
    }

    private async Task LoadAsync()
    {
        var meals = await _data.GetMealsAsync();
        _meals.Clear();
        int mealPosition = 0;
        foreach (Meal meal in meals)
        {
            mealPosition++;
            meal.Position = mealPosition;
            _meals.Add(meal);
        }
        MealCount.Text = _meals.Count.ToString();
        UpdateTopMeal();
    }
    private void UpdateTopMeal()
    {

        if (_meals.Count == 0)
        {
            TopMealCard.IsVisible = false;
            return;
        }

        TopMealCard.IsVisible = true;
        Meal topMeal = _meals[0];
        foreach (Meal meal in _meals)
        {
            if (meal.TotalProteins > topMeal.TotalProteins)
                topMeal = meal;
        }
        TopMealName.Text = topMeal.Name;
        TopMealCalories.Text = $"{topMeal.TotalCalories:0.#} kcal";
        TopMealProteins.Text = $"{topMeal.TotalProteins:0.#} g prot.";  
    }
    /// <summary>
    /// Opens the form in creation mode ("+" button)
    /// </summary>
    private async void AddButtonClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(NewMeal));
    }
}