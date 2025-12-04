using System;
using System.Collections.ObjectModel;

namespace System.ComponentModel
{
	// Token: 0x0200012C RID: 300
	public interface ICollectionViewLiveShaping
	{
		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000A70 RID: 2672
		bool CanChangeLiveSorting { get; }

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000A71 RID: 2673
		bool CanChangeLiveFiltering { get; }

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000A72 RID: 2674
		bool CanChangeLiveGrouping { get; }

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000A73 RID: 2675
		// (set) Token: 0x06000A74 RID: 2676
		bool? IsLiveSorting { get; set; }

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000A75 RID: 2677
		// (set) Token: 0x06000A76 RID: 2678
		bool? IsLiveFiltering { get; set; }

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000A77 RID: 2679
		// (set) Token: 0x06000A78 RID: 2680
		bool? IsLiveGrouping { get; set; }

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000A79 RID: 2681
		ObservableCollection<string> LiveSortingProperties { get; }

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000A7A RID: 2682
		ObservableCollection<string> LiveFilteringProperties { get; }

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000A7B RID: 2683
		ObservableCollection<string> LiveGroupingProperties { get; }
	}
}
