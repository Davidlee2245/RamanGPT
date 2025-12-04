using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006F9 RID: 1785
	[ExportMenuItem(Header = "res:DisableBookmarkCommand3", Icon = "img:dnSpy.Images,BookmarkDisabled", Group = "3000,4287B6E2-256F-4A8A-9041-EA7BE393C18A", Order = 30.0)]
	internal sealed class DisableBookmarkBookmarksCtxMenuCommand : BookmarksCtxMenuCommand
	{
		// Token: 0x06003658 RID: 13912 RVA: 0x000D6701 File Offset: 0x000D4901
		[ImportingConstructor]
		private DisableBookmarkBookmarksCtxMenuCommand(Lazy<IBookmarksContent> bookmarkesContent) : base(bookmarkesContent)
		{
		}

		// Token: 0x06003659 RID: 13913 RVA: 0x000D670A File Offset: 0x000D490A
		public override void Execute(BookmarksCtxMenuContext context)
		{
			context.Operations.DisableBookmarks();
		}

		// Token: 0x0600365A RID: 13914 RVA: 0x000D6717 File Offset: 0x000D4917
		public override bool IsVisible(BookmarksCtxMenuContext context)
		{
			return context.Operations.CanDisableBookmarks;
		}
	}
}
