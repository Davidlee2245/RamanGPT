using System;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Images;

namespace dnSpy.Bookmarks
{
	// Token: 0x020006D8 RID: 1752
	internal static class BookmarkImageUtilities
	{
		// Token: 0x060034D9 RID: 13529 RVA: 0x000D390C File Offset: 0x000D1B0C
		public static BookmarkKind GetBookmarkKind(Bookmark bookmark)
		{
			if (!bookmark.Settings.IsEnabled)
			{
				return BookmarkKind.BookmarkDisabled;
			}
			return BookmarkKind.BookmarkEnabled;
		}

		// Token: 0x060034DA RID: 13530 RVA: 0x000D392C File Offset: 0x000D1B2C
		public static ImageReference GetImage(BookmarkKind type)
		{
			if (type == BookmarkKind.BookmarkDisabled)
			{
				return DsImages.BookmarkDisabled;
			}
			if (type != BookmarkKind.BookmarkEnabled)
			{
				throw new InvalidOperationException();
			}
			return DsImages.Bookmark;
		}
	}
}
