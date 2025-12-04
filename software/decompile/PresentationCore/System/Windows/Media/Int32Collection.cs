using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Markup;
using System.Windows.Media.Converters;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.Windows.Media
{
	// Token: 0x020001CA RID: 458
	[ValueSerializer(typeof(Int32CollectionValueSerializer))]
	[TypeConverter(typeof(Int32CollectionConverter))]
	public sealed class Int32Collection : Freezable, IFormattable, IList, ICollection, IEnumerable, IList<int>, ICollection<int>, IEnumerable<int>
	{
		// Token: 0x06001654 RID: 5716 RVA: 0x000C63C8 File Offset: 0x000C49C8
		public new Int32Collection Clone()
		{
			return (Int32Collection)base.Clone();
		}

		// Token: 0x06001655 RID: 5717 RVA: 0x000C63D5 File Offset: 0x000C49D5
		public new Int32Collection CloneCurrentValue()
		{
			return (Int32Collection)base.CloneCurrentValue();
		}

		// Token: 0x06001656 RID: 5718 RVA: 0x000C63E2 File Offset: 0x000C49E2
		public void Add(int value)
		{
			this.AddHelper(value);
		}

		// Token: 0x06001657 RID: 5719 RVA: 0x000C63EC File Offset: 0x000C49EC
		public void Clear()
		{
			base.WritePreamble();
			this._collection.Clear();
			this._version += 1U;
			base.WritePostscript();
		}

		// Token: 0x06001658 RID: 5720 RVA: 0x000C6413 File Offset: 0x000C4A13
		public bool Contains(int value)
		{
			base.ReadPreamble();
			return this._collection.Contains(value);
		}

		// Token: 0x06001659 RID: 5721 RVA: 0x000C6427 File Offset: 0x000C4A27
		public int IndexOf(int value)
		{
			base.ReadPreamble();
			return this._collection.IndexOf(value);
		}

		// Token: 0x0600165A RID: 5722 RVA: 0x000C643B File Offset: 0x000C4A3B
		public void Insert(int index, int value)
		{
			base.WritePreamble();
			this._collection.Insert(index, value);
			this._version += 1U;
			base.WritePostscript();
		}

		// Token: 0x0600165B RID: 5723 RVA: 0x000C6464 File Offset: 0x000C4A64
		public bool Remove(int value)
		{
			base.WritePreamble();
			int num = this.IndexOf(value);
			if (num >= 0)
			{
				this._collection.RemoveAt(num);
				this._version += 1U;
				base.WritePostscript();
				return true;
			}
			return false;
		}

		// Token: 0x0600165C RID: 5724 RVA: 0x000C64A6 File Offset: 0x000C4AA6
		public void RemoveAt(int index)
		{
			this.RemoveAtWithoutFiringPublicEvents(index);
			base.WritePostscript();
		}

		// Token: 0x0600165D RID: 5725 RVA: 0x000C64B5 File Offset: 0x000C4AB5
		internal void RemoveAtWithoutFiringPublicEvents(int index)
		{
			base.WritePreamble();
			this._collection.RemoveAt(index);
			this._version += 1U;
		}

		// Token: 0x170003A0 RID: 928
		public int this[int index]
		{
			get
			{
				base.ReadPreamble();
				return this._collection[index];
			}
			set
			{
				base.WritePreamble();
				this._collection[index] = value;
				this._version += 1U;
				base.WritePostscript();
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06001660 RID: 5728 RVA: 0x000C6514 File Offset: 0x000C4B14
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._collection.Count;
			}
		}

		// Token: 0x06001661 RID: 5729 RVA: 0x000C6528 File Offset: 0x000C4B28
		public void CopyTo(int[] array, int index)
		{
			base.ReadPreamble();
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (index < 0 || index + this._collection.Count > array.Length)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this._collection.CopyTo(array, index);
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06001662 RID: 5730 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool ICollection<int>.IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x06001663 RID: 5731 RVA: 0x000C6577 File Offset: 0x000C4B77
		public Int32Collection.Enumerator GetEnumerator()
		{
			base.ReadPreamble();
			return new Int32Collection.Enumerator(this);
		}

		// Token: 0x06001664 RID: 5732 RVA: 0x000C6585 File Offset: 0x000C4B85
		IEnumerator<int> IEnumerable<int>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06001665 RID: 5733 RVA: 0x000C6592 File Offset: 0x000C4B92
		bool IList.IsReadOnly
		{
			get
			{
				return ((ICollection<int>)this).IsReadOnly;
			}
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06001666 RID: 5734 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool IList.IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x170003A5 RID: 933
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				this[index] = this.Cast(value);
			}
		}

		// Token: 0x06001669 RID: 5737 RVA: 0x000C65B8 File Offset: 0x000C4BB8
		int IList.Add(object value)
		{
			return this.AddHelper(this.Cast(value));
		}

		// Token: 0x0600166A RID: 5738 RVA: 0x000C65C7 File Offset: 0x000C4BC7
		bool IList.Contains(object value)
		{
			return value is int && this.Contains((int)value);
		}

		// Token: 0x0600166B RID: 5739 RVA: 0x000C65DF File Offset: 0x000C4BDF
		int IList.IndexOf(object value)
		{
			if (value is int)
			{
				return this.IndexOf((int)value);
			}
			return -1;
		}

		// Token: 0x0600166C RID: 5740 RVA: 0x000C65F7 File Offset: 0x000C4BF7
		void IList.Insert(int index, object value)
		{
			this.Insert(index, this.Cast(value));
		}

		// Token: 0x0600166D RID: 5741 RVA: 0x000C6607 File Offset: 0x000C4C07
		void IList.Remove(object value)
		{
			if (value is int)
			{
				this.Remove((int)value);
			}
		}

		// Token: 0x0600166E RID: 5742 RVA: 0x000C6620 File Offset: 0x000C4C20
		void ICollection.CopyTo(Array array, int index)
		{
			base.ReadPreamble();
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (index < 0 || index + this._collection.Count > array.Length)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (array.Rank != 1)
			{
				throw new ArgumentException(SR.Get("Collection_BadRank"));
			}
			try
			{
				int count = this._collection.Count;
				for (int i = 0; i < count; i++)
				{
					array.SetValue(this._collection[i], index + i);
				}
			}
			catch (InvalidCastException innerException)
			{
				throw new ArgumentException(SR.Get("Collection_BadDestArray", new object[]
				{
					base.GetType().Name
				}), innerException);
			}
		}

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x0600166F RID: 5743 RVA: 0x000AA610 File Offset: 0x000A8C10
		bool ICollection.IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06001670 RID: 5744 RVA: 0x000AA62B File Offset: 0x000A8C2B
		object ICollection.SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return this;
			}
		}

		// Token: 0x06001671 RID: 5745 RVA: 0x000C6585 File Offset: 0x000C4B85
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06001672 RID: 5746 RVA: 0x000C66EC File Offset: 0x000C4CEC
		internal static Int32Collection Empty
		{
			get
			{
				if (Int32Collection.s_empty == null)
				{
					Int32Collection int32Collection = new Int32Collection();
					int32Collection.Freeze();
					Int32Collection.s_empty = int32Collection;
				}
				return Int32Collection.s_empty;
			}
		}

		// Token: 0x06001673 RID: 5747 RVA: 0x000C670A File Offset: 0x000C4D0A
		internal int Internal_GetItem(int i)
		{
			return this._collection[i];
		}

		// Token: 0x06001674 RID: 5748 RVA: 0x000C6718 File Offset: 0x000C4D18
		private int Cast(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is int))
			{
				throw new ArgumentException(SR.Get("Collection_BadType", new object[]
				{
					base.GetType().Name,
					value.GetType().Name,
					"int"
				}));
			}
			return (int)value;
		}

		// Token: 0x06001675 RID: 5749 RVA: 0x000C677B File Offset: 0x000C4D7B
		private int AddHelper(int value)
		{
			int result = this.AddWithoutFiringPublicEvents(value);
			base.WritePostscript();
			return result;
		}

		// Token: 0x06001676 RID: 5750 RVA: 0x000C678A File Offset: 0x000C4D8A
		internal int AddWithoutFiringPublicEvents(int value)
		{
			base.WritePreamble();
			int result = this._collection.Add(value);
			this._version += 1U;
			return result;
		}

		// Token: 0x06001677 RID: 5751 RVA: 0x000C67AC File Offset: 0x000C4DAC
		protected override Freezable CreateInstanceCore()
		{
			return new Int32Collection();
		}

		// Token: 0x06001678 RID: 5752 RVA: 0x000C67B4 File Offset: 0x000C4DB4
		protected override void CloneCore(Freezable source)
		{
			Int32Collection int32Collection = (Int32Collection)source;
			base.CloneCore(source);
			int count = int32Collection._collection.Count;
			this._collection = new FrugalStructList<int>(count);
			for (int i = 0; i < count; i++)
			{
				this._collection.Add(int32Collection._collection[i]);
			}
		}

		// Token: 0x06001679 RID: 5753 RVA: 0x000C680C File Offset: 0x000C4E0C
		protected override void CloneCurrentValueCore(Freezable source)
		{
			Int32Collection int32Collection = (Int32Collection)source;
			base.CloneCurrentValueCore(source);
			int count = int32Collection._collection.Count;
			this._collection = new FrugalStructList<int>(count);
			for (int i = 0; i < count; i++)
			{
				this._collection.Add(int32Collection._collection[i]);
			}
		}

		// Token: 0x0600167A RID: 5754 RVA: 0x000C6864 File Offset: 0x000C4E64
		protected override void GetAsFrozenCore(Freezable source)
		{
			Int32Collection int32Collection = (Int32Collection)source;
			base.GetAsFrozenCore(source);
			int count = int32Collection._collection.Count;
			this._collection = new FrugalStructList<int>(count);
			for (int i = 0; i < count; i++)
			{
				this._collection.Add(int32Collection._collection[i]);
			}
		}

		// Token: 0x0600167B RID: 5755 RVA: 0x000C68BC File Offset: 0x000C4EBC
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			Int32Collection int32Collection = (Int32Collection)source;
			base.GetCurrentValueAsFrozenCore(source);
			int count = int32Collection._collection.Count;
			this._collection = new FrugalStructList<int>(count);
			for (int i = 0; i < count; i++)
			{
				this._collection.Add(int32Collection._collection[i]);
			}
		}

		// Token: 0x0600167C RID: 5756 RVA: 0x000C6913 File Offset: 0x000C4F13
		public override string ToString()
		{
			base.ReadPreamble();
			return this.ConvertToString(null, null);
		}

		// Token: 0x0600167D RID: 5757 RVA: 0x000C6923 File Offset: 0x000C4F23
		public string ToString(IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(null, provider);
		}

		// Token: 0x0600167E RID: 5758 RVA: 0x000C6933 File Offset: 0x000C4F33
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(format, provider);
		}

		// Token: 0x0600167F RID: 5759 RVA: 0x000C6944 File Offset: 0x000C4F44
		internal string ConvertToString(string format, IFormatProvider provider)
		{
			if (this._collection.Count == 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < this._collection.Count; i++)
			{
				stringBuilder.AppendFormat(provider, "{0:" + format + "}", this._collection[i]);
				if (i != this._collection.Count - 1)
				{
					stringBuilder.Append(" ");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06001680 RID: 5760 RVA: 0x000C69CC File Offset: 0x000C4FCC
		public static Int32Collection Parse(string source)
		{
			IFormatProvider invariantEnglishUS = TypeConverterHelper.InvariantEnglishUS;
			TokenizerHelper tokenizerHelper = new TokenizerHelper(source, invariantEnglishUS);
			Int32Collection int32Collection = new Int32Collection();
			while (tokenizerHelper.NextToken())
			{
				int value = Convert.ToInt32(tokenizerHelper.GetCurrentToken(), invariantEnglishUS);
				int32Collection.Add(value);
			}
			return int32Collection;
		}

		// Token: 0x06001681 RID: 5761 RVA: 0x000C6A0C File Offset: 0x000C500C
		public Int32Collection()
		{
			this._collection = default(FrugalStructList<int>);
		}

		// Token: 0x06001682 RID: 5762 RVA: 0x000C6A20 File Offset: 0x000C5020
		public Int32Collection(int capacity)
		{
			this._collection = new FrugalStructList<int>(capacity);
		}

		// Token: 0x06001683 RID: 5763 RVA: 0x000C6A34 File Offset: 0x000C5034
		public Int32Collection(IEnumerable<int> collection)
		{
			base.WritePreamble();
			if (collection != null)
			{
				ICollection<int> collection2 = collection as ICollection<int>;
				if (collection2 != null)
				{
					this._collection = new FrugalStructList<int>(collection2);
				}
				else
				{
					ICollection collection3 = collection as ICollection;
					if (collection3 != null)
					{
						this._collection = new FrugalStructList<int>(collection3);
					}
					else
					{
						this._collection = default(FrugalStructList<int>);
						foreach (int value in collection)
						{
							this._collection.Add(value);
						}
					}
				}
				base.WritePostscript();
				return;
			}
			throw new ArgumentNullException("collection");
		}

		// Token: 0x04000E3B RID: 3643
		private static Int32Collection s_empty;

		// Token: 0x04000E3C RID: 3644
		internal FrugalStructList<int> _collection;

		// Token: 0x04000E3D RID: 3645
		internal uint _version;

		// Token: 0x020006EE RID: 1774
		public struct Enumerator : IEnumerator, IEnumerator<int>, IDisposable
		{
			// Token: 0x06004490 RID: 17552 RVA: 0x0016DEDA File Offset: 0x0016C4DA
			internal Enumerator(Int32Collection list)
			{
				this._list = list;
				this._version = list._version;
				this._index = -1;
				this._current = 0;
			}

			// Token: 0x06004491 RID: 17553 RVA: 0x00087B63 File Offset: 0x00086163
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06004492 RID: 17554 RVA: 0x0016DF00 File Offset: 0x0016C500
			public bool MoveNext()
			{
				this._list.ReadPreamble();
				if (this._version != this._list._version)
				{
					throw new InvalidOperationException(SR.Get("Enumerator_CollectionChanged"));
				}
				if (this._index > -2 && this._index < this._list._collection.Count - 1)
				{
					Int32Collection list = this._list;
					int index = this._index + 1;
					this._index = index;
					this._current = list._collection[index];
					return true;
				}
				this._index = -2;
				return false;
			}

			// Token: 0x06004493 RID: 17555 RVA: 0x0016DF91 File Offset: 0x0016C591
			public void Reset()
			{
				this._list.ReadPreamble();
				if (this._version == this._list._version)
				{
					this._index = -1;
					return;
				}
				throw new InvalidOperationException(SR.Get("Enumerator_CollectionChanged"));
			}

			// Token: 0x17000ECE RID: 3790
			// (get) Token: 0x06004494 RID: 17556 RVA: 0x0016DFC8 File Offset: 0x0016C5C8
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x17000ECF RID: 3791
			// (get) Token: 0x06004495 RID: 17557 RVA: 0x0016DFD5 File Offset: 0x0016C5D5
			public int Current
			{
				get
				{
					if (this._index > -1)
					{
						return this._current;
					}
					if (this._index == -1)
					{
						throw new InvalidOperationException(SR.Get("Enumerator_NotStarted"));
					}
					throw new InvalidOperationException(SR.Get("Enumerator_ReachedEnd"));
				}
			}

			// Token: 0x04002BA5 RID: 11173
			private int _current;

			// Token: 0x04002BA6 RID: 11174
			private Int32Collection _list;

			// Token: 0x04002BA7 RID: 11175
			private uint _version;

			// Token: 0x04002BA8 RID: 11176
			private int _index;
		}
	}
}
