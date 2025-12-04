using System;
using System.Collections;
using System.Windows;
using MS.Internal.WindowsBase;

namespace MS.Utility
{
	// Token: 0x0200001E RID: 30
	internal sealed class SixObjectMap : FrugalMapBase
	{
		// Token: 0x06000262 RID: 610 RVA: 0x00027EAC File Offset: 0x000264AC
		public override FrugalMapStoreState InsertEntry(int key, object value)
		{
			if (this._count > 0)
			{
				if (this._entry0.Key == key)
				{
					this._entry0.Value = value;
					return FrugalMapStoreState.Success;
				}
				if (this._count > 1)
				{
					if (this._entry1.Key == key)
					{
						this._entry1.Value = value;
						return FrugalMapStoreState.Success;
					}
					if (this._count > 2)
					{
						if (this._entry2.Key == key)
						{
							this._entry2.Value = value;
							return FrugalMapStoreState.Success;
						}
						if (this._count > 3)
						{
							if (this._entry3.Key == key)
							{
								this._entry3.Value = value;
								return FrugalMapStoreState.Success;
							}
							if (this._count > 4)
							{
								if (this._entry4.Key == key)
								{
									this._entry4.Value = value;
									return FrugalMapStoreState.Success;
								}
								if (this._count > 5 && this._entry5.Key == key)
								{
									this._entry5.Value = value;
									return FrugalMapStoreState.Success;
								}
							}
						}
					}
				}
			}
			if (6 > this._count)
			{
				this._sorted = false;
				switch (this._count)
				{
				case 0:
					this._entry0.Key = key;
					this._entry0.Value = value;
					this._sorted = true;
					break;
				case 1:
					this._entry1.Key = key;
					this._entry1.Value = value;
					break;
				case 2:
					this._entry2.Key = key;
					this._entry2.Value = value;
					break;
				case 3:
					this._entry3.Key = key;
					this._entry3.Value = value;
					break;
				case 4:
					this._entry4.Key = key;
					this._entry4.Value = value;
					break;
				case 5:
					this._entry5.Key = key;
					this._entry5.Value = value;
					break;
				}
				this._count += 1;
				return FrugalMapStoreState.Success;
			}
			return FrugalMapStoreState.Array;
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00028094 File Offset: 0x00026694
		public override void RemoveEntry(int key)
		{
			switch (this._count)
			{
			case 1:
				if (this._entry0.Key == key)
				{
					this._entry0.Key = int.MaxValue;
					this._entry0.Value = DependencyProperty.UnsetValue;
					this._count -= 1;
					return;
				}
				break;
			case 2:
				if (this._entry0.Key == key)
				{
					this._entry0 = this._entry1;
					this._entry1.Key = int.MaxValue;
					this._entry1.Value = DependencyProperty.UnsetValue;
					this._count -= 1;
					return;
				}
				if (this._entry1.Key == key)
				{
					this._entry1.Key = int.MaxValue;
					this._entry1.Value = DependencyProperty.UnsetValue;
					this._count -= 1;
					return;
				}
				break;
			case 3:
				if (this._entry0.Key == key)
				{
					this._entry0 = this._entry1;
					this._entry1 = this._entry2;
					this._entry2.Key = int.MaxValue;
					this._entry2.Value = DependencyProperty.UnsetValue;
					this._count -= 1;
					return;
				}
				if (this._entry1.Key == key)
				{
					this._entry1 = this._entry2;
					this._entry2.Key = int.MaxValue;
					this._entry2.Value = DependencyProperty.UnsetValue;
					this._count -= 1;
					return;
				}
				if (this._entry2.Key == key)
				{
					this._entry2.Key = int.MaxValue;
					this._entry2.Value = DependencyProperty.UnsetValue;
					this._count -= 1;
					return;
				}
				break;
			case 4:
				if (this._entry0.Key == key)
				{
					this._entry0 = this._entry1;
					this._entry1 = this._entry2;
					this._entry2 = this._entry3;
					this._entry3.Key = int.MaxValue;
					this._entry3.Value = DependencyProperty.UnsetValue;
					this._count -= 1;
					return;
				}
				if (this._entry1.Key == key)
				{
					this._entry1 = this._entry2;
					this._entry2 = this._entry3;
					this._entry3.Key = int.MaxValue;
					this._entry3.Value = DependencyProperty.UnsetValue;
					this._count -= 1;
					return;
				}
				if (this._entry2.Key == key)
				{
					this._entry2 = this._entry3;
					this._entry3.Key = int.MaxValue;
					this._entry3.Value = DependencyProperty.UnsetValue;
					this._count -= 1;
					return;
				}
				if (this._entry3.Key == key)
				{
					this._entry3.Key = int.MaxValue;
					this._entry3.Value = DependencyProperty.UnsetValue;
					this._count -= 1;
					return;
				}
				break;
			case 5:
				if (this._entry0.Key == key)
				{
					this._entry0 = this._entry1;
					this._entry1 = this._entry2;
					this._entry2 = this._entry3;
					this._entry3 = this._entry4;
					this._entry4.Key = int.MaxValue;
					this._entry4.Value = DependencyProperty.UnsetValue;
					this._count -= 1;
					return;
				}
				if (this._entry1.Key == key)
				{
					this._entry1 = this._entry2;
					this._entry2 = this._entry3;
					this._entry3 = this._entry4;
					this._entry4.Key = int.MaxValue;
					this._entry4.Value = DependencyProperty.UnsetValue;
					this._count -= 1;
					return;
				}
				if (this._entry2.Key == key)
				{
					this._entry2 = this._entry3;
					this._entry3 = this._entry4;
					this._entry4.Key = int.MaxValue;
					this._entry4.Value = DependencyProperty.UnsetValue;
					this._count -= 1;
					return;
				}
				if (this._entry3.Key == key)
				{
					this._entry3 = this._entry4;
					this._entry4.Key = int.MaxValue;
					this._entry4.Value = DependencyProperty.UnsetValue;
					this._count -= 1;
					return;
				}
				if (this._entry4.Key == key)
				{
					this._entry4.Key = int.MaxValue;
					this._entry4.Value = DependencyProperty.UnsetValue;
					this._count -= 1;
					return;
				}
				break;
			case 6:
				if (this._entry0.Key == key)
				{
					this._entry0 = this._entry1;
					this._entry1 = this._entry2;
					this._entry2 = this._entry3;
					this._entry3 = this._entry4;
					this._entry4 = this._entry5;
					this._entry5.Key = int.MaxValue;
					this._entry5.Value = DependencyProperty.UnsetValue;
					this._count -= 1;
					return;
				}
				if (this._entry1.Key == key)
				{
					this._entry1 = this._entry2;
					this._entry2 = this._entry3;
					this._entry3 = this._entry4;
					this._entry4 = this._entry5;
					this._entry5.Key = int.MaxValue;
					this._entry5.Value = DependencyProperty.UnsetValue;
					this._count -= 1;
					return;
				}
				if (this._entry2.Key == key)
				{
					this._entry2 = this._entry3;
					this._entry3 = this._entry4;
					this._entry4 = this._entry5;
					this._entry5.Key = int.MaxValue;
					this._entry5.Value = DependencyProperty.UnsetValue;
					this._count -= 1;
					return;
				}
				if (this._entry3.Key == key)
				{
					this._entry3 = this._entry4;
					this._entry4 = this._entry5;
					this._entry5.Key = int.MaxValue;
					this._entry5.Value = DependencyProperty.UnsetValue;
					this._count -= 1;
					return;
				}
				if (this._entry4.Key == key)
				{
					this._entry4 = this._entry5;
					this._entry5.Key = int.MaxValue;
					this._entry5.Value = DependencyProperty.UnsetValue;
					this._count -= 1;
					return;
				}
				if (this._entry5.Key == key)
				{
					this._entry5.Key = int.MaxValue;
					this._entry5.Value = DependencyProperty.UnsetValue;
					this._count -= 1;
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x06000264 RID: 612 RVA: 0x00028794 File Offset: 0x00026D94
		public override object Search(int key)
		{
			if (this._count > 0)
			{
				if (this._entry0.Key == key)
				{
					return this._entry0.Value;
				}
				if (this._count > 1)
				{
					if (this._entry1.Key == key)
					{
						return this._entry1.Value;
					}
					if (this._count > 2)
					{
						if (this._entry2.Key == key)
						{
							return this._entry2.Value;
						}
						if (this._count > 3)
						{
							if (this._entry3.Key == key)
							{
								return this._entry3.Value;
							}
							if (this._count > 4)
							{
								if (this._entry4.Key == key)
								{
									return this._entry4.Value;
								}
								if (this._count > 5 && this._entry5.Key == key)
								{
									return this._entry5.Value;
								}
							}
						}
					}
				}
			}
			return DependencyProperty.UnsetValue;
		}

		// Token: 0x06000265 RID: 613 RVA: 0x00028884 File Offset: 0x00026E84
		public override void Sort()
		{
			if (!this._sorted && this._count > 1)
			{
				bool flag;
				do
				{
					flag = false;
					if (this._entry0.Key > this._entry1.Key)
					{
						FrugalMapBase.Entry entry = this._entry0;
						this._entry0 = this._entry1;
						this._entry1 = entry;
						flag = true;
					}
					if (this._count > 2)
					{
						if (this._entry1.Key > this._entry2.Key)
						{
							FrugalMapBase.Entry entry = this._entry1;
							this._entry1 = this._entry2;
							this._entry2 = entry;
							flag = true;
						}
						if (this._count > 3)
						{
							if (this._entry2.Key > this._entry3.Key)
							{
								FrugalMapBase.Entry entry = this._entry2;
								this._entry2 = this._entry3;
								this._entry3 = entry;
								flag = true;
							}
							if (this._count > 4)
							{
								if (this._entry3.Key > this._entry4.Key)
								{
									FrugalMapBase.Entry entry = this._entry3;
									this._entry3 = this._entry4;
									this._entry4 = entry;
									flag = true;
								}
								if (this._count > 5 && this._entry4.Key > this._entry5.Key)
								{
									FrugalMapBase.Entry entry = this._entry4;
									this._entry4 = this._entry5;
									this._entry5 = entry;
									flag = true;
								}
							}
						}
					}
				}
				while (flag);
				this._sorted = true;
			}
		}

		// Token: 0x06000266 RID: 614 RVA: 0x000289E8 File Offset: 0x00026FE8
		public override void GetKeyValuePair(int index, out int key, out object value)
		{
			if (index >= (int)this._count)
			{
				key = int.MaxValue;
				value = DependencyProperty.UnsetValue;
				throw new ArgumentOutOfRangeException("index");
			}
			switch (index)
			{
			case 0:
				key = this._entry0.Key;
				value = this._entry0.Value;
				return;
			case 1:
				key = this._entry1.Key;
				value = this._entry1.Value;
				return;
			case 2:
				key = this._entry2.Key;
				value = this._entry2.Value;
				return;
			case 3:
				key = this._entry3.Key;
				value = this._entry3.Value;
				return;
			case 4:
				key = this._entry4.Key;
				value = this._entry4.Value;
				return;
			case 5:
				key = this._entry5.Key;
				value = this._entry5.Value;
				return;
			default:
				key = int.MaxValue;
				value = DependencyProperty.UnsetValue;
				return;
			}
		}

		// Token: 0x06000267 RID: 615 RVA: 0x00028AF0 File Offset: 0x000270F0
		public override void Iterate(ArrayList list, FrugalMapIterationCallback callback)
		{
			if (this._count > 0)
			{
				if (this._count >= 1)
				{
					callback(list, this._entry0.Key, this._entry0.Value);
				}
				if (this._count >= 2)
				{
					callback(list, this._entry1.Key, this._entry1.Value);
				}
				if (this._count >= 3)
				{
					callback(list, this._entry2.Key, this._entry2.Value);
				}
				if (this._count >= 4)
				{
					callback(list, this._entry3.Key, this._entry3.Value);
				}
				if (this._count >= 5)
				{
					callback(list, this._entry4.Key, this._entry4.Value);
				}
				if (this._count == 6)
				{
					callback(list, this._entry5.Key, this._entry5.Value);
				}
			}
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00028BF0 File Offset: 0x000271F0
		public override void Promote(FrugalMapBase newMap)
		{
			if (newMap.InsertEntry(this._entry0.Key, this._entry0.Value) != FrugalMapStoreState.Success)
			{
				throw new ArgumentException(SR.Get("FrugalMap_TargetMapCannotHoldAllData", new object[]
				{
					this.ToString(),
					newMap.ToString()
				}), "newMap");
			}
			if (newMap.InsertEntry(this._entry1.Key, this._entry1.Value) != FrugalMapStoreState.Success)
			{
				throw new ArgumentException(SR.Get("FrugalMap_TargetMapCannotHoldAllData", new object[]
				{
					this.ToString(),
					newMap.ToString()
				}), "newMap");
			}
			if (newMap.InsertEntry(this._entry2.Key, this._entry2.Value) != FrugalMapStoreState.Success)
			{
				throw new ArgumentException(SR.Get("FrugalMap_TargetMapCannotHoldAllData", new object[]
				{
					this.ToString(),
					newMap.ToString()
				}), "newMap");
			}
			if (newMap.InsertEntry(this._entry3.Key, this._entry3.Value) != FrugalMapStoreState.Success)
			{
				throw new ArgumentException(SR.Get("FrugalMap_TargetMapCannotHoldAllData", new object[]
				{
					this.ToString(),
					newMap.ToString()
				}), "newMap");
			}
			if (newMap.InsertEntry(this._entry4.Key, this._entry4.Value) != FrugalMapStoreState.Success)
			{
				throw new ArgumentException(SR.Get("FrugalMap_TargetMapCannotHoldAllData", new object[]
				{
					this.ToString(),
					newMap.ToString()
				}), "newMap");
			}
			if (newMap.InsertEntry(this._entry5.Key, this._entry5.Value) != FrugalMapStoreState.Success)
			{
				throw new ArgumentException(SR.Get("FrugalMap_TargetMapCannotHoldAllData", new object[]
				{
					this.ToString(),
					newMap.ToString()
				}), "newMap");
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000269 RID: 617 RVA: 0x00028DBF File Offset: 0x000273BF
		public override int Count
		{
			get
			{
				return (int)this._count;
			}
		}

		// Token: 0x040007E7 RID: 2023
		private const int SIZE = 6;

		// Token: 0x040007E8 RID: 2024
		private ushort _count;

		// Token: 0x040007E9 RID: 2025
		private bool _sorted;

		// Token: 0x040007EA RID: 2026
		private FrugalMapBase.Entry _entry0;

		// Token: 0x040007EB RID: 2027
		private FrugalMapBase.Entry _entry1;

		// Token: 0x040007EC RID: 2028
		private FrugalMapBase.Entry _entry2;

		// Token: 0x040007ED RID: 2029
		private FrugalMapBase.Entry _entry3;

		// Token: 0x040007EE RID: 2030
		private FrugalMapBase.Entry _entry4;

		// Token: 0x040007EF RID: 2031
		private FrugalMapBase.Entry _entry5;
	}
}
