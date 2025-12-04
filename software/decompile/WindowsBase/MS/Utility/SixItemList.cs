using System;
using MS.Internal.WindowsBase;

namespace MS.Utility
{
	// Token: 0x02000016 RID: 22
	internal sealed class SixItemList<T> : FrugalListBase<T>
	{
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x060001FA RID: 506 RVA: 0x00025BF4 File Offset: 0x000241F4
		public override int Capacity
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x060001FB RID: 507 RVA: 0x00025BF8 File Offset: 0x000241F8
		public override FrugalListStoreState Add(T value)
		{
			switch (this._count)
			{
			case 0:
				this._entry0 = value;
				break;
			case 1:
				this._entry1 = value;
				break;
			case 2:
				this._entry2 = value;
				break;
			case 3:
				this._entry3 = value;
				break;
			case 4:
				this._entry4 = value;
				break;
			case 5:
				this._entry5 = value;
				break;
			default:
				return FrugalListStoreState.Array;
			}
			this._count++;
			return FrugalListStoreState.Success;
		}

		// Token: 0x060001FC RID: 508 RVA: 0x00025C74 File Offset: 0x00024274
		public override void Clear()
		{
			this._entry0 = default(T);
			this._entry1 = default(T);
			this._entry2 = default(T);
			this._entry3 = default(T);
			this._entry4 = default(T);
			this._entry5 = default(T);
			this._count = 0;
		}

		// Token: 0x060001FD RID: 509 RVA: 0x00025739 File Offset: 0x00023D39
		public override bool Contains(T value)
		{
			return -1 != this.IndexOf(value);
		}

		// Token: 0x060001FE RID: 510 RVA: 0x00025CD0 File Offset: 0x000242D0
		public override int IndexOf(T value)
		{
			if (this._entry0.Equals(value))
			{
				return 0;
			}
			if (this._count > 1)
			{
				if (this._entry1.Equals(value))
				{
					return 1;
				}
				if (this._count > 2)
				{
					if (this._entry2.Equals(value))
					{
						return 2;
					}
					if (this._count > 3)
					{
						if (this._entry3.Equals(value))
						{
							return 3;
						}
						if (this._count > 4)
						{
							if (this._entry4.Equals(value))
							{
								return 4;
							}
							if (6 == this._count && this._entry5.Equals(value))
							{
								return 5;
							}
						}
					}
				}
			}
			return -1;
		}

