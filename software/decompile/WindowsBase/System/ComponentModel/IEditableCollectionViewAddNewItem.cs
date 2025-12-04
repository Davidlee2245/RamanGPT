using System;

namespace System.ComponentModel
{
	// Token: 0x0200012F RID: 303
	public interface IEditableCollectionViewAddNewItem : IEditableCollectionView
	{
		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000A8D RID: 2701
		bool CanAddNewItem { get; }

		// Token: 0x06000A8E RID: 2702
		object AddNewItem(object newItem);
	}
}
