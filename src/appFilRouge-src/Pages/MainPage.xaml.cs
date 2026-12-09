///ETML
///Author      : Kentin Fankhauser
///Date        : 04.11.2026
///Description : Code-behind of the home page (ingredient library): loading, search filter, edition and deletion of ingredients

using appFilRouge.Models;
using appFilRouge.Services;
using System.Collections.ObjectModel;
namespace appFilRouge
{
    /// <summary>
    /// Home page: displays the ingredient library with a search filter,
    /// a counter and swipe actions to edit or delete an ingredient.
    /// </summary>
    public partial class MainPage : ContentPage
    {
        //Storage service injected by MauiProgram (dependency injection)
        private readonly IDataService _data;
        //_all keeps every ingredient loaded from storage, _ingredients only the ones shown
        //after the search filter. ObservableCollection notifies the CollectionView on each
        //Add/Clear, so the list on screen updates without reassigning ItemsSource.
        private List<Ingredient> _all = new();
        private readonly ObservableCollection<Ingredient> _ingredients = new();
        /// <summary>
        /// Creates the page and links the list to the displayed collection
        /// </summary>
        /// <param name="data">Data access service used to read and delete ingredients</param>
        public MainPage(IDataService data)
        {
            InitializeComponent();
            _data = data;
            IngredientsList.ItemsSource = _ingredients;
        }
        /// <summary>
        /// Opens the form in creation mode ("+" button)
        /// </summary>
        private async void AddButtonClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(NewIngredient));
        }
        /// <summary>
        /// Reloads the list each time the page is shown, so changes made in the form
        /// (new or edited ingredient) are visible when coming back
        /// </summary>
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadAsync();
        }
        /// <summary>
        /// Reads all ingredients from storage and displays them with the current filter
        /// </summary>
        private async Task LoadAsync()
        {
            _all = await _data.GetIngredientsAsync();
            ApplyFilter();
        }
        /// <summary>
        /// Filters the list again each time the search text changes
        /// </summary>
        private void OnTextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilter();
        }
        /// <summary>
        /// Shows the number of ingredients currently visible in the list
        /// </summary>
        private void UpdateIngredientCount()
        {
            CountLabel.Text = _ingredients.Count.ToString();
        }

        /// <summary>
        /// Rebuilds the displayed list from _all, keeping only the names that contain
        /// the search text (case ignored). An empty search keeps every ingredient.
        /// </summary>
        private void ApplyFilter()
        {
            string filter = MainSearchBar.Text ?? "";
            _ingredients.Clear();
            foreach (var ingredient in _all.Where(i => i.Name.Contains(filter, StringComparison.OrdinalIgnoreCase)))
            {
                _ingredients.Add(ingredient);
            }
            UpdateIngredientCount();
        }
        /// <summary>
        /// Swipe "Edit": opens the NewIngredient form in edit mode for the swiped ingredient
        /// </summary>
        /// <param name="e">Contains the swiped ingredient (CommandParameter="{Binding .}" in the XAML)</param>
        private async void OnEditTapped(object sender, TappedEventArgs e)
        {
            if (e.Parameter is not Ingredient ingredient) return;

            //The "item" key is read by NewIngredient.ApplyQueryAttributes to switch to edit mode
            await Shell.Current.GoToAsync(nameof(NewIngredient), new ShellNavigationQueryParameters
            {
                { "item", ingredient }
            });

        }
        /// <summary>
        /// Swipe "Delete": deletes the swiped ingredient after confirmation.
        /// The deletion is refused if the ingredient is still used in a meal.
        /// </summary>
        /// <param name="e">Contains the swiped ingredient (CommandParameter="{Binding .}" in the XAML)</param>
        private async void OnDeleteTapped(object sender, TappedEventArgs e)
        {
            if (e.Parameter is not Ingredient ingredient) return;

            //Ask for confirmation before deleting
            bool isConfirmed = await DisplayAlert(
                "Delete",
                $"Are you sure you want to delete the ingredient: {ingredient.Name}",
                "Yes", "No");

            if (!isConfirmed) return;

            //The service returns false when a meal still uses this ingredient
            bool deleteAccepted = await _data.DeleteIngredientAsync(ingredient.Id);

            if (!deleteAccepted)
            {
                //Tell the user which meals block the deletion
                List<Meal> meals = await _data.GetMealsUsingIngredientAsync(ingredient.Id);
                string mealNames = string.Join(", ", meals.Select(m => m.Name));
                await DisplayAlert(
                    "Delete Refused",
                    $"{ingredient.Name} is used in: {mealNames}",
                    "Ok");
                return;
            }

            //Reload from storage so the deleted ingredient disappears from the list
            await LoadAsync();
        }
    }
}
