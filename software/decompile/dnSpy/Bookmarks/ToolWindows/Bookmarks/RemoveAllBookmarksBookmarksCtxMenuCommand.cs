using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006F7 RID: 1783
	[ExportMenuItem(Header = "res:RemoveAllBookmarksCommand", Icon = "img:dnSpy.Images,ClearBookmark", Group = "3000,4287B6E2-256F-4A8A-9041-EA7BE393C18A", Order = 10.0)]
	internal sealed class RemoveAllBookmarksBookmarksCtxMenuCommand : BookmarksCtxMenuCommand
	{
		// Token: 0x06003652 RID: 13906 RVA: 0x000D66BB File Offset: 0x000D48BB
		[ImportingConstructor]
		private RemoveAllBookmarksBookmarksCtxMenuCommand(Lazy<IBookmarksContent> bookmarkesContent) : base(bookmarkesContent)
		{
		}

		// Token: 0x06003653 RID: 13907 RVA: 0x000D66C4 File Offset: 0x000D48C4
		public override void Execute(BookmarksCtxMenuContext context)
		{
			context.Operations.RemoveMatchingBookmarks();
		}

		// Token: 0x06003654 RID: 13908 RVA: 0x000D66D1 File Offset: 0x000D48D1
		public override bool IsEnabled(BookmarksCtxMenuContext context)
		{
			return context.Operations.CanRemoveMatchingBookmarks;
		}
	}
}
