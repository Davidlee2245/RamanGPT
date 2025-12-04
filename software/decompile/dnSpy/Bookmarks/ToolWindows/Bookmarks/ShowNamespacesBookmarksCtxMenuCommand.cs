using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x02000700 RID: 1792
	[ExportMenuItem(Header = "res:ShowNamespacesCommand", Group = "10000,1D7EEE8F-CD29-4F4E-A4A8-6906680B0601", Order = 50.0)]
	internal sealed class ShowNamespacesBookmarksCtxMenuCommand : BookmarksCtxMenuCommand
	{
		// Token: 0x0600366D RID: 13933 RVA: 0x000D683C File Offset: 0x000D4A3C
		[ImportingConstructor]
		private ShowNamespacesBookmarksCtxMenuCommand(Lazy<IBookmarksContent> bookmarkesContent) : base(bookmarkesContent)
		{
		}

		// Token: 0x0600366E RID: 13934 RVA: 0x000D6845 File Offset: 0x000D4A45
		public override void Execute(BookmarksCtxMenuContext context)
		{
			context.Operations.ShowNamespaces = !context.Operations.ShowNamespaces;
		}

		// Token: 0x0600366F RID: 13935 RVA: 0x000D6860 File Offset: 0x000D4A60
		public override bool IsChecked(BookmarksCtxMenuContext context)
		{
			return context.Operations.ShowNamespaces;
		}
	}
}
