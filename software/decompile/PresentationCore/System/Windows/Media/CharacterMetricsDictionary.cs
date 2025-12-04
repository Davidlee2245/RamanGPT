using System;
using System.Collections;
using System.Collections.Generic;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x020002BB RID: 699
	public sealed class CharacterMetricsDictionary : IDictionary<int, CharacterMetrics>, ICollection<KeyValuePair<int, CharacterMetrics>>, IEnumerable<KeyValuePair<int, CharacterMetrics>>, IEnumerable, IDictionary, ICollection
	{
		// Token: 0x06001DF1 RID: 7665 RVA: 0x00084533 File Offset: 0x00082B33
		internal CharacterMetricsDictionary()
		{
		}

		// Token: 0x06001DF2 RID: 7666 RVA: 0x000E2AD9 File Offset: 0x000E10D9
		[CLSCompliant(false)]
		public IEnumerator<KeyValuePair<int, CharacterMetrics>> GetEnumerator()
		{
			return new CharacterMetricsDictionary.Enumerator(this);
		}

		// Token: 0x06001DF3 RID: 7667 RVA: 0x000E2AD9 File Offset: 0x000E10D9
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new CharacterMetricsDictionary.Enumerator(this);
		}

		// Token: 0x06001DF4 RID: 7668 RVA: 0x000E2AD9 File Offset: 0x000E10D9
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return new CharacterMetricsDictionary.Enumerator(this);
		}

		// Token: 0x06001DF5 RID: 7669 RVA: 0x000E2AE6 File Offset: 0x000E10E6
		public bool TryGetValue(int key, out CharacterMetrics value)
		{
			value = this.GetValue(key);
			return value != null;
		}

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x06001DF6 RID: 7670 RVA: 0x000E2AF6 File Offset: 0x000E10F6
		public int Count
		{
			get
			{
				if (this._count == 0)
				{
					this._count = this.CountValues();
				}
				return this._count;
			}
		}

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06001DF7 RID: 7671 RVA: 0x000864F4 File Offset: 0x00084AF4
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001DF8 RID: 7672 RVA: 0x000E2B12 File Offset: 0x000E1112
		[CLSCompliant(false)]
		public void Add(KeyValuePair<int, CharacterMetrics> item)
		{
			this.SetValue(item.Key, item.Value, true);
		}

		// Token: 0x06001DF9 RID: 7673 RVA: 0x000E2B29 File Offset: 0x000E1129
		public void Clear()
		{
			this._count = 0;
			this._pageTable = null;
		}

		// Token: 0x06001DFA RID: 7674 RVA: 0x000E2B39 File Offset: 0x000E1139
		[CLSCompliant(false)]
		public bool Contains(KeyValuePair<int, CharacterMetrics> item)
		{
			return item.Value != null && item.Value.Equals(this.GetValue(item.Key));
		}

		// Token: 0x06001DFB RID: 7675 RVA: 0x000E2B60 File Offset: 0x000E1160
		[CLSCompliant(false)]
		public void CopyTo(KeyValuePair<int, CharacterMetrics>[] array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (index >= array.Length)
			{
				throw new ArgumentException(SR.Get("Collection_CopyTo_IndexGreaterThanOrEqualToArrayLength", new object[]
				{
					"index",
					"array"
				}));
			}
			CharacterMetrics[][] pageTable = this._pageTable;
			if (pageTable != null)
			{
				int num = index;
				for (int i = 0; i < pageTable.Length; i++)
				{
					CharacterMetrics[] array2 = pageTable[i];
					if (array2 != null)
					{
						for (int j = 0; j < array2.Length; j++)
						{
							CharacterMetrics characterMetrics = array2[j];
							if (characterMetrics != null)
							{
								if (num >= array.Length)
								{
									throw new ArgumentException(SR.Get("Collection_CopyTo_NumberOfElementsExceedsArrayLength", new object[]
									{
										index,
										"array"
									}));
								}
								array[num++] = new KeyValuePair<int, CharacterMetrics>(i << 8 | j, characterMetrics);
							}
						}
					}
				}
			}
		}

		// Token: 0x06001DFC RID: 7676 RVA: 0x000E2C38 File Offset: 0x000E1238
		[CLSCompliant(false)]
		public bool Remove(KeyValuePair<int, CharacterMetrics> item)
		{
			return item.Value != null && this.RemoveValue(item.Key, item.Value);
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06001DFD RID: 7677 RVA: 0x000864F4 File Offset: 0x00084AF4
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06001DFE RID: 7678 RVA: 0x0008C1AE File Offset: 0x0008A7AE
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06001DFF RID: 7679 RVA: 0x000E2C5C File Offset: 0x000E125C
		void ICollection.CopyTo(Array array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (index >= array.Length)
			{
				throw new ArgumentException(SR.Get("Collection_CopyTo_IndexGreaterThanOrEqualToArrayLength", new object[]
				{
					"index",
					"array"
				}));
			}
			if (this.Count > array.Length - index)
			{
				throw new ArgumentException(SR.Get("Collection_CopyTo_NumberOfElementsExceedsArrayLength", new object[]
				{
					index,
					"array"
				}));
			}
			DictionaryEntry[] array2 = array as DictionaryEntry[];
			if (array2 != null)
			{
				using (IEnumerator<KeyValuePair<int, CharacterMetrics>> enumerator = this.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<int, CharacterMetrics> keyValuePair = enumerator.Current;
						array2[index++] = new DictionaryEntry(keyValuePair.Key, keyValuePair.Value);
					}
					return;
				}
			}
			if (array.Rank != 1)
			{
				throw new ArgumentException(SR.Get("Collection_CopyTo_ArrayCannotBeMultidimensional"));
			}
			Type elementType = array.GetType().GetElementType();
			if (!elementType.IsAssignableFrom(typeof(DictionaryEntry)))
			{
				throw new ArgumentException(SR.Get("CannotConvertType", new object[]
				{
					typeof(DictionaryEntry),
					elementType
				}));
			}
			foreach (KeyValuePair<int, CharacterMetrics> keyValuePair2 in this)
			{
				array.SetValue(new DictionaryEntry(keyValuePair2.Key, keyValuePair2.Value), index++);
			}
		}

		// Token: 0x06001E00 RID: 7680 RVA: 0x000E2E0C File Offset: 0x000E140C
		public void Add(int key, CharacterMetrics value)
		{
			this.SetValue(key, value, true);
		}

		// Token: 0x06001E01 RID: 7681 RVA: 0x000E2E17 File Offset: 0x000E1417
		public bool ContainsKey(int key)
		{
			return this.GetValue(key) != null;
		}

		// Token: 0x06001E02 RID: 7682 RVA: 0x000E2E23 File Offset: 0x000E1423
		public bool Remove(int key)
		{
			return this.RemoveValue(key, null);
		}

		// Token: 0x170005E8 RID: 1512
		public CharacterMetrics this[int key]
		{
			get
			{
				return this.GetValue(key);
			}
			set
			{
				this.SetValue(key, value, false);
			}
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06001E05 RID: 7685 RVA: 0x000E2E41 File Offset: 0x000E1441
		[CLSCompliant(false)]
		public ICollection<int> Keys
		{
			get
			{
				return this.GetKeys();
			}
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06001E06 RID: 7686 RVA: 0x000E2E49 File Offset: 0x000E1449
		[CLSCompliant(false)]
		public ICollection<CharacterMetrics> Values
		{
			get
			{
				return this.GetValues();
			}
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06001E07 RID: 7687 RVA: 0x000864F4 File Offset: 0x00084AF4
		bool IDictionary.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170005EC RID: 1516
		object IDictionary.this[object key]
		{
			get
			{
				if (!(key is int))
				{
					return null;
				}
				return this.GetValue((int)key);
			}
			set
			{
				this.SetValue(CharacterMetricsDictionary.ConvertKey(key), this.ConvertValue(value), false);
			}
		}

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x06001E0A RID: 7690 RVA: 0x000E2E41 File Offset: 0x000E1441
		ICollection IDictionary.Keys
		{
			get
			{
				return this.GetKeys();
			}
		}

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x06001E0B RID: 7691 RVA: 0x000E2E49 File Offset: 0x000E1449
		ICollection IDictionary.Values
		{
			get
			{
				return this.GetValues();
			}
		}

		// Token: 0x06001E0C RID: 7692 RVA: 0x000E2E69 File Offset: 0x000E1469
		void IDictionary.Add(object key, object value)
		{
			this.SetValue(CharacterMetricsDictionary.ConvertKey(key), this.ConvertValue(value), false);
		}

		// Token: 0x06001E0D RID: 7693 RVA: 0x000E2E7F File Offset: 0x000E147F
		bool IDictionary.Contains(object key)
		{
			return key is int && this.GetValue((int)key) != null;
		}

		// Token: 0x06001E0E RID: 7694 RVA: 0x000E2E9A File Offset: 0x000E149A
		void IDictionary.Remove(object key)
		{
			if (key is int)
			{
				this.RemoveValue((int)key, null);
			}
		}

		// Token: 0x06001E0F RID: 7695 RVA: 0x000E2EB2 File Offset: 0x000E14B2
		internal CharacterMetrics[] GetPage(int i)
		{
			if (this._pageTable == null)
			{
				return null;
			}
			return this._pageTable[i];
		}

		// Token: 0x06001E10 RID: 7696 RVA: 0x000E2EC8 File Offset: 0x000E14C8
		private CharacterMetrics[] GetPageFromUnicodeScalar(int unicodeScalar)
		{
			int num = unicodeScalar >> 8;
			CharacterMetrics[] array;
			if (this._pageTable != null)
			{
				array = this._pageTable[num];
				if (array == null)
				{
					array = (this._pageTable[num] = new CharacterMetrics[256]);
				}
			}
			else
			{
				this._pageTable = new CharacterMetrics[256][];
				array = (this._pageTable[num] = new CharacterMetrics[256]);
			}
			return array;
		}

		// Token: 0x06001E11 RID: 7697 RVA: 0x000E2F28 File Offset: 0x000E1528
		private void SetValue(int key, CharacterMetrics value, bool failIfExists)
		{
			if (key < 0 || key > 65535)
			{
				throw new ArgumentOutOfRangeException(SR.Get("CodePointOutOfRange", new object[]
				{
					key
				}));
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			CharacterMetrics[] pageFromUnicodeScalar = this.GetPageFromUnicodeScalar(key);
			int num = key & 255;
			if (failIfExists && pageFromUnicodeScalar[num] != null)
			{
				throw new ArgumentException(SR.Get("CollectionDuplicateKey", new object[]
				{
					key
				}));
			}
			pageFromUnicodeScalar[num] = value;
			this._count = 0;
		}

		// Token: 0x06001E12 RID: 7698 RVA: 0x000E2FB0 File Offset: 0x000E15B0
		internal CharacterMetrics GetValue(int key)
		{
			CharacterMetrics result = null;
			if (key >= 0 && key <= 1114111 && this._pageTable != null)
			{
				CharacterMetrics[] array = this._pageTable[key >> 8];
				if (array != null)
				{
					result = array[key & 255];
				}
			}
			return result;
		}

		// Token: 0x06001E13 RID: 7699 RVA: 0x000E2FEC File Offset: 0x000E15EC
		private bool RemoveValue(int key, CharacterMetrics value)
		{
			if (key >= 0 && key <= 1114111 && this._pageTable != null)
			{
				CharacterMetrics[] array = this._pageTable[key >> 8];
				if (array != null)
				{
					int num = key & 255;
					CharacterMetrics characterMetrics = array[num];
					if (characterMetrics != null && (value == null || characterMetrics.Equals(value)))
					{
						array[num] = null;
						this._count = 0;
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06001E14 RID: 7700 RVA: 0x000E3044 File Offset: 0x000E1644
		private CharacterMetrics GetNextValue(ref int unicodeScalar)
		{
			CharacterMetrics[][] pageTable = this._pageTable;
			if (pageTable != null)
			{
				int i = unicodeScalar + 1 & 255;
				for (int j = unicodeScalar + 1 >> 8; j < 256; j++)
				{
					CharacterMetrics[] array = pageTable[j];
					if (array != null)
					{
						while (i < 256)
						{
							CharacterMetrics characterMetrics = array[i];
							if (characterMetrics != null)
							{
								unicodeScalar = (j << 8 | i);
								return characterMetrics;
							}
							i++;
						}
						i = 0;
					}
				}
			}
			unicodeScalar = int.MaxValue;
			return null;
		}

		// Token: 0x06001E15 RID: 7701 RVA: 0x000E30B0 File Offset: 0x000E16B0
		private int CountValues()
		{
			int num = 0;
			CharacterMetrics[][] pageTable = this._pageTable;
			if (pageTable != null)
			{
				foreach (CharacterMetrics[] array in pageTable)
				{
					if (array != null)
					{
						for (int j = 0; j < array.Length; j++)
						{
							if (array[j] != null)
							{
								num++;
							}
						}
					}
				}
			}
			return num;
		}

		// Token: 0x06001E16 RID: 7702 RVA: 0x000E30FC File Offset: 0x000E16FC
		private int[] GetKeys()
		{
			int[] array = new int[this.Count];
			int num = 0;
			foreach (KeyValuePair<int, CharacterMetrics> keyValuePair in this)
			{
				array[num++] = keyValuePair.Key;
			}
			return array;
		}

		// Token: 0x06001E17 RID: 7703 RVA: 0x000E315C File Offset: 0x000E175C
		private CharacterMetrics[] GetValues()
		{
			CharacterMetrics[] array = new CharacterMetrics[this.Count];
			int num = 0;
			foreach (KeyValuePair<int, CharacterMetrics> keyValuePair in this)
			{
				array[num++] = keyValuePair.Value;
			}
			return array;
		}

		// Token: 0x06001E18 RID: 7704 RVA: 0x000E31BC File Offset: 0x000E17BC
		internal static int ConvertKey(object key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			string text = key as string;
			int num2;
			if (text != null)
			{
				int num = 0;
				if (!FontFamilyMap.ParseHexNumber(text, ref num, out num2) || num < text.Length)
				{
					throw new ArgumentException(SR.Get("CannotConvertStringToType", new object[]
					{
						text,
						"int"
					}), "key");
				}
			}
			else
			{
				if (!(key is int))
				{
					throw new ArgumentException(SR.Get("CannotConvertType", new object[]
					{
						key.GetType(),
						"int"
					}), "key");
				}
				num2 = (int)key;
			}
			if (num2 < 0 || num2 > 1114111)
			{
				throw new ArgumentException(SR.Get("CodePointOutOfRange", new object[]
				{
					num2
				}), "key");
			}
			return num2;
		}

		// Token: 0x06001E19 RID: 7705 RVA: 0x000E3290 File Offset: 0x000E1890
		private CharacterMetrics ConvertValue(object value)
		{
			CharacterMetrics characterMetrics = value as CharacterMetrics;
			if (characterMetrics != null)
			{
				return characterMetrics;
			}
			if (value != null)
			{
				throw new ArgumentException(SR.Get("CannotConvertType", new object[]
				{
					typeof(CharacterMetrics),
					value.GetType()
				}));
			}
			throw new ArgumentNullException("value");
		}

		// Token: 0x04001448 RID: 5192
		internal const int LastDeviceFontCharacterCode = 65535;

		// Token: 0x04001449 RID: 5193
		internal const int PageShift = 8;

		// Token: 0x0400144A RID: 5194
		internal const int PageSize = 256;

		// Token: 0x0400144B RID: 5195
		internal const int PageMask = 255;

		// Token: 0x0400144C RID: 5196
		internal const int PageCount = 256;

		// Token: 0x0400144D RID: 5197
		private CharacterMetrics[][] _pageTable;

		// Token: 0x0400144E RID: 5198
		private int _count;

		// Token: 0x02000606 RID: 1542
		private struct Enumerator : IDictionaryEnumerator, IEnumerator, IEnumerator<KeyValuePair<int, CharacterMetrics>>, IDisposable
		{
			// Token: 0x06003D35 RID: 15669 RVA: 0x0015862D File Offset: 0x00156C2D
			internal Enumerator(CharacterMetricsDictionary dictionary)
			{
				this._dictionary = dictionary;
				this._unicodeScalar = -1;
				this._value = null;
			}

			// Token: 0x06003D36 RID: 15670 RVA: 0x00087B63 File Offset: 0x00086163
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06003D37 RID: 15671 RVA: 0x00158644 File Offset: 0x00156C44
			public bool MoveNext()
			{
				if (this._unicodeScalar < 2147483647)
				{
					this._value = this._dictionary.GetNextValue(ref this._unicodeScalar);
				}
				return this._value != null;
			}

			// Token: 0x06003D38 RID: 15672 RVA: 0x00158673 File Offset: 0x00156C73
			void IEnumerator.Reset()
			{
				this._unicodeScalar = -1;
			}

			// Token: 0x17000D60 RID: 3424
			// (get) Token: 0x06003D39 RID: 15673 RVA: 0x0015867C File Offset: 0x00156C7C
			object IEnumerator.Current
			{
				get
				{
					KeyValuePair<int, CharacterMetrics> currentEntry = this.GetCurrentEntry();
					return new DictionaryEntry(currentEntry.Key, currentEntry.Value);
				}
			}

			// Token: 0x17000D61 RID: 3425
			// (get) Token: 0x06003D3A RID: 15674 RVA: 0x001586AD File Offset: 0x00156CAD
			public KeyValuePair<int, CharacterMetrics> Current
			{
				get
				{
					return new KeyValuePair<int, CharacterMetrics>(this._unicodeScalar, this._value);
				}
			}

			// Token: 0x06003D3B RID: 15675 RVA: 0x001586C0 File Offset: 0x00156CC0
			private KeyValuePair<int, CharacterMetrics> GetCurrentEntry()
			{
				if (this._value != null)
				{
					return new KeyValuePair<int, CharacterMetrics>(this._unicodeScalar, this._value);
				}
				throw new InvalidOperationException(SR.Get("Enumerator_VerifyContext"));
			}

			// Token: 0x17000D62 RID: 3426
			// (get) Token: 0x06003D3C RID: 15676 RVA: 0x001586EC File Offset: 0x00156CEC
			DictionaryEntry IDictionaryEnumerator.Entry
			{
				get
				{
					KeyValuePair<int, CharacterMetrics> currentEntry = this.GetCurrentEntry();
					return new DictionaryEntry(currentEntry.Key, currentEntry.Value);
				}
			}

			// Token: 0x17000D63 RID: 3427
			// (get) Token: 0x06003D3D RID: 15677 RVA: 0x00158718 File Offset: 0x00156D18
			object IDictionaryEnumerator.Key
			{
				get
				{
					return this.GetCurrentEntry().Key;
				}
			}

			// Token: 0x17000D64 RID: 3428
			// (get) Token: 0x06003D3E RID: 15678 RVA: 0x00158738 File Offset: 0x00156D38
			object IDictionaryEnumerator.Value
			{
				get
				{
					return this.GetCurrentEntry().Value;
				}
			}

			// Token: 0x040027C9 RID: 10185
			private CharacterMetricsDictionary _dictionary;

			// Token: 0x040027CA RID: 10186
			private int _unicodeScalar;

			// Token: 0x040027CB RID: 10187
			private CharacterMetrics _value;
		}
	}
}
