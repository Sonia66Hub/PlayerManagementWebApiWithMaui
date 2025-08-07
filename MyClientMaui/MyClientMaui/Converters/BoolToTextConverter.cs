using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyClientMaui.Converters{
    class BoolToTextConverter : IValueConverter{
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture){
            if (value is bool b){return b ? "Fresher" : "Experienced";}
            return "N/A";
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture){ throw new NotImplementedException();}
    }
}
