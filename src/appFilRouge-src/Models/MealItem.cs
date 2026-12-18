///ETML
///Author      : Kentin Fankhauser
///Date        : 20.11.2026
///Description : Model of an ingredient in a meal, with its quantity in grams

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace appFilRouge.Models
{
    /// <summary>
    /// One line of a meal: an ingredient and its quantity. Only the Ids are saved in the JSON;
    /// the Ingredient object is reconnected after loading (JsonDataService.LinkIngredients).
    /// </summary>
    public class MealItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid MealId { get; set; }
        public Guid IngredientId { get; set; }
        public double QuantityInGrams { get; set; }
        //Not saved: the ingredient is only stored once, in the ingredient list
        [JsonIgnore] public Ingredient? Ingredient { get; set; }
        //(quantity / 100) x value for 100 g. Counts for 0 if the ingredient is missing (null)
        [JsonIgnore] public double Calories => (Ingredient?.CaloriesPer100g ?? 0) * QuantityInGrams / 100;
        [JsonIgnore] public double Proteins => (Ingredient?.ProteinsPer100g ?? 0) * QuantityInGrams / 100;
    }
}