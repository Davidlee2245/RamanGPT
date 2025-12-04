using System;
using System.Globalization;
using System.Windows.Data;
using dnSpy.Bookmarks.UI;
using dnSpy.Contracts.Text.Classification;
using dnSpy.Contracts.ToolWindows.Search;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006DE RID: 1758
	internal sealed class BookmarkColumnConverter : IValueConverter
	{
		// Token: 0x060034F9 RID: 13561 RVA: 0x000D3CA8 File Offset: 0x000D1EA8
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			FormatterObject<BookmarkVM> obj = value as FormatterObject<BookmarkVM>;
			if (obj == null)
			{
				return null;
			}
			TextClassifierTextColorWriter writer = obj.VM.Context.TextClassifierTextColorWriter;
			writer.Clear();
			BookmarkFormatter formatter = obj.VM.Context.Formatter;
			if (obj.Tag == PredefinedTextClassifierTags.BookmarksWindowName)
			{
				formatter.WriteName(writer, obj.VM);
			}
			else if (obj.Tag == PredefinedTextClassifierTags.BookmarksWindowLabels)
			{
				formatter.WriteLabels(writer, obj.VM);
			}
			else if (obj.Tag == PredefinedTextClassifierTags.BookmarksWindowLocation)
			{
				formatter.WriteLocation(writer, obj.VM);
			}
			else
			{
				if (!(obj.Tag == PredefinedTextClassifierTags.BookmarksWindowModule))
				{
					return null;
				}
				formatter.WriteModule(writer, obj.VM);
			}
			SearchTextClassifierContext context = new SearchTextClassifierContext(obj.VM.Context.SearchMatcher, writer.Text, obj.Tag, obj.VM.Context.SyntaxHighlight, writer.Colors);
			return obj.VM.Context.TextElementProvider.CreateTextElement(obj.VM.Context.ClassificationFormatMap, context, "BookmarksWindow", TextElementFlags.FilterOutNewLines | TextElementFlags.CharacterEllipsis);
		}

		// Token: 0x060034FA RID: 13562 RVA: 0x000D3DD4 File Offset: 0x000D1FD4
		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}
	}
}
