using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace System.Xml.Schema
{
	// Token: 0x02000395 RID: 917
	[Nullable(0)]
	[NullableContext(1)]
	public class XmlSchemaObjectTable
	{
		// Token: 0x060024DD RID: 9437 RVA: 0x00127416 File Offset: 0x00126016
		internal XmlSchemaObjectTable()
		{
		}

		// Token: 0x060024DE RID: 9438 RVA: 0x00127434 File Offset: 0x00126034
		internal void Add(XmlQualifiedName name, XmlSchemaObject value)
		{
			this._table.Add(name, value);
			this._entries.Add(new XmlSchemaObjectTable.XmlSchemaObjectEntry(name, value));
		}

		// Token: 0x060024DF RID: 9439 RVA: 0x00127458 File Offset: 0x00126058
		internal void Insert(XmlQualifiedName name, XmlSchemaObject value)
		{
			XmlSchemaObject xso = null;
			if (this._table.TryGetValue(name, out xso))
			{
				this._table[name] = value;
				int index = this.FindIndexByValue(xso);
				this._entries[index] = new XmlSchemaObjectTable.XmlSchemaObjectEntry(name, value);
				return;
			}
			this.Add(name, value);
		}

		// Token: 0x060024E0 RID: 9440 RVA: 0x001274A8 File Offset: 0x001260A8
		internal void Replace(XmlQualifiedName name, XmlSchemaObject value)
		{
			XmlSchemaObject xso;
			if (this._table.TryGetValue(name, out xso))
			{
				this._table[name] = value;
				int index = this.FindIndexByValue(xso);
				this._entries[index] = new XmlSchemaObjectTable.XmlSchemaObjectEntry(name, value);
			}
		}

		// Token: 0x060024E1 RID: 9441 RVA: 0x001274ED File Offset: 0x001260ED
		internal void Clear()
		{
			this._table.Clear();
			this._entries.Clear();
		}

		// Token: 0x060024E2 RID: 9442 RVA: 0x00127508 File Offset: 0x00126108
		internal void Remove(XmlQualifiedName name)
		{
			XmlSchemaObject xso;
			if (this._table.TryGetValue(name, out xso))
			{
				this._table.Remove(name);
				int index = this.FindIndexByValue(xso);
				this._entries.RemoveAt(index);
			}
		}

		// Token: 0x060024E3 RID: 9443 RVA: 0x00127548 File Offset: 0x00126148
		private int FindIndexByValue(XmlSchemaObject xso)
		{
			for (int i = 0; i < this._entries.Count; i++)
			{
				if (this._entries[i].xso == xso)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x17000B58 RID: 2904
		// (get) Token: 0x060024E4 RID: 9444 RVA: 0x00127582 File Offset: 0x00126182
		public int Count
		{
			get
			{
				return this._table.Count;
			}
		}

		// Token: 0x060024E5 RID: 9445 RVA: 0x0012758F File Offset: 0x0012618F
		public bool Contains(XmlQualifiedName name)
		{
			return this._table.ContainsKey(name);
		}

		// Token: 0x17000B59 RID: 2905
		[Nullable(2)]
		public XmlSchemaObject this[XmlQualifiedName name]
		{
			[return: Nullable(2)]
			get
			{
				XmlSchemaObject result;
				if (this._table.TryGetValue(name, out result))
				{
					return result;
				}
				return null;
			}
		}

		// Token: 0x17000B5A RID: 2906
		// (get) Token: 0x060024E7 RID: 9447 RVA: 0x001275C0 File Offset: 0x001261C0
		public ICollection Names
		{
			get
			{
				return new XmlSchemaObjectTable.NamesCollection(this._entries, this._table.Count);
			}
		}

		// Token: 0x17000B5B RID: 2907
		// (get) Token: 0x060024E8 RID: 9448 RVA: 0x001275D8 File Offset: 0x001261D8
		public ICollection Values
		{
			get
			{
				return new XmlSchemaObjectTable.ValuesCollection(this._entries, this._table.Count);
			}
		}

		// Token: 0x060024E9 RID: 9449 RVA: 0x001275F0 File Offset: 0x001261F0
		public IDictionaryEnumerator GetEnumerator()
		{
			return new XmlSchemaObjectTable.XSODictionaryEnumerator(this._entries, this._table.Count, XmlSchemaObjectTable.EnumeratorType.DictionaryEntry);
		}

		// Token: 0x0400141D RID: 5149
		private readonly Dictionary<XmlQualifiedName, XmlSchemaObject> _table = new Dictionary<XmlQualifiedName, XmlSchemaObject>();

		// Token: 0x0400141E RID: 5150
		private readonly List<XmlSchemaObjectTable.XmlSchemaObjectEntry> _entries = new List<XmlSchemaObjectTable.XmlSchemaObjectEntry>();

		// Token: 0x02000396 RID: 918
		internal enum EnumeratorType
		{
			// Token: 0x04001420 RID: 5152
			Keys,
			// Token: 0x04001421 RID: 5153
			Values,
			// Token: 0x04001422 RID: 5154
			DictionaryEntry
		}

		// Token: 0x02000397 RID: 919
		internal struct XmlSchemaObjectEntry
		{
			// Token: 0x060024EA RID: 9450 RVA: 0x00127609 File Offset: 0x00126209
			public XmlSchemaObjectEntry(XmlQualifiedName name, XmlSchemaObject value)
			{
				this.qname = name;
				this.xso = value;
			}

			// Token: 0x04001423 RID: 5155
			internal XmlQualifiedName qname;

			// Token: 0x04001424 RID: 5156
			internal XmlSchemaObject xso;
		}

		// Token: 0x02000398 RID: 920
		internal class NamesCollection : ICollection, IEnumerable
		{
			// Token: 0x060024EB RID: 9451 RVA: 0x00127619 File Offset: 0x00126219
			internal NamesCollection(List<XmlSchemaObjectTable.XmlSchemaObjectEntry> entries, int size)
			{
				this._entries = entries;
				this._size = size;
			}

			// Token: 0x17000B5C RID: 2908
			// (get) Token: 0x060024EC RID: 9452 RVA: 0x0012762F File Offset: 0x0012622F
			public int Count
			{
				get
				{
					return this._size;
				}
			}

			// Token: 0x17000B5D RID: 2909
			// (get) Token: 0x060024ED RID: 9453 RVA: 0x00127637 File Offset: 0x00126237
			public object SyncRoot
			{
				get
				{
					return ((ICollection)this._entries).SyncRoot;
				}
			}

			// Token: 0x17000B5E RID: 2910
			// (get) Token: 0x060024EE RID: 9454 RVA: 0x00127644 File Offset: 0x00126244
			public bool IsSynchronized
			{
				get
				{
					return ((ICollection)this._entries).IsSynchronized;
				}
			}

			// Token: 0x060024EF RID: 9455 RVA: 0x00127654 File Offset: 0x00126254
			public void CopyTo(Array array, int arrayIndex)
			{
				if (array == null)
				{
					throw new ArgumentNullException("array");
				}
				if (arrayIndex < 0)
				{
					throw new ArgumentOutOfRangeException("arrayIndex");
				}
				for (int i = 0; i < this._size; i++)
				{
					array.SetValue(this._entries[i].qname, arrayIndex++);
				}
			}

			// Token: 0x060024F0 RID: 9456 RVA: 0x001276AC File Offset: 0x001262AC
			public IEnumerator GetEnumerator()
			{
				return new XmlSchemaObjectTable.XSOEnumerator(this._entries, this._size, XmlSchemaObjectTable.EnumeratorType.Keys);
			}

			// Token: 0x04001425 RID: 5157
			private readonly List<XmlSchemaObjectTable.XmlSchemaObjectEntry> _entries;

			// Token: 0x04001426 RID: 5158
			private readonly int _size;
		}

		// Token: 0x02000399 RID: 921
		internal class ValuesCollection : ICollection, IEnumerable
		{
			// Token: 0x060024F1 RID: 9457 RVA: 0x001276C0 File Offset: 0x001262C0
			internal ValuesCollection(List<XmlSchemaObjectTable.XmlSchemaObjectEntry> entries, int size)
			{
				this._entries = entries;
				this._size = size;
			}

			// Token: 0x17000B5F RID: 2911
			// (get) Token: 0x060024F2 RID: 9458 RVA: 0x001276D6 File Offset: 0x001262D6
			public int Count
			{
				get
				{
					return this._size;
				}
			}

			// Token: 0x17000B60 RID: 2912
			// (get) Token: 0x060024F3 RID: 9459 RVA: 0x001276DE File Offset: 0x001262DE
			public object SyncRoot
			{
				get
				{
					return ((ICollection)this._entries).SyncRoot;
				}
			}

			// Token: 0x17000B61 RID: 2913
			// (get) Token: 0x060024F4 RID: 9460 RVA: 0x001276EB File Offset: 0x001262EB
			public bool IsSynchronized
			{
				get
				{
					return ((ICollection)this._entries).IsSynchronized;
				}
			}

			// Token: 0x060024F5 RID: 9461 RVA: 0x001276F8 File Offset: 0x001262F8
			public void CopyTo(Array array, int arrayIndex)
			{
				if (array == null)
				{
					throw new ArgumentNullException("array");
				}
				if (arrayIndex < 0)
				{
					throw new ArgumentOutOfRangeException("arrayIndex");
				}
				for (int i = 0; i < this._size; i++)
				{
					array.SetValue(this._entries[i].xso, arrayIndex++);
				}
			}

			// Token: 0x060024F6 RID: 9462 RVA: 0x00127750 File Offset: 0x00126350
			public IEnumerator GetEnumerator()
			{
				return new XmlSchemaObjectTable.XSOEnumerator(this._entries, this._size, XmlSchemaObjectTable.EnumeratorType.Values);
			}

			// Token: 0x04001427 RID: 5159
			private readonly List<XmlSchemaObjectTable.XmlSchemaObjectEntry> _entries;

			// Token: 0x04001428 RID: 5160
			private readonly int _size;
		}

		// Token: 0x0200039A RID: 922
		internal class XSOEnumerator : IEnumerator
		{
			// Token: 0x060024F7 RID: 9463 RVA: 0x00127764 File Offset: 0x00126364
			internal XSOEnumerator(List<XmlSchemaObjectTable.XmlSchemaObjectEntry> entries, int size, XmlSchemaObjectTable.EnumeratorType enumType)
			{
				this._entries = entries;
				this.size = size;
				this._enumType = enumType;
				this.currentIndex = -1;
			}

			// Token: 0x17000B62 RID: 2914
			// (get) Token: 0x060024F8 RID: 9464 RVA: 0x00127788 File Offset: 0x00126388
			public object Current
			{
				get
				{
					if (this.currentIndex == -1)
					{
						throw new InvalidOperationException(SR.Format(SR.Sch_EnumNotStarted, string.Empty));
					}
					if (this.currentIndex >= this.size)
					{
						throw new InvalidOperationException(SR.Format(SR.Sch_EnumFinished, string.Empty));
					}
					switch (this._enumType)
					{
					case XmlSchemaObjectTable.EnumeratorType.Keys:
						return this.currentKey;
					case XmlSchemaObjectTable.EnumeratorType.Values:
						return this.currentValue;
					case XmlSchemaObjectTable.EnumeratorType.DictionaryEntry:
						return new DictionaryEntry(this.currentKey, this.currentValue);
					default:
						return null;
					}
				}
			}

			// Token: 0x060024F9 RID: 9465 RVA: 0x00127818 File Offset: 0x00126418
			public bool MoveNext()
			{
				if (this.currentIndex >= this.size - 1)
				{
					this.currentValue = null;
					this.currentKey = null;
					return false;
				}
				this.currentIndex++;
				this.currentValue = this._entries[this.currentIndex].xso;
				this.currentKey = this._entries[this.currentIndex].qname;
				return true;
			}

			// Token: 0x060024FA RID: 9466 RVA: 0x0012788C File Offset: 0x0012648C
			public void Reset()
			{
				this.currentIndex = -1;
				this.currentValue = null;
				this.currentKey = null;
			}

			// Token: 0x04001429 RID: 5161
			private readonly List<XmlSchemaObjectTable.XmlSchemaObjectEntry> _entries;

			// Token: 0x0400142A RID: 5162
			private readonly XmlSchemaObjectTable.EnumeratorType _enumType;

			// Token: 0x0400142B RID: 5163
			protected int currentIndex;

			// Token: 0x0400142C RID: 5164
			protected int size;

			// Token: 0x0400142D RID: 5165
			protected XmlQualifiedName currentKey;

			// Token: 0x0400142E RID: 5166
			protected XmlSchemaObject currentValue;
		}

		// Token: 0x0200039B RID: 923
		internal class XSODictionaryEnumerator : XmlSchemaObjectTable.XSOEnumerator, IDictionaryEnumerator, IEnumerator
		{
			// Token: 0x060024FB RID: 9467 RVA: 0x001278A3 File Offset: 0x001264A3
			internal XSODictionaryEnumerator(List<XmlSchemaObjectTable.XmlSchemaObjectEntry> entries, int size, XmlSchemaObjectTable.EnumeratorType enumType) : base(entries, size, enumType)
			{
			}

			// Token: 0x17000B63 RID: 2915
			// (get) Token: 0x060024FC RID: 9468 RVA: 0x001278B0 File Offset: 0x001264B0
			public DictionaryEntry Entry
			{
				get
				{
					if (this.currentIndex == -1)
					{
						throw new InvalidOperationException(SR.Format(SR.Sch_EnumNotStarted, string.Empty));
					}
					if (this.currentIndex >= this.size)
					{
						throw new InvalidOperationException(SR.Format(SR.Sch_EnumFinished, string.Empty));
					}
					return new DictionaryEntry(this.currentKey, this.currentValue);
				}
			}

			// Token: 0x17000B64 RID: 2916
			// (get) Token: 0x060024FD RID: 9469 RVA: 0x00127910 File Offset: 0x00126510
			public object Key
			{
				get
				{
					if (this.currentIndex == -1)
					{
						throw new InvalidOperationException(SR.Format(SR.Sch_EnumNotStarted, string.Empty));
					}
					if (this.currentIndex >= this.size)
					{
						throw new InvalidOperationException(SR.Format(SR.Sch_EnumFinished, string.Empty));
					}
					return this.currentKey;
				}
			}

			// Token: 0x17000B65 RID: 2917
			// (get) Token: 0x060024FE RID: 9470 RVA: 0x00127964 File Offset: 0x00126564
			public object Value
			{
				get
				{
					if (this.currentIndex == -1)
					{
						throw new InvalidOperationException(SR.Format(SR.Sch_EnumNotStarted, string.Empty));
					}
					if (this.currentIndex >= this.size)
					{
						throw new InvalidOperationException(SR.Format(SR.Sch_EnumFinished, string.Empty));
					}
					return this.currentValue;
				}
			}
		}
	}
}
