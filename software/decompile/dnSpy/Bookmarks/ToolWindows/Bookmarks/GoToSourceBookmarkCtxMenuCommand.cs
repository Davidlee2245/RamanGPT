using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006F3 RID: 1779
	[ExportMenuItem(Header = "res:GoToBookmarkCommand", Icon = "img:dnSpy.Images,GoToSourceCode", InputGestureText = "res:ShortCutKeyEnter", Group = "1000,3932F616-AD0B-4310-A4DE-678AF7E9C149", Order = 0.0)]
	internal sealed class GoToSourceBookmarkCtxMenuCommand : BookmarksCtxMenuCommand
	{
		// Token: 0x06003645 RID: 13893 RVA: 0x000D661D File Offset: 0x000D481D
		[ImportingConstructor]
		private GoToSourceBookmarkCtxMenuCommand(Lazy<IBookmarksContent> bookmarkesContent) : base(bookmarkesContent)
		{
		}

		// Token: 0x06003646 RID: 13894 RVA: 0x000D6626 File Offset: 0x000D4826
		public override void Execute(BookmarksCtxMenuContext context)
		{
			context.Operations.GoToLocation(false);
		}

		// Token: 0x06003647 RID: 13895 RVA: 0x000D6634 File Offset: 0x000D4834
		public override bool IsEnabled(BookmarksCtxMenuContext context)
		{
			return context.Operations.CanGoToLocation;
		}
	}
}
