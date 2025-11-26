using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Data;

namespace GraphicalAssetPackager.ValueConverters
{
    [ValueConversion(typeof(string), typeof(string))]
    public class FilePathToNameValueConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            if (value is not string)
            {
                throw new ArgumentException("Value is not a string.", nameof(value));
            }

            var filePath = (string)value;

            return Path.GetFileName(filePath);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
