using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace dnSpy.MainApp.Settings
{
	// Token: 0x020002C8 RID: 712
	internal sealed class FontFamilyVMConverter : IValueConverter
	{
		// Token: 0x06001862 RID: 6242 RVA: 0x00060C98 File Offset: 0x0005EE98
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			FontFamilyVM vm = (FontFamilyVM)value;
			if (!vm.IsMonospaced)
			{
				return new TextBlock
				{
					Text = vm.FontFamily.Source
				};
			}
			return new TextBlock
			{
				Text = vm.FontFamily.Source,
				FontWeight = FontWeights.Bold
			};
		}

		// Token: 0x06001863 RID: 6243 RVA: 0x00060CEC File Offset: 0x0005EEEC
		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}
	}
}
