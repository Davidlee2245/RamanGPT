using System;
using System.Collections;
using System.Windows;
using MS.Internal.WindowsBase;

namespace MS.Utility
{
	// Token: 0x02000020 RID: 32
	internal sealed class SortedObjectMap : FrugalMapBase
	{
		// Token: 0x06000277 RID: 631 RVA: 0x000291FC File Offset: 0x000277FC
		public override FrugalMapStoreState InsertEntry(int key, object value)
		{
			bool flag;
			int num = this.FindInsertIndex(key, out flag);
			if (flag)
			{
				this._entries[num].Value = value;
				return FrugalMapStoreState.Success;
			}
			if (128 > this._count)
			{
				if (this._entries != null)
				{
					if (this._entries.Length <= this._count)
					{
						FrugalMapBase.Entry[] array = new FrugalMapBase.Entry[this._entries.Length + 8];
						Array.Copy(this._entries, 0, array, 0, this._entries.Length);
						this._entries = array;
					}
				}
				else
				{
					this._entries = new FrugalMapBase.Entry[16];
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
			return FrugalMapStoreState.Hashtable;
		}

		// Token: 0x06000278 RID: 632 RVA: 0x000292F4 File Offset: 0x000278F4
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

		// Token: 0x06000279 RID: 633 RVA: 0x000293B4 File Offset: 0x000279B4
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

		// Token: 0x0600027A RID: 634 RVA: 0x0002771B File Offset: 0x00025D1B
		public override void Sort()
		{
		}

		// Token: 0x0600027B RID: 635 RVA: 0x000293E8 File Offset: 0x000279E8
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

		// Token: 0x0600027C RID: 636 RVA: 0x00029440 File Offset: 0x00027A40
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

		// Token: 0x0600027D RID: 637 RVA: 0x00029490 File Offset: 0x00027A90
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

		// Token: 0x0600027E RID: 638 RVA: 0x00029508 File Offset: 0x00027B08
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

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600027F RID: 639 RVA: 0x0002957B File Offset: 0x00027B7B
		public override int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x040007F6 RID: 2038
		private const int MINSIZE = 16;

		// Token: 0x040007F7 RID: 2039
		private const int MAXSIZE = 128;

		// Token: 0x040007F8 RID: 2040
		private const int GROWTH = 8;

		// Token: 0x040007F9 RID: 2041
		internal int _count;

		// Token: 0x040007FA RID: 2042
		private int _lastKey = int.MaxValue;

		// Token: 0x040007FB RID: 2043
		private FrugalMapBase.Entry[] _entries;
	}
}
