using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x02000701 RID: 1793
	[ExportMenuItem(Header = "res:ShowReturnTypesCommand", Group = "10000,1D7EEE8F-CD29-4F4E-A4A8-6906680B0601", Order = 60.0)]
	internal sealed class ShowReturnTypesBookmarksCtxMenuCommand : BookmarksCtxMenuCommand
	{
		// Token: 0x06003670 RID: 13936 RVA: 0x000D686D File Offset: 0x000D4A6D
		[ImportingConstructor]
		private ShowReturnTypesBookmarksCtxMenuCommand(Lazy<IBookmarksContent> bookmarkesContent) : base(bookmarkesContent)
		{
		}

		// Token: 0x06003671 RID: 13937 RVA: 0x000D6876 File Offset: 0x000D4A76
		public override void Execute(BookmarksCtxMenuContext context)
		{
			context.Operations.ShowReturnTypes = !context.Operations.ShowReturnTypes;
		}

		// Token: 0x06003672 RID: 13938 RVA: 0x000D6891 File Offset: 0x000D4A91
		public override bool IsChecked(BookmarksCtxMenuContext context)
		{
			return context.Operations.ShowReturnTypes;
		}
	}
}
