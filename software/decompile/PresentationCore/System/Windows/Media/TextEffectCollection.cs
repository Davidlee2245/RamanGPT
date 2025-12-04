using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Media.Animation;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.Windows.Media
{
	// Token: 0x02000246 RID: 582
	[Localizability(LocalizationCategory.None, Readability = Readability.Unreadable)]
	public sealed class TextEffectCollection : Animatable, IList, ICollection, IEnumerable, IList<TextEffect>, ICollection<TextEffect>, IEnumerable<TextEffect>
	{
		// Token: 0x06001B4A RID: 6986 RVA: 0x000D8C87 File Offset: 0x000D7287
		public new TextEffectCollection Clone()
		{
			return (TextEffectCollection)base.Clone();
		}

		// Token: 0x06001B4B RID: 6987 RVA: 0x000D8C94 File Offset: 0x000D7294
		public new TextEffectCollection CloneCurrentValue()
		{
			return (TextEffectCollection)base.CloneCurrentValue();
		}

		// Token: 0x06001B4C RID: 6988 RVA: 0x000D8CA1 File Offset: 0x000D72A1
		public void Add(TextEffect value)
		{
			this.AddHelper(value);
		}

		// Token: 0x06001B4D RID: 6989 RVA: 0x000D8CAC File Offset: 0x000D72AC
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

		// Token: 0x06001B4E RID: 6990 RVA: 0x000D8D09 File Offset: 0x000D7309
		public bool Contains(TextEffect value)
		{
			base.ReadPreamble();
			return this._collection.Contains(value);
		}

		// Token: 0x06001B4F RID: 6991 RVA: 0x000D8D1D File Offset: 0x000D731D
		public int IndexOf(TextEffect value)
		{
			base.ReadPreamble();
			return this._collection.IndexOf(value);
		}

		// Token: 0x06001B50 RID: 6992 RVA: 0x000D8D34 File Offset: 0x000D7334
		public void Insert(int index, TextEffect value)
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

		// Token: 0x06001B51 RID: 6993 RVA: 0x000D8D84 File Offset: 0x000D7384
		public bool Remove(TextEffect value)
		{
			base.WritePreamble();
			int num = this.IndexOf(value);
			if (num >= 0)
			{
				TextEffect oldValue = this._collection[num];
				base.OnFreezablePropertyChanged(oldValue, null);
				this._collection.RemoveAt(num);
				this._version += 1U;
				base.WritePostscript();
				return true;
			}
			return false;
		}

		// Token: 0x06001B52 RID: 6994 RVA: 0x000D8DDB File Offset: 0x000D73DB
		public void RemoveAt(int index)
		{
			this.RemoveAtWithoutFiringPublicEvents(index);
			base.WritePostscript();
		}

		// Token: 0x06001B53 RID: 6995 RVA: 0x000D8DEC File Offset: 0x000D73EC
		internal void RemoveAtWithoutFiringPublicEvents(int index)
		{
			base.WritePreamble();
			TextEffect oldValue = this._collection[index];
			base.OnFreezablePropertyChanged(oldValue, null);
			this._collection.RemoveAt(index);
			this._version += 1U;
		}

		// Token: 0x17000542 RID: 1346
		public TextEffect this[int index]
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
					TextEffect oldValue = this._collection[index];
					base.OnFreezablePropertyChanged(oldValue, value);
					this._collection[index] = value;
				}
				this._version += 1U;
				base.WritePostscript();
			}
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x06001B56 RID: 6998 RVA: 0x000D8EAF File Offset: 0x000D74AF
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._collection.Count;
			}
		}

		// Token: 0x06001B57 RID: 6999 RVA: 0x000D8EC4 File Offset: 0x000D74C4
		public void CopyTo(TextEffect[] array, int index)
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

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x06001B58 RID: 7000 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool ICollection<TextEffect>.IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x06001B59 RID: 7001 RVA: 0x000D8F13 File Offset: 0x000D7513
		public TextEffectCollection.Enumerator GetEnumerator()
		{
			base.ReadPreamble();
			return new TextEffectCollection.Enumerator(this);
		}

		// Token: 0x06001B5A RID: 7002 RVA: 0x000D8F21 File Offset: 0x000D7521
		IEnumerator<TextEffect> IEnumerable<TextEffect>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x06001B5B RID: 7003 RVA: 0x000D8F2E File Offset: 0x000D752E
		bool IList.IsReadOnly
		{
			get
			{
				return ((ICollection<TextEffect>)this).IsReadOnly;
			}
		}

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x06001B5C RID: 7004 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool IList.IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x17000547 RID: 1351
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

		// Token: 0x06001B5F RID: 7007 RVA: 0x000D8F4F File Offset: 0x000D754F
		int IList.Add(object value)
		{
			return this.AddHelper(this.Cast(value));
		}

		// Token: 0x06001B60 RID: 7008 RVA: 0x000D8F5E File Offset: 0x000D755E
		bool IList.Contains(object value)
		{
			return this.Contains(value as TextEffect);
		}

		// Token: 0x06001B61 RID: 7009 RVA: 0x000D8F6C File Offset: 0x000D756C
		int IList.IndexOf(object value)
		{
			return this.IndexOf(value as TextEffect);
		}

		// Token: 0x06001B62 RID: 7010 RVA: 0x000D8F7A File Offset: 0x000D757A
		void IList.Insert(int index, object value)
		{
			this.Insert(index, this.Cast(value));
		}

		// Token: 0x06001B63 RID: 7011 RVA: 0x000D8F8A File Offset: 0x000D758A
		void IList.Remove(object value)
		{
			this.Remove(value as TextEffect);
		}

		// Token: 0x06001B64 RID: 7012 RVA: 0x000D8F9C File Offset: 0x000D759C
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

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x06001B65 RID: 7013 RVA: 0x000AA610 File Offset: 0x000A8C10
		bool ICollection.IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x06001B66 RID: 7014 RVA: 0x000AA62B File Offset: 0x000A8C2B
		object ICollection.SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return this;
			}
		}

		// Token: 0x06001B67 RID: 7015 RVA: 0x000D8F21 File Offset: 0x000D7521
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x06001B68 RID: 7016 RVA: 0x000D9060 File Offset: 0x000D7660
		internal static TextEffectCollection Empty
		{
			get
			{
				if (TextEffectCollection.s_empty == null)
				{
					TextEffectCollection textEffectCollection = new TextEffectCollection();
					textEffectCollection.Freeze();
					TextEffectCollection.s_empty = textEffectCollection;
				}
				return TextEffectCollection.s_empty;
			}
		}

		// Token: 0x06001B69 RID: 7017 RVA: 0x000D907E File Offset: 0x000D767E
		internal TextEffect Internal_GetItem(int i)
		{
			return this._collection[i];
		}

		// Token: 0x06001B6A RID: 7018 RVA: 0x000D908C File Offset: 0x000D768C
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

		// Token: 0x06001B6B RID: 7019 RVA: 0x000D90D4 File Offset: 0x000D76D4
		private TextEffect Cast(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is TextEffect))
			{
				throw new ArgumentException(SR.Get("Collection_BadType", new object[]
				{
					base.GetType().Name,
					value.GetType().Name,
					"TextEffect"
				}));
			}
			return (TextEffect)value;
		}

		// Token: 0x06001B6C RID: 7020 RVA: 0x000D9137 File Offset: 0x000D7737
		private int AddHelper(TextEffect value)
		{
			int result = this.AddWithoutFiringPublicEvents(value);
			base.WritePostscript();
			return result;
		}

		// Token: 0x06001B6D RID: 7021 RVA: 0x000D9148 File Offset: 0x000D7748
		internal int AddWithoutFiringPublicEvents(TextEffect value)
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

		// Token: 0x06001B6E RID: 7022 RVA: 0x000D9192 File Offset: 0x000D7792
		protected override Freezable CreateInstanceCore()
		{
			return new TextEffectCollection();
		}

		// Token: 0x06001B6F RID: 7023 RVA: 0x000D919C File Offset: 0x000D779C
		protected override void CloneCore(Freezable source)
		{
			TextEffectCollection textEffectCollection = (TextEffectCollection)source;
			base.CloneCore(source);
			int count = textEffectCollection._collection.Count;
			this._collection = new FrugalStructList<TextEffect>(count);
			for (int i = 0; i < count; i++)
			{
				TextEffect textEffect = textEffectCollection._collection[i].Clone();
				base.OnFreezablePropertyChanged(null, textEffect);
				this._collection.Add(textEffect);
			}
		}

		// Token: 0x06001B70 RID: 7024 RVA: 0x000D9204 File Offset: 0x000D7804
		protected override void CloneCurrentValueCore(Freezable source)
		{
			TextEffectCollection textEffectCollection = (TextEffectCollection)source;
			base.CloneCurrentValueCore(source);
			int count = textEffectCollection._collection.Count;
			this._collection = new FrugalStructList<TextEffect>(count);
			for (int i = 0; i < count; i++)
			{
				TextEffect textEffect = textEffectCollection._collection[i].CloneCurrentValue();
				base.OnFreezablePropertyChanged(null, textEffect);
				this._collection.Add(textEffect);
			}
		}

		// Token: 0x06001B71 RID: 7025 RVA: 0x000D926C File Offset: 0x000D786C
		protected override void GetAsFrozenCore(Freezable source)
		{
			TextEffectCollection textEffectCollection = (TextEffectCollection)source;
			base.GetAsFrozenCore(source);
			int count = textEffectCollection._collection.Count;
			this._collection = new FrugalStructList<TextEffect>(count);
			for (int i = 0; i < count; i++)
			{
				TextEffect textEffect = (TextEffect)textEffectCollection._collection[i].GetAsFrozen();
				base.OnFreezablePropertyChanged(null, textEffect);
				this._collection.Add(textEffect);
			}
		}

		// Token: 0x06001B72 RID: 7026 RVA: 0x000D92D8 File Offset: 0x000D78D8
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			TextEffectCollection textEffectCollection = (TextEffectCollection)source;
			base.GetCurrentValueAsFrozenCore(source);
			int count = textEffectCollection._collection.Count;
			this._collection = new FrugalStructList<TextEffect>(count);
			for (int i = 0; i < count; i++)
			{
				TextEffect textEffect = (TextEffect)textEffectCollection._collection[i].GetCurrentValueAsFrozen();
				base.OnFreezablePropertyChanged(null, textEffect);
				this._collection.Add(textEffect);
			}
		}

		// Token: 0x06001B73 RID: 7027 RVA: 0x000D9344 File Offset: 0x000D7944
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

		// Token: 0x06001B74 RID: 7028 RVA: 0x000D938B File Offset: 0x000D798B
		public TextEffectCollection()
		{
			this._collection = default(FrugalStructList<TextEffect>);
		}

		// Token: 0x06001B75 RID: 7029 RVA: 0x000D939F File Offset: 0x000D799F
		public TextEffectCollection(int capacity)
		{
			this._collection = new FrugalStructList<TextEffect>(capacity);
		}

		// Token: 0x06001B76 RID: 7030 RVA: 0x000D93B4 File Offset: 0x000D79B4
		public TextEffectCollection(IEnumerable<TextEffect> collection)
		{
			base.WritePreamble();
			if (collection != null)
			{
				bool flag = true;
				ICollection<TextEffect> collection2 = collection as ICollection<TextEffect>;
				if (collection2 != null)
				{
					this._collection = new FrugalStructList<TextEffect>(collection2);
				}
				else
				{
					ICollection collection3 = collection as ICollection;
					if (collection3 != null)
					{
						this._collection = new FrugalStructList<TextEffect>(collection3);
					}
					else
					{
						this._collection = default(FrugalStructList<TextEffect>);
						foreach (TextEffect textEffect in collection)
						{
							if (textEffect == null)
							{
								throw new ArgumentException(SR.Get("Collection_NoNull"));
							}
							TextEffect textEffect2 = textEffect;
							base.OnFreezablePropertyChanged(null, textEffect2);
							this._collection.Add(textEffect2);
						}
						flag = false;
					}
				}
				if (flag)
				{
					foreach (TextEffect textEffect3 in collection)
					{
						if (textEffect3 == null)
						{
							throw new ArgumentException(SR.Get("Collection_NoNull"));
						}
						base.OnFreezablePropertyChanged(null, textEffect3);
					}
				}
				base.WritePostscript();
				return;
			}
			throw new ArgumentNullException("collection");
		}

		// Token: 0x0400112D RID: 4397
		private static TextEffectCollection s_empty;

		// Token: 0x0400112E RID: 4398
		internal FrugalStructList<TextEffect> _collection;

		// Token: 0x0400112F RID: 4399
		internal uint _version;

		// Token: 0x020006DC RID: 1756
		public struct Enumerator : IEnumerator, IEnumerator<TextEffect>, IDisposable
		{
			// Token: 0x0600443A RID: 17466 RVA: 0x0016CCD4 File Offset: 0x0016B2D4
			internal Enumerator(TextEffectCollection list)
			{
				this._list = list;
				this._version = list._version;
				this._index = -1;
				this._current = null;
			}

			// Token: 0x0600443B RID: 17467 RVA: 0x00087B63 File Offset: 0x00086163
			void IDisposable.Dispose()
			{
			}

			// Token: 0x0600443C RID: 17468 RVA: 0x0016CCF8 File Offset: 0x0016B2F8
			public bool MoveNext()
			{
				this._list.ReadPreamble();
				if (this._version != this._list._version)
				{
					throw new InvalidOperationException(SR.Get("Enumerator_CollectionChanged"));
				}
				if (this._index > -2 && this._index < this._list._collection.Count - 1)
				{
					TextEffectCollection list = this._list;
					int index = this._index + 1;
					this._index = index;
					this._current = list._collection[index];
					return true;
				}
				this._index = -2;
				return false;
			}

			// Token: 0x0600443D RID: 17469 RVA: 0x0016CD89 File Offset: 0x0016B389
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

			// Token: 0x17000EC0 RID: 3776
			// (get) Token: 0x0600443E RID: 17470 RVA: 0x0016CDC0 File Offset: 0x0016B3C0
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x17000EC1 RID: 3777
			// (get) Token: 0x0600443F RID: 17471 RVA: 0x0016CDC8 File Offset: 0x0016B3C8
			public TextEffect Current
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

			// Token: 0x04002B51 RID: 11089
			private TextEffect _current;

			// Token: 0x04002B52 RID: 11090
			private TextEffectCollection _list;

			// Token: 0x04002B53 RID: 11091
			private uint _version;

			// Token: 0x04002B54 RID: 11092
			private int _index;
		}
	}
}
