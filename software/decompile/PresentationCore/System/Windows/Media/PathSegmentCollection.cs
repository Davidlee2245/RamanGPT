using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Windows.Media.Animation;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.Windows.Media
{
	// Token: 0x020005D0 RID: 1488
	[Localizability(LocalizationCategory.None, Readability = Readability.Unreadable)]
	public sealed class PathSegmentCollection : Animatable, IList, ICollection, IEnumerable, IList<PathSegment>, ICollection<PathSegment>, IEnumerable<PathSegment>
	{
		// Token: 0x06003B8C RID: 15244 RVA: 0x00153560 File Offset: 0x00151B60
		internal bool CanSerializeToString()
		{
			bool result = true;
			for (int i = 0; i < this._collection.Count; i++)
			{
				if (!this._collection[i].IsStroked)
				{
					result = false;
					break;
				}
			}
			return result;
		}

		// Token: 0x06003B8D RID: 15245 RVA: 0x001535A0 File Offset: 0x00151BA0
		internal string ConvertToString(string format, IFormatProvider provider)
		{
			if (this._collection.Count == 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < this._collection.Count; i++)
			{
				stringBuilder.Append(this._collection[i].ConvertToString(format, provider));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06003B8E RID: 15246 RVA: 0x001535FC File Offset: 0x00151BFC
		public new PathSegmentCollection Clone()
		{
			return (PathSegmentCollection)base.Clone();
		}

		// Token: 0x06003B8F RID: 15247 RVA: 0x00153609 File Offset: 0x00151C09
		public new PathSegmentCollection CloneCurrentValue()
		{
			return (PathSegmentCollection)base.CloneCurrentValue();
		}

		// Token: 0x06003B90 RID: 15248 RVA: 0x00153616 File Offset: 0x00151C16
		public void Add(PathSegment value)
		{
			this.AddHelper(value);
		}

		// Token: 0x06003B91 RID: 15249 RVA: 0x00153620 File Offset: 0x00151C20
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

		// Token: 0x06003B92 RID: 15250 RVA: 0x0015367D File Offset: 0x00151C7D
		public bool Contains(PathSegment value)
		{
			base.ReadPreamble();
			return this._collection.Contains(value);
		}

		// Token: 0x06003B93 RID: 15251 RVA: 0x00153691 File Offset: 0x00151C91
		public int IndexOf(PathSegment value)
		{
			base.ReadPreamble();
			return this._collection.IndexOf(value);
		}

		// Token: 0x06003B94 RID: 15252 RVA: 0x001536A8 File Offset: 0x00151CA8
		public void Insert(int index, PathSegment value)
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

		// Token: 0x06003B95 RID: 15253 RVA: 0x001536F8 File Offset: 0x00151CF8
		public bool Remove(PathSegment value)
		{
			base.WritePreamble();
			int num = this.IndexOf(value);
			if (num >= 0)
			{
				PathSegment oldValue = this._collection[num];
				base.OnFreezablePropertyChanged(oldValue, null);
				this._collection.RemoveAt(num);
				this._version += 1U;
				base.WritePostscript();
				return true;
			}
			return false;
		}

		// Token: 0x06003B96 RID: 15254 RVA: 0x0015374F File Offset: 0x00151D4F
		public void RemoveAt(int index)
		{
			this.RemoveAtWithoutFiringPublicEvents(index);
			base.WritePostscript();
		}

		// Token: 0x06003B97 RID: 15255 RVA: 0x00153760 File Offset: 0x00151D60
		internal void RemoveAtWithoutFiringPublicEvents(int index)
		{
			base.WritePreamble();
			PathSegment oldValue = this._collection[index];
			base.OnFreezablePropertyChanged(oldValue, null);
			this._collection.RemoveAt(index);
			this._version += 1U;
		}

		// Token: 0x17000D1B RID: 3355
		public PathSegment this[int index]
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
					PathSegment oldValue = this._collection[index];
					base.OnFreezablePropertyChanged(oldValue, value);
					this._collection[index] = value;
				}
				this._version += 1U;
				base.WritePostscript();
			}
		}

		// Token: 0x17000D1C RID: 3356
		// (get) Token: 0x06003B9A RID: 15258 RVA: 0x00153823 File Offset: 0x00151E23
		public int Count
		{
			get
			{
				base.ReadPreamble();
				return this._collection.Count;
			}
		}

		// Token: 0x06003B9B RID: 15259 RVA: 0x00153838 File Offset: 0x00151E38
		public void CopyTo(PathSegment[] array, int index)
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

		// Token: 0x17000D1D RID: 3357
		// (get) Token: 0x06003B9C RID: 15260 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool ICollection<PathSegment>.IsReadOnly
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x06003B9D RID: 15261 RVA: 0x00153887 File Offset: 0x00151E87
		public PathSegmentCollection.Enumerator GetEnumerator()
		{
			base.ReadPreamble();
			return new PathSegmentCollection.Enumerator(this);
		}

		// Token: 0x06003B9E RID: 15262 RVA: 0x00153895 File Offset: 0x00151E95
		IEnumerator<PathSegment> IEnumerable<PathSegment>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000D1E RID: 3358
		// (get) Token: 0x06003B9F RID: 15263 RVA: 0x001538A2 File Offset: 0x00151EA2
		bool IList.IsReadOnly
		{
			get
			{
				return ((ICollection<PathSegment>)this).IsReadOnly;
			}
		}

		// Token: 0x17000D1F RID: 3359
		// (get) Token: 0x06003BA0 RID: 15264 RVA: 0x000AA4B7 File Offset: 0x000A8AB7
		bool IList.IsFixedSize
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen;
			}
		}

		// Token: 0x17000D20 RID: 3360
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

		// Token: 0x06003BA3 RID: 15267 RVA: 0x001538C3 File Offset: 0x00151EC3
		int IList.Add(object value)
		{
			return this.AddHelper(this.Cast(value));
		}

		// Token: 0x06003BA4 RID: 15268 RVA: 0x001538D2 File Offset: 0x00151ED2
		bool IList.Contains(object value)
		{
			return this.Contains(value as PathSegment);
		}

		// Token: 0x06003BA5 RID: 15269 RVA: 0x001538E0 File Offset: 0x00151EE0
		int IList.IndexOf(object value)
		{
			return this.IndexOf(value as PathSegment);
		}

		// Token: 0x06003BA6 RID: 15270 RVA: 0x001538EE File Offset: 0x00151EEE
		void IList.Insert(int index, object value)
		{
			this.Insert(index, this.Cast(value));
		}

		// Token: 0x06003BA7 RID: 15271 RVA: 0x001538FE File Offset: 0x00151EFE
		void IList.Remove(object value)
		{
			this.Remove(value as PathSegment);
		}

		// Token: 0x06003BA8 RID: 15272 RVA: 0x00153910 File Offset: 0x00151F10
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

		// Token: 0x17000D21 RID: 3361
		// (get) Token: 0x06003BA9 RID: 15273 RVA: 0x000AA610 File Offset: 0x000A8C10
		bool ICollection.IsSynchronized
		{
			get
			{
				base.ReadPreamble();
				return base.IsFrozen || base.Dispatcher != null;
			}
		}

		// Token: 0x17000D22 RID: 3362
		// (get) Token: 0x06003BAA RID: 15274 RVA: 0x000AA62B File Offset: 0x000A8C2B
		object ICollection.SyncRoot
		{
			get
			{
				base.ReadPreamble();
				return this;
			}
		}

		// Token: 0x06003BAB RID: 15275 RVA: 0x00153895 File Offset: 0x00151E95
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000D23 RID: 3363
		// (get) Token: 0x06003BAC RID: 15276 RVA: 0x001539D4 File Offset: 0x00151FD4
		internal static PathSegmentCollection Empty
		{
			get
			{
				if (PathSegmentCollection.s_empty == null)
				{
					PathSegmentCollection pathSegmentCollection = new PathSegmentCollection();
					pathSegmentCollection.Freeze();
					PathSegmentCollection.s_empty = pathSegmentCollection;
				}
				return PathSegmentCollection.s_empty;
			}
		}

		// Token: 0x06003BAD RID: 15277 RVA: 0x001539F2 File Offset: 0x00151FF2
		internal PathSegment Internal_GetItem(int i)
		{
			return this._collection[i];
		}

		// Token: 0x06003BAE RID: 15278 RVA: 0x00153A00 File Offset: 0x00152000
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

		// Token: 0x06003BAF RID: 15279 RVA: 0x00153A48 File Offset: 0x00152048
		private PathSegment Cast(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is PathSegment))
			{
				throw new ArgumentException(SR.Get("Collection_BadType", new object[]
				{
					base.GetType().Name,
					value.GetType().Name,
					"PathSegment"
				}));
			}
			return (PathSegment)value;
		}

		// Token: 0x06003BB0 RID: 15280 RVA: 0x00153AAB File Offset: 0x001520AB
		private int AddHelper(PathSegment value)
		{
			int result = this.AddWithoutFiringPublicEvents(value);
			base.WritePostscript();
			return result;
		}

		// Token: 0x06003BB1 RID: 15281 RVA: 0x00153ABC File Offset: 0x001520BC
		internal int AddWithoutFiringPublicEvents(PathSegment value)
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

		// Token: 0x06003BB2 RID: 15282 RVA: 0x00153B06 File Offset: 0x00152106
		protected override Freezable CreateInstanceCore()
		{
			return new PathSegmentCollection();
		}

		// Token: 0x06003BB3 RID: 15283 RVA: 0x00153B10 File Offset: 0x00152110
		protected override void CloneCore(Freezable source)
		{
			PathSegmentCollection pathSegmentCollection = (PathSegmentCollection)source;
			base.CloneCore(source);
			int count = pathSegmentCollection._collection.Count;
			this._collection = new FrugalStructList<PathSegment>(count);
			for (int i = 0; i < count; i++)
			{
				PathSegment pathSegment = pathSegmentCollection._collection[i].Clone();
				base.OnFreezablePropertyChanged(null, pathSegment);
				this._collection.Add(pathSegment);
			}
		}

		// Token: 0x06003BB4 RID: 15284 RVA: 0x00153B78 File Offset: 0x00152178
		protected override void CloneCurrentValueCore(Freezable source)
		{
			PathSegmentCollection pathSegmentCollection = (PathSegmentCollection)source;
			base.CloneCurrentValueCore(source);
			int count = pathSegmentCollection._collection.Count;
			this._collection = new FrugalStructList<PathSegment>(count);
			for (int i = 0; i < count; i++)
			{
				PathSegment pathSegment = pathSegmentCollection._collection[i].CloneCurrentValue();
				base.OnFreezablePropertyChanged(null, pathSegment);
				this._collection.Add(pathSegment);
			}
		}

		// Token: 0x06003BB5 RID: 15285 RVA: 0x00153BE0 File Offset: 0x001521E0
		protected override void GetAsFrozenCore(Freezable source)
		{
			PathSegmentCollection pathSegmentCollection = (PathSegmentCollection)source;
			base.GetAsFrozenCore(source);
			int count = pathSegmentCollection._collection.Count;
			this._collection = new FrugalStructList<PathSegment>(count);
			for (int i = 0; i < count; i++)
			{
				PathSegment pathSegment = (PathSegment)pathSegmentCollection._collection[i].GetAsFrozen();
				base.OnFreezablePropertyChanged(null, pathSegment);
				this._collection.Add(pathSegment);
			}
		}

		// Token: 0x06003BB6 RID: 15286 RVA: 0x00153C4C File Offset: 0x0015224C
		protected override void GetCurrentValueAsFrozenCore(Freezable source)
		{
			PathSegmentCollection pathSegmentCollection = (PathSegmentCollection)source;
			base.GetCurrentValueAsFrozenCore(source);
			int count = pathSegmentCollection._collection.Count;
			this._collection = new FrugalStructList<PathSegment>(count);
			for (int i = 0; i < count; i++)
			{
				PathSegment pathSegment = (PathSegment)pathSegmentCollection._collection[i].GetCurrentValueAsFrozen();
				base.OnFreezablePropertyChanged(null, pathSegment);
				this._collection.Add(pathSegment);
			}
		}

		// Token: 0x06003BB7 RID: 15287 RVA: 0x00153CB8 File Offset: 0x001522B8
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

		// Token: 0x06003BB8 RID: 15288 RVA: 0x00153CFF File Offset: 0x001522FF
		public PathSegmentCollection()
		{
			this._collection = default(FrugalStructList<PathSegment>);
		}

		// Token: 0x06003BB9 RID: 15289 RVA: 0x00153D13 File Offset: 0x00152313
		public PathSegmentCollection(int capacity)
		{
			this._collection = new FrugalStructList<PathSegment>(capacity);
		}

		// Token: 0x06003BBA RID: 15290 RVA: 0x00153D28 File Offset: 0x00152328
		public PathSegmentCollection(IEnumerable<PathSegment> collection)
		{
			base.WritePreamble();
			if (collection != null)
			{
				bool flag = true;
				ICollection<PathSegment> collection2 = collection as ICollection<PathSegment>;
				if (collection2 != null)
				{
					this._collection = new FrugalStructList<PathSegment>(collection2);
				}
				else
				{
					ICollection collection3 = collection as ICollection;
					if (collection3 != null)
					{
						this._collection = new FrugalStructList<PathSegment>(collection3);
					}
					else
					{
						this._collection = default(FrugalStructList<PathSegment>);
						foreach (PathSegment pathSegment in collection)
						{
							if (pathSegment == null)
							{
								throw new ArgumentException(SR.Get("Collection_NoNull"));
							}
							PathSegment pathSegment2 = pathSegment;
							base.OnFreezablePropertyChanged(null, pathSegment2);
							this._collection.Add(pathSegment2);
						}
						flag = false;
					}
				}
				if (flag)
				{
					foreach (PathSegment pathSegment3 in collection)
					{
						if (pathSegment3 == null)
						{
							throw new ArgumentException(SR.Get("Collection_NoNull"));
						}
						base.OnFreezablePropertyChanged(null, pathSegment3);
					}
				}
				base.WritePostscript();
				return;
			}
			throw new ArgumentNullException("collection");
		}

		// Token: 0x040026C7 RID: 9927
		private static PathSegmentCollection s_empty;

		// Token: 0x040026C8 RID: 9928
		internal FrugalStructList<PathSegment> _collection;

		// Token: 0x040026C9 RID: 9929
		internal uint _version;

		// Token: 0x02000690 RID: 1680
		public struct Enumerator : IEnumerator, IEnumerator<PathSegment>, IDisposable
		{
			// Token: 0x060042FA RID: 17146 RVA: 0x0016A0A2 File Offset: 0x001686A2
			internal Enumerator(PathSegmentCollection list)
			{
				this._list = list;
				this._version = list._version;
				this._index = -1;
				this._current = null;
			}

			// Token: 0x060042FB RID: 17147 RVA: 0x00087B63 File Offset: 0x00086163
			void IDisposable.Dispose()
			{
			}

			// Token: 0x060042FC RID: 17148 RVA: 0x0016A0C8 File Offset: 0x001686C8
			public bool MoveNext()
			{
				this._list.ReadPreamble();
				if (this._version != this._list._version)
				{
					throw new InvalidOperationException(SR.Get("Enumerator_CollectionChanged"));
				}
				if (this._index > -2 && this._index < this._list._collection.Count - 1)
				{
					PathSegmentCollection list = this._list;
					int index = this._index + 1;
					this._index = index;
					this._current = list._collection[index];
					return true;
				}
				this._index = -2;
				return false;
			}

			// Token: 0x060042FD RID: 17149 RVA: 0x0016A159 File Offset: 0x00168759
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

			// Token: 0x17000E94 RID: 3732
			// (get) Token: 0x060042FE RID: 17150 RVA: 0x0016A190 File Offset: 0x00168790
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x17000E95 RID: 3733
			// (get) Token: 0x060042FF RID: 17151 RVA: 0x0016A198 File Offset: 0x00168798
			public PathSegment Current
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

			// Token: 0x04002A38 RID: 10808
			private PathSegment _current;

			// Token: 0x04002A39 RID: 10809
			private PathSegmentCollection _list;

			// Token: 0x04002A3A RID: 10810
			private uint _version;

			// Token: 0x04002A3B RID: 10811
			private int _index;
		}
	}
}
