using Microsoft.UI.Xaml.Data;

namespace FluentFin.Converters;

public partial class MillisecondsToTimeConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, string language)
	{
		if (value is double ms && double.IsFinite(ms) && ms >= 0)
		{
			return Converters.TimeSpanToString(TimeSpan.FromMilliseconds(ms));
		}

		return string.Empty;
	}

	public object ConvertBack(object value, Type targetType, object parameter, string language)
	{
		throw new NotSupportedException();
	}
}
