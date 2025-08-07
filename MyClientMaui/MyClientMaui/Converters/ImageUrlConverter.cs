using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyClientMaui.Converters
{
    public class ImageUrlConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string imageName && !string.IsNullOrWhiteSpace(imageName))
            {
                string baseUrl;
                if (DeviceInfo.Platform == DevicePlatform.Android)
                {
                    baseUrl = "http://10.0.2.2:5201";
                }
                else
                {
                    baseUrl = "http://localhost:5201";
                }
                return $"{baseUrl}/images/{imageName}";
            }
            return null;
        }
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
