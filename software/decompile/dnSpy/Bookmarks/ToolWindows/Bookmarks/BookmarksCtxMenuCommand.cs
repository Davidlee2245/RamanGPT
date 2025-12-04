using System;
using System.Windows.Controls;
using dnSpy.Contracts.Menus;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006F0 RID: 1776
	internal abstract class BookmarksCtxMenuCommand : MenuItemBase<BookmarksCtxMenuContext>
	{
		// Token: 0x17000EDD RID: 3805
		// (get) Token: 0x0600363A RID: 13882 RVA: 0x000D6552 File Offset: 0x000D4752
		protected sealed override object CachedContextKey
		{
			get
			{
				return BookmarksCtxMenuCommand.ContextKey;
			}
		}

		// Token: 0x0600363B RID: 13883 RVA: 0x000D6559 File Offset: 0x000D4759
		protected BookmarksCtxMenuCommand(Lazy<IBookmarksContent> bookmarksContent)
		{
			this.bookmarksContent = bookmarksContent;
		}

		// Token: 0x0600363C RID: 13884 RVA: 0x000D6568 File Offset: 0x000D4768
		protected sealed override BookmarksCtxMenuContext CreateContext(IMenuItemContext context)
		{
			if (!(context.CreatorObject.Object is ListView))
			{
				return null;
			}
			if (context.CreatorObject.Object != this.bookmarksContent.Value.ListView)
			{
				return null;
			}
			return this.Create();
		}

		// Token: 0x0600363D RID: 13885 RVA: 0x000D65B4 File Offset: 0x000D47B4
		private BookmarksCtxMenuContext Create()
		{
			return new BookmarksCtxMenuContext(this.bookmarksContent.Value.Operations);
		}

		// Token: 0x040014EB RID: 5355
		private static readonly object ContextKey = new object();

		// Token: 0x040014EC RID: 5356
		protected readonly Lazy<IBookmarksContent> bookmarksContent;
	}
}
