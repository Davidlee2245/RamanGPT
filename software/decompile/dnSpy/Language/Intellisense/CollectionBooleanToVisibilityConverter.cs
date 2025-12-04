using System;
using System.Collections;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002CE RID: 718
	internal sealed class CollectionBooleanToVisibilityConverter : IValueConverter
	{
		// Token: 0x0600188B RID: 6283 RVA: 0x000615B0 File Offset: 0x0005F7B0
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			IList collection = (IList)value;
			return (collection == null || collection.Count == 0) ? Visibility.Collapsed : Visibility.Visible;
		}

		// Token: 0x0600188C RID: 6284 RVA: 0x000615D8 File Offset: 0x0005F7D8
		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			throw new NotSupportedException();
		}
	}
}
