using System;
using System.Collections.ObjectModel;
using dnSpy.Contracts.Text;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006E2 RID: 1762
	internal sealed class BookmarkFormatter
	{
		// Token: 0x06003512 RID: 13586 RVA: 0x000D3E85 File Offset: 0x000D2085
		private BookmarkFormatter()
		{
		}

		// Token: 0x06003513 RID: 13587 RVA: 0x000D3E8D File Offset: 0x000D208D
		internal static BookmarkFormatter Create_DONT_USE()
		{
			return new BookmarkFormatter();
		}

		// Token: 0x06003514 RID: 13588 RVA: 0x000D3E94 File Offset: 0x000D2094
		internal void WriteLabels(ITextColorWriter output, BookmarkVM vm)
		{
			bool needSep = false;
			foreach (string label in (vm.Bookmark.Labels ?? BookmarkFormatter.emptyLabels))
			{
				if (needSep)
				{
					output.Write(BoxedTextColor.Text, BookmarkFormatter.LabelsSeparatorString);
					output.WriteSpace<ITextColorWriter>();
				}
				needSep = true;
				output.Write(BoxedTextColor.Text, label);
			}
		}

		// Token: 0x06003515 RID: 13589 RVA: 0x000D3F14 File Offset: 0x000D2114
		internal void WriteName(ITextColorWriter output, BookmarkVM vm)
		{
			object color = vm.IsActive ? BoxedTextColor.ActiveBookmarkName : BoxedTextColor.BookmarkName;
			output.Write(color, vm.Bookmark.Name ?? string.Empty);
		}

		// Token: 0x06003516 RID: 13590 RVA: 0x000D3F51 File Offset: 0x000D2151
		internal void WriteLocation(ITextColorWriter output, BookmarkVM vm)
		{
			vm.BookmarkLocationFormatter.WriteLocation(output, vm.Context.FormatterOptions);
		}

		// Token: 0x06003517 RID: 13591 RVA: 0x000D3F6A File Offset: 0x000D216A
		internal void WriteModule(ITextColorWriter output, BookmarkVM vm)
		{
			vm.BookmarkLocationFormatter.WriteModule(output);
		}

		// Token: 0x040014A7 RID: 5287
		public const char LabelsSeparatorChar = ',';

		// Token: 0x040014A8 RID: 5288
		private static readonly string LabelsSeparatorString = ','.ToString();

		// Token: 0x040014A9 RID: 5289
		private static readonly ReadOnlyCollection<string> emptyLabels = new ReadOnlyCollection<string>(Array.Empty<string>());
	}
}
