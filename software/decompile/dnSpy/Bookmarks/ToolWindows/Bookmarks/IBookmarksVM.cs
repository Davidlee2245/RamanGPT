using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using dnSpy.Bookmarks.UI;
using dnSpy.Contracts.MVVM;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006EA RID: 1770
	internal interface IBookmarksVM : IGridViewColumnDescsProvider
	{
		// Token: 0x17000EBE RID: 3774
		// (get) Token: 0x060035CB RID: 13771
		// (set) Token: 0x060035CC RID: 13772
		bool IsOpen { get; set; }

		// Token: 0x17000EBF RID: 3775
		// (get) Token: 0x060035CD RID: 13773
		// (set) Token: 0x060035CE RID: 13774
		bool IsVisible { get; set; }

		// Token: 0x17000EC0 RID: 3776
		// (get) Token: 0x060035CF RID: 13775
		BulkObservableCollection<BookmarkVM> AllItems { get; }

		// Token: 0x17000EC1 RID: 3777
		// (get) Token: 0x060035D0 RID: 13776
		ObservableCollection<BookmarkVM> SelectedItems { get; }

		// Token: 0x060035D1 RID: 13777
		void ResetSearchSettings();

		// Token: 0x060035D2 RID: 13778
		string GetSearchHelpText();

		// Token: 0x140000E4 RID: 228
		// (add) Token: 0x060035D3 RID: 13779
		// (remove) Token: 0x060035D4 RID: 13780
		event EventHandler OnShowChanged;

		// Token: 0x140000E5 RID: 229
		// (add) Token: 0x060035D5 RID: 13781
		// (remove) Token: 0x060035D6 RID: 13782
		event EventHandler AllItemsFiltered;

		// Token: 0x060035D7 RID: 13783
		IEnumerable<BookmarkVM> Sort(IEnumerable<BookmarkVM> bookmarks);
	}
}
