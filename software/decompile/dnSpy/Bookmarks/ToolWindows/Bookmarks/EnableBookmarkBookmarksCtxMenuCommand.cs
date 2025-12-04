using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006F8 RID: 1784
	[ExportMenuItem(Header = "res:EnableBookmarkCommand3", Icon = "img:dnSpy.Images,BookmarkDisabled", Group = "3000,4287B6E2-256F-4A8A-9041-EA7BE393C18A", Order = 20.0)]
	internal sealed class EnableBookmarkBookmarksCtxMenuCommand : BookmarksCtxMenuCommand
	{
		// Token: 0x06003655 RID: 13909 RVA: 0x000D66DE File Offset: 0x000D48DE
		[ImportingConstructor]
		private EnableBookmarkBookmarksCtxMenuCommand(Lazy<IBookmarksContent> bookmarkesContent) : base(bookmarkesContent)
		{
		}

		// Token: 0x06003656 RID: 13910 RVA: 0x000D66E7 File Offset: 0x000D48E7
		public override void Execute(BookmarksCtxMenuContext context)
		{
			context.Operations.EnableBookmarks();
		}

		// Token: 0x06003657 RID: 13911 RVA: 0x000D66F4 File Offset: 0x000D48F4
		public override bool IsVisible(BookmarksCtxMenuContext context)
		{
			return context.Operations.CanEnableBookmarks;
		}
	}
}
