using System;
using System.Collections.Generic;
using System.Collections.Specialized;

namespace dnSpy.Bookmarks.UI
{
	// Token: 0x020006D9 RID: 1753
	internal sealed class BulkObservableCollection<T> : List<T>, INotifyCollectionChanged
	{
		// Token: 0x140000E2 RID: 226
		// (add) Token: 0x060034DB RID: 13531 RVA: 0x000D3948 File Offset: 0x000D1B48
		// (remove) Token: 0x060034DC RID: 13532 RVA: 0x000D3980 File Offset: 0x000D1B80
		public event NotifyCollectionChangedEventHandler CollectionChanged;

		// Token: 0x060034DD RID: 13533 RVA: 0x000D39B5 File Offset: 0x000D1BB5
		public new void Insert(int index, T item)
		{
			base.Insert(index, item);
			NotifyCollectionChangedEventHandler collectionChanged = this.CollectionChanged;
			if (collectionChanged == null)
			{
				return;
			}
			collectionChanged(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, item, index));
		}

		// Token: 0x060034DE RID: 13534 RVA: 0x000D39E0 File Offset: 0x000D1BE0
		public new bool Remove(T item)
		{
			int index = base.IndexOf(item);
			if (index < 0)
			{
				return false;
			}
			base.RemoveAt(index);
			NotifyCollectionChangedEventHandler collectionChanged = this.CollectionChanged;
			if (collectionChanged != null)
			{
				collectionChanged(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, item, index));
			}
			return true;
		}

		// Token: 0x060034DF RID: 13535 RVA: 0x000D3A22 File Offset: 0x000D1C22
		public void Reset(IEnumerable<T> newItems)
		{
			base.Clear();
			base.AddRange(newItems);
			NotifyCollectionChangedEventHandler collectionChanged = this.CollectionChanged;
			if (collectionChanged == null)
			{
				return;
			}
			collectionChanged(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
		}
	}
}
