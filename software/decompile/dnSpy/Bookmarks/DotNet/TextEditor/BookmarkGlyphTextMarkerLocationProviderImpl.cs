using System;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Bookmarks.DotNet;
using dnSpy.Contracts.Bookmarks.TextEditor;
using dnSpy.Contracts.Text.Editor;

namespace dnSpy.Bookmarks.DotNet.TextEditor
{
	// Token: 0x02000740 RID: 1856
	[ExportBookmarkGlyphTextMarkerLocationProvider(1.7976931348623157E+308)]
	internal sealed class BookmarkGlyphTextMarkerLocationProviderImpl : BookmarkGlyphTextMarkerLocationProvider
	{
		// Token: 0x060037E4 RID: 14308 RVA: 0x000DAA18 File Offset: 0x000D8C18
		public override GlyphTextMarkerLocationInfo GetLocation(Bookmark bookmark)
		{
			DotNetMethodBodyBookmarkLocation bodyLoc = bookmark.Location as DotNetMethodBodyBookmarkLocation;
			if (bodyLoc != null)
			{
				return new DotNetMethodBodyGlyphTextMarkerLocationInfo(bodyLoc.Module, bodyLoc.Token, bodyLoc.Offset);
			}
			DotNetTokenBookmarkLocation tokenLoc = bookmark.Location as DotNetTokenBookmarkLocation;
			if (tokenLoc != null)
			{
				return new DotNetTokenGlyphTextMarkerLocationInfo(tokenLoc.Module, tokenLoc.Token);
			}
			return null;
		}
	}
}
