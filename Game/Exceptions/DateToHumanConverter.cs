using System;
using System.Globalization;
using System.Windows.Data;

namespace Minesweeper
{
    public class DateToHumanConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not DateTime date)
                return "";

            var ts = DateTime.Now - date;

            if (ts.TotalSeconds < 60)
                return "just now";

            if (ts.TotalMinutes < 60)
                return $"{(int)ts.TotalMinutes} minutes ago";

            if (ts.TotalHours < 24)
                return $"{(int)ts.TotalHours} hours ago";

            if (ts.TotalDays < 2)
                return "yesterday";

            if (ts.TotalDays < 7)
                return $"{(int)ts.TotalDays} days ago";

            if (ts.TotalDays < 30)
                return $"{(int)(ts.TotalDays / 7)} weeks ago";

            if (ts.TotalDays < 365)
                return $"{(int)(ts.TotalDays / 30)} months ago";

            return $"{(int)(ts.TotalDays / 365)} years ago";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
