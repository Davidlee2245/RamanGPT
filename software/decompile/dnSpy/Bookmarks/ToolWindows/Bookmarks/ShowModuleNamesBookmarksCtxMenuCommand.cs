using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006FC RID: 1788
	[ExportMenuItem(Header = "res:ShowModuleNamesCommand", Group = "10000,1D7EEE8F-CD29-4F4E-A4A8-6906680B0601", Order = 10.0)]
	internal sealed class ShowModuleNamesBookmarksCtxMenuCommand : BookmarksCtxMenuCommand
	{
		// Token: 0x06003661 RID: 13921 RVA: 0x000D6778 File Offset: 0x000D4978
		[ImportingConstructor]
		private ShowModuleNamesBookmarksCtxMenuCommand(Lazy<IBookmarksContent> bookmarkesContent) : base(bookmarkesContent)
		{
		}

		// Token: 0x06003662 RID: 13922 RVA: 0x000D6781 File Offset: 0x000D4981
		public override void Execute(BookmarksCtxMenuContext context)
		{
			context.Operations.ShowModuleNames = !context.Operations.ShowModuleNames;
		}

		// Token: 0x06003663 RID: 13923 RVA: 0x000D679C File Offset: 0x000D499C
		public override bool IsChecked(BookmarksCtxMenuContext context)
		{
			return context.Operations.ShowModuleNames;
		}
	}
}
