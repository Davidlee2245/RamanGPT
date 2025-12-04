using System;
using System.Globalization;
using System.Windows.Data;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002E3 RID: 739
	internal sealed class FilterToolTipConverter : IMultiValueConverter
	{
		// Token: 0x0600196F RID: 6511 RVA: 0x00064740 File Offset: 0x00062940
		public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
		{
			FilterVM filterVM = (FilterVM)values[0];
			CompletionPresenter presenter = (CompletionPresenter)values[1];
			if (filterVM == null || presenter == null)
			{
				return null;
			}
			return presenter.GetToolTip(filterVM);
		}

		// Token: 0x06001970 RID: 6512 RVA: 0x0006476E File Offset: 0x0006296E
		public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
		{
			throw new NotSupportedException();
		}
	}
}
