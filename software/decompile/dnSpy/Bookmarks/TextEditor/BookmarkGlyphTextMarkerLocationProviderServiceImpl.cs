using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Bookmarks.TextEditor;
using dnSpy.Contracts.Text.Editor;

namespace dnSpy.Bookmarks.TextEditor
{
	// Token: 0x0200070A RID: 1802
	[Export(typeof(BookmarkGlyphTextMarkerLocationProviderService))]
	internal sealed class BookmarkGlyphTextMarkerLocationProviderServiceImpl : BookmarkGlyphTextMarkerLocationProviderService
	{
		// Token: 0x0600369A RID: 13978 RVA: 0x000D6C95 File Offset: 0x000D4E95
		[ImportingConstructor]
		private BookmarkGlyphTextMarkerLocationProviderServiceImpl([ImportMany] IEnumerable<Lazy<BookmarkGlyphTextMarkerLocationProvider, IBookmarkGlyphTextMarkerLocationProviderMetadata>> bookmarkGlyphTextMarkerLocationProviders)
		{
			this.bookmarkGlyphTextMarkerLocationProviders = (from a in bookmarkGlyphTextMarkerLocationProviders
			orderby a.Metadata.Order
			select a).ToArray<Lazy<BookmarkGlyphTextMarkerLocationProvider, IBookmarkGlyphTextMarkerLocationProviderMetadata>>();
		}

		// Token: 0x0600369B RID: 13979 RVA: 0x000D6CD0 File Offset: 0x000D4ED0
		public override GlyphTextMarkerLocationInfo GetLocation(Bookmark bookmark)
		{
			if (bookmark == null)
			{
				throw new ArgumentNullException("bookmark");
			}
			Lazy<BookmarkGlyphTextMarkerLocationProvider, IBookmarkGlyphTextMarkerLocationProviderMetadata>[] array = this.bookmarkGlyphTextMarkerLocationProviders;
			for (int i = 0; i < array.Length; i++)
			{
				GlyphTextMarkerLocationInfo loc = array[i].Value.GetLocation(bookmark);
				if (loc != null)
				{
					return loc;
				}
			}
			return null;
		}

		// Token: 0x040014F7 RID: 5367
		private readonly Lazy<BookmarkGlyphTextMarkerLocationProvider, IBookmarkGlyphTextMarkerLocationProviderMetadata>[] bookmarkGlyphTextMarkerLocationProviders;
	}
}
