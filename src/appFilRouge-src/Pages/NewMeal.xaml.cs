using appFilRouge.Models;
using appFilRouge.Services;
using System.Collections.ObjectModel;
using static Android.Renderscripts.ScriptGroup;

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
        UpdateTotal();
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
        // removes the spaces before and after the name ("  Lunch " -> "Lunch")
        string mealName = (MealName.Text ?? "").Trim();
        if (mealName.Length < 2 || mealName.Length > 50)
        {
            await DisplayAlert("Invalid input", "Name must have at least 2 and maximum 50 characters.", "OK");
            return;
        }

        // check for number of ingredients selected for the meal
        if (_mealItems.Count == 0)
        {
            await DisplayAlert("Invalid input", "Meal has to have at least 1 ingredient", "OK");
            return;
        }

        // every quantity must be between 1 and 2000 g (an empty field was set to 0 by QuantityTextChanged)
        foreach (MealItem item in _mealItems)
        {
            if (item.QuantityInGrams < 1 || item.QuantityInGrams > 2000)
            {
                await DisplayAlert("Invalid input", $"The quantity of {item.Ingredient?.Name} must be between 1 and 2000 g.", "OK");
                return;
            }
        }
        
        // creates the meal with the cleaned name
        Meal meal = new Meal { Name = mealName };

        // links each item to the meal, then adds it to the meal
        foreach (MealItem item in _mealItems)
        {
            item.MealId = meal.Id;
            meal.Items.Add(item);
        }
        await _data.SaveMealAsync(meal);
        await Shell.Current.GoToAsync("..");
    }
    private void RemoveButtonClicked(object sender, EventArgs e)
    {
        // gets the MealItem of the tapped row, stops if the sender isn't a button linked to a MealItem
        if ((sender as Button)?.BindingContext is not MealItem item)
            return;

        // removing it from the ObservableCollection also removes the row from the CollectionView
        _mealItems.Remove(item);
        
        // recomputes the live total without the removed ingredient
        UpdateTotal();
    }
    private async void AddButtonClicked(object sender, EventArgs e)
    {
        // check if ingredients contains smth
        if (_ingredients.Count == 0)
        {
            await DisplayAlert("No ingredients yet", "You need at least one ingredient to build a meal. Add one in the Ingredients tab first.", "Ok");
            return;
        }

        // build the list of names for the buttons
        string[] names = _ingredients.Select(i => i.Name).ToArray();

        // show the action sheet and get the chosen name
        string? chosenName = await DisplayActionSheet("Choose an ingredient", "Cancel", null, names);

        // guard clause: the user cancelled
        if (chosenName is null || chosenName == "Cancel")
            return;

        // find the matching Ingredient
        Ingredient? chosen = _ingredients.FirstOrDefault(i => i.Name == chosenName);
        if (chosen is null)
            return;

        // ask for the quantity
        string? input = await DisplayPromptAsync(
            "Quantity", $"How many grams of {chosen.Name}?",
            accept: "Add", cancel: "Cancel",
            placeholder: "e.g. 150", keyboard: Keyboard.Numeric);

        // guard clause: cancelled
        if (input is null)
            return;

        // validate: a number between 1 and 2000
        if (!double.TryParse(input, out double grams) || grams < 1 || grams > 2000)
        {
            await DisplayAlert("Invalid quantity", "Enter a number of grams between 1 and 2000.", "OK");
            return;
        }

        // 5. create the item and add it to the list
        MealItem item = new MealItem
        {
            IngredientId = chosen.Id,
            Ingredient = chosen,
            QuantityInGrams = grams
        };
        _mealItems.Add(item);

        UpdateTotal();
    }
    private void UpdateTotal()
    {
        double totalProteins = 0;
        double totalCalories = 0;
        foreach (MealItem item in _mealItems)
        {
            totalProteins += item.Proteins;
            totalCalories += item.Calories;

        }
        TotalCaloriesLabel.Text = $"{totalCalories:0.#} kcal";
        TotalProteinsLabel.Text = $"{totalProteins:0.#} g prot.";
    }

    private void QuantityTextChanged(object sender, TextChangedEventArgs e)
    {
        // gets the MealItem of the row whose quantity changed
        if ((sender as Entry)?.BindingContext is not MealItem item)
            return;

        // an empty or invalid text counts as 0 g, so the total matches what the user sees
        if (!double.TryParse(e.NewTextValue, out _))
            item.QuantityInGrams = 0;

        UpdateTotal();
    }
}