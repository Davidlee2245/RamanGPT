using System;
using System.Collections;
using System.Windows;
using MS.Internal.WindowsBase;

namespace MS.Utility
{
	// Token: 0x0200001F RID: 31
	internal sealed class ArrayObjectMap : FrugalMapBase
	{
		// Token: 0x0600026B RID: 619 RVA: 0x00028DC8 File Offset: 0x000273C8
		public override FrugalMapStoreState InsertEntry(int key, object value)
		{
			for (int i = 0; i < (int)this._count; i++)
			{
				if (this._entries[i].Key == key)
				{
					this._entries[i].Value = value;
					return FrugalMapStoreState.Success;
				}
			}
			if (15 > this._count)
			{
				if (this._entries != null)
				{
					this._sorted = false;
					if (this._entries.Length <= (int)this._count)
					{
						FrugalMapBase.Entry[] array = new FrugalMapBase.Entry[this._entries.Length + 3];
						Array.Copy(this._entries, 0, array, 0, this._entries.Length);
						this._entries = array;
					}
				}
				else
				{
					this._entries = new FrugalMapBase.Entry[9];
					this._sorted = true;
				}
				this._entries[(int)this._count].Key = key;
				this._entries[(int)this._count].Value = value;
				this._count += 1;
				return FrugalMapStoreState.Success;
			}
			return FrugalMapStoreState.SortedArray;
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00028EC0 File Offset: 0x000274C0
		public override void RemoveEntry(int key)
		{
			for (int i = 0; i < (int)this._count; i++)
			{
				if (this._entries[i].Key == key)
				{
					int num = (int)this._count - i - 1;
					if (num > 0)
					{
						Array.Copy(this._entries, i + 1, this._entries, i, num);
					}
					this._entries[(int)(this._count - 1)].Key = int.MaxValue;
					this._entries[(int)(this._count - 1)].Value = DependencyProperty.UnsetValue;
					this._count -= 1;
					return;
				}
			}
		}

		// Token: 0x0600026D RID: 621 RVA: 0x00028F68 File Offset: 0x00027568
		public override object Search(int key)
		{
			for (int i = 0; i < (int)this._count; i++)
			{
				if (key == this._entries[i].Key)
				{
					return this._entries[i].Value;
				}
			}
			return DependencyProperty.UnsetValue;
		}

		// Token: 0x0600026E RID: 622 RVA: 0x00028FB1 File Offset: 0x000275B1
		public override void Sort()
		{
			if (!this._sorted && this._count > 1)
			{
				this.QSort(0, (int)(this._count - 1));
				this._sorted = true;
			}
		}

		// Token: 0x0600026F RID: 623 RVA: 0x00028FDC File Offset: 0x000275DC
		public override void GetKeyValuePair(int index, out int key, out object value)
		{
			if (index < (int)this._count)
			{
				value = this._entries[index].Value;
				key = this._entries[index].Key;
				return;
			}
			value = DependencyProperty.UnsetValue;
			key = int.MaxValue;
			throw new ArgumentOutOfRangeException("index");
		}

		// Token: 0x06000270 RID: 624 RVA: 0x00029034 File Offset: 0x00027634
		public override void Iterate(ArrayList list, FrugalMapIterationCallback callback)
		{
			if (this._count > 0)
			{
				for (int i = 0; i < (int)this._count; i++)
				{
					callback(list, this._entries[i].Key, this._entries[i].Value);
				}
			}
		}

		// Token: 0x06000271 RID: 625 RVA: 0x00029084 File Offset: 0x00027684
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

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000272 RID: 626 RVA: 0x000290FB File Offset: 0x000276FB
		public override int Count
		{
			get
			{
				return (int)this._count;
			}
		}

		// Token: 0x06000273 RID: 627 RVA: 0x00029103 File Offset: 0x00027703
		private int Compare(int left, int right)
		{
			return this._entries[left].Key - this._entries[right].Key;
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00029128 File Offset: 0x00027728
		private int Partition(int left, int right)
		{
			int num = left - 1;
			int num2 = right;
			FrugalMapBase.Entry entry;
			for (;;)
			{
				if (this.Compare(++num, right) >= 0)
				{
					while (this.Compare(right, --num2) < 0 && num2 != left)
					{
					}
					if (num >= num2)
					{
						break;
					}
					entry = this._entries[num2];
					this._entries[num2] = this._entries[num];
					this._entries[num] = entry;
				}
			}
			entry = this._entries[right];
			this._entries[right] = this._entries[num];
			this._entries[num] = entry;
			return num;
		}

		// Token: 0x06000275 RID: 629 RVA: 0x000291CC File Offset: 0x000277CC
		private void QSort(int left, int right)
		{
			if (left < right)
			{
				int num = this.Partition(left, right);
				this.QSort(left, num - 1);
				this.QSort(num + 1, right);
			}
		}

		// Token: 0x040007F0 RID: 2032
		private const int MINSIZE = 9;

		// Token: 0x040007F1 RID: 2033
		private const int MAXSIZE = 15;

		// Token: 0x040007F2 RID: 2034
		private const int GROWTH = 3;

		// Token: 0x040007F3 RID: 2035
		private ushort _count;

		// Token: 0x040007F4 RID: 2036
		private bool _sorted;

		// Token: 0x040007F5 RID: 2037
		private FrugalMapBase.Entry[] _entries;
	}
}
