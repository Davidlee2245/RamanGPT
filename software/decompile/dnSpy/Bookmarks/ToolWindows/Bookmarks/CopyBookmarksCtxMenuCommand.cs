using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006F1 RID: 1777
	[ExportMenuItem(Header = "res:CopyCommand", Icon = "img:dnSpy.Images,Copy", InputGestureText = "res:ShortCutKeyCtrlC", Group = "0,1633C2A1-5A65-41FF-B83D-E6B0E1B565EC", Order = 0.0)]
	internal sealed class CopyBookmarksCtxMenuCommand : BookmarksCtxMenuCommand
	{
		// Token: 0x0600363F RID: 13887 RVA: 0x000D65D7 File Offset: 0x000D47D7
		[ImportingConstructor]
		private CopyBookmarksCtxMenuCommand(Lazy<IBookmarksContent> bookmarksContent) : base(bookmarksContent)
		{
		}

		// Token: 0x06003640 RID: 13888 RVA: 0x000D65E0 File Offset: 0x000D47E0
		public override void Execute(BookmarksCtxMenuContext context)
		{
			context.Operations.Copy();
		}

		// Token: 0x06003641 RID: 13889 RVA: 0x000D65ED File Offset: 0x000D47ED
		public override bool IsEnabled(BookmarksCtxMenuContext context)
		{
			return context.Operations.CanCopy;
		}
	}
}
