using System;
using System.Globalization;
using System.Windows.Data;
using statki.Models;

namespace statki
{
    public class StateConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is CellState state)
            {
                return state switch
                {
                    CellState.Hidden => "",
                    CellState.Hit => "??",
                    CellState.Miss => "?",
                    _ => ""
                };
            }
            return "";
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
