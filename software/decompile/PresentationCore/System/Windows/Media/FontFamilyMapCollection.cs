using System;
using System.Collections;
using System.Collections.Generic;
using MS.Internal.FontFace;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x02000137 RID: 311
	public sealed class FontFamilyMapCollection : IList<FontFamilyMap>, ICollection<FontFamilyMap>, IEnumerable<FontFamilyMap>, IEnumerable, IList, ICollection
	{
		// Token: 0x06000FE7 RID: 4071 RVA: 0x000AEEED File Offset: 0x000AD4ED
		internal FontFamilyMapCollection(CompositeFontInfo fontInfo)
		{
			this._fontInfo = fontInfo;
			this._items = null;
			this._count = 0;
		}

		// Token: 0x06000FE8 RID: 4072 RVA: 0x000AEF0A File Offset: 0x000AD50A
		public IEnumerator<FontFamilyMap> GetEnumerator()
		{
			return new FontFamilyMapCollection.Enumerator(this._items, this._count);
		}

		// Token: 0x06000FE9 RID: 4073 RVA: 0x000AEF0A File Offset: 0x000AD50A
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new FontFamilyMapCollection.Enumerator(this._items, this._count);
		}

		// Token: 0x06000FEA RID: 4074 RVA: 0x000AEF1D File Offset: 0x000AD51D
		public void Add(FontFamilyMap item)
		{
			this.InsertItem(this._count, item);
		}

		// Token: 0x06000FEB RID: 4075 RVA: 0x000AEF2D File Offset: 0x000AD52D
		public void Clear()
		{
			this.ClearItems();
		}

		// Token: 0x06000FEC RID: 4076 RVA: 0x000AEF35 File Offset: 0x000AD535
		public bool Contains(FontFamilyMap item)
		{
			return this.FindItem(item) >= 0;
		}

		// Token: 0x06000FED RID: 4077 RVA: 0x000AEF44 File Offset: 0x000AD544
		public void CopyTo(FontFamilyMap[] array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (index >= array.Length)
			{
				throw new ArgumentException(SR.Get("Collection_CopyTo_IndexGreaterThanOrEqualToArrayLength", new object[]
				{
					"index",
					"array"
				}));
			}
			if (this._count > array.Length - index)
			{
				throw new ArgumentException(SR.Get("Collection_CopyTo_NumberOfElementsExceedsArrayLength", new object[]
				{
					index,
					"array"
				}));
			}
			if (this._count != 0)
			{
				Array.Copy(this._items, 0, array, index, this._count);
			}
		}

		// Token: 0x06000FEE RID: 4078 RVA: 0x000AEFDC File Offset: 0x000AD5DC
		void ICollection.CopyTo(Array array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (array.Rank != 1)
			{
				throw new ArgumentException(SR.Get("Collection_CopyTo_ArrayCannotBeMultidimensional"));
			}
			Type elementType = array.GetType().GetElementType();
			if (!elementType.IsAssignableFrom(typeof(FamilyTypeface)))
			{
				throw new ArgumentException(SR.Get("CannotConvertType", new object[]
				{
					typeof(FamilyTypeface),
					elementType
				}));
			}
			if (index >= array.Length)
			{
				throw new ArgumentException(SR.Get("Collection_CopyTo_IndexGreaterThanOrEqualToArrayLength", new object[]
				{
					"index",
					"array"
				}));
			}
			if (this._count > array.Length - index)
			{
				throw new ArgumentException(SR.Get("Collection_CopyTo_NumberOfElementsExceedsArrayLength", new object[]
				{
					index,
					"array"
				}));
			}
			if (this._count != 0)
			{
				Array.Copy(this._items, 0, array, index, this._count);
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000FEF RID: 4079 RVA: 0x000864F4 File Offset: 0x00084AF4
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000FF0 RID: 4080 RVA: 0x000AF0D7 File Offset: 0x000AD6D7
		object ICollection.SyncRoot
		{
			get
			{
				if (this._fontInfo == null)
				{
					return this;
				}
				return this._fontInfo;
			}
		}

		// Token: 0x06000FF1 RID: 4081 RVA: 0x000AF0EC File Offset: 0x000AD6EC
		public bool Remove(FontFamilyMap item)
		{
			this.VerifyChangeable();
			int num = this.FindItem(item);
			if (num >= 0)
			{
				this.RemoveAt(num);
				return true;
			}
			return false;
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000FF2 RID: 4082 RVA: 0x000AF115 File Offset: 0x000AD715
		public int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000FF3 RID: 4083 RVA: 0x000AF11D File Offset: 0x000AD71D
		public bool IsReadOnly
		{
			get
			{
				return this._fontInfo == null;
			}
		}

		// Token: 0x06000FF4 RID: 4084 RVA: 0x000AF128 File Offset: 0x000AD728
		public int IndexOf(FontFamilyMap item)
		{
			return this.FindItem(item);
		}

		// Token: 0x06000FF5 RID: 4085 RVA: 0x000AF131 File Offset: 0x000AD731
		public void Insert(int index, FontFamilyMap item)
		{
			this.InsertItem(index, item);
		}

		// Token: 0x06000FF6 RID: 4086 RVA: 0x000AF13C File Offset: 0x000AD73C
		public void RemoveAt(int index)
		{
			this.RemoveItem(index);
		}

		// Token: 0x1700021E RID: 542
		public FontFamilyMap this[int index]
		{
			get
			{
				this.RangeCheck(index);
				return this._items[index];
			}
			set
			{
				this.SetItem(index, value);
			}
		}

		// Token: 0x06000FF9 RID: 4089 RVA: 0x000AF160 File Offset: 0x000AD760
		int IList.Add(object value)
		{
			return this.InsertItem(this._count, this.ConvertValue(value));
		}

		// Token: 0x06000FFA RID: 4090 RVA: 0x000AF175 File Offset: 0x000AD775
		bool IList.Contains(object value)
		{
			return this.FindItem(value as FontFamilyMap) >= 0;
		}

		// Token: 0x06000FFB RID: 4091 RVA: 0x000AF189 File Offset: 0x000AD789
		int IList.IndexOf(object value)
		{
			return this.FindItem(value as FontFamilyMap);
		}

		// Token: 0x06000FFC RID: 4092 RVA: 0x000AF197 File Offset: 0x000AD797
		void IList.Insert(int index, object item)
		{
			this.InsertItem(index, this.ConvertValue(item));
		}

		// Token: 0x06000FFD RID: 4093 RVA: 0x000AF1A8 File Offset: 0x000AD7A8
		void IList.Remove(object value)
		{
			this.VerifyChangeable();
			int num = this.FindItem(value as FontFamilyMap);
			if (num >= 0)
			{
				this.RemoveItem(num);
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000FFE RID: 4094 RVA: 0x000AF1D3 File Offset: 0x000AD7D3
		bool IList.IsFixedSize
		{
			get
			{
				return this.IsReadOnly;
			}
		}

		// Token: 0x17000220 RID: 544
		object IList.this[int index]
		{
			get
			{
				this.RangeCheck(index);
				return this._items[index];
			}
			set
			{
				this.SetItem(index, this.ConvertValue(value));
			}
		}

		// Token: 0x06001001 RID: 4097 RVA: 0x000AF1EC File Offset: 0x000AD7EC
		private int InsertItem(int index, FontFamilyMap item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			this.VerifyChangeable();
			if (this._count + 1 >= 65535)
			{
				throw new InvalidOperationException(SR.Get("CompositeFont_TooManyFamilyMaps"));
			}
			if (index < 0 || index > this.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this._fontInfo.PrepareToAddFamilyMap(item);
			if (this._items == null)
			{
				this._items = new FontFamilyMap[8];
			}
			else if (this._count == this._items.Length)
			{
				FontFamilyMap[] array = new FontFamilyMap[this._count * 2];
				for (int i = 0; i < index; i++)
				{
					array[i] = this._items[i];
				}
				for (int j = index; j < this._count; j++)
				{
					array[j + 1] = this._items[j];
				}
				this._items = array;
			}
			else if (index < this._count)
			{
				for (int k = this._count - 1; k >= index; k--)
				{
					this._items[k + 1] = this._items[k];
				}
			}
			this._items[index] = item;
			this._count++;
			return index;
		}

		// Token: 0x06001002 RID: 4098 RVA: 0x000AF30C File Offset: 0x000AD90C
		private void SetItem(int index, FontFamilyMap item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			this.VerifyChangeable();
			this.RangeCheck(index);
			this._fontInfo.PrepareToAddFamilyMap(item);
			if (item.Language != this._items[index].Language)
			{
				this._fontInfo.InvalidateFamilyMapRanges();
			}
			this._items[index] = item;
		}

		// Token: 0x06001003 RID: 4099 RVA: 0x000AF369 File Offset: 0x000AD969
		private void ClearItems()
		{
			this.VerifyChangeable();
			this._fontInfo.InvalidateFamilyMapRanges();
			this._count = 0;
			this._items = null;
		}

		// Token: 0x06001004 RID: 4100 RVA: 0x000AF38C File Offset: 0x000AD98C
		private void RemoveItem(int index)
		{
			this.VerifyChangeable();
			this.RangeCheck(index);
			this._fontInfo.InvalidateFamilyMapRanges();
			this._count--;
			for (int i = index; i < this._count; i++)
			{
				this._items[i] = this._items[i + 1];
			}
			this._items[this._count] = null;
		}

		// Token: 0x06001005 RID: 4101 RVA: 0x000AF3F0 File Offset: 0x000AD9F0
		private int FindItem(FontFamilyMap item)
		{
			if (this._count != 0 && item != null)
			{
				for (int i = 0; i < this._count; i++)
				{
					if (this._items[i].Equals(item))
					{
						return i;
					}
				}
			}
			return -1;
		}

		// Token: 0x06001006 RID: 4102 RVA: 0x000AF42C File Offset: 0x000ADA2C
		private void RangeCheck(int index)
		{
			if (index < 0 || index >= this._count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
		}

		// Token: 0x06001007 RID: 4103 RVA: 0x000AF446 File Offset: 0x000ADA46
		private void VerifyChangeable()
		{
			if (this._fontInfo == null)
			{
				throw new NotSupportedException(SR.Get("General_ObjectIsReadOnly"));
			}
		}

		// Token: 0x06001008 RID: 4104 RVA: 0x000AF460 File Offset: 0x000ADA60
		private FontFamilyMap ConvertValue(object obj)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			FontFamilyMap fontFamilyMap = obj as FontFamilyMap;
			if (fontFamilyMap == null)
			{
				throw new ArgumentException(SR.Get("CannotConvertType", new object[]
				{
					obj.GetType(),
					typeof(FontFamilyMap)
				}));
			}
			return fontFamilyMap;
		}

		// Token: 0x04000B6E RID: 2926
		private const int InitialCapacity = 8;

		// Token: 0x04000B6F RID: 2927
		private CompositeFontInfo _fontInfo;

		// Token: 0x04000B70 RID: 2928
		private FontFamilyMap[] _items;

		// Token: 0x04000B71 RID: 2929
		private int _count;

		// Token: 0x02000639 RID: 1593
		private class Enumerator : IEnumerator<FontFamilyMap>, IEnumerator, IDisposable
		{
			// Token: 0x06003F79 RID: 16249 RVA: 0x0015F1EE File Offset: 0x0015D7EE
			internal Enumerator(FontFamilyMap[] items, int count)
			{
				this._items = items;
				this._count = count;
				this._index = -1;
				this._current = null;
			}

			// Token: 0x06003F7A RID: 16250 RVA: 0x0015F214 File Offset: 0x0015D814
			public bool MoveNext()
			{
				if (this._index < this._count)
				{
					this._index++;
					if (this._index < this._count)
					{
						this._current = this._items[this._index];
						return true;
					}
				}
				this._current = null;
				return false;
			}

			// Token: 0x06003F7B RID: 16251 RVA: 0x0015F268 File Offset: 0x0015D868
			void IEnumerator.Reset()
			{
				this._index = -1;
			}

			// Token: 0x17000DD7 RID: 3543
			// (get) Token: 0x06003F7C RID: 16252 RVA: 0x0015F271 File Offset: 0x0015D871
			public FontFamilyMap Current
			{
				get
				{
					return this._current;
				}
			}

			// Token: 0x17000DD8 RID: 3544
			// (get) Token: 0x06003F7D RID: 16253 RVA: 0x0015F279 File Offset: 0x0015D879
			object IEnumerator.Current
			{
				get
				{
					if (this._current == null)
					{
						throw new InvalidOperationException(SR.Get("Enumerator_VerifyContext"));
					}
					return this._current;
				}
			}

			// Token: 0x06003F7E RID: 16254 RVA: 0x00087B63 File Offset: 0x00086163
			public void Dispose()
			{
			}

			// Token: 0x040028A1 RID: 10401
			private FontFamilyMap[] _items;

			// Token: 0x040028A2 RID: 10402
			private int _count;

			// Token: 0x040028A3 RID: 10403
			private int _index;

			// Token: 0x040028A4 RID: 10404
			private FontFamilyMap _current;
		}
	}
}
