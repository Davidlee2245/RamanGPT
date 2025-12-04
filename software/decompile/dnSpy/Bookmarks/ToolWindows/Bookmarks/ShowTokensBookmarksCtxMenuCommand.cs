using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006FB RID: 1787
	[ExportMenuItem(Header = "res:ShowTokensCommand", Group = "10000,1D7EEE8F-CD29-4F4E-A4A8-6906680B0601", Order = 0.0)]
	internal sealed class ShowTokensBookmarksCtxMenuCommand : BookmarksCtxMenuCommand
	{
		// Token: 0x0600365E RID: 13918 RVA: 0x000D6747 File Offset: 0x000D4947
		[ImportingConstructor]
		private ShowTokensBookmarksCtxMenuCommand(Lazy<IBookmarksContent> bookmarkesContent) : base(bookmarkesContent)
		{
		}

		// Token: 0x0600365F RID: 13919 RVA: 0x000D6750 File Offset: 0x000D4950
		public override void Execute(BookmarksCtxMenuContext context)
		{
			context.Operations.ShowTokens = !context.Operations.ShowTokens;
		}

		// Token: 0x06003660 RID: 13920 RVA: 0x000D676B File Offset: 0x000D496B
		public override bool IsChecked(BookmarksCtxMenuContext context)
		{
			return context.Operations.ShowTokens;
		}
	}
}
