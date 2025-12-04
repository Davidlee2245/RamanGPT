using System;
using System.Globalization;
using System.Windows.Data;
using dnSpy.Contracts.Text.Classification;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x02000658 RID: 1624
	internal sealed class DocumentListColumnConverter : IValueConverter
	{
		// Token: 0x0600311C RID: 12572 RVA: 0x000C6EB4 File Offset: 0x000C50B4
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			DocumentListVM vm = value as DocumentListVM;
			string tag = parameter as string;
			if (vm == null || tag == null)
			{
				return null;
			}
			TextClassifierTextColorWriter writer = DocumentListColumnConverter.Cache.GetWriter();
			object result;
			try
			{
				DocumentListPrinter printer = new DocumentListPrinter(writer);
				if (tag == PredefinedTextClassifierTags.DocListDialogName)
				{
					printer.WriteName(vm);
				}
				else
				{
					if (!(tag == PredefinedTextClassifierTags.DocListDialogCount))
					{
						return null;
					}
					printer.WriteDocumentCount(vm);
				}
				OpenDocumentListTextClassifierContext context = new OpenDocumentListTextClassifierContext(vm.Owner.SearchText, writer.Text, tag, vm.Owner.SyntaxHighlight, writer.Colors);
				result = vm.Owner.TextElementProvider.CreateTextElement(vm.Owner.ClassificationFormatMap, context, "DocListDialog", TextElementFlags.FilterOutNewLines | TextElementFlags.CharacterEllipsis);
			}
			finally
			{
				DocumentListColumnConverter.Cache.FreeWriter(writer);
			}
			return result;
		}

		// Token: 0x0600311D RID: 12573 RVA: 0x000C6F80 File Offset: 0x000C5180
		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}

		// Token: 0x02000BE6 RID: 3046
		private static class Cache
		{
			// Token: 0x06004A40 RID: 19008 RVA: 0x0010F9A7 File Offset: 0x0010DBA7
			public static TextClassifierTextColorWriter GetWriter()
			{
				return DocumentListColumnConverter.Cache.writer;
			}

			// Token: 0x06004A41 RID: 19009 RVA: 0x0010F9AE File Offset: 0x0010DBAE
			public static void FreeWriter(TextClassifierTextColorWriter writer)
			{
				writer.Clear();
			}

			// Token: 0x0400229F RID: 8863
			private static readonly TextClassifierTextColorWriter writer = new TextClassifierTextColorWriter();
		}
	}
}
