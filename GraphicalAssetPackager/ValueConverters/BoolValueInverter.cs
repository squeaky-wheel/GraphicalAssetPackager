using System.Globalization;
using System.Windows.Data;

namespace GraphicalAssetPackager.ValueConverters
{
    public class BoolValueInverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            if (value is not bool)
            {
                throw new ArgumentException("Value is not a bool.", nameof(value));
            }

            return !(bool)value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
