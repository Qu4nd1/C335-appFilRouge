///ETML
///Author      : Kentin Fankhauser
///Date        : 20.11.2026
///Description : Converter giving each ingredient badge a color chosen from its name

using System.Globalization;

namespace appFilRouge.Converters
{
    /// <summary>
    /// Converts an ingredient name into one of the palette colors.
    /// The same name always gives the same color.
    /// </summary>
    public class NameToColorConverter : IValueConverter
    {
        //Colors available for the badges
        private static readonly Color[] Palette =
        {
            Color.FromArgb("#F2B86B"),
            Color.FromArgb("#D9C39E"),
            Color.FromArgb("#9BBF7A"),
            Color.FromArgb("#EBC45C"),
        };

        /// <summary>
        /// Chooses a palette color from the name
        /// </summary>
        /// <param name="value">The ingredient name (binding value)</param>
        /// <param name="targetType">Type expected by the binding (not used)</param>
        /// <param name="parameter">Converter parameter (not used)</param>
        /// <param name="culture">Culture of the binding (not used)</param>
        /// <returns>The color of the badge</returns>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var name = value as string ?? string.Empty;

            // stable hash: string.GetHashCode() changes on every app run in .NET
            int sum = 0;
            foreach (var c in name) sum += c;

            //The remainder of the division keeps the index inside the palette
            return Palette[sum % Palette.Length];
        }

        /// <summary>
        /// Not used: a color cannot be converted back into a name
        /// </summary>
        /// <exception cref="NotImplementedException">Always thrown</exception>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}