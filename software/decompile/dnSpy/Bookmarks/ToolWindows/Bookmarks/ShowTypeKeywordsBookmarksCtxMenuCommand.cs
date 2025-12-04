using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x02000702 RID: 1794
	[ExportMenuItem(Header = "res:ShowIntrinsicTypeKeywordsCommand", Group = "10000,1D7EEE8F-CD29-4F4E-A4A8-6906680B0601", Order = 70.0)]
	internal sealed class ShowTypeKeywordsBookmarksCtxMenuCommand : BookmarksCtxMenuCommand
	{
		// Token: 0x06003673 RID: 13939 RVA: 0x000D689E File Offset: 0x000D4A9E
		[ImportingConstructor]
		private ShowTypeKeywordsBookmarksCtxMenuCommand(Lazy<IBookmarksContent> bookmarkesContent) : base(bookmarkesContent)
		{
		}

		// Token: 0x06003674 RID: 13940 RVA: 0x000D68A7 File Offset: 0x000D4AA7
		public override void Execute(BookmarksCtxMenuContext context)
		{
			context.Operations.ShowIntrinsicTypeKeywords = !context.Operations.ShowIntrinsicTypeKeywords;
		}

		// Token: 0x06003675 RID: 13941 RVA: 0x000D68C2 File Offset: 0x000D4AC2
		public override bool IsChecked(BookmarksCtxMenuContext context)
		{
			return context.Operations.ShowIntrinsicTypeKeywords;
		}
	}
}
