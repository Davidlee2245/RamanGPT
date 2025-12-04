using System;
using System.Collections;
using System.Windows;
using MS.Internal.WindowsBase;

namespace MS.Utility
{
	// Token: 0x02000023 RID: 35
	internal sealed class LargeSortedObjectMap : FrugalMapBase
	{
		// Token: 0x06000291 RID: 657 RVA: 0x000298A4 File Offset: 0x00027EA4
		public override FrugalMapStoreState InsertEntry(int key, object value)
		{
			bool flag;
			int num = this.FindInsertIndex(key, out flag);
			if (flag)
			{
				this._entries[num].Value = value;
				return FrugalMapStoreState.Success;
			}
			if (this._entries != null)
			{
				if (this._entries.Length <= this._count)
				{
					int num2 = this._entries.Length;
					FrugalMapBase.Entry[] array = new FrugalMapBase.Entry[num2 + (num2 >> 1)];
					Array.Copy(this._entries, 0, array, 0, this._entries.Length);
					this._entries = array;
				}
			}
			else
			{
				this._entries = new FrugalMapBase.Entry[2];
			}
			if (num < this._count)
			{
				Array.Copy(this._entries, num, this._entries, num + 1, this._count - num);
			}
			else
			{
				this._lastKey = key;
			}
			this._entries[num].Key = key;
			this._entries[num].Value = value;
			this._count++;
			return FrugalMapStoreState.Success;
		}

		// Token: 0x06000292 RID: 658 RVA: 0x0002998C File Offset: 0x00027F8C
		public override void RemoveEntry(int key)
		{
			bool flag;
			int num = this.FindInsertIndex(key, out flag);
			if (flag)
			{
				int num2 = this._count - num - 1;
				if (num2 > 0)
				{
					Array.Copy(this._entries, num + 1, this._entries, num, num2);
				}
				else if (this._count > 1)
				{
					this._lastKey = this._entries[this._count - 2].Key;
				}
				else
				{
					this._lastKey = int.MaxValue;
				}
				this._entries[this._count - 1].Key = int.MaxValue;
				this._entries[this._count - 1].Value = DependencyProperty.UnsetValue;
				this._count--;
			}
		}

		// Token: 0x06000293 RID: 659 RVA: 0x00029A4C File Offset: 0x0002804C
		public override object Search(int key)
		{
			bool flag;
			int num = this.FindInsertIndex(key, out flag);
			if (flag)
			{
				return this._entries[num].Value;
			}
			return DependencyProperty.UnsetValue;
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0002771B File Offset: 0x00025D1B
		public override void Sort()
		{
		}

		// Token: 0x06000295 RID: 661 RVA: 0x00029A80 File Offset: 0x00028080
		public override void GetKeyValuePair(int index, out int key, out object value)
		{
			if (index < this._count)
			{
				value = this._entries[index].Value;
				key = this._entries[index].Key;
				return;
			}
			value = DependencyProperty.UnsetValue;
			key = int.MaxValue;
			throw new ArgumentOutOfRangeException("index");
		}

		// Token: 0x06000296 RID: 662 RVA: 0x00029AD8 File Offset: 0x000280D8
		public override void Iterate(ArrayList list, FrugalMapIterationCallback callback)
		{
			if (this._count > 0)
			{
				for (int i = 0; i < this._count; i++)
				{
					callback(list, this._entries[i].Key, this._entries[i].Value);
				}
			}
		}

		// Token: 0x06000297 RID: 663 RVA: 0x00029B28 File Offset: 0x00028128
		public override void Promote(FrugalMapBase newMap)
		{
			for (int i = 0; i < this._entries.Length; i++)
			{
				if (newMap.InsertEntry(this._entries[i].Key, this._entries[i].Value) != FrugalMapStoreState.Success)
				{
					throw new ArgumentException(SR.Get("FrugalMap_TargetMapCannotHoldAllData", new object[]
					{
						this.ToString(),
						newMap.ToString()
					}), "newMap");
				}
			}
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00029BA0 File Offset: 0x000281A0
		private int FindInsertIndex(int key, out bool found)
		{
			int num = 0;
			if (this._count > 0 && key <= this._lastKey)
			{
				int num2 = this._count - 1;
				do
				{
					int num3 = (num2 + num) / 2;
					if (key <= this._entries[num3].Key)
					{
						num2 = num3;
					}
					else
					{
						num = num3 + 1;
					}
				}
				while (num < num2);
				found = (key == this._entries[num].Key);
			}
			else
			{
				num = this._count;
				found = false;
			}
			return num;
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000299 RID: 665 RVA: 0x00029C13 File Offset: 0x00028213
		public override int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x04000800 RID: 2048
		private const int MINSIZE = 2;

		// Token: 0x04000801 RID: 2049
		internal int _count;

		// Token: 0x04000802 RID: 2050
		private int _lastKey = int.MaxValue;

		// Token: 0x04000803 RID: 2051
		private FrugalMapBase.Entry[] _entries;
	}
}
