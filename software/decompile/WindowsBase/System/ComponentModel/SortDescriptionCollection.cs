using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace System.ComponentModel
{
	// Token: 0x02000137 RID: 311
	public class SortDescriptionCollection : Collection<SortDescription>, INotifyCollectionChanged
	{
		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000AC9 RID: 2761 RVA: 0x00049E62 File Offset: 0x00048462
		// (remove) Token: 0x06000ACA RID: 2762 RVA: 0x00049E6B File Offset: 0x0004846B
		event NotifyCollectionChangedEventHandler INotifyCollectionChanged.CollectionChanged
		{
			add
			{
				this.CollectionChanged += value;
			}
			remove
			{
				this.CollectionChanged -= value;
			}
		}

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06000ACB RID: 2763 RVA: 0x00049E74 File Offset: 0x00048474
		// (remove) Token: 0x06000ACC RID: 2764 RVA: 0x00049EAC File Offset: 0x000484AC
		protected event NotifyCollectionChangedEventHandler CollectionChanged;

		// Token: 0x06000ACD RID: 2765 RVA: 0x00049EE1 File Offset: 0x000484E1
		protected override void ClearItems()
		{
			base.ClearItems();
			this.OnCollectionChanged(NotifyCollectionChangedAction.Reset);
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x00049EF0 File Offset: 0x000484F0
		protected override void RemoveItem(int index)
		{
			SortDescription sortDescription = base[index];
			base.RemoveItem(index);
			this.OnCollectionChanged(NotifyCollectionChangedAction.Remove, sortDescription, index);
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x00049F1A File Offset: 0x0004851A
		protected override void InsertItem(int index, SortDescription item)
		{
			item.Seal();
			base.InsertItem(index, item);
			this.OnCollectionChanged(NotifyCollectionChangedAction.Add, item, index);
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x00049F3C File Offset: 0x0004853C
		protected override void SetItem(int index, SortDescription item)
		{
			item.Seal();
			SortDescription sortDescription = base[index];
			base.SetItem(index, item);
			this.OnCollectionChanged(NotifyCollectionChangedAction.Remove, sortDescription, index);
			this.OnCollectionChanged(NotifyCollectionChangedAction.Add, item, index);
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x00049F7C File Offset: 0x0004857C
		private void OnCollectionChanged(NotifyCollectionChangedAction action, object item, int index)
		{
			if (this.CollectionChanged != null)
			{
				this.CollectionChanged(this, new NotifyCollectionChangedEventArgs(action, item, index));
			}
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x00049F9A File Offset: 0x0004859A
		private void OnCollectionChanged(NotifyCollectionChangedAction action)
		{
			if (this.CollectionChanged != null)
			{
				this.CollectionChanged(this, new NotifyCollectionChangedEventArgs(action));
			}
		}

		// Token: 0x0400115C RID: 4444
		public static readonly SortDescriptionCollection Empty = new SortDescriptionCollection.EmptySortDescriptionCollection();

		// Token: 0x0200030D RID: 781
		private class EmptySortDescriptionCollection : SortDescriptionCollection, IList, ICollection, IEnumerable
		{
			// Token: 0x06001698 RID: 5784 RVA: 0x00061197 File Offset: 0x0005F797
			protected override void ClearItems()
			{
				throw new NotSupportedException();
			}

			// Token: 0x06001699 RID: 5785 RVA: 0x00061197 File Offset: 0x0005F797
			protected override void RemoveItem(int index)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600169A RID: 5786 RVA: 0x00061197 File Offset: 0x0005F797
			protected override void InsertItem(int index, SortDescription item)
			{
				throw new NotSupportedException();
			}

			// Token: 0x0600169B RID: 5787 RVA: 0x00061197 File Offset: 0x0005F797
			protected override void SetItem(int index, SortDescription item)
			{
				throw new NotSupportedException();
			}

			// Token: 0x17000398 RID: 920
			// (get) Token: 0x0600169C RID: 5788 RVA: 0x0002537C File Offset: 0x0002397C
			bool IList.IsFixedSize
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17000399 RID: 921
			// (get) Token: 0x0600169D RID: 5789 RVA: 0x0002537C File Offset: 0x0002397C
			bool IList.IsReadOnly
			{
				get
				{
					return true;
				}
			}
		}
	}
}
