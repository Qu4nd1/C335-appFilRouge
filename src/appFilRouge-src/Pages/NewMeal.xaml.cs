//ETML
//Author      : Kentin Fankhauser
//Date        : 20.11.2026
//Description : Code-behind of the meal form: choice of the ingredients and their quantity,
//              live total of calories and proteins, validation and saving of the meal

using appFilRouge.Models;
using appFilRouge.Services;
using System.Collections.ObjectModel;

namespace appFilRouge;

/// <summary>
/// Form used to create or edit a meal: the user gives a name, adds ingredients with a quantity
/// in grams, sees the total update live, then saves the meal.
/// </summary>
public partial class NewMeal : ContentPage, IQueryAttributable
{
    private Meal? _editing; // null = creating, not null = editing
    //Every ingredient of the library, used to build the choice list (not displayed directly)
    private List<Ingredient> _ingredients = new();
    //Ingredients of the meal being built. ObservableCollection notifies the CollectionView
    //on each Add/Remove, so the rows on screen follow the list.
    private readonly ObservableCollection<MealItem> _mealItems = new();
    //Storage service injected by MauiProgram (dependency injection)
    private readonly IDataService _data;
    /// <summary>
    /// Creates the page, links the ingredient list to the displayed collection
    /// and shows an empty total
    /// </summary>
    /// <param name="data">Data access service used to read the ingredients and save the meal</param>
    public NewMeal(IDataService data)
    {
        InitializeComponent();
        _data = data;
        MealItemsList.ItemsSource = _mealItems;
        UpdateTotal();
    }
    /// <summary>
    /// Sets the page title and header texts for creation or edition mode
    /// </summary>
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
    /// <summary>
    /// Reads every ingredient from storage, to offer them in the choice list
    /// </summary>
    private async Task LoadAsync()
    {
        _ingredients = await _data.GetIngredientsAsync();
    }
    /// <summary>
    /// Loads the ingredients each time the page is shown
    /// </summary>
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        //async void: an error is caught here to show a message instead of closing the app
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
    /// <summary>
    /// Checks the form (name, at least one ingredient, quantities), then creates or edits the meal
    /// and goes back to the meal list
    /// </summary>
    private async void SaveButtonClicked(object sender, EventArgs e)
    {
        //Removes the spaces before and after the name ("  Lunch " -> "Lunch")
        string mealName = (MealName.Text ?? "").Trim();
        if (mealName.Length < 2 || mealName.Length > 50)
        {
            await DisplayAlert("Invalid input", "Name must have at least 2 and maximum 50 characters.", "OK");
            return;
        }

        //A meal needs at least one ingredient
        if (_mealItems.Count == 0)
        {
            await DisplayAlert("Invalid input", "Meal has to have at least 1 ingredient", "OK");
            return;
        }

        //Every quantity must be between 1 and 2000 g (an empty field was set to 0 by QuantityTextChanged)
        foreach (MealItem item in _mealItems)
        {
            if (item.QuantityInGrams < 1 || item.QuantityInGrams > 2000)
            {
                await DisplayAlert("Invalid input", $"The quantity of {item.Ingredient?.Name} must be between 1 and 2000 g.", "OK");
                return;
            }
        }
        //Saves the meal, then goes back to the list.
        //async void: an error here would close the app, so it is caught and shown to the user
        try
        {
            //Edit mode reuses the received object: it keeps its Id, so the service updates it
            //instead of adding a new meal
            if (_editing is null)
            {
                //Creates the meal with the cleaned name (the constructor gives it its Id)
                Meal meal = new Meal { Name = mealName };
                //Links each item to the meal, then adds it to the meal
                foreach (MealItem item in _mealItems)
                {
                    item.MealId = meal.Id;
                    meal.Items.Add(item);
                }
                await _data.SaveMealAsync(meal);
            }
            else
            {
                _editing.Name = mealName;
                _editing.Items.Clear();
                //Links each item to the meal, then adds it to the meal
                foreach (MealItem item in _mealItems)
                {
                    item.MealId = _editing.Id;
                    _editing.Items.Add(item);
                }
                //The items changed: tells the meal list to reread the totals
                _editing.RefreshTotals();
                await _data.SaveMealAsync(_editing);
            }
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Save error", "Impossible to save the meal", "OK");
            System.Diagnostics.Debug.WriteLine(ex.Message);
        }
    }
    /// <summary>
    /// Removes an ingredient row from the meal form ("−" button) and updates the total.
    /// Only the form's list changes: nothing is saved until the meal is saved.
    /// </summary>
    /// <param name="sender">The "−" button of the row; its BindingContext is the row's MealItem</param>
    /// <param name="e">Not used</param>
    private void RemoveButtonClicked(object sender, EventArgs e)
    {
        //Gets the MealItem of the tapped row, stops if the sender isn't a button linked to a MealItem
        if ((sender as Button)?.BindingContext is not MealItem item)
            return;

        //Removing it from the ObservableCollection also removes the row from the CollectionView
        _mealItems.Remove(item);

        //Recomputes the live total without the removed ingredient
        UpdateTotal();
    }
    /// <summary>
    /// Adds an ingredient to the meal: the user chooses it in a list, then gives its
    /// quantity in grams (1 to 2000). Each cancel or invalid input stops the method.
    /// </summary>
    private async void AddButtonClicked(object sender, EventArgs e)
    {
        //No ingredient in the library: nothing to choose from
        if (_ingredients.Count == 0)
        {
            await DisplayAlert("No ingredients yet", "You need at least one ingredient to build a meal. Add one in the Ingredients tab first.", "Ok");
            return;
        }

        //Builds the list of names for the buttons
        string[] names = _ingredients.Select(i => i.Name).ToArray();

        //Shows the action sheet and gets the chosen name
        string? chosenName = await DisplayActionSheet("Choose an ingredient", "Cancel", null, names);

        //Guard clause: the user cancelled (tapped "Cancel" or outside the popup)
        if (chosenName is null || chosenName == "Cancel")
            return;

        //Finds the Ingredient matching the chosen name
        Ingredient? chosen = _ingredients.FirstOrDefault(i => i.Name == chosenName);
        if (chosen is null)
            return;

        //Asks for the quantity with a numeric keyboard
        string? input = await DisplayPromptAsync(
            "Quantity", $"How many grams of {chosen.Name}?",
            accept: "Add", cancel: "Cancel",
            placeholder: "e.g. 150", keyboard: Keyboard.Numeric);

        //Guard clause: the user cancelled
        if (input is null)
            return;

        //Validates the quantity: a number between 1 and 2000
        if (!double.TryParse(input, out double grams) || grams < 1 || grams > 2000)
        {
            await DisplayAlert("Invalid quantity", "Enter a number of grams between 1 and 2000.", "OK");
            return;
        }

        //Creates the item and adds it to the list. Ingredient is filled too (not only its Id)
        //so Calories and Proteins can be computed right away for the total
        MealItem item = new MealItem
        {
            IngredientId = chosen.Id,
            Ingredient = chosen,
            QuantityInGrams = grams
        };
        _mealItems.Add(item);
        UpdateTotal();
    }
    /// <summary>
    /// Adds up the calories and proteins of every ingredient of the meal
    /// and displays the totals
    /// </summary>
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

