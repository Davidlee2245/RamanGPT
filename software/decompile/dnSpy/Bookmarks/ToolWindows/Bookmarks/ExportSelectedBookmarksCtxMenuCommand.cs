using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006FA RID: 1786
	[ExportMenuItem(Header = "res:ExportSelectedCommand", Icon = "img:dnSpy.Images,Open", Group = "5000,565EDE0D-4139-486E-A486-CD6B3657E5FF", Order = 0.0)]
	internal sealed class ExportSelectedBookmarksCtxMenuCommand : BookmarksCtxMenuCommand
	{
		// Token: 0x0600365B RID: 13915 RVA: 0x000D6724 File Offset: 0x000D4924
		[ImportingConstructor]
		private ExportSelectedBookmarksCtxMenuCommand(Lazy<IBookmarksContent> bookmarkesContent) : base(bookmarkesContent)
		{
		}

		// Token: 0x0600365C RID: 13916 RVA: 0x000D672D File Offset: 0x000D492D
		public override void Execute(BookmarksCtxMenuContext context)
		{
			context.Operations.ExportSelectedBookmarks();
		}

		// Token: 0x0600365D RID: 13917 RVA: 0x000D673A File Offset: 0x000D493A
		public override bool IsEnabled(BookmarksCtxMenuContext context)
		{
			return context.Operations.CanExportSelectedBookmarks;
		}
	}
}
