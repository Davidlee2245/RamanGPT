using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;

namespace System.ComponentModel
{
	// Token: 0x0200012A RID: 298
	public interface ICollectionView : IEnumerable, INotifyCollectionChanged
	{
		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000A52 RID: 2642
		// (set) Token: 0x06000A53 RID: 2643
		CultureInfo Culture { get; set; }

		// Token: 0x06000A54 RID: 2644
		bool Contains(object item);

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000A55 RID: 2645
		IEnumerable SourceCollection { get; }

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000A56 RID: 2646
		// (set) Token: 0x06000A57 RID: 2647
		Predicate<object> Filter { get; set; }

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000A58 RID: 2648
		bool CanFilter { get; }

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000A59 RID: 2649
		SortDescriptionCollection SortDescriptions { get; }

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000A5A RID: 2650
		bool CanSort { get; }

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000A5B RID: 2651
		bool CanGroup { get; }

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000A5C RID: 2652
		ObservableCollection<GroupDescription> GroupDescriptions { get; }

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000A5D RID: 2653
		ReadOnlyObservableCollection<object> Groups { get; }

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000A5E RID: 2654
		bool IsEmpty { get; }

		// Token: 0x06000A5F RID: 2655
		void Refresh();

		// Token: 0x06000A60 RID: 2656
		IDisposable DeferRefresh();

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000A61 RID: 2657
		object CurrentItem { get; }

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000A62 RID: 2658
		int CurrentPosition { get; }

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000A63 RID: 2659
		bool IsCurrentAfterLast { get; }

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000A64 RID: 2660
		bool IsCurrentBeforeFirst { get; }

		// Token: 0x06000A65 RID: 2661
		bool MoveCurrentToFirst();

		// Token: 0x06000A66 RID: 2662
		bool MoveCurrentToLast();

		// Token: 0x06000A67 RID: 2663
		bool MoveCurrentToNext();

		// Token: 0x06000A68 RID: 2664
		bool MoveCurrentToPrevious();

		// Token: 0x06000A69 RID: 2665
		bool MoveCurrentTo(object item);

		// Token: 0x06000A6A RID: 2666
		bool MoveCurrentToPosition(int position);

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000A6B RID: 2667
		// (remove) Token: 0x06000A6C RID: 2668
		event CurrentChangingEventHandler CurrentChanging;

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000A6D RID: 2669
		// (remove) Token: 0x06000A6E RID: 2670
		event EventHandler CurrentChanged;
	}
}
