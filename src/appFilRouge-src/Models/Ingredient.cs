using CommunityToolkit.Mvvm.ComponentModel;
using System.Text.Json.Serialization;

namespace appFilRouge.Models
{
    public partial class Ingredient : ObservableObject
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Initials))]
        private string name;

        [ObservableProperty]
        private double caloriesPer100g;

        [ObservableProperty]
        private double proteinsPer100g;

        [JsonIgnore]
        public string Initials =>
            string.IsNullOrEmpty(Name) ? string.Empty : Name[..Math.Min(2, Name.Length)].ToUpper();

        public Ingredient()
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.UtcNow;
        }
    }

}
