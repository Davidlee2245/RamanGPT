using System;

namespace System.ComponentModel
{
	// Token: 0x0200012E RID: 302
	public interface IEditableCollectionView
	{
		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000A7C RID: 2684
		// (set) Token: 0x06000A7D RID: 2685
		NewItemPlaceholderPosition NewItemPlaceholderPosition { get; set; }

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000A7E RID: 2686
		bool CanAddNew { get; }

		// Token: 0x06000A7F RID: 2687
		object AddNew();

		// Token: 0x06000A80 RID: 2688
		void CommitNew();

		// Token: 0x06000A81 RID: 2689
		void CancelNew();

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000A82 RID: 2690
		bool IsAddingNew { get; }

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000A83 RID: 2691
		object CurrentAddItem { get; }

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000A84 RID: 2692
		bool CanRemove { get; }

		// Token: 0x06000A85 RID: 2693
		void RemoveAt(int index);

		// Token: 0x06000A86 RID: 2694
		void Remove(object item);

		// Token: 0x06000A87 RID: 2695
		void EditItem(object item);

		// Token: 0x06000A88 RID: 2696
		void CommitEdit();

		// Token: 0x06000A89 RID: 2697
		void CancelEdit();

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000A8A RID: 2698
		bool CanCancelEdit { get; }

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000A8B RID: 2699
		bool IsEditingItem { get; }

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000A8C RID: 2700
		object CurrentEditItem { get; }
	}
}
