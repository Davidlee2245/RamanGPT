using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.Windows.Media
{
	// Token: 0x02000660 RID: 1632
	public sealed class GradientStopCollection : Animatable, IFormattable, IList, ICollection, IEnumerable, IList<GradientStop>, ICollection<GradientStop>, IEnumerable<GradientStop>
	{
		// Token: 0x0600409D RID: 16541 RVA: 0x0016280B File Offset: 0x00160E0B
		public new GradientStopCollection Clone()
		{
			return (GradientStopCollection)base.Clone();
		}

		// Token: 0x0600409E RID: 16542 RVA: 0x00162818 File Offset: 0x00160E18
		public new GradientStopCollection CloneCurrentValue()
		{
			return (GradientStopCollection)base.CloneCurrentValue();
		}

		// Token: 0x0600409F RID: 16543 RVA: 0x00162825 File Offset: 0x00160E25
		public void Add(GradientStop value)
		{
			this.AddHelper(value);
		}

		// Token: 0x060040A0 RID: 16544 RVA: 0x00162830 File Offset: 0x00160E30
		public void Clear()
		{
			base.WritePreamble();
			for (int i = this._collection.Count - 1; i >= 0; i--)
			{
				base.OnFreezablePropertyChanged(this._collection[i], null);
			}
			this._collection.Clear();
			this._version += 1U;
			base.WritePostscript();
		}

		// Token: 0x060040A1 RID: 16545 RVA: 0x0016288D File Offset: 0x00160E8D
		public bool Contains(GradientStop value)
		{
			base.ReadPreamble();
			return this._collection.Contains(value);
		}

		// Token: 0x060040A2 RID: 16546 RVA: 0x001628A1 File Offset: 0x00160EA1
		public int IndexOf(GradientStop value)
		{
			base.ReadPreamble();
			return this._collection.IndexOf(value);
		}

		// Token: 0x060040A3 RID: 16547 RVA: 0x001628B8 File Offset: 0x00160EB8
		public void Insert(int index, GradientStop value)
		{
			if (value == null)
			{
				throw new ArgumentException(SR.Get("Collection_NoNull"));
			}
			base.WritePreamble();
			base.OnFreezablePropertyChanged(null, value);
			this._collection.Insert(index, value);
			this._version += 1U;
			base.WritePostscript();
		}

		// Token: 0x060040A4 RID: 16548 RVA: 0x00162908 File Offset: 0x00160F08
		public bool Remove(GradientStop value)
		{
			base.WritePreamble();
			int num = this.IndexOf(value);
			if (num >= 0)
			{
				GradientStop oldValue = this._collection[num];
				base.OnFreezablePropertyChanged(oldValue, null);
				this._collection.RemoveAt(num);
				this._version += 1U;
				base.WritePostscript();
				return true;
			}
			return false;
		}

		// Token: 0x060040A5 RID: 16549 RVA: 0x0016295F File Offset: 0x00160F5F
		public void RemoveAt(int index)
		{
			this.RemoveAtWithoutFiringPublicEvents(index);
			base.WritePostscript();
		}

		// Token: 0x060040A6 RID: 16550 RVA: 0x00162970 File Offset: 0x00160F70
		internal void RemoveAtWithoutFiringPublicEvents(int index)
		{
			base.WritePreamble();
			GradientStop oldValue = this._collection[index];
			base.OnFreezablePropertyChanged(oldValue, null);
			this._collection.RemoveAt(index);
			this._version += 1U;
		}

		// Token: 0x17000E16 RID: 3606
		public GradientStop this[int index]
		{
			get
			{
				base.ReadPreamble();
				return this._collection[index];
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentException(SR.Get("Collection_NoNull"));
				}
				base.WritePreamble();
				if (this._collection[index] != value)
				{
					GradientStop oldValue = this._collection[index];
					base.OnFreezablePropertyChanged(oldValue, value);
					this._collection[index] = value;
				}
				this._version += 1U;
				base.WritePostscript();
			}
		}

		// Token: 0x17000E17 RID: 3607
		// (get) Token: 0x060040A9 RID: 16553 RVA: 0x00162A33 File Offset: 0x00161033
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._collection.Count;
			}
		}

		// Token: 0x060040AA RID: 16554 RVA: 0x00162A48 File Offset: 0x00161048
		public void CopyTo(GradientStop[] array, int index)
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

		// Token: 0x17000E18 RID: 3608
		// (get) Token: 0x060040AB RID: 16555 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool ICollection<GradientStop>.IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x060040AC RID: 16556 RVA: 0x00162A97 File Offset: 0x00161097
		public GradientStopCollection.Enumerator GetEnumerator()
		{
			base.ReadPreamble();
			return new GradientStopCollection.Enumerator(this);
		}

		// Token: 0x060040AD RID: 16557 RVA: 0x00162AA5 File Offset: 0x001610A5
		IEnumerator<GradientStop> IEnumerable<GradientStop>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000E19 RID: 3609
		// (get) Token: 0x060040AE RID: 16558 RVA: 0x00162AB2 File Offset: 0x001610B2
		bool IList.IsReadOnly
		{
			get
			{
				return ((ICollection<GradientStop>)this).IsReadOnly;
			}
		}

		// Token: 0x17000E1A RID: 3610
		// (get) Token: 0x060040AF RID: 16559 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool IList.IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x17000E1B RID: 3611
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

		// Token: 0x060040B2 RID: 16562 RVA: 0x00162AD3 File Offset: 0x001610D3
		int IList.Add(object value)
		{
			return this.AddHelper(this.Cast(value));
		}

		// Token: 0x060040B3 RID: 16563 RVA: 0x00162AE2 File Offset: 0x001610E2
		bool IList.Contains(object value)
		{
			return this.Contains(value as GradientStop);
		}

		// Token: 0x060040B4 RID: 16564 RVA: 0x00162AF0 File Offset: 0x001610F0
		int IList.IndexOf(object value)
		{
			return this.IndexOf(value as GradientStop);
		}

		// Token: 0x060040B5 RID: 16565 RVA: 0x00162AFE File Offset: 0x001610FE
		void IList.Insert(int index, object value)
		{
			this.Insert(index, this.Cast(value));
		}

		// Token: 0x060040B6 RID: 16566 RVA: 0x00162B0E File Offset: 0x0016110E
		void IList.Remove(object value)
		{
			this.Remove(value as GradientStop);
		}

		// Token: 0x060040B7 RID: 16567 RVA: 0x00162B20 File Offset: 0x00161120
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

		// Token: 0x17000E1C RID: 3612
		// (get) Token: 0x060040B8 RID: 16568 RVA: 0x000AA610 File Offset: 0x000A8C10
		bool ICollection.IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x17000E1D RID: 3613
		// (get) Token: 0x060040B9 RID: 16569 RVA: 0x000AA62B File Offset: 0x000A8C2B
		object ICollection.SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return this;
			}
		}

		// Token: 0x060040BA RID: 16570 RVA: 0x00162AA5 File Offset: 0x001610A5
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000E1E RID: 3614
		// (get) Token: 0x060040BB RID: 16571 RVA: 0x00162BE4 File Offset: 0x001611E4
		internal static GradientStopCollection Empty
		{
			get
			{
				if (GradientStopCollection.s_empty == null)
				{
					GradientStopCollection gradientStopCollection = new GradientStopCollection();
					gradientStopCollection.Freeze();
					GradientStopCollection.s_empty = gradientStopCollection;
				}
				return GradientStopCollection.s_empty;
			}
		}

		// Token: 0x060040BC RID: 16572 RVA: 0x00162C02 File Offset: 0x00161202
		internal GradientStop Internal_GetItem(int i)
		{
			return this._collection[i];
		}

		// Token: 0x060040BD RID: 16573 RVA: 0x00162C10 File Offset: 0x00161210
		internal override void OnInheritanceContextChangedCore(EventArgs args)
		{
			base.OnInheritanceContextChangedCore(args);
			for (int i = 0; i < this.Count; i++)
			{
				DependencyObject dependencyObject = this._collection[i];
				if (dependencyObject != null && dependencyObject.InheritanceContext == this)
				{
					dependencyObject.OnInheritanceContextChanged(args);
				}
			}
		}

		// Token: 0x060040BE RID: 16574 RVA: 0x00162C58 File Offset: 0x00161258
		private GradientStop Cast(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is GradientStop))
			{
				throw new ArgumentException(SR.Get("Collection_BadType", new object[]
				{
					base.GetType().Name,
					value.GetType().Name,
					"GradientStop"
				}));
			}
			return (GradientStop)value;
		}

		// Token: 0x060040BF RID: 16575 RVA: 0x00162CBB File Offset: 0x001612BB
		private int AddHelper(GradientStop value)
		{
			int result = this.AddWithoutFiringPublicEvents(value);
			base.WritePostscript();
			return result;
		}

		// Token: 0x060040C0 RID: 16576 RVA: 0x00162CCC File Offset: 0x001612CC
		internal int AddWithoutFiringPublicEvents(GradientStop value)
		{
			if (value == null)
			{
				throw new ArgumentException(SR.Get("Collection_NoNull"));
			}
			base.WritePreamble();
			base.OnFreezablePropertyChanged(null, value);
			int result = this._collection.Add(value);
			this._version += 1U;
			return result;
		}

		// Token: 0x060040C1 RID: 16577 RVA: 0x00162D16 File Offset: 0x00161316
		protected override Freezable CreateInstanceCore()
		{
			return new GradientStopCollection();
		}

		// Token: 0x060040C2 RID: 16578 RVA: 0x00162D20 File Offset: 0x00161320
		protected override void CloneCore(Freezable source)
		{
			GradientStopCollection gradientStopCollection = (GradientStopCollection)source;
			base.CloneCore(source);
			int count = gradientStopCollection._collection.Count;
			this._collection = new FrugalStructList<GradientStop>(count);
			for (int i = 0; i < count; i++)
			{
				GradientStop gradientStop = gradientStopCollection._collection[i].Clone();
				base.OnFreezablePropertyChanged(null, gradientStop);
				this._collection.Add(gradientStop);
			}
		}

		// Token: 0x060040C3 RID: 16579 RVA: 0x00162D88 File Offset: 0x00161388
		protected override void CloneCurrentValueCore(Freezable source)
		{
			GradientStopCollection gradientStopCollection = (GradientStopCollection)source;
			base.CloneCurrentValueCore(source);
			int count = gradientStopCollection._collection.Count;
			this._collection = new FrugalStructList<GradientStop>(count);
			for (int i = 0; i < count; i++)
			{
				GradientStop gradientStop = gradientStopCollection._collection[i].CloneCurrentValue();
				base.OnFreezablePropertyChanged(null, gradientStop);
				this._collection.Add(gradientStop);
			}
		}

		// Token: 0x060040C4 RID: 16580 RVA: 0x00162DF0 File Offset: 0x001613F0
		protected override void GetAsFrozenCore(Freezable source)
		{
			GradientStopCollection gradientStopCollection = (GradientStopCollection)source;
			base.GetAsFrozenCore(source);
			int count = gradientStopCollection._collection.Count;
			this._collection = new FrugalStructList<GradientStop>(count);
			for (int i = 0; i < count; i++)
			{
				GradientStop gradientStop = (GradientStop)gradientStopCollection._collection[i].GetAsFrozen();
				base.OnFreezablePropertyChanged(null, gradientStop);
				this._collection.Add(gradientStop);
			}
		}

		// Token: 0x060040C5 RID: 16581 RVA: 0x00162E5C File Offset: 0x0016145C
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			GradientStopCollection gradientStopCollection = (GradientStopCollection)source;
			base.GetCurrentValueAsFrozenCore(source);
			int count = gradientStopCollection._collection.Count;
			this._collection = new FrugalStructList<GradientStop>(count);
			for (int i = 0; i < count; i++)
			{
				GradientStop gradientStop = (GradientStop)gradientStopCollection._collection[i].GetCurrentValueAsFrozen();
				base.OnFreezablePropertyChanged(null, gradientStop);
				this._collection.Add(gradientStop);
			}
		}

		// Token: 0x060040C6 RID: 16582 RVA: 0x00162EC8 File Offset: 0x001614C8
		protected override bool FreezeCore(bool isChecking)
		{
			bool flag = base.FreezeCore(isChecking);
			int count = this._collection.Count;
			int num = 0;
			while (num < count && flag)
			{
				flag &= Freezable.Freeze(this._collection[num], isChecking);
				num++;
			}
			return flag;
		}

		// Token: 0x060040C7 RID: 16583 RVA: 0x00162F0F File Offset: 0x0016150F
		public override string ToString()
		{
			base.ReadPreamble();
			return this.ConvertToString(null, null);
		}

		// Token: 0x060040C8 RID: 16584 RVA: 0x00162F1F File Offset: 0x0016151F
		public string ToString(IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(null, provider);
		}

		// Token: 0x060040C9 RID: 16585 RVA: 0x00162F2F File Offset: 0x0016152F
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(format, provider);
		}

		// Token: 0x060040CA RID: 16586 RVA: 0x00162F40 File Offset: 0x00161540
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

		// Token: 0x060040CB RID: 16587 RVA: 0x00162FC4 File Offset: 0x001615C4
		public static GradientStopCollection Parse(string source)
		{
			IFormatProvider invariantEnglishUS = TypeConverterHelper.InvariantEnglishUS;
			TokenizerHelper tokenizerHelper = new TokenizerHelper(source, invariantEnglishUS);
			GradientStopCollection gradientStopCollection = new GradientStopCollection();
			while (tokenizerHelper.NextToken())
			{
				GradientStop value = new GradientStop(Parsers.ParseColor(tokenizerHelper.GetCurrentToken(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS));
				gradientStopCollection.Add(value);
			}
			return gradientStopCollection;
		}

		// Token: 0x060040CC RID: 16588 RVA: 0x00163015 File Offset: 0x00161615
		public GradientStopCollection()
		{
			this._collection = default(FrugalStructList<GradientStop>);
		}

		// Token: 0x060040CD RID: 16589 RVA: 0x00163029 File Offset: 0x00161629
		public GradientStopCollection(int capacity)
		{
			this._collection = new FrugalStructList<GradientStop>(capacity);
		}

		// Token: 0x060040CE RID: 16590 RVA: 0x00163040 File Offset: 0x00161640
		public GradientStopCollection(IEnumerable<GradientStop> collection)
		{
			base.WritePreamble();
			if (collection != null)
			{
				bool flag = true;
				ICollection<GradientStop> collection2 = collection as ICollection<GradientStop>;
				if (collection2 != null)
				{
					this._collection = new FrugalStructList<GradientStop>(collection2);
				}
				else
				{
					ICollection collection3 = collection as ICollection;
					if (collection3 != null)
					{
						this._collection = new FrugalStructList<GradientStop>(collection3);
					}
					else
					{
						this._collection = default(FrugalStructList<GradientStop>);
						foreach (GradientStop gradientStop in collection)
						{
							if (gradientStop == null)
							{
								throw new ArgumentException(SR.Get("Collection_NoNull"));
							}
							GradientStop gradientStop2 = gradientStop;
							base.OnFreezablePropertyChanged(null, gradientStop2);
							this._collection.Add(gradientStop2);
						}
						flag = false;
					}
				}
				if (flag)
				{
					foreach (GradientStop gradientStop3 in collection)
					{
						if (gradientStop3 == null)
						{
							throw new ArgumentException(SR.Get("Collection_NoNull"));
						}
						base.OnFreezablePropertyChanged(null, gradientStop3);
					}
				}
				base.WritePostscript();
				return;
			}
			throw new ArgumentNullException("collection");
		}

		// Token: 0x04002937 RID: 10551
		private static GradientStopCollection s_empty;

		// Token: 0x04002938 RID: 10552
		internal FrugalStructList<GradientStop> _collection;

		// Token: 0x04002939 RID: 10553
		internal uint _version;

		// Token: 0x020006ED RID: 1773
		public struct Enumerator : IEnumerator, IEnumerator<GradientStop>, IDisposable
		{
			// Token: 0x0600448A RID: 17546 RVA: 0x0016DDAC File Offset: 0x0016C3AC
			internal Enumerator(GradientStopCollection list)
			{
				this._list = list;
				this._version = list._version;
				this._index = -1;
				this._current = null;
			}

			// Token: 0x0600448B RID: 17547 RVA: 0x00087B63 File Offset: 0x00086163
			void IDisposable.Dispose()
			{
			}

			// Token: 0x0600448C RID: 17548 RVA: 0x0016DDD0 File Offset: 0x0016C3D0
			public bool MoveNext()
			{
				this._list.ReadPreamble();
				if (this._version != this._list._version)
				{
					throw new InvalidOperationException(SR.Get("Enumerator_CollectionChanged"));
				}
				if (this._index > -2 && this._index < this._list._collection.Count - 1)
				{
					GradientStopCollection list = this._list;
					int index = this._index + 1;
					this._index = index;
					this._current = list._collection[index];
					return true;
				}
				this._index = -2;
				return false;
			}

			// Token: 0x0600448D RID: 17549 RVA: 0x0016DE61 File Offset: 0x0016C461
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

			// Token: 0x17000ECC RID: 3788
			// (get) Token: 0x0600448E RID: 17550 RVA: 0x0016DE98 File Offset: 0x0016C498
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x17000ECD RID: 3789
			// (get) Token: 0x0600448F RID: 17551 RVA: 0x0016DEA0 File Offset: 0x0016C4A0
			public GradientStop Current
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

			// Token: 0x04002BA1 RID: 11169
			private GradientStop _current;

			// Token: 0x04002BA2 RID: 11170
			private GradientStopCollection _list;

			// Token: 0x04002BA3 RID: 11171
			private uint _version;

			// Token: 0x04002BA4 RID: 11172
			private int _index;
		}
	}
}
