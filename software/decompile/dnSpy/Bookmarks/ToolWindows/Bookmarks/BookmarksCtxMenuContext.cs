using System;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006EF RID: 1775
	internal sealed class BookmarksCtxMenuContext
	{
		// Token: 0x17000EDC RID: 3804
		// (get) Token: 0x06003638 RID: 13880 RVA: 0x000D653B File Offset: 0x000D473B
		public BookmarksOperations Operations { get; }

		// Token: 0x06003639 RID: 13881 RVA: 0x000D6543 File Offset: 0x000D4743
		public BookmarksCtxMenuContext(BookmarksOperations operations)
		{
			this.Operations = operations;
		}
	}
}
