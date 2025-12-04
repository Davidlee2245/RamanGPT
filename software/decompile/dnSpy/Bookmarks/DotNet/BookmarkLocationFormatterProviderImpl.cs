using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Bookmarks;

namespace dnSpy.Bookmarks.DotNet
{
	// Token: 0x02000731 RID: 1841
	[ExportBookmarkLocationFormatterProvider(new string[]
	{
		"DotNetBody",
		"DotNetToken"
	})]
	internal sealed class BookmarkLocationFormatterProviderImpl : BookmarkLocationFormatterProvider
	{
		// Token: 0x0600379E RID: 14238 RVA: 0x000D9F07 File Offset: 0x000D8107
		[ImportingConstructor]
		private BookmarkLocationFormatterProviderImpl(Lazy<BookmarkFormatterService> bookmarkFormatterService)
		{
			this.bookmarkFormatterService = bookmarkFormatterService;
		}

		// Token: 0x0600379F RID: 14239 RVA: 0x000D9F18 File Offset: 0x000D8118
		public override BookmarkLocationFormatter Create(BookmarkLocation location)
		{
			DotNetMethodBodyBookmarkLocationImpl loc = location as DotNetMethodBodyBookmarkLocationImpl;
			if (loc == null)
			{
				DotNetTokenBookmarkLocationImpl loc2 = location as DotNetTokenBookmarkLocationImpl;
				if (loc2 == null)
				{
					return null;
				}
				DotNetBookmarkLocationFormatter formatter = loc2.Formatter;
				if (formatter != null)
				{
					return formatter;
				}
				formatter = this.bookmarkFormatterService.Value.Create(loc2);
				loc2.Formatter = formatter;
				return formatter;
			}
			else
			{
				DotNetBookmarkLocationFormatter formatter = loc.Formatter;
				if (formatter != null)
				{
					return formatter;
				}
				formatter = this.bookmarkFormatterService.Value.Create(loc);
				loc.Formatter = formatter;
				return formatter;
			}
		}

		// Token: 0x0400155D RID: 5469
		private readonly Lazy<BookmarkFormatterService> bookmarkFormatterService;
	}
}
