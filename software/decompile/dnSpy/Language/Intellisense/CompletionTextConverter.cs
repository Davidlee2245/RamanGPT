using System;
using System.Globalization;
using System.Windows.Data;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002D9 RID: 729
	internal sealed class CompletionTextConverter : IMultiValueConverter
	{
		// Token: 0x06001941 RID: 6465 RVA: 0x00063E58 File Offset: 0x00062058
		public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
		{
			string func = parameter as string;
			if (func == null)
			{
				return null;
			}
			CompletionVM completion = (CompletionVM)values[0];
			CompletionPresenter presenter = (CompletionPresenter)values[1];
			if (completion == null || presenter == null)
			{
				return null;
			}
			if (func == "DisplayText")
			{
				return presenter.GetDisplayText(completion);
			}
			if (!(func == "Suffix"))
			{
				return null;
			}
			return presenter.GetSuffix(completion);
		}

		// Token: 0x06001942 RID: 6466 RVA: 0x00063EB8 File Offset: 0x000620B8
		public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
		{
			throw new NotSupportedException();
		}
	}
}