		// Token: 0x060001FF RID: 511 RVA: 0x00025DB4 File Offset: 0x000243B4
		public override void Insert(int index, T value)
		{
			if (this._count < 6)
			{
				switch (index)
				{
				case 0:
					this._entry5 = this._entry4;
					this._entry4 = this._entry3;
					this._entry3 = this._entry2;
					this._entry2 = this._entry1;
					this._entry1 = this._entry0;
					this._entry0 = value;
					break;
				case 1:
					this._entry5 = this._entry4;
					this._entry4 = this._entry3;
					this._entry3 = this._entry2;
					this._entry2 = this._entry1;
					this._entry1 = value;
					break;
				case 2:
					this._entry5 = this._entry4;
					this._entry4 = this._entry3;
					this._entry3 = this._entry2;
					this._entry2 = value;
					break;
				case 3:
					this._entry5 = this._entry4;
					this._entry4 = this._entry3;
					this._entry3 = value;
					break;
				case 4:
					this._entry5 = this._entry4;
					this._entry4 = value;
					break;
				case 5:
					this._entry5 = value;
					break;
				default:
					throw new ArgumentOutOfRangeException("index");
				}
				this._count++;
				return;
			}
			throw new ArgumentOutOfRangeException("index");
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00025F04 File Offset: 0x00024504
		public override void SetAt(int index, T value)
		{
			switch (index)
			{
			case 0:
				this._entry0 = value;
				return;
			case 1:
				this._entry1 = value;
				return;
			case 2:
				this._entry2 = value;
				return;
			case 3:
				this._entry3 = value;
				return;
			case 4:
				this._entry4 = value;
				return;
			case 5:
				this._entry5 = value;
				return;
			default:
				throw new ArgumentOutOfRangeException("index");
			}
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00025F6C File Offset: 0x0002456C
		public override bool Remove(T value)
		{
			if (this._entry0.Equals(value))
			{
				this.RemoveAt(0);
				return true;
			}
			if (this._count > 1)
			{
				if (this._entry1.Equals(value))
				{
					this.RemoveAt(1);
					return true;
				}
				if (this._count > 2)
				{
					if (this._entry2.Equals(value))
					{
						this.RemoveAt(2);
						return true;
					}
					if (this._count > 3)
					{
						if (this._entry3.Equals(value))
						{
							this.RemoveAt(3);
							return true;
						}
						if (this._count > 4)
						{
							if (this._entry4.Equals(value))
							{
								this.RemoveAt(4);
								return true;
							}
							if (6 == this._count && this._entry5.Equals(value))
							{
								this.RemoveAt(5);
								return true;
							}
						}
					}
				}
			}
			return false;
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0002607C File Offset: 0x0002467C
		public override void RemoveAt(int index)
		{
			switch (index)
			{
			case 0:
				this._entry0 = this._entry1;
				this._entry1 = this._entry2;
				this._entry2 = this._entry3;
				this._entry3 = this._entry4;
				this._entry4 = this._entry5;
				break;
			case 1:
				this._entry1 = this._entry2;
				this._entry2 = this._entry3;
				this._entry3 = this._entry4;
				this._entry4 = this._entry5;
				break;
			case 2:
				this._entry2 = this._entry3;
				this._entry3 = this._entry4;
				this._entry4 = this._entry5;
				break;
			case 3:
				this._entry3 = this._entry4;
				this._entry4 = this._entry5;
				break;
			case 4:
				this._entry4 = this._entry5;
				break;
			case 5:
				break;
			default:
				throw new ArgumentOutOfRangeException("index");
			}
			this._entry5 = default(T);
			this._count--;
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00026194 File Offset: 0x00024794
		public override T EntryAt(int index)
		{
			switch (index)
			{
			case 0:
				return this._entry0;
			case 1:
				return this._entry1;
			case 2:
				return this._entry2;
			case 3:
				return this._entry3;
			case 4:
				return this._entry4;
			case 5:
				return this._entry5;
			default:
				throw new ArgumentOutOfRangeException("index");
			}
		}

		// Token: 0x06000204 RID: 516 RVA: 0x000261F8 File Offset: 0x000247F8
		public override void Promote(FrugalListBase<T> oldList)
		{
			int count = oldList.Count;
			if (6 < count)
			{
				throw new ArgumentException(SR.Get("FrugalList_TargetMapCannotHoldAllData", new object[]
				{
					oldList.ToString(),
					this.ToString()
				}), "oldList");
			}
			this.SetCount(oldList.Count);
			switch (count)
			{
			case 0:
				return;
			case 1:
				this.SetAt(0, oldList.EntryAt(0));
				return;
			case 2:
				this.SetAt(0, oldList.EntryAt(0));
				this.SetAt(1, oldList.EntryAt(1));
				return;
			case 3:
				this.SetAt(0, oldList.EntryAt(0));
				this.SetAt(1, oldList.EntryAt(1));
				this.SetAt(2, oldList.EntryAt(2));
				return;
			case 4:
				this.SetAt(0, oldList.EntryAt(0));
				this.SetAt(1, oldList.EntryAt(1));
				this.SetAt(2, oldList.EntryAt(2));
				this.SetAt(3, oldList.EntryAt(3));
				return;
			case 5:
				this.SetAt(0, oldList.EntryAt(0));
				this.SetAt(1, oldList.EntryAt(1));
				this.SetAt(2, oldList.EntryAt(2));
				this.SetAt(3, oldList.EntryAt(3));
				this.SetAt(4, oldList.EntryAt(4));
				return;
			case 6:
				this.SetAt(0, oldList.EntryAt(0));
				this.SetAt(1, oldList.EntryAt(1));
				this.SetAt(2, oldList.EntryAt(2));
				this.SetAt(3, oldList.EntryAt(3));
				this.SetAt(4, oldList.EntryAt(4));
				this.SetAt(5, oldList.EntryAt(5));
				return;
			default:
				throw new ArgumentOutOfRangeException("oldList");
			}
		}

		// Token: 0x06000205 RID: 517 RVA: 0x000263AC File Offset: 0x000249AC
		public void Promote(ThreeItemList<T> oldList)
		{
			int count = oldList.Count;
			if (6 > count)
			{
				throw new ArgumentException(SR.Get("FrugalList_TargetMapCannotHoldAllData", new object[]
				{
					oldList.ToString(),
					this.ToString()
				}), "oldList");
			}
			this.SetCount(oldList.Count);
			switch (count)
			{
			case 0:
				return;
			case 1:
				this.SetAt(0, oldList.EntryAt(0));
				return;
			case 2:
				this.SetAt(0, oldList.EntryAt(0));
				this.SetAt(1, oldList.EntryAt(1));
				return;
			case 3:
				this.SetAt(0, oldList.EntryAt(0));
				this.SetAt(1, oldList.EntryAt(1));
				this.SetAt(2, oldList.EntryAt(2));
				return;
			default:
				throw new ArgumentOutOfRangeException("oldList");
			}
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0002647C File Offset: 0x00024A7C
		public void Promote(SixItemList<T> oldList)
		{
			int count = oldList.Count;
			this.SetCount(oldList.Count);
			switch (count)
			{
			case 0:
				return;
			case 1:
				this.SetAt(0, oldList.EntryAt(0));
				return;
			case 2:
				this.SetAt(0, oldList.EntryAt(0));
				this.SetAt(1, oldList.EntryAt(1));
				return;
			case 3:
				this.SetAt(0, oldList.EntryAt(0));
				this.SetAt(1, oldList.EntryAt(1));
				this.SetAt(2, oldList.EntryAt(2));
				return;
			case 4:
				this.SetAt(0, oldList.EntryAt(0));
				this.SetAt(1, oldList.EntryAt(1));
				this.SetAt(2, oldList.EntryAt(2));
				this.SetAt(3, oldList.EntryAt(3));
				return;
			case 5:
				this.SetAt(0, oldList.EntryAt(0));
				this.SetAt(1, oldList.EntryAt(1));
				this.SetAt(2, oldList.EntryAt(2));
				this.SetAt(3, oldList.EntryAt(3));
				this.SetAt(4, oldList.EntryAt(4));
				return;
			case 6:
				this.SetAt(0, oldList.EntryAt(0));
				this.SetAt(1, oldList.EntryAt(1));
				this.SetAt(2, oldList.EntryAt(2));
				this.SetAt(3, oldList.EntryAt(3));
				this.SetAt(4, oldList.EntryAt(4));
				this.SetAt(5, oldList.EntryAt(5));
				return;
			default:
				throw new ArgumentOutOfRangeException("oldList");
			}
		}

		// Token: 0x06000207 RID: 519 RVA: 0x000265FC File Offset: 0x00024BFC
		public override T[] ToArray()
		{
			T[] array = new T[this._count];
			if (this._count >= 1)
			{
				array[0] = this._entry0;
				if (this._count >= 2)
				{
					array[1] = this._entry1;
					if (this._count >= 3)
					{
						array[2] = this._entry2;
						if (this._count >= 4)
						{
							array[3] = this._entry3;
							if (this._count >= 5)
							{
								array[4] = this._entry4;
								if (this._count == 6)
								{
									array[5] = this._entry5;
								}
							}
						}
					}
				}
			}
			return array;
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0002669C File Offset: 0x00024C9C
		public override void CopyTo(T[] array, int index)
		{
			if (this._count >= 1)
			{
				array[index] = this._entry0;
				if (this._count >= 2)
				{
					array[index + 1] = this._entry1;
					if (this._count >= 3)
					{
						array[index + 2] = this._entry2;
						if (this._count >= 4)
						{
							array[index + 3] = this._entry3;
							if (this._count >= 5)
							{
								array[index + 4] = this._entry4;
								if (this._count == 6)
								{
									array[index + 5] = this._entry5;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000209 RID: 521 RVA: 0x0002673A File Offset: 0x00024D3A
		public override object Clone()
		{
			SixItemList<T> sixItemList = new SixItemList<T>();
			sixItemList.Promote(this);
			return sixItemList;
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00026748 File Offset: 0x00024D48
		private void SetCount(int value)
		{
			if (value >= 0 && value <= 6)
			{
				this._count = value;
				return;
			}
			throw new ArgumentOutOfRangeException("value");
		}

		// Token: 0x040007CB RID: 1995
		private const int SIZE = 6;

		// Token: 0x040007CC RID: 1996
		private T _entry0;

		// Token: 0x040007CD RID: 1997
		private T _entry1;

		// Token: 0x040007CE RID: 1998
		private T _entry2;

		// Token: 0x040007CF RID: 1999
		private T _entry3;

		// Token: 0x040007D0 RID: 2000
		private T _entry4;

		// Token: 0x040007D1 RID: 2001
		private T _entry5;
	}
}
