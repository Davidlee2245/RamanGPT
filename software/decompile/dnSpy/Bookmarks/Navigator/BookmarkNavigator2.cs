using System;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Bookmarks.Navigator;

namespace dnSpy.Bookmarks.Navigator
{
	// Token: 0x0200071E RID: 1822
	internal abstract class BookmarkNavigator2 : BookmarkNavigator
	{
		// Token: 0x06003715 RID: 14101
		public abstract void SetActiveBookmarkNoCheck(Bookmark bookmark);
	}
}
