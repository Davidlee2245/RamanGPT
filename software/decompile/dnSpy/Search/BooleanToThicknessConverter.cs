using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace dnSpy.Search
{
	// Token: 0x02000211 RID: 529
	public sealed class BooleanToThicknessConverter : IValueConverter
	{
		// Token: 0x0600119B RID: 4507 RVA: 0x0004DFC8 File Offset: 0x0004C1C8
		object IValueConverter.Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			string[] ary = ((string)parameter).Split(BooleanToThicknessConverter.sep);
			string s = ((bool)value) ? ary[0] : ary[1];
			return TypeDescriptor.GetConverter(typeof(Thickness)).ConvertFrom(null, culture, s);
		}

		// Token: 0x0600119C RID: 4508 RVA: 0x0004E00F File Offset: 0x0004C20F
		object IValueConverter.ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}

		// Token: 0x04000774 RID: 1908
		private static readonly char[] sep = new char[]
		{
			'|'
		};
	}
}
