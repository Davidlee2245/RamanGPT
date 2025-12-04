using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006FD RID: 1789
	[ExportMenuItem(Header = "res:ShowParameterTypesCommand2", Group = "10000,1D7EEE8F-CD29-4F4E-A4A8-6906680B0601", Order = 20.0)]
	internal sealed class ShowParameterTypesBookmarksCtxMenuCommand : BookmarksCtxMenuCommand
	{
		// Token: 0x06003664 RID: 13924 RVA: 0x000D67A9 File Offset: 0x000D49A9
		[ImportingConstructor]
		private ShowParameterTypesBookmarksCtxMenuCommand(Lazy<IBookmarksContent> bookmarkesContent) : base(bookmarkesContent)
		{
		}

		// Token: 0x06003665 RID: 13925 RVA: 0x000D67B2 File Offset: 0x000D49B2
		public override void Execute(BookmarksCtxMenuContext context)
		{
			context.Operations.ShowParameterTypes = !context.Operations.ShowParameterTypes;
		}

		// Token: 0x06003666 RID: 13926 RVA: 0x000D67CD File Offset: 0x000D49CD
		public override bool IsChecked(BookmarksCtxMenuContext context)
		{
			return context.Operations.ShowParameterTypes;
		}
	}
}
