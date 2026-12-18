///ETML
///Author      : Kentin Fankhauser
///Date        : 20.11.2026
///Description : Code-behind of the meal list page: loading of the meals, numbering,
///              meal counter and highest protein meal card

using appFilRouge.Models;
using appFilRouge.Services;
using System.Collections.ObjectModel;
namespace appFilRouge;


/// <summary>
/// Meal list page: displays every meal with its number and calories, the number of meals
/// and a card with the meal that has the most proteins.
/// </summary>
public partial class Meals : ContentPage
{
    //Storage service injected by MauiProgram (dependency injection)
    private readonly IDataService _data;

    //Meals shown in the list. ObservableCollection notifies the CollectionView on each
    //Add/Clear, so the list on screen updates without reassigning ItemsSource.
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
    /// <summary>
    /// Reloads the meals each time the page is shown, so a meal created in the form
    /// is visible when coming back
    /// </summary>
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        //async void: nobody can catch an error outside this method, so it is caught here
        //to show a message instead of closing the app
        try
        {
            await LoadAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Loading Error", "Impossible to load the meals", "OK");
            System.Diagnostics.Debug.WriteLine(ex.Message);
        }
    }

    /// <summary>
    /// Reads the meals from storage, numbers them and displays them with the counter
    /// and the highest protein meal card
    /// </summary>
    private async Task LoadAsync()
    {
        var meals = await _data.GetMealsAsync();
        _meals.Clear();

        //Gives each meal its position in the list (1, 2, 3...), displayed as "01", "02"...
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
    /// <summary>
    /// Fills the card with the meal that has the most proteins.
    /// The card is hidden when there is no meal.
    /// </summary>
    private void UpdateTopMeal()
    {
        //Guard clause: no meal, nothing to show
        if (_meals.Count == 0)
        {
            TopMealCard.IsVisible = false;
            return;
        }

        //Maximum search: starts with the first meal, then keeps the one with more proteins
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
    /// <summary>
    /// Swipe "Edit": opens the NewMeal form in edit mode for the swiped meal
    /// </summary>
    /// <param name="e">Contains the swiped meal (CommandParameter="{Binding .}" in the XAML)</param>
    private async void OnEditTapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is not Meal meal) return;

        //The "item" key is read by NewMeal.ApplyQueryAttributes to switch to edit mode
        await Shell.Current.GoToAsync(nameof(NewMeal), new ShellNavigationQueryParameters
            {
                { "item", meal }
            });
    }
    /// <summary>
    /// Swipe "Delete": deletes the swiped meal after confirmation.
    /// </summary>
    /// <param name="e">Contains the swiped meal (CommandParameter="{Binding .}" in the XAML)</param>
    private async void OnDeleteTapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is not Meal meal) return;

        //Ask for confirmation before deleting
        bool isConfirmed = await DisplayAlert(
            "Delete",
            $"Are you sure you want to delete the meal: {meal.Name} ?",
            "Yes", "No");

        if (!isConfirmed) return;
        try
        {
            await _data.DeleteMealAsync(meal.Id);

            //Reload from storage so the deleted meal disappears from the list
            await LoadAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Delete error", "Impossible to delete the meal", "OK");
            System.Diagnostics.Debug.WriteLine(ex.Message);
        }
    }
    /// <summary>
    /// Tapping the meal: opens the detail page 
    /// </summary>
    /// <param name="e">Contains the tapped meal (CommandParameter="{Binding .}" in the XAML)</param>
    private async void OnMealTapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is not Meal meal) return;

        //The "item" key is read by DetailMeal.ApplyQueryAttributes to switch to edit mode
        await Shell.Current.GoToAsync(nameof(DetailMeal), new ShellNavigationQueryParameters
            {
                { "item", meal }
            });
    }
}