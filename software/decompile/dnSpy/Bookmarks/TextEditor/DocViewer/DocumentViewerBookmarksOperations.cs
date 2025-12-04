using System;

namespace dnSpy.Bookmarks.TextEditor.DocViewer
{
	// Token: 0x02000715 RID: 1813
	internal abstract class DocumentViewerBookmarksOperations
	{
		// Token: 0x060036DF RID: 14047
		public abstract void ShowBookmarkWindow();

		// Token: 0x060036E0 RID: 14048
		public abstract void ClearAllBookmarksInDocument();

		// Token: 0x060036E1 RID: 14049
		public abstract void ClearBookmarks();

		// Token: 0x060036E2 RID: 14050
		public abstract void EnableAllBookmarks();

		// Token: 0x060036E3 RID: 14051
		public abstract void EnableBookmark();

		// Token: 0x060036E4 RID: 14052
		public abstract void ToggleBookmark();

		// Token: 0x060036E5 RID: 14053
		public abstract void SelectNextBookmark();

		// Token: 0x060036E6 RID: 14054
		public abstract void SelectPreviousBookmark();

		// Token: 0x060036E7 RID: 14055
		public abstract void SelectNextBookmarkInDocument();

		// Token: 0x060036E8 RID: 14056
		public abstract void SelectPreviousBookmarkInDocument();

		// Token: 0x060036E9 RID: 14057
		public abstract void SelectNextBookmarkWithSameLabel();

		// Token: 0x060036EA RID: 14058
		public abstract void SelectPreviousBookmarkWithSameLabel();
	}
}
