using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006F4 RID: 1780
	[ExportMenuItem(Header = "res:RenameCommand", Icon = "img:dnSpy.Images,Edit", InputGestureText = "res:ShortCutKeyF2", Group = "2000,12AFA15C-7D72-41FB-A65C-92367D8091A2", Order = 0.0)]
	internal sealed class EditNameBookmarksCtxMenuCommand : BookmarksCtxMenuCommand
	{
		// Token: 0x06003648 RID: 13896 RVA: 0x000D6641 File Offset: 0x000D4841
		[ImportingConstructor]
		private EditNameBookmarksCtxMenuCommand(Lazy<IBookmarksContent> bookmarkesContent) : base(bookmarkesContent)
		{
		}

		// Token: 0x06003649 RID: 13897 RVA: 0x000D664A File Offset: 0x000D484A
		public override void Execute(BookmarksCtxMenuContext context)
		{
			context.Operations.EditName();
		}

		// Token: 0x0600364A RID: 13898 RVA: 0x000D6657 File Offset: 0x000D4857
		public override bool IsEnabled(BookmarksCtxMenuContext context)
		{
			return context.Operations.CanEditName;
		}
	}
}
