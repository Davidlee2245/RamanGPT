using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006FF RID: 1791
	[ExportMenuItem(Header = "res:ShowDeclaringTypesCommand", Group = "10000,1D7EEE8F-CD29-4F4E-A4A8-6906680B0601", Order = 40.0)]
	internal sealed class ShowDeclaringTypesBookmarksCtxMenuCommand : BookmarksCtxMenuCommand
	{
		// Token: 0x0600366A RID: 13930 RVA: 0x000D680B File Offset: 0x000D4A0B
		[ImportingConstructor]
		private ShowDeclaringTypesBookmarksCtxMenuCommand(Lazy<IBookmarksContent> bookmarkesContent) : base(bookmarkesContent)
		{
		}

		// Token: 0x0600366B RID: 13931 RVA: 0x000D6814 File Offset: 0x000D4A14
		public override void Execute(BookmarksCtxMenuContext context)
		{
			context.Operations.ShowDeclaringTypes = !context.Operations.ShowDeclaringTypes;
		}

		// Token: 0x0600366C RID: 13932 RVA: 0x000D682F File Offset: 0x000D4A2F
		public override bool IsChecked(BookmarksCtxMenuContext context)
		{
			return context.Operations.ShowDeclaringTypes;
		}
	}
}
