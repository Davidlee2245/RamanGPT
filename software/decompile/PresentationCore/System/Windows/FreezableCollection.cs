using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows.Media.Animation;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows
{
	// Token: 0x02000451 RID: 1105
	public class FreezableCollection<T> : Animatable, IList, ICollection, IEnumerable, IList<T>, ICollection<T>, IEnumerable<!0>, INotifyCollectionChanged, INotifyPropertyChanged where T : DependencyObject
	{
		// Token: 0x06002F01 RID: 12033 RVA: 0x0012974A File Offset: 0x00127D4A
		public FreezableCollection()
		{
			this._collection = new List<T>();
		}

		// Token: 0x06002F02 RID: 12034 RVA: 0x00129768 File Offset: 0x00127D68
		public FreezableCollection(int capacity)
		{
			this._collection = new List<T>(capacity);
		}

		// Token: 0x06002F03 RID: 12035 RVA: 0x00129788 File Offset: 0x00127D88
		public FreezableCollection(IEnumerable<T> collection)
		{
			base.WritePreamble();
			if (collection != null)
			{
				int count = this.GetCount(collection);
				if (count > 0)
				{
					this._collection = new List<T>(count);
				}
				else
				{
					this._collection = new List<T>();
				}
				foreach (T t in collection)
				{
					if (t == null)
					{
						throw new ArgumentException(SR.Get("Collection_NoNull"));
					}
					base.OnFreezablePropertyChanged(null, t);
					this._collection.Add(t);
				}
				base.WritePostscript();
				return;
			}
			throw new ArgumentNullException("collection");
		}

		// Token: 0x06002F04 RID: 12036 RVA: 0x00129850 File Offset: 0x00127E50
		public new FreezableCollection<T> Clone()
		{
			return (FreezableCollection<T>)base.Clone();
		}

		// Token: 0x06002F05 RID: 12037 RVA: 0x0012985D File Offset: 0x00127E5D
		public new FreezableCollection<T> CloneCurrentValue()
		{
			return (FreezableCollection<T>)base.CloneCurrentValue();
		}

		// Token: 0x06002F06 RID: 12038 RVA: 0x0012986A File Offset: 0x00127E6A
		public void Add(T value)
		{
			this.AddHelper(value);
		}

		// Token: 0x06002F07 RID: 12039 RVA: 0x00129874 File Offset: 0x00127E74
		public void Clear()
		{
			this.CheckReentrancy();
			base.WritePreamble();
			for (int i = this._collection.Count - 1; i >= 0; i--)
			{
				base.OnFreezablePropertyChanged(this._collection[i], null);
			}
			this._collection.Clear();
			this._version += 1U;
			base.WritePostscript();
			this.OnCollectionChanged(NotifyCollectionChangedAction.Reset, 0, default(T), 0, default(T));
		}

		// Token: 0x06002F08 RID: 12040 RVA: 0x001298F7 File Offset: 0x00127EF7
		public bool Contains(T value)
		{
			base.ReadPreamble();
			return this._collection.Contains(value);
		}

		// Token: 0x06002F09 RID: 12041 RVA: 0x0012990B File Offset: 0x00127F0B
		public int IndexOf(T value)
		{
			base.ReadPreamble();
			return this._collection.IndexOf(value);
		}

		// Token: 0x06002F0A RID: 12042 RVA: 0x00129920 File Offset: 0x00127F20
		public void Insert(int index, T value)
		{
			if (value == null)
			{
				throw new ArgumentException(SR.Get("Collection_NoNull"));
			}
			this.CheckReentrancy();
			base.WritePreamble();
			base.OnFreezablePropertyChanged(null, value);
			this._collection.Insert(index, value);
			this._version += 1U;
			base.WritePostscript();
			this.OnCollectionChanged(NotifyCollectionChangedAction.Add, 0, default(T), index, value);
		}

		// Token: 0x06002F0B RID: 12043 RVA: 0x00129994 File Offset: 0x00127F94
		public bool Remove(T value)
		{
			base.WritePreamble();
			int num = this.IndexOf(value);
			if (num >= 0)
			{
				this.CheckReentrancy();
				T t = this._collection[num];
				base.OnFreezablePropertyChanged(t, null);
				this._collection.RemoveAt(num);
				this._version += 1U;
				base.WritePostscript();
				this.OnCollectionChanged(NotifyCollectionChangedAction.Remove, num, t, 0, default(T));
				return true;
			}
			return false;
		}

		// Token: 0x06002F0C RID: 12044 RVA: 0x00129A0C File Offset: 0x0012800C
		public void RemoveAt(int index)
		{
			T oldValue = this._collection[index];
			this.RemoveAtWithoutFiringPublicEvents(index);
			base.WritePostscript();
			this.OnCollectionChanged(NotifyCollectionChangedAction.Remove, index, oldValue, 0, default(T));
		}

		// Token: 0x06002F0D RID: 12045 RVA: 0x00129A48 File Offset: 0x00128048
		internal void RemoveAtWithoutFiringPublicEvents(int index)
		{
			this.CheckReentrancy();
			base.WritePreamble();
			T t = this._collection[index];
			base.OnFreezablePropertyChanged(t, null);
			this._collection.RemoveAt(index);
			this._version += 1U;
		}

		// Token: 0x170008E6 RID: 2278
		public T this[int index]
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
				this.CheckReentrancy();
				base.WritePreamble();
				T t = this._collection[index];
				bool flag = t != value;
				if (flag)
				{
					base.OnFreezablePropertyChanged(t, value);
					this._collection[index] = value;
				}
				this._version += 1U;
				base.WritePostscript();
				if (flag)
				{
					this.OnCollectionChanged(NotifyCollectionChangedAction.Replace, index, t, index, value);
				}
			}
		}

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x06002F10 RID: 12048 RVA: 0x00129B3E File Offset: 0x0012813E
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._collection.Count;
			}
		}

		// Token: 0x06002F11 RID: 12049 RVA: 0x00129B54 File Offset: 0x00128154
		public void CopyTo(T[] array, int index)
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

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x06002F12 RID: 12050 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool ICollection<!0>.IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x06002F13 RID: 12051 RVA: 0x00129BA3 File Offset: 0x001281A3
		public FreezableCollection<T>.Enumerator GetEnumerator()
		{
			base.ReadPreamble();
			return new FreezableCollection<T>.Enumerator(this);
		}

		// Token: 0x06002F14 RID: 12052 RVA: 0x00129BB1 File Offset: 0x001281B1
		IEnumerator<T> IEnumerable<!0>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x06002F15 RID: 12053 RVA: 0x00129BBE File Offset: 0x001281BE
		bool IList.IsReadOnly
		{
			get
			{
				return ((ICollection<T>)this).IsReadOnly;
			}
		}

		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x06002F16 RID: 12054 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool IList.IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x170008EB RID: 2283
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

		// Token: 0x06002F19 RID: 12057 RVA: 0x00129BE4 File Offset: 0x001281E4
		int IList.Add(object value)
		{
			return this.AddHelper(this.Cast(value));
		}

		// Token: 0x06002F1A RID: 12058 RVA: 0x00129BF3 File Offset: 0x001281F3
		bool IList.Contains(object value)
		{
			return this.Contains(value as T);
		}

		// Token: 0x06002F1B RID: 12059 RVA: 0x00129C06 File Offset: 0x00128206
		int IList.IndexOf(object value)
		{
			return this.IndexOf(value as T);
		}

		// Token: 0x06002F1C RID: 12060 RVA: 0x00129C19 File Offset: 0x00128219
		void IList.Insert(int index, object value)
		{
			this.Insert(index, this.Cast(value));
		}

		// Token: 0x06002F1D RID: 12061 RVA: 0x00129C29 File Offset: 0x00128229
		void IList.Remove(object value)
		{
			this.Remove(value as T);
		}

		// Token: 0x06002F1E RID: 12062 RVA: 0x00129C40 File Offset: 0x00128240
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

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x06002F1F RID: 12063 RVA: 0x000AA610 File Offset: 0x000A8C10
		bool ICollection.IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x06002F20 RID: 12064 RVA: 0x000AA62B File Offset: 0x000A8C2B
		object ICollection.SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return this;
			}
		}

		// Token: 0x06002F21 RID: 12065 RVA: 0x00129BB1 File Offset: 0x001281B1
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x14000180 RID: 384
		// (add) Token: 0x06002F22 RID: 12066 RVA: 0x00129D0C File Offset: 0x0012830C
		// (remove) Token: 0x06002F23 RID: 12067 RVA: 0x00129D15 File Offset: 0x00128315
		event NotifyCollectionChangedEventHandler INotifyCollectionChanged.CollectionChanged
		{
			add
			{
				this.CollectionChanged += value;
			}
			remove
			{
				this.CollectionChanged -= value;
			}
		}

		// Token: 0x14000181 RID: 385
		// (add) Token: 0x06002F24 RID: 12068 RVA: 0x00129D20 File Offset: 0x00128320
		// (remove) Token: 0x06002F25 RID: 12069 RVA: 0x00129D58 File Offset: 0x00128358
		private event NotifyCollectionChangedEventHandler CollectionChanged;

		// Token: 0x06002F26 RID: 12070 RVA: 0x00129D90 File Offset: 0x00128390
		private void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
		{
			if (this.CollectionChanged != null)
			{
				using (this.BlockReentrancy())
				{
					this.CollectionChanged(this, e);
				}
			}
		}

		// Token: 0x14000182 RID: 386
		// (add) Token: 0x06002F27 RID: 12071 RVA: 0x00129DD8 File Offset: 0x001283D8
		// (remove) Token: 0x06002F28 RID: 12072 RVA: 0x00129DE1 File Offset: 0x001283E1
		event PropertyChangedEventHandler INotifyPropertyChanged.PropertyChanged
		{
			add
			{
				this.PrivatePropertyChanged += value;
			}
			remove
			{
				this.PrivatePropertyChanged -= value;
			}
		}

		// Token: 0x14000183 RID: 387
		// (add) Token: 0x06002F29 RID: 12073 RVA: 0x00129DEC File Offset: 0x001283EC
		// (remove) Token: 0x06002F2A RID: 12074 RVA: 0x00129E24 File Offset: 0x00128424
		private event PropertyChangedEventHandler PrivatePropertyChanged;

		// Token: 0x06002F2B RID: 12075 RVA: 0x00129E59 File Offset: 0x00128459
		private void OnPropertyChanged(PropertyChangedEventArgs e)
		{
			if (this.PrivatePropertyChanged != null)
			{
				this.PrivatePropertyChanged(this, e);
			}
		}

		// Token: 0x06002F2C RID: 12076 RVA: 0x00129E70 File Offset: 0x00128470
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

		// Token: 0x06002F2D RID: 12077 RVA: 0x00129EBC File Offset: 0x001284BC
		private T Cast(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is T))
			{
				throw new ArgumentException(SR.Get("Collection_BadType", new object[]
				{
					base.GetType().Name,
					value.GetType().Name,
					"T"
				}));
			}
			return (T)((object)value);
		}

		// Token: 0x06002F2E RID: 12078 RVA: 0x00129F20 File Offset: 0x00128520
		private int GetCount(IEnumerable<T> enumerable)
		{
			ICollection collection = enumerable as ICollection;
			if (collection != null)
			{
				return collection.Count;
			}
			ICollection<T> collection2 = enumerable as ICollection<!0>;
			if (collection2 != null)
			{
				return collection2.Count;
			}
			return -1;
		}

		// Token: 0x06002F2F RID: 12079 RVA: 0x00129F50 File Offset: 0x00128550
		private int AddHelper(T value)
		{
			this.CheckReentrancy();
			int num = this.AddWithoutFiringPublicEvents(value);
			base.WritePostscript();
			this.OnCollectionChanged(NotifyCollectionChangedAction.Add, 0, default(T), num - 1, value);
			return num;
		}

		// Token: 0x06002F30 RID: 12080 RVA: 0x00129F88 File Offset: 0x00128588
		internal int AddWithoutFiringPublicEvents(T value)
		{
			if (value == null)
			{
				throw new ArgumentException(SR.Get("Collection_NoNull"));
			}
			base.WritePreamble();
			base.OnFreezablePropertyChanged(null, value);
			this._collection.Add(value);
			this._version += 1U;
			return this._collection.Count;
		}

		// Token: 0x06002F31 RID: 12081 RVA: 0x00129FE8 File Offset: 0x001285E8
		private void OnCollectionChanged(NotifyCollectionChangedAction action, int oldIndex, T oldValue, int newIndex, T newValue)
		{
			if (this.PrivatePropertyChanged == null && this.CollectionChanged == null)
			{
				return;
			}
			using (this.BlockReentrancy())
			{
				if (this.PrivatePropertyChanged != null)
				{
					if (action != NotifyCollectionChangedAction.Replace && action != NotifyCollectionChangedAction.Move)
					{
						this.OnPropertyChanged(new PropertyChangedEventArgs("Count"));
					}
					this.OnPropertyChanged(new PropertyChangedEventArgs("Item[]"));
				}
				if (this.CollectionChanged != null)
				{
					NotifyCollectionChangedEventArgs e;
					switch (action)
					{
					case NotifyCollectionChangedAction.Add:
						e = new NotifyCollectionChangedEventArgs(action, newValue, newIndex);
						goto IL_BF;
					case NotifyCollectionChangedAction.Remove:
						e = new NotifyCollectionChangedEventArgs(action, oldValue, oldIndex);
						goto IL_BF;
					case NotifyCollectionChangedAction.Replace:
						e = new NotifyCollectionChangedEventArgs(action, newValue, oldValue, newIndex);
						goto IL_BF;
					case NotifyCollectionChangedAction.Reset:
						e = new NotifyCollectionChangedEventArgs(action);
						goto IL_BF;
					}
					throw new InvalidOperationException(SR.Get("Freezable_UnexpectedChange"));
					IL_BF:
					this.OnCollectionChanged(e);
				}
			}
		}

		// Token: 0x06002F32 RID: 12082 RVA: 0x0012A0D8 File Offset: 0x001286D8
		protected override Freezable CreateInstanceCore()
		{
			return new FreezableCollection<T>();
		}

		// Token: 0x06002F33 RID: 12083 RVA: 0x0012A0E0 File Offset: 0x001286E0
		private void CloneCommon(FreezableCollection<T> source, FreezableCollection<T>.CloneCommonType cloneType)
		{
			int count = source._collection.Count;
			this._collection = new List<T>(count);
			for (int i = 0; i < count; i++)
			{
				T t = source._collection[i];
				Freezable freezable = t as Freezable;
				if (freezable != null)
				{
					switch (cloneType)
					{
					case FreezableCollection<T>.CloneCommonType.Clone:
						t = (freezable.Clone() as T);
						break;
					case FreezableCollection<T>.CloneCommonType.CloneCurrentValue:
						t = (freezable.CloneCurrentValue() as T);
						break;
					case FreezableCollection<T>.CloneCommonType.GetAsFrozen:
						t = (freezable.GetAsFrozen() as T);
						break;
					case FreezableCollection<T>.CloneCommonType.GetCurrentValueAsFrozen:
						t = (freezable.GetCurrentValueAsFrozen() as T);
						break;
					default:
						Invariant.Assert(false, "Invalid CloneCommonType encountered.");
						break;
					}
					if (t == null)
					{
						throw new InvalidOperationException(SR.Get("Freezable_CloneInvalidType", new object[]
						{
							typeof(T).Name
						}));
					}
				}
				base.OnFreezablePropertyChanged(null, t);
				this._collection.Add(t);
			}
		}

		// Token: 0x06002F34 RID: 12084 RVA: 0x0012A1F0 File Offset: 0x001287F0
		protected override void CloneCore(Freezable source)
		{
			base.CloneCore(source);
			FreezableCollection<T> source2 = (FreezableCollection<T>)source;
			this.CloneCommon(source2, FreezableCollection<T>.CloneCommonType.Clone);
		}

		// Token: 0x06002F35 RID: 12085 RVA: 0x0012A214 File Offset: 0x00128814
		protected override void CloneCurrentValueCore(Freezable source)
		{
			base.CloneCurrentValueCore(source);
			FreezableCollection<T> source2 = (FreezableCollection<T>)source;
			this.CloneCommon(source2, FreezableCollection<T>.CloneCommonType.CloneCurrentValue);
		}

		// Token: 0x06002F36 RID: 12086 RVA: 0x0012A238 File Offset: 0x00128838
		protected override void GetAsFrozenCore(Freezable source)
		{
			base.GetAsFrozenCore(source);
			FreezableCollection<T> source2 = (FreezableCollection<T>)source;
			this.CloneCommon(source2, FreezableCollection<T>.CloneCommonType.GetAsFrozen);
		}

		// Token: 0x06002F37 RID: 12087 RVA: 0x0012A25C File Offset: 0x0012885C
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			base.GetCurrentValueAsFrozenCore(source);
			FreezableCollection<T> source2 = (FreezableCollection<T>)source;
			this.CloneCommon(source2, FreezableCollection<T>.CloneCommonType.GetCurrentValueAsFrozen);
		}

		// Token: 0x06002F38 RID: 12088 RVA: 0x0012A280 File Offset: 0x00128880
		protected override bool FreezeCore(bool isChecking)
		{
			bool flag = base.FreezeCore(isChecking);
			int count = this._collection.Count;
			int num = 0;
			while (num < count && flag)
			{
				T t = this._collection[num];
				Freezable freezable = t as Freezable;
				if (freezable != null)
				{
					flag &= Freezable.Freeze(freezable, isChecking);
				}
				else
				{
					flag &= (t.Dispatcher == null);
				}
				num++;
			}
			return flag;
		}

		// Token: 0x06002F39 RID: 12089 RVA: 0x0012A2EE File Offset: 0x001288EE
		private IDisposable BlockReentrancy()
		{
			this._monitor.Enter();
			return this._monitor;
		}

		// Token: 0x06002F3A RID: 12090 RVA: 0x0012A301 File Offset: 0x00128901
		private void CheckReentrancy()
		{
			if (this._monitor.Busy)
			{
				throw new InvalidOperationException(SR.Get("Freezable_Reentrant"));
			}
		}

		// Token: 0x04001EF1 RID: 7921
		internal List<T> _collection;

		// Token: 0x04001EF2 RID: 7922
		internal uint _version;

		// Token: 0x04001EF3 RID: 7923
		private const string CountPropertyName = "Count";

		// Token: 0x04001EF4 RID: 7924
		private const string IndexerPropertyName = "Item[]";

		// Token: 0x04001EF5 RID: 7925
		private FreezableCollection<T>.SimpleMonitor _monitor = new FreezableCollection<T>.SimpleMonitor();

		// Token: 0x02000452 RID: 1106
		private enum CloneCommonType
		{
			// Token: 0x04001EF7 RID: 7927
			Clone,
			// Token: 0x04001EF8 RID: 7928
			CloneCurrentValue,
			// Token: 0x04001EF9 RID: 7929
			GetAsFrozen,
			// Token: 0x04001EFA RID: 7930
			GetCurrentValueAsFrozen
		}

		// Token: 0x02000453 RID: 1107
		public struct Enumerator : IEnumerator, IEnumerator<!0>, IDisposable
		{
			// Token: 0x06002F3B RID: 12091 RVA: 0x0012A320 File Offset: 0x00128920
			internal Enumerator(FreezableCollection<T> list)
			{
				this._list = list;
				this._version = list._version;
				this._index = -1;
				this._current = default(T);
			}

			// Token: 0x06002F3C RID: 12092 RVA: 0x00087B63 File Offset: 0x00086163
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06002F3D RID: 12093 RVA: 0x0012A348 File Offset: 0x00128948
			public bool MoveNext()
			{
				this._list.ReadPreamble();
				if (this._version != this._list._version)
				{
					throw new InvalidOperationException(SR.Get("Enumerator_CollectionChanged"));
				}
				if (this._index > -2 && this._index < this._list._collection.Count - 1)
				{
					List<T> collection = this._list._collection;
					int index = this._index + 1;
					this._index = index;
					this._current = collection[index];
					return true;
				}
				this._index = -2;
				return false;
			}

			// Token: 0x06002F3E RID: 12094 RVA: 0x0012A3D9 File Offset: 0x001289D9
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

			// Token: 0x170008EE RID: 2286
			// (get) Token: 0x06002F3F RID: 12095 RVA: 0x0012A410 File Offset: 0x00128A10
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x170008EF RID: 2287
			// (get) Token: 0x06002F40 RID: 12096 RVA: 0x0012A41D File Offset: 0x00128A1D
			public T Current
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

			// Token: 0x04001EFB RID: 7931
			private T _current;

			// Token: 0x04001EFC RID: 7932
			private FreezableCollection<T> _list;

			// Token: 0x04001EFD RID: 7933
			private uint _version;

			// Token: 0x04001EFE RID: 7934
			private int _index;
		}

		// Token: 0x02000454 RID: 1108
		private class SimpleMonitor : IDisposable
		{
			// Token: 0x06002F41 RID: 12097 RVA: 0x0012A457 File Offset: 0x00128A57
			public void Enter()
			{
				this._busyCount++;
			}

			// Token: 0x06002F42 RID: 12098 RVA: 0x0012A467 File Offset: 0x00128A67
			public void Dispose()
			{
				this._busyCount--;
				GC.SuppressFinalize(this);
			}

			// Token: 0x170008F0 RID: 2288
			// (get) Token: 0x06002F43 RID: 12099 RVA: 0x0012A47D File Offset: 0x00128A7D
			public bool Busy
			{
				get
				{
					return this._busyCount > 0;
				}
			}

			// Token: 0x04001EFF RID: 7935
			private int _busyCount;
		}
	}
}
