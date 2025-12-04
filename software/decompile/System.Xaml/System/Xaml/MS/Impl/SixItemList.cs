using System;

namespace System.Xaml.MS.Impl
{
	// Token: 0x0200006D RID: 109
	internal sealed class SixItemList<T> : FrugalListBase<T>
	{
		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000523 RID: 1315 RVA: 0x0002BD08 File Offset: 0x0002AB08
		public override int Capacity
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x0002BD0C File Offset: 0x0002AB0C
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

		// Token: 0x06000525 RID: 1317 RVA: 0x0002BD88 File Offset: 0x0002AB88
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

		// Token: 0x06000526 RID: 1318 RVA: 0x0002B84D File Offset: 0x0002A64D
		public override bool Contains(T value)
		{
			return -1 != this.IndexOf(value);
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x0002BDE4 File Offset: 0x0002ABE4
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

		// Token: 0x06000528 RID: 1320 RVA: 0x0002BEC8 File Offset: 0x0002ACC8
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

		// Token: 0x06000529 RID: 1321 RVA: 0x0002C018 File Offset: 0x0002AE18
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

		// Token: 0x0600052A RID: 1322 RVA: 0x0002C080 File Offset: 0x0002AE80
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

		// Token: 0x0600052B RID: 1323 RVA: 0x0002C190 File Offset: 0x0002AF90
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

		// Token: 0x0600052C RID: 1324 RVA: 0x0002C2A8 File Offset: 0x0002B0A8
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

		// Token: 0x0600052D RID: 1325 RVA: 0x0002C30C File Offset: 0x0002B10C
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

		// Token: 0x0600052E RID: 1326 RVA: 0x0002C4C0 File Offset: 0x0002B2C0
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

		// Token: 0x0600052F RID: 1327 RVA: 0x0002C590 File Offset: 0x0002B390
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

		// Token: 0x06000530 RID: 1328 RVA: 0x0002C710 File Offset: 0x0002B510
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

		// Token: 0x06000531 RID: 1329 RVA: 0x0002C7B0 File Offset: 0x0002B5B0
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

		// Token: 0x06000532 RID: 1330 RVA: 0x0002C84E File Offset: 0x0002B64E
		public override object Clone()
		{
			SixItemList<T> sixItemList = new SixItemList<T>();
			sixItemList.Promote(this);
			return sixItemList;
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x0002C85C File Offset: 0x0002B65C
		private void SetCount(int value)
		{
			if (value >= 0 && value <= 6)
			{
				this._count = value;
				return;
			}
			throw new ArgumentOutOfRangeException("value");
		}

		// Token: 0x04000305 RID: 773
		private const int SIZE = 6;

		// Token: 0x04000306 RID: 774
		private T _entry0;

		// Token: 0x04000307 RID: 775
		private T _entry1;

		// Token: 0x04000308 RID: 776
		private T _entry2;

		// Token: 0x04000309 RID: 777
		private T _entry3;

		// Token: 0x0400030A RID: 778
		private T _entry4;

		// Token: 0x0400030B RID: 779
		private T _entry5;
	}
}
