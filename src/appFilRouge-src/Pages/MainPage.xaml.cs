using appFilRouge.Models;
using appFilRouge.Services;
using System.Collections.ObjectModel;
namespace appFilRouge
{
    public partial class MainPage : ContentPage
    {
        private readonly IDataService _data;
        private List<Ingredient> _all = new();
        private readonly ObservableCollection<Ingredient> _ingredients = new();
        public MainPage(IDataService data)
        {
            InitializeComponent();
            _data = data;
            IngredientsList.ItemsSource = _ingredients;
        }
        private async void AddButtonClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(NewIngredient));
        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadAsync();
        }
        private async Task LoadAsync()
        {
            _all = await _data.GetIngredientsAsync();
            ApplyFilter();
        }
        private void OnTextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilter();
        }
        private void UpdateIngredientCount()
        {
            CountLabel.Text = _ingredients.Count.ToString();
        }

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
        private async void OnEditTapped(object sender, TappedEventArgs e)
        {
            if (e.Parameter is not Ingredient ingredient) return;
            
            await Shell.Current.GoToAsync(nameof(NewIngredient), new ShellNavigationQueryParameters
            {
                { "item", ingredient }
            });
            
        }
        private async void OnDeleteTapped(object sender, TappedEventArgs e)
        {
            if (e.Parameter is not Ingredient ingredient) return;

            bool isConfirmed = await DisplayAlert(
                "Delete",
                $"Are you sure you want to delete the ingredient: {ingredient.Name}",
                "Yes", "No");

            if (!isConfirmed) return;

            bool deleteAccepted = await _data.DeleteIngredientAsync(ingredient.Id);

            if (!deleteAccepted)
            {
                List<Meal> meals = await _data.GetMealsUsingIngredientAsync(ingredient.Id);
                string mealNames = string.Join(", ", meals.Select(m => m.Name));
                await DisplayAlert(
                    "Delete Refused",
                    $"{ingredient.Name} is used in: {mealNames}",
                    "Ok");
                return;
            }

            await LoadAsync();
        }
    }
}
