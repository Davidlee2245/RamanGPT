using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Media.Animation;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.Windows
{
	// Token: 0x02000226 RID: 550
	[TypeConverter(typeof(TextDecorationCollectionConverter))]
	[Localizability(LocalizationCategory.None, Readability = Readability.Unreadable)]
	public sealed class TextDecorationCollection : Animatable, IList, ICollection, IEnumerable, IList<TextDecoration>, ICollection<TextDecoration>, IEnumerable<TextDecoration>
	{
		// Token: 0x06001AC4 RID: 6852 RVA: 0x000D7AC9 File Offset: 0x000D60C9
		public new TextDecorationCollection Clone()
		{
			return (TextDecorationCollection)base.Clone();
		}

		// Token: 0x06001AC5 RID: 6853 RVA: 0x000D7AD6 File Offset: 0x000D60D6
		public new TextDecorationCollection CloneCurrentValue()
		{
			return (TextDecorationCollection)base.CloneCurrentValue();
		}

		// Token: 0x06001AC6 RID: 6854 RVA: 0x000D7AE3 File Offset: 0x000D60E3
		public void Add(TextDecoration value)
		{
			this.AddHelper(value);
		}

		// Token: 0x06001AC7 RID: 6855 RVA: 0x000D7AF0 File Offset: 0x000D60F0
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

		// Token: 0x06001AC8 RID: 6856 RVA: 0x000D7B4D File Offset: 0x000D614D
		public bool Contains(TextDecoration value)
		{
			base.ReadPreamble();
			return this._collection.Contains(value);
		}

		// Token: 0x06001AC9 RID: 6857 RVA: 0x000D7B61 File Offset: 0x000D6161
		public int IndexOf(TextDecoration value)
		{
			base.ReadPreamble();
			return this._collection.IndexOf(value);
		}

		// Token: 0x06001ACA RID: 6858 RVA: 0x000D7B78 File Offset: 0x000D6178
		public void Insert(int index, TextDecoration value)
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

		// Token: 0x06001ACB RID: 6859 RVA: 0x000D7BC8 File Offset: 0x000D61C8
		public bool Remove(TextDecoration value)
		{
			base.WritePreamble();
			int num = this.IndexOf(value);
			if (num >= 0)
			{
				TextDecoration oldValue = this._collection[num];
				base.OnFreezablePropertyChanged(oldValue, null);
				this._collection.RemoveAt(num);
				this._version += 1U;
				base.WritePostscript();
				return true;
			}
			return false;
		}

		// Token: 0x06001ACC RID: 6860 RVA: 0x000D7C1F File Offset: 0x000D621F
		public void RemoveAt(int index)
		{
			this.RemoveAtWithoutFiringPublicEvents(index);
			base.WritePostscript();
		}

		// Token: 0x06001ACD RID: 6861 RVA: 0x000D7C30 File Offset: 0x000D6230
		internal void RemoveAtWithoutFiringPublicEvents(int index)
		{
			base.WritePreamble();
			TextDecoration oldValue = this._collection[index];
			base.OnFreezablePropertyChanged(oldValue, null);
			this._collection.RemoveAt(index);
			this._version += 1U;
		}

		// Token: 0x17000513 RID: 1299
		public TextDecoration this[int index]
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
					TextDecoration oldValue = this._collection[index];
					base.OnFreezablePropertyChanged(oldValue, value);
					this._collection[index] = value;
				}
				this._version += 1U;
				base.WritePostscript();
			}
		}

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06001AD0 RID: 6864 RVA: 0x000D7CF3 File Offset: 0x000D62F3
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._collection.Count;
			}
		}

		// Token: 0x06001AD1 RID: 6865 RVA: 0x000D7D08 File Offset: 0x000D6308
		public void CopyTo(TextDecoration[] array, int index)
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

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06001AD2 RID: 6866 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool ICollection<TextDecoration>.IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x06001AD3 RID: 6867 RVA: 0x000D7D57 File Offset: 0x000D6357
		public TextDecorationCollection.Enumerator GetEnumerator()
		{
			base.ReadPreamble();
			return new TextDecorationCollection.Enumerator(this);
		}

		// Token: 0x06001AD4 RID: 6868 RVA: 0x000D7D65 File Offset: 0x000D6365
		IEnumerator<TextDecoration> IEnumerable<TextDecoration>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06001AD5 RID: 6869 RVA: 0x000D7D72 File Offset: 0x000D6372
		bool IList.IsReadOnly
		{
			get
			{
				return ((ICollection<TextDecoration>)this).IsReadOnly;
			}
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06001AD6 RID: 6870 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool IList.IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x17000518 RID: 1304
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

		// Token: 0x06001AD9 RID: 6873 RVA: 0x000D7D93 File Offset: 0x000D6393
		int IList.Add(object value)
		{
			return this.AddHelper(this.Cast(value));
		}

		// Token: 0x06001ADA RID: 6874 RVA: 0x000D7DA2 File Offset: 0x000D63A2
		bool IList.Contains(object value)
		{
			return this.Contains(value as TextDecoration);
		}

		// Token: 0x06001ADB RID: 6875 RVA: 0x000D7DB0 File Offset: 0x000D63B0
		int IList.IndexOf(object value)
		{
			return this.IndexOf(value as TextDecoration);
		}

		// Token: 0x06001ADC RID: 6876 RVA: 0x000D7DBE File Offset: 0x000D63BE
		void IList.Insert(int index, object value)
		{
			this.Insert(index, this.Cast(value));
		}

		// Token: 0x06001ADD RID: 6877 RVA: 0x000D7DCE File Offset: 0x000D63CE
		void IList.Remove(object value)
		{
			this.Remove(value as TextDecoration);
		}

		// Token: 0x06001ADE RID: 6878 RVA: 0x000D7DE0 File Offset: 0x000D63E0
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

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06001ADF RID: 6879 RVA: 0x000AA610 File Offset: 0x000A8C10
		bool ICollection.IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06001AE0 RID: 6880 RVA: 0x000AA62B File Offset: 0x000A8C2B
		object ICollection.SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return this;
			}
		}

		// Token: 0x06001AE1 RID: 6881 RVA: 0x000D7D65 File Offset: 0x000D6365
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06001AE2 RID: 6882 RVA: 0x000D7EA4 File Offset: 0x000D64A4
		internal static TextDecorationCollection Empty
		{
			get
			{
				if (TextDecorationCollection.s_empty == null)
				{
					TextDecorationCollection textDecorationCollection = new TextDecorationCollection();
					textDecorationCollection.Freeze();
					TextDecorationCollection.s_empty = textDecorationCollection;
				}
				return TextDecorationCollection.s_empty;
			}
		}

		// Token: 0x06001AE3 RID: 6883 RVA: 0x000D7EC2 File Offset: 0x000D64C2
		internal TextDecoration Internal_GetItem(int i)
		{
			return this._collection[i];
		}

		// Token: 0x06001AE4 RID: 6884 RVA: 0x000D7ED0 File Offset: 0x000D64D0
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

		// Token: 0x06001AE5 RID: 6885 RVA: 0x000D7F18 File Offset: 0x000D6518
		private TextDecoration Cast(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is TextDecoration))
			{
				throw new ArgumentException(SR.Get("Collection_BadType", new object[]
				{
					base.GetType().Name,
					value.GetType().Name,
					"TextDecoration"
				}));
			}
			return (TextDecoration)value;
		}

		// Token: 0x06001AE6 RID: 6886 RVA: 0x000D7F7B File Offset: 0x000D657B
		private int AddHelper(TextDecoration value)
		{
			int result = this.AddWithoutFiringPublicEvents(value);
			base.WritePostscript();
			return result;
		}

		// Token: 0x06001AE7 RID: 6887 RVA: 0x000D7F8C File Offset: 0x000D658C
		internal int AddWithoutFiringPublicEvents(TextDecoration value)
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

		// Token: 0x06001AE8 RID: 6888 RVA: 0x000D7FD6 File Offset: 0x000D65D6
		protected override Freezable CreateInstanceCore()
		{
			return new TextDecorationCollection();
		}

		// Token: 0x06001AE9 RID: 6889 RVA: 0x000D7FE0 File Offset: 0x000D65E0
		protected override void CloneCore(Freezable source)
		{
			TextDecorationCollection textDecorationCollection = (TextDecorationCollection)source;
			base.CloneCore(source);
			int count = textDecorationCollection._collection.Count;
			this._collection = new FrugalStructList<TextDecoration>(count);
			for (int i = 0; i < count; i++)
			{
				TextDecoration textDecoration = textDecorationCollection._collection[i].Clone();
				base.OnFreezablePropertyChanged(null, textDecoration);
				this._collection.Add(textDecoration);
			}
		}

		// Token: 0x06001AEA RID: 6890 RVA: 0x000D8048 File Offset: 0x000D6648
		protected override void CloneCurrentValueCore(Freezable source)
		{
			TextDecorationCollection textDecorationCollection = (TextDecorationCollection)source;
			base.CloneCurrentValueCore(source);
			int count = textDecorationCollection._collection.Count;
			this._collection = new FrugalStructList<TextDecoration>(count);
			for (int i = 0; i < count; i++)
			{
				TextDecoration textDecoration = textDecorationCollection._collection[i].CloneCurrentValue();
				base.OnFreezablePropertyChanged(null, textDecoration);
				this._collection.Add(textDecoration);
			}
		}

		// Token: 0x06001AEB RID: 6891 RVA: 0x000D80B0 File Offset: 0x000D66B0
		protected override void GetAsFrozenCore(Freezable source)
		{
			TextDecorationCollection textDecorationCollection = (TextDecorationCollection)source;
			base.GetAsFrozenCore(source);
			int count = textDecorationCollection._collection.Count;
			this._collection = new FrugalStructList<TextDecoration>(count);
			for (int i = 0; i < count; i++)
			{
				TextDecoration textDecoration = (TextDecoration)textDecorationCollection._collection[i].GetAsFrozen();
				base.OnFreezablePropertyChanged(null, textDecoration);
				this._collection.Add(textDecoration);
			}
		}

		// Token: 0x06001AEC RID: 6892 RVA: 0x000D811C File Offset: 0x000D671C
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			TextDecorationCollection textDecorationCollection = (TextDecorationCollection)source;
			base.GetCurrentValueAsFrozenCore(source);
			int count = textDecorationCollection._collection.Count;
			this._collection = new FrugalStructList<TextDecoration>(count);
			for (int i = 0; i < count; i++)
			{
				TextDecoration textDecoration = (TextDecoration)textDecorationCollection._collection[i].GetCurrentValueAsFrozen();
				base.OnFreezablePropertyChanged(null, textDecoration);
				this._collection.Add(textDecoration);
			}
		}

		// Token: 0x06001AED RID: 6893 RVA: 0x000D8188 File Offset: 0x000D6788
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

		// Token: 0x06001AEE RID: 6894 RVA: 0x000D81CF File Offset: 0x000D67CF
		public TextDecorationCollection()
		{
			this._collection = default(FrugalStructList<TextDecoration>);
		}

		// Token: 0x06001AEF RID: 6895 RVA: 0x000D81E3 File Offset: 0x000D67E3
		public TextDecorationCollection(int capacity)
		{
			this._collection = new FrugalStructList<TextDecoration>(capacity);
		}

		// Token: 0x06001AF0 RID: 6896 RVA: 0x000D81F8 File Offset: 0x000D67F8
		public TextDecorationCollection(IEnumerable<TextDecoration> collection)
		{
			base.WritePreamble();
			if (collection != null)
			{
				bool flag = true;
				ICollection<TextDecoration> collection2 = collection as ICollection<TextDecoration>;
				if (collection2 != null)
				{
					this._collection = new FrugalStructList<TextDecoration>(collection2);
				}
				else
				{
					ICollection collection3 = collection as ICollection;
					if (collection3 != null)
					{
						this._collection = new FrugalStructList<TextDecoration>(collection3);
					}
					else
					{
						this._collection = default(FrugalStructList<TextDecoration>);
						foreach (TextDecoration textDecoration in collection)
						{
							if (textDecoration == null)
							{
								throw new ArgumentException(SR.Get("Collection_NoNull"));
							}
							TextDecoration textDecoration2 = textDecoration;
							base.OnFreezablePropertyChanged(null, textDecoration2);
							this._collection.Add(textDecoration2);
						}
						flag = false;
					}
				}
				if (flag)
				{
					foreach (TextDecoration textDecoration3 in collection)
					{
						if (textDecoration3 == null)
						{
							throw new ArgumentException(SR.Get("Collection_NoNull"));
						}
						base.OnFreezablePropertyChanged(null, textDecoration3);
					}
				}
				base.WritePostscript();
				return;
			}
			throw new ArgumentNullException("collection");
		}

		// Token: 0x06001AF1 RID: 6897 RVA: 0x000D8318 File Offset: 0x000D6918
		[FriendAccessAllowed]
		internal bool ValueEquals(TextDecorationCollection textDecorations)
		{
			if (textDecorations == null)
			{
				return false;
			}
			if (this == textDecorations)
			{
				return true;
			}
			if (this.Count != textDecorations.Count)
			{
				return false;
			}
			for (int i = 0; i < this.Count; i++)
			{
				if (!this[i].ValueEquals(textDecorations[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001AF2 RID: 6898 RVA: 0x000D836C File Offset: 0x000D696C
		[CLSCompliant(false)]
		public void Add(IEnumerable<TextDecoration> textDecorations)
		{
			if (textDecorations == null)
			{
				throw new ArgumentNullException("textDecorations");
			}
			foreach (TextDecoration value in textDecorations)
			{
				this.Add(value);
			}
		}

		// Token: 0x06001AF3 RID: 6899 RVA: 0x000D83C4 File Offset: 0x000D69C4
		public bool TryRemove(IEnumerable<TextDecoration> textDecorations, out TextDecorationCollection result)
		{
			if (textDecorations == null)
			{
				throw new ArgumentNullException("textDecorations");
			}
			bool result2 = false;
			result = this.Clone();
			foreach (TextDecoration textDecoration in textDecorations)
			{
				for (int i = result.Count - 1; i >= 0; i--)
				{
					if (result[i].ValueEquals(textDecoration))
					{
						result.RemoveAt(i);
						result2 = true;
					}
				}
			}
			return result2;
		}

		// Token: 0x04001099 RID: 4249
		private static TextDecorationCollection s_empty;

		// Token: 0x0400109A RID: 4250
		internal FrugalStructList<TextDecoration> _collection;

		// Token: 0x0400109B RID: 4251
		internal uint _version;

		// Token: 0x02000289 RID: 649
		public struct Enumerator : IEnumerator, IEnumerator<TextDecoration>, IDisposable
		{
			// Token: 0x06001C58 RID: 7256 RVA: 0x000DCDC5 File Offset: 0x000DB3C5
			internal Enumerator(TextDecorationCollection list)
			{
				this._list = list;
				this._version = list._version;
				this._index = -1;
				this._current = null;
			}

			// Token: 0x06001C59 RID: 7257 RVA: 0x00087B63 File Offset: 0x00086163
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06001C5A RID: 7258 RVA: 0x000DCDE8 File Offset: 0x000DB3E8
			public bool MoveNext()
			{
				this._list.ReadPreamble();
				if (this._version != this._list._version)
				{
					throw new InvalidOperationException(SR.Get("Enumerator_CollectionChanged"));
				}
				if (this._index > -2 && this._index < this._list._collection.Count - 1)
				{
					TextDecorationCollection list = this._list;
					int index = this._index + 1;
					this._index = index;
					this._current = list._collection[index];
					return true;
				}
				this._index = -2;
				return false;
			}

			// Token: 0x06001C5B RID: 7259 RVA: 0x000DCE79 File Offset: 0x000DB479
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

			// Token: 0x1700056F RID: 1391
			// (get) Token: 0x06001C5C RID: 7260 RVA: 0x000DCEB0 File Offset: 0x000DB4B0
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x17000570 RID: 1392
			// (get) Token: 0x06001C5D RID: 7261 RVA: 0x000DCEB8 File Offset: 0x000DB4B8
			public TextDecoration Current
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

			// Token: 0x040012DF RID: 4831
			private TextDecoration _current;

			// Token: 0x040012E0 RID: 4832
			private TextDecorationCollection _list;

			// Token: 0x040012E1 RID: 4833
			private uint _version;

			// Token: 0x040012E2 RID: 4834
			private int _index;
		}
	}
}
