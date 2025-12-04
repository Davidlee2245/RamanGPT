using System;
using System.Collections.Generic;

namespace System.Windows.Threading
{
	// Token: 0x02000179 RID: 377
	internal class PriorityQueue<T>
	{
		// Token: 0x06000EA0 RID: 3744 RVA: 0x00054380 File Offset: 0x00052980
		public PriorityQueue()
		{
			this._priorityChains = new SortedList<int, PriorityChain<T>>();
			this._cacheReusableChains = new Stack<PriorityChain<T>>(10);
			this._head = (this._tail = null);
			this._count = 0;
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000EA1 RID: 3745 RVA: 0x000543C4 File Offset: 0x000529C4
		public DispatcherPriority MaxPriority
		{
			get
			{
				int count = this._priorityChains.Count;
				if (count > 0)
				{
					return (DispatcherPriority)this._priorityChains.Keys[count - 1];
				}
				return DispatcherPriority.Invalid;
			}
		}

		// Token: 0x06000EA2 RID: 3746 RVA: 0x000543F8 File Offset: 0x000529F8
		public PriorityItem<T> Enqueue(DispatcherPriority priority, T data)
		{
			PriorityChain<T> chain = this.GetChain(priority);
			PriorityItem<T> priorityItem = new PriorityItem<T>(data);
			this.InsertItemInSequentialChain(priorityItem, this._tail);
			this.InsertItemInPriorityChain(priorityItem, chain, chain.Tail);
			return priorityItem;
		}

		// Token: 0x06000EA3 RID: 3747 RVA: 0x00054430 File Offset: 0x00052A30
		public T Dequeue()
		{
			int count = this._priorityChains.Count;
			if (count > 0)
			{
				PriorityItem<T> head = this._priorityChains.Values[count - 1].Head;
				this.RemoveItem(head);
				return head.Data;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06000EA4 RID: 3748 RVA: 0x0005447C File Offset: 0x00052A7C
		public T Peek()
		{
			T result = default(T);
			int count = this._priorityChains.Count;
			if (count > 0)
			{
				result = this._priorityChains.Values[count - 1].Head.Data;
			}
			return result;
		}

		// Token: 0x06000EA5 RID: 3749 RVA: 0x000544C0 File Offset: 0x00052AC0
		public void RemoveItem(PriorityItem<T> item)
		{
			PriorityChain<T> chain = item.Chain;
			this.RemoveItemFromPriorityChain(item);
			this.RemoveItemFromSequentialChain(item);
		}

		// Token: 0x06000EA6 RID: 3750 RVA: 0x000544D8 File Offset: 0x00052AD8
		public void ChangeItemPriority(PriorityItem<T> item, DispatcherPriority priority)
		{
			this.RemoveItemFromPriorityChain(item);
			PriorityChain<T> chain = this.GetChain(priority);
			this.InsertItemInPriorityChain(item, chain);
		}

		// Token: 0x06000EA7 RID: 3751 RVA: 0x000544FC File Offset: 0x00052AFC
		private PriorityChain<T> GetChain(DispatcherPriority priority)
		{
			PriorityChain<T> priorityChain = null;
			int count = this._priorityChains.Count;
			if (count > 0)
			{
				if (priority == (DispatcherPriority)this._priorityChains.Keys[0])
				{
					priorityChain = this._priorityChains.Values[0];
				}
				else if (priority == (DispatcherPriority)this._priorityChains.Keys[count - 1])
				{
					priorityChain = this._priorityChains.Values[count - 1];
				}
				else if (priority > (DispatcherPriority)this._priorityChains.Keys[0] && priority < (DispatcherPriority)this._priorityChains.Keys[count - 1])
				{
					this._priorityChains.TryGetValue((int)priority, out priorityChain);
				}
			}
			if (priorityChain == null)
			{
				if (this._cacheReusableChains.Count > 0)
				{
					priorityChain = this._cacheReusableChains.Pop();
					priorityChain.Priority = priority;
				}
				else
				{
					priorityChain = new PriorityChain<T>(priority);
				}
				this._priorityChains.Add((int)priority, priorityChain);
			}
			return priorityChain;
		}

		// Token: 0x06000EA8 RID: 3752 RVA: 0x000545E8 File Offset: 0x00052BE8
		private void InsertItemInPriorityChain(PriorityItem<T> item, PriorityChain<T> chain)
		{
			if (chain.Head == null)
			{
				this.InsertItemInPriorityChain(item, chain, null);
				return;
			}
			PriorityItem<T> sequentialPrev = item.SequentialPrev;
			while (sequentialPrev != null && sequentialPrev.Chain != chain)
			{
				sequentialPrev = sequentialPrev.SequentialPrev;
			}
			this.InsertItemInPriorityChain(item, chain, sequentialPrev);
		}

		// Token: 0x06000EA9 RID: 3753 RVA: 0x00054630 File Offset: 0x00052C30
		internal void InsertItemInPriorityChain(PriorityItem<T> item, PriorityChain<T> chain, PriorityItem<T> after)
		{
			item.Chain = chain;
			if (after == null)
			{
				if (chain.Head != null)
				{
					chain.Head.PriorityPrev = item;
					item.PriorityNext = chain.Head;
					chain.Head = item;
				}
				else
				{
					chain.Tail = item;
					chain.Head = item;
				}
			}
			else
			{
				item.PriorityPrev = after;
				if (after.PriorityNext != null)
				{
					item.PriorityNext = after.PriorityNext;
					after.PriorityNext.PriorityPrev = item;
					after.PriorityNext = item;
				}
				else
				{
					after.PriorityNext = item;
					chain.Tail = item;
				}
			}
			int count = chain.Count;
			chain.Count = count + 1;
		}

		// Token: 0x06000EAA RID: 3754 RVA: 0x000546D0 File Offset: 0x00052CD0
		private void RemoveItemFromPriorityChain(PriorityItem<T> item)
		{
			if (item.PriorityPrev != null)
			{
				item.PriorityPrev.PriorityNext = item.PriorityNext;
			}
			else
			{
				item.Chain.Head = item.PriorityNext;
			}
			if (item.PriorityNext != null)
			{
				item.PriorityNext.PriorityPrev = item.PriorityPrev;
			}
			else
			{
				item.Chain.Tail = item.PriorityPrev;
			}
			item.PriorityPrev = (item.PriorityNext = null);
			PriorityChain<T> chain = item.Chain;
			int count = chain.Count;
			chain.Count = count - 1;
			if (item.Chain.Count == 0)
			{
				if (item.Chain.Priority == (DispatcherPriority)this._priorityChains.Keys[this._priorityChains.Count - 1])
				{
					this._priorityChains.RemoveAt(this._priorityChains.Count - 1);
				}
				else
				{
					this._priorityChains.Remove((int)item.Chain.Priority);
				}
				if (this._cacheReusableChains.Count < 10)
				{
					item.Chain.Priority = DispatcherPriority.Invalid;
					this._cacheReusableChains.Push(item.Chain);
				}
			}
			item.Chain = null;
		}

		// Token: 0x06000EAB RID: 3755 RVA: 0x000547F8 File Offset: 0x00052DF8
		internal void InsertItemInSequentialChain(PriorityItem<T> item, PriorityItem<T> after)
		{
			if (after == null)
			{
				if (this._head != null)
				{
					this._head.SequentialPrev = item;
					item.SequentialNext = this._head;
					this._head = item;
				}
				else
				{
					this._tail = item;
					this._head = item;
				}
			}
			else
			{
				item.SequentialPrev = after;
				if (after.SequentialNext != null)
				{
					item.SequentialNext = after.SequentialNext;
					after.SequentialNext.SequentialPrev = item;
					after.SequentialNext = item;
				}
				else
				{
					after.SequentialNext = item;
					this._tail = item;
				}
			}
			this._count++;
		}

		// Token: 0x06000EAC RID: 3756 RVA: 0x00054890 File Offset: 0x00052E90
		private void RemoveItemFromSequentialChain(PriorityItem<T> item)
		{
			if (item.SequentialPrev != null)
			{
				item.SequentialPrev.SequentialNext = item.SequentialNext;
			}
			else
			{
				this._head = item.SequentialNext;
			}
			if (item.SequentialNext != null)
			{
				item.SequentialNext.SequentialPrev = item.SequentialPrev;
			}
			else
			{
				this._tail = item.SequentialPrev;
			}
			item.SequentialPrev = (item.SequentialNext = null);
			this._count--;
		}

		// Token: 0x04001233 RID: 4659
		private SortedList<int, PriorityChain<T>> _priorityChains;

		// Token: 0x04001234 RID: 4660
		private Stack<PriorityChain<T>> _cacheReusableChains;

		// Token: 0x04001235 RID: 4661
		private PriorityItem<T> _head;

		// Token: 0x04001236 RID: 4662
		private PriorityItem<T> _tail;

		// Token: 0x04001237 RID: 4663
		private int _count;
	}
}
