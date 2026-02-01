using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace App_Tasker
{
    internal class CountToTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is ICollection collection)
                return $"{collection.Count} Task{(collection.Count == 1 ? "" : "s")}";

            return "0 Tasks";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    
}
}
