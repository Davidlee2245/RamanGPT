using System;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Bookmarks.TextEditor
{
	// Token: 0x0200070E RID: 1806
	internal abstract class TextViewBookmarkService
	{
		// Token: 0x060036B0 RID: 14000
		public abstract void ToggleCreateBookmark(ITextView textView);

		// Token: 0x17000EE8 RID: 3816
		// (get) Token: 0x060036B1 RID: 14001
		public abstract bool CanToggleCreateBookmark { get; }

		// Token: 0x060036B2 RID: 14002
		public abstract void ToggleCreateBookmark();

		// Token: 0x060036B3 RID: 14003
		public abstract ToggleCreateBookmarkKind GetToggleCreateBookmarkKind();

		// Token: 0x17000EE9 RID: 3817
		// (get) Token: 0x060036B4 RID: 14004
		public abstract bool CanToggleEnableBookmark { get; }

		// Token: 0x060036B5 RID: 14005
		public abstract void ToggleEnableBookmark(ITextView textView);

		// Token: 0x060036B6 RID: 14006
		public abstract void ToggleEnableBookmark();

		// Token: 0x060036B7 RID: 14007
		public abstract ToggleEnableBookmarkKind GetToggleEnableBookmarkKind();

		// Token: 0x17000EEA RID: 3818
		// (get) Token: 0x060036B8 RID: 14008
		public abstract bool CanClearBookmarks { get; }

		// Token: 0x060036B9 RID: 14009
		public abstract void ClearBookmarks();

		// Token: 0x060036BA RID: 14010
		public abstract EnableAllBookmarksKind GetEnableAllBookmarksKind();

		// Token: 0x17000EEB RID: 3819
		// (get) Token: 0x060036BB RID: 14011
		public abstract bool CanEnableAllBookmarks { get; }

		// Token: 0x060036BC RID: 14012
		public abstract void EnableAllBookmarks();

		// Token: 0x17000EEC RID: 3820
		// (get) Token: 0x060036BD RID: 14013
		public abstract bool CanClearAllBookmarksInDocument { get; }

		// Token: 0x060036BE RID: 14014
		public abstract void ClearAllBookmarksInDocument();
	}
}
