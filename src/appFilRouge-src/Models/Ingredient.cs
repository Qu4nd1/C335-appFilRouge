///ETML
///Author      : Kentin Fankhauser
///Date        : 20.11.2026
///Description : Model of an ingredient: name, calories and proteins per 100 g

using CommunityToolkit.Mvvm.ComponentModel;
using System.Text.Json.Serialization;

namespace appFilRouge.Models
{
    /// <summary>
    /// An ingredient of the library. ObservableObject notifies the screen when a value
    /// changes, so the ingredient list refreshes after an edit.
    /// </summary>
    public partial class Ingredient : ObservableObject
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }

        //[ObservableProperty] generates the public property (Name, CaloriesPer100g...)
        //that notifies the screen on each change. Initials is notified too when the name changes.
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Initials))]
        private string name;

        [ObservableProperty]
        private double caloriesPer100g;

        [ObservableProperty]
        private double proteinsPer100g;

        //First 2 letters of the name in capitals, shown in the badge (not saved in the JSON).
        //Safe for an empty name or a name of 1 letter.
        [JsonIgnore]
        public string Initials =>
            string.IsNullOrEmpty(Name) ? string.Empty : Name[..Math.Min(2, Name.Length)].ToUpper();

        /// <summary>
        /// Creates an ingredient with a new unique Id and its creation date
        /// </summary>
        public Ingredient()
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.UtcNow;
        }
    }

}