    /// <summary>
    /// Updates the total live when a quantity is changed in a row
    /// </summary>
    /// <param name="sender">The quantity Entry of the row; its BindingContext is the row's MealItem</param>
    /// <param name="e">Contains the new text of the Entry</param>
    private void QuantityTextChanged(object sender, TextChangedEventArgs e)
    {
        //Gets the MealItem of the row whose quantity changed
        if ((sender as Entry)?.BindingContext is not MealItem item)
            return;

        //An empty or invalid text counts as 0 g, so the total matches what the user sees.
        //The binding cannot do it: it keeps the last valid value when the text is not a number
        if (!double.TryParse(e.NewTextValue, out _))
            item.QuantityInGrams = 0;

        UpdateTotal();
    }

    /// <summary>
    /// Called by Shell when the page is opened with navigation parameters (Meals.OnEditTapped).
    /// Switches to edit mode and pre-fills the fields with the received meal.
    /// </summary>
    /// <param name="query">Navigation parameters, the meal is under the "item" key</param>
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("item", out var value) && value is Meal meal)
        {
            _editing = meal;
            MealName.Text = meal.Name;
            foreach (MealItem item in meal.Items)
            {
                MealItem mealItem = new MealItem
                {
                    IngredientId = item.IngredientId,
                    Ingredient = item.Ingredient,
                    QuantityInGrams = item.QuantityInGrams,
                };
                _mealItems.Add(mealItem);
            }
            UpdateTotal();
        }
        ApplyPageVersion();
    }
}