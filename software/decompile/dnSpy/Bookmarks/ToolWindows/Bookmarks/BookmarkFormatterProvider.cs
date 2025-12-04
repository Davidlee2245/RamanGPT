using System;
using System.ComponentModel.Composition;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006E1 RID: 1761
	[Export(typeof(BookmarkFormatterProvider))]
	internal sealed class BookmarkFormatterProvider
	{
		// Token: 0x06003510 RID: 13584 RVA: 0x000D3E76 File Offset: 0x000D2076
		public BookmarkFormatter Create()
		{
			return BookmarkFormatter.Create_DONT_USE();
		}
	}
}
