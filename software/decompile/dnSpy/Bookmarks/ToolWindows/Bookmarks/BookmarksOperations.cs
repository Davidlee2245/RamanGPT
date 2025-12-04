using System;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006E6 RID: 1766
	internal abstract class BookmarksOperations
	{
		// Token: 0x17000E74 RID: 3700
		// (get) Token: 0x0600353A RID: 13626
		public abstract bool CanCopy { get; }

		// Token: 0x0600353B RID: 13627
		public abstract void Copy();

		// Token: 0x17000E75 RID: 3701
		// (get) Token: 0x0600353C RID: 13628
		public abstract bool CanSelectAll { get; }

		// Token: 0x0600353D RID: 13629
		public abstract void SelectAll();

		// Token: 0x17000E76 RID: 3702
		// (get) Token: 0x0600353E RID: 13630
		public abstract bool CanRemoveBookmarks { get; }

		// Token: 0x0600353F RID: 13631
		public abstract void RemoveBookmarks();

		// Token: 0x17000E77 RID: 3703
		// (get) Token: 0x06003540 RID: 13632
		public abstract bool CanRemoveMatchingBookmarks { get; }

		// Token: 0x06003541 RID: 13633
		public abstract void RemoveMatchingBookmarks();

		// Token: 0x17000E78 RID: 3704
		// (get) Token: 0x06003542 RID: 13634
		public abstract bool IsEditingValues { get; }

		// Token: 0x17000E79 RID: 3705
		// (get) Token: 0x06003543 RID: 13635
		public abstract bool CanToggleCreateBookmark { get; }

		// Token: 0x06003544 RID: 13636
		public abstract void ToggleCreateBookmark();

		// Token: 0x17000E7A RID: 3706
		// (get) Token: 0x06003545 RID: 13637
		public abstract bool CanSelectPreviousBookmark { get; }

		// Token: 0x06003546 RID: 13638
		public abstract void SelectPreviousBookmark();

		// Token: 0x17000E7B RID: 3707
		// (get) Token: 0x06003547 RID: 13639
		public abstract bool CanSelectNextBookmark { get; }

		// Token: 0x06003548 RID: 13640
		public abstract void SelectNextBookmark();

		// Token: 0x17000E7C RID: 3708
		// (get) Token: 0x06003549 RID: 13641
		public abstract bool CanSelectPreviousBookmarkWithSameLabel { get; }

		// Token: 0x0600354A RID: 13642
		public abstract void SelectPreviousBookmarkWithSameLabel();

		// Token: 0x17000E7D RID: 3709
		// (get) Token: 0x0600354B RID: 13643
		public abstract bool CanSelectNextBookmarkWithSameLabel { get; }

		// Token: 0x0600354C RID: 13644
		public abstract void SelectNextBookmarkWithSameLabel();

		// Token: 0x17000E7E RID: 3710
		// (get) Token: 0x0600354D RID: 13645
		public abstract bool CanSelectPreviousBookmarkInDocument { get; }

		// Token: 0x0600354E RID: 13646
		public abstract void SelectPreviousBookmarkInDocument();

		// Token: 0x17000E7F RID: 3711
		// (get) Token: 0x0600354F RID: 13647
		public abstract bool CanSelectNextBookmarkInDocument { get; }

		// Token: 0x06003550 RID: 13648
		public abstract void SelectNextBookmarkInDocument();

		// Token: 0x17000E80 RID: 3712
		// (get) Token: 0x06003551 RID: 13649
		public abstract bool CanToggleEnabled { get; }

		// Token: 0x06003552 RID: 13650
		public abstract void ToggleEnabled();

		// Token: 0x17000E81 RID: 3713
		// (get) Token: 0x06003553 RID: 13651
		public abstract bool CanToggleMatchingBookmarks { get; }

		// Token: 0x06003554 RID: 13652
		public abstract void ToggleMatchingBookmarks();

		// Token: 0x17000E82 RID: 3714
		// (get) Token: 0x06003555 RID: 13653
		public abstract bool CanEnableBookmarks { get; }

		// Token: 0x06003556 RID: 13654
		public abstract void EnableBookmarks();

		// Token: 0x17000E83 RID: 3715
		// (get) Token: 0x06003557 RID: 13655
		public abstract bool CanDisableBookmarks { get; }

		// Token: 0x06003558 RID: 13656
		public abstract void DisableBookmarks();

		// Token: 0x17000E84 RID: 3716
		// (get) Token: 0x06003559 RID: 13657
		public abstract bool CanExportSelectedBookmarks { get; }

		// Token: 0x0600355A RID: 13658
		public abstract void ExportSelectedBookmarks();

		// Token: 0x17000E85 RID: 3717
		// (get) Token: 0x0600355B RID: 13659
		public abstract bool CanExportMatchingBookmarks { get; }

		// Token: 0x0600355C RID: 13660
		public abstract void ExportMatchingBookmarks();

		// Token: 0x17000E86 RID: 3718
		// (get) Token: 0x0600355D RID: 13661
		public abstract bool CanImportBookmarks { get; }

		// Token: 0x0600355E RID: 13662
		public abstract void ImportBookmarks();

		// Token: 0x17000E87 RID: 3719
		// (get) Token: 0x0600355F RID: 13663
		public abstract bool CanResetSearchSettings { get; }

		// Token: 0x06003560 RID: 13664
		public abstract void ResetSearchSettings();

		// Token: 0x17000E88 RID: 3720
		// (get) Token: 0x06003561 RID: 13665
		public abstract bool CanGoToLocation { get; }

		// Token: 0x06003562 RID: 13666
		public abstract void GoToLocation(bool newTab);

		// Token: 0x17000E89 RID: 3721
		// (get) Token: 0x06003563 RID: 13667
		public abstract bool CanEditName { get; }

		// Token: 0x06003564 RID: 13668
		public abstract void EditName();

		// Token: 0x17000E8A RID: 3722
		// (get) Token: 0x06003565 RID: 13669
		public abstract bool CanEditLabels { get; }

		// Token: 0x06003566 RID: 13670
		public abstract void EditLabels();

		// Token: 0x17000E8B RID: 3723
		// (get) Token: 0x06003567 RID: 13671
		// (set) Token: 0x06003568 RID: 13672
		public abstract bool ShowTokens { get; set; }

		// Token: 0x17000E8C RID: 3724
		// (get) Token: 0x06003569 RID: 13673
		// (set) Token: 0x0600356A RID: 13674
		public abstract bool ShowModuleNames { get; set; }

		// Token: 0x17000E8D RID: 3725
		// (get) Token: 0x0600356B RID: 13675
		// (set) Token: 0x0600356C RID: 13676
		public abstract bool ShowParameterTypes { get; set; }

		// Token: 0x17000E8E RID: 3726
		// (get) Token: 0x0600356D RID: 13677
		// (set) Token: 0x0600356E RID: 13678
		public abstract bool ShowParameterNames { get; set; }

		// Token: 0x17000E8F RID: 3727
		// (get) Token: 0x0600356F RID: 13679
		// (set) Token: 0x06003570 RID: 13680
		public abstract bool ShowDeclaringTypes { get; set; }

		// Token: 0x17000E90 RID: 3728
		// (get) Token: 0x06003571 RID: 13681
		// (set) Token: 0x06003572 RID: 13682
		public abstract bool ShowReturnTypes { get; set; }

		// Token: 0x17000E91 RID: 3729
		// (get) Token: 0x06003573 RID: 13683
		// (set) Token: 0x06003574 RID: 13684
		public abstract bool ShowNamespaces { get; set; }

		// Token: 0x17000E92 RID: 3730
		// (get) Token: 0x06003575 RID: 13685
		// (set) Token: 0x06003576 RID: 13686
		public abstract bool ShowIntrinsicTypeKeywords { get; set; }
	}
}
