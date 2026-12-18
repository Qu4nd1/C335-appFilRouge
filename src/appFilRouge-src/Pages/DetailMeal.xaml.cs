using appFilRouge.Models;

namespace appFilRouge;

public partial class DetailMeal : ContentPage, IQueryAttributable
{
    public DetailMeal()
    {
        InitializeComponent();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("item", out var value) && value is Meal meal)
        {
            Title = meal.Name;
        }
    }
}