using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006F6 RID: 1782
	[ExportMenuItem(Header = "res:RemoveBookmarkCommand", InputGestureText = "res:ShortCutKeyDelete", Icon = "img:dnSpy.Images,Cancel", Group = "3000,4287B6E2-256F-4A8A-9041-EA7BE393C18A", Order = 0.0)]
	internal sealed class RemoveBookmarkBookmarksCtxMenuCommand : BookmarksCtxMenuCommand
	{
		// Token: 0x0600364F RID: 13903 RVA: 0x000D6698 File Offset: 0x000D4898
		[ImportingConstructor]
		private RemoveBookmarkBookmarksCtxMenuCommand(Lazy<IBookmarksContent> bookmarkesContent) : base(bookmarkesContent)
		{
		}

		// Token: 0x06003650 RID: 13904 RVA: 0x000D66A1 File Offset: 0x000D48A1
		public override void Execute(BookmarksCtxMenuContext context)
		{
			context.Operations.RemoveBookmarks();
		}

		// Token: 0x06003651 RID: 13905 RVA: 0x000D66AE File Offset: 0x000D48AE
		public override bool IsEnabled(BookmarksCtxMenuContext context)
		{
			return context.Operations.CanRemoveBookmarks;
		}
	}
}
