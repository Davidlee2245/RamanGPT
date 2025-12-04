using System;
using System.Globalization;
using System.Windows.Data;
using dnSpy.Contracts.Text.Classification;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x02000676 RID: 1654
	internal sealed class TabColumnConverter : IValueConverter
	{
		// Token: 0x060031FE RID: 12798 RVA: 0x000C8FC8 File Offset: 0x000C71C8
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			TabVM vm = value as TabVM;
			string tag = parameter as string;
			if (vm == null || tag == null)
			{
				return null;
			}
			TextClassifierTextColorWriter writer = TabColumnConverter.Cache.GetWriter();
			object result;
			try
			{
				TabPrinter printer = new TabPrinter(writer);
				if (tag == PredefinedTextClassifierTags.TabsDialogName)
				{
					printer.WriteName(vm);
				}
				else if (tag == PredefinedTextClassifierTags.TabsDialogModule)
				{
					printer.WriteModule(vm);
				}
				else
				{
					if (!(tag == PredefinedTextClassifierTags.TabsDialogPath))
					{
						return null;
					}
					printer.WritePath(vm);
				}
				TextClassifierContext context = new TextClassifierContext(writer.Text, tag, vm.Owner.Settings.SyntaxHighlight, writer.Colors);
				result = vm.Owner.TextElementProvider.CreateTextElement(vm.Owner.ClassificationFormatMap, context, "TabsDialog", TextElementFlags.FilterOutNewLines | TextElementFlags.CharacterEllipsis);
			}
			finally
			{
				TabColumnConverter.Cache.FreeWriter(writer);
			}
			return result;
		}

		// Token: 0x060031FF RID: 12799 RVA: 0x000C90A4 File Offset: 0x000C72A4
		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}

		// Token: 0x02000BF5 RID: 3061
		private static class Cache
		{
			// Token: 0x06004A7D RID: 19069 RVA: 0x001101DF File Offset: 0x0010E3DF
			public static TextClassifierTextColorWriter GetWriter()
			{
				return TabColumnConverter.Cache.writer;
			}

			// Token: 0x06004A7E RID: 19070 RVA: 0x001101E6 File Offset: 0x0010E3E6
			public static void FreeWriter(TextClassifierTextColorWriter writer)
			{
				writer.Clear();
			}

			// Token: 0x040022D3 RID: 8915
			private static readonly TextClassifierTextColorWriter writer = new TextClassifierTextColorWriter();
		}
	}
}
