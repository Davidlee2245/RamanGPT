using System;
using dnSpy.Bookmarks.TextEditor;

namespace dnSpy.Bookmarks.Commands
{
	// Token: 0x02000745 RID: 1861
	internal abstract class MainMenuOperations
	{
		// Token: 0x17000F1F RID: 3871
		// (get) Token: 0x060037F1 RID: 14321
		public abstract bool CanToggleBookmark { get; }

		// Token: 0x060037F2 RID: 14322
		public abstract void ToggleBookmark();

		// Token: 0x060037F3 RID: 14323
		public abstract EnableAllBookmarksKind GetEnableAllBookmarksKind();

		// Token: 0x17000F20 RID: 3872
		// (get) Token: 0x060037F4 RID: 14324
		public abstract bool CanEnableAllBookmarks { get; }

		// Token: 0x060037F5 RID: 14325
		public abstract void EnableAllBookmarks();

		// Token: 0x17000F21 RID: 3873
		// (get) Token: 0x060037F6 RID: 14326
		public abstract bool CanEnableBookmark { get; }

		// Token: 0x060037F7 RID: 14327
		public abstract void EnableBookmark();

		// Token: 0x17000F22 RID: 3874
		// (get) Token: 0x060037F8 RID: 14328
		public abstract bool CanClearBookmarks { get; }

		// Token: 0x060037F9 RID: 14329
		public abstract void ClearBookmarks();

		// Token: 0x17000F23 RID: 3875
		// (get) Token: 0x060037FA RID: 14330
		public abstract bool CanClearAllBookmarksInDocument { get; }

		// Token: 0x060037FB RID: 14331
		public abstract void ClearAllBookmarksInDocument();

		// Token: 0x17000F24 RID: 3876
		// (get) Token: 0x060037FC RID: 14332
		public abstract bool CanSelectPreviousBookmark { get; }

		// Token: 0x060037FD RID: 14333
		public abstract void SelectPreviousBookmark();

		// Token: 0x17000F25 RID: 3877
		// (get) Token: 0x060037FE RID: 14334
		public abstract bool CanSelectNextBookmark { get; }

		// Token: 0x060037FF RID: 14335
		public abstract void SelectNextBookmark();

		// Token: 0x17000F26 RID: 3878
		// (get) Token: 0x06003800 RID: 14336
		public abstract bool CanSelectPreviousBookmarkWithSameLabel { get; }

		// Token: 0x06003801 RID: 14337
		public abstract void SelectPreviousBookmarkWithSameLabel();

		// Token: 0x17000F27 RID: 3879
		// (get) Token: 0x06003802 RID: 14338
		public abstract bool CanSelectNextBookmarkWithSameLabel { get; }

		// Token: 0x06003803 RID: 14339
		public abstract void SelectNextBookmarkWithSameLabel();

		// Token: 0x17000F28 RID: 3880
		// (get) Token: 0x06003804 RID: 14340
		public abstract bool CanSelectPreviousBookmarkInDocument { get; }

		// Token: 0x06003805 RID: 14341
		public abstract void SelectPreviousBookmarkInDocument();

		// Token: 0x17000F29 RID: 3881
		// (get) Token: 0x06003806 RID: 14342
		public abstract bool CanSelectNextBookmarkInDocument { get; }

		// Token: 0x06003807 RID: 14343
		public abstract void SelectNextBookmarkInDocument();
	}
}
