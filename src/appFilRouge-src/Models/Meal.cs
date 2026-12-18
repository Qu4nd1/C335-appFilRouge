///ETML
///Author      : Kentin Fankhauser
///Date        : 20.11.2026
///Description : Model of a meal: a name and a list of ingredients with their quantity,
///              totals computed from the ingredients

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;



namespace appFilRouge.Models
{
    /// <summary>
    /// A meal composed of ingredients (MealItem). Totals are computed, not stored:
    /// properties marked [JsonIgnore] are not saved in data.json.
    /// </summary>
    public class Meal
    {
        public Guid Id { get; set; }
        //Number of the meal in the Meals list ("01", "02"...), set when the list is loaded
        [JsonIgnore] public int Position { get; set; }
        public string Name { get; set; }
        //Optional, not used by the forms yet (possible bonus)
        public string Description { get; set; }
        [JsonIgnore] public double TotalCalories => Items.Sum(i => i.Calories);
        [JsonIgnore] public double TotalProteins => Items.Sum(i => i.Proteins);
        public List<MealItem> Items { get; set; } = new();
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Creates a meal with a new unique Id and its creation date
        /// </summary>
        public Meal()
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.UtcNow;
        }
    }
}