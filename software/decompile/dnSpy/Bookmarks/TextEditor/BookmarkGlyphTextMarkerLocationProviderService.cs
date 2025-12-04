using System;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Text.Editor;

namespace dnSpy.Bookmarks.TextEditor
{
	// Token: 0x02000709 RID: 1801
	internal abstract class BookmarkGlyphTextMarkerLocationProviderService
	{
		// Token: 0x06003698 RID: 13976
		public abstract GlyphTextMarkerLocationInfo GetLocation(Bookmark bookmark);
	}
}
