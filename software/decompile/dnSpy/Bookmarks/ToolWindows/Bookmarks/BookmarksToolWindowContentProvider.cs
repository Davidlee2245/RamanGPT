using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using dnSpy.Contracts.ToolWindows;
using dnSpy.Contracts.ToolWindows.App;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006E8 RID: 1768
	[Export(typeof(IToolWindowContentProvider))]
	internal sealed class BookmarksToolWindowContentProvider : IToolWindowContentProvider
	{
		// Token: 0x17000EB6 RID: 3766
		// (get) Token: 0x060035BD RID: 13757 RVA: 0x000D4D58 File Offset: 0x000D2F58
		public BookmarksToolWindowContent BookmarksToolWindowContent
		{
			get
			{
				BookmarksToolWindowContent result;
				if ((result = this.bookmarksToolWindowContent) == null)
				{
					result = (this.bookmarksToolWindowContent = new BookmarksToolWindowContent(this.bookmarksContent));
				}
				return result;
			}
		}

		// Token: 0x060035BE RID: 13758 RVA: 0x000D4D83 File Offset: 0x000D2F83
		[ImportingConstructor]
		private BookmarksToolWindowContentProvider(Lazy<IBookmarksContent> bookmarksContent)
		{
			this.bookmarksContent = bookmarksContent;
		}

		// Token: 0x17000EB7 RID: 3767
		// (get) Token: 0x060035BF RID: 13759 RVA: 0x000D4D92 File Offset: 0x000D2F92
		public IEnumerable<ToolWindowContentInfo> ContentInfos
		{
			get
			{
				yield return new ToolWindowContentInfo(BookmarksToolWindowContent.THE_GUID, AppToolWindowLocation.DefaultHorizontal, AppToolWindowConstants.DEFAULT_CONTENT_ORDER_BOTTOM_BOOKMARKS, false);
				yield break;
			}
		}

		// Token: 0x060035C0 RID: 13760 RVA: 0x000D4D9B File Offset: 0x000D2F9B
		public ToolWindowContent GetOrCreate(Guid guid)
		{
			if (!(guid == BookmarksToolWindowContent.THE_GUID))
			{
				return null;
			}
			return this.BookmarksToolWindowContent;
		}

		// Token: 0x040014BD RID: 5309
		private readonly Lazy<IBookmarksContent> bookmarksContent;

		// Token: 0x040014BE RID: 5310
		private BookmarksToolWindowContent bookmarksToolWindowContent;
	}
}
