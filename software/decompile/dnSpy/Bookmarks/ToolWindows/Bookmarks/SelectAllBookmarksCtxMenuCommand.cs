using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006F2 RID: 1778
	[ExportMenuItem(Header = "res:SelectAllCommand", Icon = "img:dnSpy.Images,Select", InputGestureText = "res:ShortCutKeyCtrlA", Group = "0,1633C2A1-5A65-41FF-B83D-E6B0E1B565EC", Order = 10.0)]
	internal sealed class SelectAllBookmarksCtxMenuCommand : BookmarksCtxMenuCommand
	{
		// Token: 0x06003642 RID: 13890 RVA: 0x000D65FA File Offset: 0x000D47FA
		[ImportingConstructor]
		private SelectAllBookmarksCtxMenuCommand(Lazy<IBookmarksContent> bookmarksContent) : base(bookmarksContent)
		{
		}

		// Token: 0x06003643 RID: 13891 RVA: 0x000D6603 File Offset: 0x000D4803
		public override void Execute(BookmarksCtxMenuContext context)
		{
			context.Operations.SelectAll();
		}

		// Token: 0x06003644 RID: 13892 RVA: 0x000D6610 File Offset: 0x000D4810
		public override bool IsEnabled(BookmarksCtxMenuContext context)
		{
			return context.Operations.CanSelectAll;
		}
	}
}
