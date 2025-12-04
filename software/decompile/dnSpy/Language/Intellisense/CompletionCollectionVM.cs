using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using Microsoft.VisualStudio.Language.Intellisense;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002D0 RID: 720
	internal sealed class CompletionCollectionVM : INotifyCollectionChanged, IList, ICollection, IEnumerable
	{
		// Token: 0x14000064 RID: 100
		// (add) Token: 0x06001895 RID: 6293 RVA: 0x000617C8 File Offset: 0x0005F9C8
		// (remove) Token: 0x06001896 RID: 6294 RVA: 0x00061800 File Offset: 0x0005FA00
		public event NotifyCollectionChangedEventHandler CollectionChanged;

		// Token: 0x170007CC RID: 1996
		public object this[int index]
		{
			get
			{
				return this.list[index];
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x06001899 RID: 6297 RVA: 0x0006184A File Offset: 0x0005FA4A
		public int Count
		{
			get
			{
				return this.list.Count;
			}
		}

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x0600189A RID: 6298 RVA: 0x00061857 File Offset: 0x0005FA57
		public bool IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x0600189B RID: 6299 RVA: 0x0006185A File Offset: 0x0005FA5A
		public bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x0600189C RID: 6300 RVA: 0x0006185D File Offset: 0x0005FA5D
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x0600189D RID: 6301 RVA: 0x00061860 File Offset: 0x0005FA60
		public object SyncRoot
		{
			get
			{
				return this.list;
			}
		}

		// Token: 0x0600189E RID: 6302 RVA: 0x00061868 File Offset: 0x0005FA68
		public CompletionCollectionVM(IList<Completion> completionList)
		{
			if (completionList == null)
			{
				throw new ArgumentNullException("completionList");
			}
			this.completionList = completionList;
			this.completionListNotifyCollectionChanged = (completionList as INotifyCollectionChanged);
			if (this.completionListNotifyCollectionChanged != null)
			{
				this.completionListNotifyCollectionChanged.CollectionChanged += this.CompletionList_CollectionChanged;
			}
			this.list = new List<CompletionVM>(completionList.Count);
			this.ReinitializeList();
		}

		// Token: 0x0600189F RID: 6303 RVA: 0x000618D4 File Offset: 0x0005FAD4
		private void CompletionList_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			switch (e.Action)
			{
			case NotifyCollectionChangedAction.Add:
			{
				int i = e.NewStartingIndex;
				List<CompletionVM> newList = new List<CompletionVM>();
				foreach (object obj in e.NewItems)
				{
					Completion c = (Completion)obj;
					CompletionVM vm = this.GetOrCreateVM(c);
					newList.Add(vm);
					this.list.Insert(i++, vm);
				}
				NotifyCollectionChangedEventHandler collectionChanged = this.CollectionChanged;
				if (collectionChanged == null)
				{
					return;
				}
				collectionChanged(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, newList, e.NewStartingIndex));
				return;
			}
			case NotifyCollectionChangedAction.Remove:
			{
				List<CompletionVM> oldList = new List<CompletionVM>();
				foreach (object obj2 in e.OldItems)
				{
					CompletionVM vm2 = CompletionVM.TryGet((Completion)obj2);
					if (vm2 != null)
					{
						oldList.Add(vm2);
					}
					this.list.RemoveAt(e.OldStartingIndex);
				}
				NotifyCollectionChangedEventHandler collectionChanged2 = this.CollectionChanged;
				if (collectionChanged2 == null)
				{
					return;
				}
				collectionChanged2(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, oldList, e.NewStartingIndex));
				return;
			}
			case NotifyCollectionChangedAction.Replace:
				throw new NotSupportedException();
			case NotifyCollectionChangedAction.Move:
				throw new NotSupportedException();
			case NotifyCollectionChangedAction.Reset:
			{
				this.ReinitializeList();
				NotifyCollectionChangedEventHandler collectionChanged3 = this.CollectionChanged;
				if (collectionChanged3 == null)
				{
					return;
				}
				collectionChanged3(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x060018A0 RID: 6304 RVA: 0x00061A5C File Offset: 0x0005FC5C
		private CompletionVM GetOrCreateVM(Completion completion)
		{
			return CompletionVM.TryGet(completion) ?? new CompletionVM(completion);
		}

		// Token: 0x060018A1 RID: 6305 RVA: 0x00061A70 File Offset: 0x0005FC70
		private void ReinitializeList()
		{
			this.list.Clear();
			foreach (Completion c in this.completionList)
			{
				this.list.Add(this.GetOrCreateVM(c));
			}
		}

		// Token: 0x060018A2 RID: 6306 RVA: 0x00061AD4 File Offset: 0x0005FCD4
		public bool Contains(object value)
		{
			return this.list.Contains(value as CompletionVM);
		}

		// Token: 0x060018A3 RID: 6307 RVA: 0x00061AE7 File Offset: 0x0005FCE7
		public int IndexOf(object value)
		{
			return this.list.IndexOf(value as CompletionVM);
		}

		// Token: 0x060018A4 RID: 6308 RVA: 0x00061AFA File Offset: 0x0005FCFA
		public void CopyTo(Array array, int index)
		{
			Array.Copy(this.list.ToArray(), 0, array, index, this.list.Count);
		}

		// Token: 0x060018A5 RID: 6309 RVA: 0x00061B1A File Offset: 0x0005FD1A
		public IEnumerator GetEnumerator()
		{
			return this.list.GetEnumerator();
		}

		// Token: 0x060018A6 RID: 6310 RVA: 0x00061B2C File Offset: 0x0005FD2C
		public int Add(object value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060018A7 RID: 6311 RVA: 0x00061B33 File Offset: 0x0005FD33
		public void Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060018A8 RID: 6312 RVA: 0x00061B3A File Offset: 0x0005FD3A
		public void Insert(int index, object value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060018A9 RID: 6313 RVA: 0x00061B41 File Offset: 0x0005FD41
		public void Remove(object value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060018AA RID: 6314 RVA: 0x00061B48 File Offset: 0x0005FD48
		public void RemoveAt(int index)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060018AB RID: 6315 RVA: 0x00061B4F File Offset: 0x0005FD4F
		public void Dispose()
		{
			if (this.completionListNotifyCollectionChanged != null)
			{
				this.completionListNotifyCollectionChanged.CollectionChanged -= this.CompletionList_CollectionChanged;
			}
			this.list.Clear();
		}

		// Token: 0x04000953 RID: 2387
		private readonly List<CompletionVM> list;

		// Token: 0x04000954 RID: 2388
		private readonly IList<Completion> completionList;

		// Token: 0x04000955 RID: 2389
		private readonly INotifyCollectionChanged completionListNotifyCollectionChanged;
	}
}
