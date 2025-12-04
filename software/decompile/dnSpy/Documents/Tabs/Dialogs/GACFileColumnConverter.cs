using System;
using System.Globalization;
using System.Windows.Data;
using dnSpy.Contracts.Text.Classification;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x02000662 RID: 1634
	internal sealed class GACFileColumnConverter : IValueConverter
	{
		// Token: 0x0600317E RID: 12670 RVA: 0x000C7918 File Offset: 0x000C5B18
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			GACFileVM vm = value as GACFileVM;
			string tag = parameter as string;
			if (vm == null || tag == null)
			{
				return null;
			}
			TextClassifierTextColorWriter writer = GACFileColumnConverter.Cache.GetWriter();
			object result;
			try
			{
				GACFilePrinter printer = new GACFilePrinter(writer);
				if (tag == PredefinedTextClassifierTags.GacDialogName)
				{
					printer.WriteName(vm);
				}
				else
				{
					if (!(tag == PredefinedTextClassifierTags.GacDialogVersion))
					{
						return null;
					}
					printer.WriteVersion(vm);
				}
				OpenFromGACTextClassifierContext context = new OpenFromGACTextClassifierContext(vm.Owner.SearchText, writer.Text, tag, vm.Owner.SyntaxHighlight, writer.Colors);
				result = vm.Owner.TextElementProvider.CreateTextElement(vm.Owner.ClassificationFormatMap, context, "GacDialog", TextElementFlags.FilterOutNewLines | TextElementFlags.CharacterEllipsis);
			}
			finally
			{
				GACFileColumnConverter.Cache.FreeWriter(writer);
			}
			return result;
		}

		// Token: 0x0600317F RID: 12671 RVA: 0x000C79E4 File Offset: 0x000C5BE4
		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}

		// Token: 0x02000BE9 RID: 3049
		private static class Cache
		{
			// Token: 0x06004A47 RID: 19015 RVA: 0x0010F9E9 File Offset: 0x0010DBE9
			public static TextClassifierTextColorWriter GetWriter()
			{
				return GACFileColumnConverter.Cache.writer;
			}

			// Token: 0x06004A48 RID: 19016 RVA: 0x0010F9F0 File Offset: 0x0010DBF0
			public static void FreeWriter(TextClassifierTextColorWriter writer)
			{
				writer.Clear();
			}

			// Token: 0x040022A7 RID: 8871
			private static readonly TextClassifierTextColorWriter writer = new TextClassifierTextColorWriter();
		}
	}
}
