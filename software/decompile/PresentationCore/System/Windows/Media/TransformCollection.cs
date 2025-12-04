using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Media.Animation;
using MS.Internal.Collections;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.Windows.Media
{
	// Token: 0x020003FB RID: 1019
	public sealed class TransformCollection : Animatable, IList, ICollection, IEnumerable, IList<Transform>, ICollection<Transform>, IEnumerable<Transform>
	{
		// Token: 0x06002AC4 RID: 10948 RVA: 0x00119021 File Offset: 0x00117621
		public new TransformCollection Clone()
		{
			return (TransformCollection)base.Clone();
		}

		// Token: 0x06002AC5 RID: 10949 RVA: 0x0011902E File Offset: 0x0011762E
		public new TransformCollection CloneCurrentValue()
		{
			return (TransformCollection)base.CloneCurrentValue();
		}

		// Token: 0x06002AC6 RID: 10950 RVA: 0x0011903B File Offset: 0x0011763B
		public void Add(Transform value)
		{
			this.AddHelper(value);
		}

		// Token: 0x06002AC7 RID: 10951 RVA: 0x00119048 File Offset: 0x00117648
		public void Clear()
		{
			base.WritePreamble();
			FrugalStructList<Transform> collection = this._collection;
			this._collection = new FrugalStructList<Transform>(this._collection.Capacity);
			for (int i = collection.Count - 1; i >= 0; i--)
			{
				base.OnFreezablePropertyChanged(collection[i], null);
				this.OnRemove(collection[i]);
			}
			this._version += 1U;
			base.WritePostscript();
		}

		// Token: 0x06002AC8 RID: 10952 RVA: 0x001190BD File Offset: 0x001176BD
		public bool Contains(Transform value)
		{
			base.ReadPreamble();
			return this._collection.Contains(value);
		}

		// Token: 0x06002AC9 RID: 10953 RVA: 0x001190D1 File Offset: 0x001176D1
		public int IndexOf(Transform value)
		{
			base.ReadPreamble();
			return this._collection.IndexOf(value);
		}

		// Token: 0x06002ACA RID: 10954 RVA: 0x001190E8 File Offset: 0x001176E8
		public void Insert(int index, Transform value)
		{
			if (value == null)
			{
				throw new ArgumentException(SR.Get("Collection_NoNull"));
			}
			base.WritePreamble();
			base.OnFreezablePropertyChanged(null, value);
			this._collection.Insert(index, value);
			this.OnInsert(value);
			this._version += 1U;
			base.WritePostscript();
		}

		// Token: 0x06002ACB RID: 10955 RVA: 0x00119140 File Offset: 0x00117740
		public bool Remove(Transform value)
		{
			base.WritePreamble();
			int num = this.IndexOf(value);
			if (num >= 0)
			{
				Transform oldValue = this._collection[num];
				base.OnFreezablePropertyChanged(oldValue, null);
				this._collection.RemoveAt(num);
				this.OnRemove(oldValue);
				this._version += 1U;
				base.WritePostscript();
				return true;
			}
			return false;
		}

		// Token: 0x06002ACC RID: 10956 RVA: 0x0011919E File Offset: 0x0011779E
		public void RemoveAt(int index)
		{
			this.RemoveAtWithoutFiringPublicEvents(index);
			base.WritePostscript();
		}

		// Token: 0x06002ACD RID: 10957 RVA: 0x001191B0 File Offset: 0x001177B0
		internal void RemoveAtWithoutFiringPublicEvents(int index)
		{
			base.WritePreamble();
			Transform oldValue = this._collection[index];
			base.OnFreezablePropertyChanged(oldValue, null);
			this._collection.RemoveAt(index);
			this.OnRemove(oldValue);
			this._version += 1U;
		}

		// Token: 0x17000843 RID: 2115
		public Transform this[int index]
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
					Transform oldValue = this._collection[index];
					base.OnFreezablePropertyChanged(oldValue, value);
					this._collection[index] = value;
					this.OnSet(oldValue, value);
				}
				this._version += 1U;
				base.WritePostscript();
			}
		}

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x06002AD0 RID: 10960 RVA: 0x00119283 File Offset: 0x00117883
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._collection.Count;
			}
		}

		// Token: 0x06002AD1 RID: 10961 RVA: 0x00119298 File Offset: 0x00117898
		public void CopyTo(Transform[] array, int index)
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

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x06002AD2 RID: 10962 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool ICollection<Transform>.IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x06002AD3 RID: 10963 RVA: 0x001192E7 File Offset: 0x001178E7
		public TransformCollection.Enumerator GetEnumerator()
		{
			base.ReadPreamble();
			return new TransformCollection.Enumerator(this);
		}

		// Token: 0x06002AD4 RID: 10964 RVA: 0x001192F5 File Offset: 0x001178F5
		IEnumerator<Transform> IEnumerable<Transform>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x06002AD5 RID: 10965 RVA: 0x00119302 File Offset: 0x00117902
		bool IList.IsReadOnly
		{
			get
			{
				return ((ICollection<Transform>)this).IsReadOnly;
			}
		}

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x06002AD6 RID: 10966 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool IList.IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x17000848 RID: 2120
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

		// Token: 0x06002AD9 RID: 10969 RVA: 0x00119323 File Offset: 0x00117923
		int IList.Add(object value)
		{
			return this.AddHelper(this.Cast(value));
		}

		// Token: 0x06002ADA RID: 10970 RVA: 0x00119332 File Offset: 0x00117932
		bool IList.Contains(object value)
		{
			return this.Contains(value as Transform);
		}

		// Token: 0x06002ADB RID: 10971 RVA: 0x00119340 File Offset: 0x00117940
		int IList.IndexOf(object value)
		{
			return this.IndexOf(value as Transform);
		}

		// Token: 0x06002ADC RID: 10972 RVA: 0x0011934E File Offset: 0x0011794E
		void IList.Insert(int index, object value)
		{
			this.Insert(index, this.Cast(value));
		}

		// Token: 0x06002ADD RID: 10973 RVA: 0x0011935E File Offset: 0x0011795E
		void IList.Remove(object value)
		{
			this.Remove(value as Transform);
		}

		// Token: 0x06002ADE RID: 10974 RVA: 0x00119370 File Offset: 0x00117970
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

		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x06002ADF RID: 10975 RVA: 0x000AA610 File Offset: 0x000A8C10
		bool ICollection.IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x06002AE0 RID: 10976 RVA: 0x000AA62B File Offset: 0x000A8C2B
		object ICollection.SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return this;
			}
		}

		// Token: 0x06002AE1 RID: 10977 RVA: 0x001192F5 File Offset: 0x001178F5
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x06002AE2 RID: 10978 RVA: 0x00119434 File Offset: 0x00117A34
		internal static TransformCollection Empty
		{
			get
			{
				if (TransformCollection.s_empty == null)
				{
					TransformCollection transformCollection = new TransformCollection();
					transformCollection.Freeze();
					TransformCollection.s_empty = transformCollection;
				}
				return TransformCollection.s_empty;
			}
		}

		// Token: 0x06002AE3 RID: 10979 RVA: 0x00119452 File Offset: 0x00117A52
		internal Transform Internal_GetItem(int i)
		{
			return this._collection[i];
		}

		// Token: 0x06002AE4 RID: 10980 RVA: 0x00119460 File Offset: 0x00117A60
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

		// Token: 0x06002AE5 RID: 10981 RVA: 0x001194A8 File Offset: 0x00117AA8
		private Transform Cast(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is Transform))
			{
				throw new ArgumentException(SR.Get("Collection_BadType", new object[]
				{
					base.GetType().Name,
					value.GetType().Name,
					"Transform"
				}));
			}
			return (Transform)value;
		}

		// Token: 0x06002AE6 RID: 10982 RVA: 0x0011950B File Offset: 0x00117B0B
		private int AddHelper(Transform value)
		{
			int result = this.AddWithoutFiringPublicEvents(value);
			base.WritePostscript();
			return result;
		}

		// Token: 0x06002AE7 RID: 10983 RVA: 0x0011951C File Offset: 0x00117B1C
		internal int AddWithoutFiringPublicEvents(Transform value)
		{
			if (value == null)
			{
				throw new ArgumentException(SR.Get("Collection_NoNull"));
			}
			base.WritePreamble();
			base.OnFreezablePropertyChanged(null, value);
			int result = this._collection.Add(value);
			this.OnInsert(value);
			this._version += 1U;
			return result;
		}

		// Token: 0x14000172 RID: 370
		// (add) Token: 0x06002AE8 RID: 10984 RVA: 0x00119570 File Offset: 0x00117B70
		// (remove) Token: 0x06002AE9 RID: 10985 RVA: 0x001195A8 File Offset: 0x00117BA8
		internal event ItemInsertedHandler ItemInserted;

		// Token: 0x14000173 RID: 371
		// (add) Token: 0x06002AEA RID: 10986 RVA: 0x001195E0 File Offset: 0x00117BE0
		// (remove) Token: 0x06002AEB RID: 10987 RVA: 0x00119618 File Offset: 0x00117C18
		internal event ItemRemovedHandler ItemRemoved;

		// Token: 0x06002AEC RID: 10988 RVA: 0x0011964D File Offset: 0x00117C4D
		private void OnInsert(object item)
		{
			if (this.ItemInserted != null)
			{
				this.ItemInserted(this, item);
			}
		}

		// Token: 0x06002AED RID: 10989 RVA: 0x00119664 File Offset: 0x00117C64
		private void OnRemove(object oldValue)
		{
			if (this.ItemRemoved != null)
			{
				this.ItemRemoved(this, oldValue);
			}
		}

		// Token: 0x06002AEE RID: 10990 RVA: 0x0011967B File Offset: 0x00117C7B
		private void OnSet(object oldValue, object newValue)
		{
			this.OnInsert(newValue);
			this.OnRemove(oldValue);
		}

		// Token: 0x06002AEF RID: 10991 RVA: 0x0011968B File Offset: 0x00117C8B
		protected override Freezable CreateInstanceCore()
		{
			return new TransformCollection();
		}

		// Token: 0x06002AF0 RID: 10992 RVA: 0x00119694 File Offset: 0x00117C94
		protected override void CloneCore(Freezable source)
		{
			TransformCollection transformCollection = (TransformCollection)source;
			base.CloneCore(source);
			int count = transformCollection._collection.Count;
			this._collection = new FrugalStructList<Transform>(count);
			for (int i = 0; i < count; i++)
			{
				Transform transform = transformCollection._collection[i].Clone();
				base.OnFreezablePropertyChanged(null, transform);
				this._collection.Add(transform);
				this.OnInsert(transform);
			}
		}

		// Token: 0x06002AF1 RID: 10993 RVA: 0x00119704 File Offset: 0x00117D04
		protected override void CloneCurrentValueCore(Freezable source)
		{
			TransformCollection transformCollection = (TransformCollection)source;
			base.CloneCurrentValueCore(source);
			int count = transformCollection._collection.Count;
			this._collection = new FrugalStructList<Transform>(count);
			for (int i = 0; i < count; i++)
			{
				Transform transform = transformCollection._collection[i].CloneCurrentValue();
				base.OnFreezablePropertyChanged(null, transform);
				this._collection.Add(transform);
				this.OnInsert(transform);
			}
		}

		// Token: 0x06002AF2 RID: 10994 RVA: 0x00119774 File Offset: 0x00117D74
		protected override void GetAsFrozenCore(Freezable source)
		{
			TransformCollection transformCollection = (TransformCollection)source;
			base.GetAsFrozenCore(source);
			int count = transformCollection._collection.Count;
			this._collection = new FrugalStructList<Transform>(count);
			for (int i = 0; i < count; i++)
			{
				Transform transform = (Transform)transformCollection._collection[i].GetAsFrozen();
				base.OnFreezablePropertyChanged(null, transform);
				this._collection.Add(transform);
				this.OnInsert(transform);
			}
		}

		// Token: 0x06002AF3 RID: 10995 RVA: 0x001197E8 File Offset: 0x00117DE8
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			TransformCollection transformCollection = (TransformCollection)source;
			base.GetCurrentValueAsFrozenCore(source);
			int count = transformCollection._collection.Count;
			this._collection = new FrugalStructList<Transform>(count);
			for (int i = 0; i < count; i++)
			{
				Transform transform = (Transform)transformCollection._collection[i].GetCurrentValueAsFrozen();
				base.OnFreezablePropertyChanged(null, transform);
				this._collection.Add(transform);
				this.OnInsert(transform);
			}
		}

		// Token: 0x06002AF4 RID: 10996 RVA: 0x0011985C File Offset: 0x00117E5C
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

		// Token: 0x06002AF5 RID: 10997 RVA: 0x001198A3 File Offset: 0x00117EA3
		public TransformCollection()
		{
			this._collection = default(FrugalStructList<Transform>);
		}

		// Token: 0x06002AF6 RID: 10998 RVA: 0x001198B7 File Offset: 0x00117EB7
		public TransformCollection(int capacity)
		{
			this._collection = new FrugalStructList<Transform>(capacity);
		}

		// Token: 0x06002AF7 RID: 10999 RVA: 0x001198CC File Offset: 0x00117ECC
		public TransformCollection(IEnumerable<Transform> collection)
		{
			base.WritePreamble();
			if (collection != null)
			{
				bool flag = true;
				ICollection<Transform> collection2 = collection as ICollection<Transform>;
				if (collection2 != null)
				{
					this._collection = new FrugalStructList<Transform>(collection2);
				}
				else
				{
					ICollection collection3 = collection as ICollection;
					if (collection3 != null)
					{
						this._collection = new FrugalStructList<Transform>(collection3);
					}
					else
					{
						this._collection = default(FrugalStructList<Transform>);
						foreach (Transform transform in collection)
						{
							if (transform == null)
							{
								throw new ArgumentException(SR.Get("Collection_NoNull"));
							}
							Transform transform2 = transform;
							base.OnFreezablePropertyChanged(null, transform2);
							this._collection.Add(transform2);
							this.OnInsert(transform2);
						}
						flag = false;
					}
				}
				if (flag)
				{
					foreach (Transform transform3 in collection)
					{
						if (transform3 == null)
						{
							throw new ArgumentException(SR.Get("Collection_NoNull"));
						}
						base.OnFreezablePropertyChanged(null, transform3);
						this.OnInsert(transform3);
					}
				}
				base.WritePostscript();
				return;
			}
			throw new ArgumentNullException("collection");
		}

		// Token: 0x04001D8A RID: 7562
		private static TransformCollection s_empty;

		// Token: 0x04001D8B RID: 7563
		internal FrugalStructList<Transform> _collection;

		// Token: 0x04001D8C RID: 7564
		internal uint _version;

		// Token: 0x020006F4 RID: 1780
		public struct Enumerator : IEnumerator, IEnumerator<Transform>, IDisposable
		{
			// Token: 0x060044A5 RID: 17573 RVA: 0x0016E231 File Offset: 0x0016C831
			internal Enumerator(TransformCollection list)
			{
				this._list = list;
				this._version = list._version;
				this._index = -1;
				this._current = null;
			}

			// Token: 0x060044A6 RID: 17574 RVA: 0x00087B63 File Offset: 0x00086163
			void IDisposable.Dispose()
			{
			}

			// Token: 0x060044A7 RID: 17575 RVA: 0x0016E254 File Offset: 0x0016C854
			public bool MoveNext()
			{
				this._list.ReadPreamble();
				if (this._version != this._list._version)
				{
					throw new InvalidOperationException(SR.Get("Enumerator_CollectionChanged"));
				}
				if (this._index > -2 && this._index < this._list._collection.Count - 1)
				{
					TransformCollection list = this._list;
					int index = this._index + 1;
					this._index = index;
					this._current = list._collection[index];
					return true;
				}
				this._index = -2;
				return false;
			}

			// Token: 0x060044A8 RID: 17576 RVA: 0x0016E2E5 File Offset: 0x0016C8E5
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

			// Token: 0x17000ED0 RID: 3792
			// (get) Token: 0x060044A9 RID: 17577 RVA: 0x0016E31C File Offset: 0x0016C91C
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x17000ED1 RID: 3793
			// (get) Token: 0x060044AA RID: 17578 RVA: 0x0016E324 File Offset: 0x0016C924
			public Transform Current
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

			// Token: 0x04002BB1 RID: 11185
			private Transform _current;

			// Token: 0x04002BB2 RID: 11186
			private TransformCollection _list;

			// Token: 0x04002BB3 RID: 11187
			private uint _version;

			// Token: 0x04002BB4 RID: 11188
			private int _index;
		}
	}
}
