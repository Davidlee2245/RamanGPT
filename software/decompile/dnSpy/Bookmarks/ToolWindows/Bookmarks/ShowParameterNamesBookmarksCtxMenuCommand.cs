using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006FE RID: 1790
	[ExportMenuItem(Header = "res:ShowParameterNamesCommand", Group = "10000,1D7EEE8F-CD29-4F4E-A4A8-6906680B0601", Order = 30.0)]
	internal sealed class ShowParameterNamesBookmarksCtxMenuCommand : BookmarksCtxMenuCommand
	{
		// Token: 0x06003667 RID: 13927 RVA: 0x000D67DA File Offset: 0x000D49DA
		[ImportingConstructor]
		private ShowParameterNamesBookmarksCtxMenuCommand(Lazy<IBookmarksContent> bookmarkesContent) : base(bookmarkesContent)
		{
		}

		// Token: 0x06003668 RID: 13928 RVA: 0x000D67E3 File Offset: 0x000D49E3
		public override void Execute(BookmarksCtxMenuContext context)
		{
			context.Operations.ShowParameterNames = !context.Operations.ShowParameterNames;
		}

		// Token: 0x06003669 RID: 13929 RVA: 0x000D67FE File Offset: 0x000D49FE
		public override bool IsChecked(BookmarksCtxMenuContext context)
		{
			return context.Operations.ShowParameterNames;
		}
	}
}
