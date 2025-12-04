using System;

namespace System.Windows
{
	// Token: 0x020003F6 RID: 1014
	internal class LayoutEventList
	{
		// Token: 0x06002A74 RID: 10868 RVA: 0x001181B4 File Offset: 0x001167B4
		internal LayoutEventList()
		{
			for (int i = 0; i < 153; i++)
			{
				this._pocket = new LayoutEventList.ListItem
				{
					Next = this._pocket
				};
			}
			this._pocketSize = 153;
		}

		// Token: 0x06002A75 RID: 10869 RVA: 0x001181FC File Offset: 0x001167FC
		internal LayoutEventList.ListItem Add(object target)
		{
			LayoutEventList.ListItem newListItem = this.getNewListItem(target);
			newListItem.Next = this._head;
			if (this._head != null)
			{
				this._head.Prev = newListItem;
			}
			this._head = newListItem;
			this._count++;
			return newListItem;
		}

		// Token: 0x06002A76 RID: 10870 RVA: 0x00118248 File Offset: 0x00116848
		internal void Remove(LayoutEventList.ListItem t)
		{
			if (!t.InUse)
			{
				return;
			}
			if (t.Prev == null)
			{
				this._head = t.Next;
			}
			else
			{
				t.Prev.Next = t.Next;
			}
			if (t.Next != null)
			{
				t.Next.Prev = t.Prev;
			}
			this.reuseListItem(t);
			this._count--;
		}

		// Token: 0x06002A77 RID: 10871 RVA: 0x001182B4 File Offset: 0x001168B4
		private LayoutEventList.ListItem getNewListItem(object target)
		{
			LayoutEventList.ListItem listItem;
			if (this._pocket != null)
			{
				listItem = this._pocket;
				this._pocket = listItem.Next;
				this._pocketSize--;
				listItem.Next = (listItem.Prev = null);
			}
			else
			{
				listItem = new LayoutEventList.ListItem();
			}
			listItem.Target = target;
			listItem.InUse = true;
			return listItem;
		}

		// Token: 0x06002A78 RID: 10872 RVA: 0x00118314 File Offset: 0x00116914
		private void reuseListItem(LayoutEventList.ListItem t)
		{
			t.Target = null;
			t.Next = (t.Prev = null);
			t.InUse = false;
			if (this._pocketSize < 153)
			{
				t.Next = this._pocket;
				this._pocket = t;
				this._pocketSize++;
			}
		}

		// Token: 0x06002A79 RID: 10873 RVA: 0x00118370 File Offset: 0x00116970
		internal LayoutEventList.ListItem[] CopyToArray()
		{
			LayoutEventList.ListItem[] array = new LayoutEventList.ListItem[this._count];
			LayoutEventList.ListItem listItem = this._head;
			int num = 0;
			while (listItem != null)
			{
				array[num++] = listItem;
				listItem = listItem.Next;
			}
			return array;
		}

		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x06002A7A RID: 10874 RVA: 0x001183A7 File Offset: 0x001169A7
		internal int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x04001D7A RID: 7546
		private const int PocketCapacity = 153;

		// Token: 0x04001D7B RID: 7547
		private LayoutEventList.ListItem _head;

		// Token: 0x04001D7C RID: 7548
		private LayoutEventList.ListItem _pocket;

		// Token: 0x04001D7D RID: 7549
		private int _pocketSize;

		// Token: 0x04001D7E RID: 7550
		private int _count;

		// Token: 0x020003F7 RID: 1015
		internal class ListItem : WeakReference
		{
			// Token: 0x06002A7B RID: 10875 RVA: 0x001183AF File Offset: 0x001169AF
			internal ListItem() : base(null)
			{
			}

			// Token: 0x04001D7F RID: 7551
			internal LayoutEventList.ListItem Next;

			// Token: 0x04001D80 RID: 7552
			internal LayoutEventList.ListItem Prev;

			// Token: 0x04001D81 RID: 7553
			internal bool InUse;
		}
	}
}
