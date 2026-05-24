using System.Globalization;

namespace AlonAppGame.Helper
{
    // ממיר bool לצבע — כפתור נבחר ירוק, לא נבחר אפור
    public class BoolToColorConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool isSelected && isSelected)
                return Color.FromArgb("#087e8b"); // נבחר — ירוק-כחול
            return Color.FromArgb("#888888");      // לא נבחר — אפור
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
