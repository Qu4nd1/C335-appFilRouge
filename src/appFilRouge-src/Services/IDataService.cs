///ETML
///Author      : Kentin Fankhauser
///Date        : 20.11.2026
///Description : Interface of the storage service (ingredients and meals)

using appFilRouge.Models;

namespace appFilRouge.Services
{
    /// <summary>
    /// Data access used by the pages. The pages only know this interface,
    /// so the storage (JSON file today) can be replaced without changing them.
    /// </summary>
    public interface IDataService
    {
        /**
         * Ingredient Methods
         */
        /// <summary>
        /// Reads every ingredient (ingredient list screen)
        /// </summary>
        /// <returns>The ingredients sorted by name</returns>
        Task<List<Ingredient>> GetIngredientsAsync();

        /// <summary>
        /// Deletes an ingredient (swipe to delete), unless it is used in a meal
        /// </summary>
        /// <param name="id">Id of the ingredient to delete</param>
        /// <returns>true = deleted, false = refused (ingredient used in a meal)</returns>
        Task<bool> DeleteIngredientAsync(Guid id);

        /// <summary>
        /// Finds the meals that use an ingredient, to build the message "Used in: Lunch, Dinner"
        /// </summary>
        /// <param name="ingredientId">Id of the ingredient</param>
        /// <returns>The meals using it (empty list = unused)</returns>
        Task<List<Meal>> GetMealsUsingIngredientAsync(Guid ingredientId);

        /// <summary>
        /// Adds a new ingredient, or updates it if its Id already exists (ingredient form)
        /// </summary>
        /// <param name="ingredient">Ingredient to save</param>
        Task SaveIngredientAsync(Ingredient ingredient);

        /**
         * Meal Methods
         */
        /// <summary>
        /// Reads every meal, with their ingredients linked (meal list screen)
        /// </summary>
        /// <returns>The meals sorted by name</returns>
        Task<List<Meal>> GetMealsAsync();

        /// <summary>
        /// Adds a new meal, or updates it if its Id already exists (meal form)
        /// </summary>
        /// <param name="meal">Meal to save</param>
        Task SaveMealAsync(Meal meal);

        /// <summary>
        /// Deletes a meal (swipe to delete meal)
        /// </summary>
        /// <param name="id">Id of the meal to delete</param>
        Task DeleteMealAsync(Guid id);
    }
}