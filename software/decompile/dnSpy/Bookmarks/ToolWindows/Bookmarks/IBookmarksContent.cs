using System;
using System.Windows.Controls;
using dnSpy.Contracts.Controls;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006E3 RID: 1763
	internal interface IBookmarksContent : IUIObjectProvider
	{
		// Token: 0x06003519 RID: 13593
		void OnShow();

		// Token: 0x0600351A RID: 13594
		void OnClose();

		// Token: 0x0600351B RID: 13595
		void OnVisible();

		// Token: 0x0600351C RID: 13596
		void OnHidden();

		// Token: 0x0600351D RID: 13597
		void Focus();

		// Token: 0x0600351E RID: 13598
		void FocusSearchTextBox();

		// Token: 0x17000E6B RID: 3691
		// (get) Token: 0x0600351F RID: 13599
		ListView ListView { get; }

		// Token: 0x17000E6C RID: 3692
		// (get) Token: 0x06003520 RID: 13600
		BookmarksOperations Operations { get; }
	}
}
