using System;
using MS.Internal.WindowsBase;

namespace MS.Utility
{
	// Token: 0x02000026 RID: 38
	[FriendAccessAllowed]
	internal struct ItemStructList<T>
	{
		// Token: 0x060002A5 RID: 677 RVA: 0x00029D6F File Offset: 0x0002836F
		public ItemStructList(int capacity)
		{
			this.List = new T[capacity];
			this.Count = 0;
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x00029D84 File Offset: 0x00028384
		public void EnsureIndex(int index)
		{
			int num = index + 1 - this.Count;
			if (num > 0)
			{
				this.Add(num);
			}
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x00029DA8 File Offset: 0x000283A8
		public bool IsValidIndex(int index)
		{
			return index >= 0 && index < this.Count;
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x00029DBC File Offset: 0x000283BC
		public int IndexOf(T value)
		{
			int result = -1;
			for (int i = 0; i < this.Count; i++)
			{
				if (this.List[i].Equals(value))
				{
					result = i;
					break;
				}
			}
			return result;
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x00029E02 File Offset: 0x00028402
		public bool Contains(T value)
		{
			return this.IndexOf(value) != -1;
		}

		// Token: 0x060002AA RID: 682 RVA: 0x00029E14 File Offset: 0x00028414
		public void Add(T item)
		{
			int num = this.Add(1, false);
			this.List[num] = item;
			this.Count++;
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00029E48 File Offset: 0x00028448
		public void Add(ref T item)
		{
			int num = this.Add(1, false);
			this.List[num] = item;
			this.Count++;
		}

		// Token: 0x060002AC RID: 684 RVA: 0x00029E7E File Offset: 0x0002847E
		public int Add()
		{
			return this.Add(1, true);
		}

		// Token: 0x060002AD RID: 685 RVA: 0x00029E88 File Offset: 0x00028488
		public int Add(int delta)
		{
			return this.Add(delta, true);
		}

		// Token: 0x060002AE RID: 686 RVA: 0x00029E94 File Offset: 0x00028494
		private int Add(int delta, bool incrCount)
		{
			if (this.List != null)
			{
				if (this.Count + delta > this.List.Length)
				{
					T[] array = new T[Math.Max(this.List.Length * 2, this.Count + delta)];
					this.List.CopyTo(array, 0);
					this.List = array;
				}
			}
			else
			{
				this.List = new T[Math.Max(delta, 2)];
			}
			int count = this.Count;
			if (incrCount)
			{
				this.Count += delta;
			}
			return count;
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00029F17 File Offset: 0x00028517
		public void Sort()
		{
			if (this.List != null)
			{
				Array.Sort<T>(this.List, 0, this.Count);
			}
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x00029F34 File Offset: 0x00028534
		public void AppendTo(ref ItemStructList<T> destinationList)
		{
			for (int i = 0; i < this.Count; i++)
			{
				destinationList.Add(ref this.List[i]);
			}
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x00029F64 File Offset: 0x00028564
		public T[] ToArray()
		{
			T[] array = new T[this.Count];
			Array.Copy(this.List, 0, array, 0, this.Count);
			return array;
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x00029F92 File Offset: 0x00028592
		public void Clear()
		{
			Array.Clear(this.List, 0, this.Count);
			this.Count = 0;
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x00029FB0 File Offset: 0x000285B0
		public void Remove(T value)
		{
			int num = this.IndexOf(value);
			if (num != -1)
			{
				Array.Copy(this.List, num + 1, this.List, num, this.Count - num - 1);
				Array.Clear(this.List, this.Count - 1, 1);
				this.Count--;
			}
		}

		// Token: 0x04000805 RID: 2053
		public T[] List;

		// Token: 0x04000806 RID: 2054
		public int Count;
	}
}
