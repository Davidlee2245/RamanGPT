using System;
using System.Collections.Generic;
using dnSpy.Contracts.Bookmarks;

namespace dnSpy.Bookmarks.Navigator
{
	// Token: 0x02000720 RID: 1824
	internal abstract class ViewBookmarkProvider
	{
		// Token: 0x17000EFF RID: 3839
		// (get) Token: 0x06003736 RID: 14134
		public abstract IList<Bookmark> BookmarksViewOrder { get; }

		// Token: 0x140000EB RID: 235
		// (add) Token: 0x06003737 RID: 14135
		// (remove) Token: 0x06003738 RID: 14136
		public abstract event EventHandler BookmarksViewOrderChanged;

		// Token: 0x17000F00 RID: 3840
		// (get) Token: 0x06003739 RID: 14137
		public abstract Bookmark DefaultBookmark { get; }

		// Token: 0x0600373A RID: 14138
		public abstract void SetActiveBookmark(Bookmark bookmark);
	}
}
