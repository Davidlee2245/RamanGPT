using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using MS.Internal.WindowsBase;

namespace System.Collections.ObjectModel
{
	// Token: 0x02000139 RID: 313
	[ComVisible(false)]
	[DebuggerDisplay("Count = {Count}")]
	[FriendAccessAllowed]
	[Serializable]
	internal class WeakReadOnlyCollection<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IList, ICollection
	{
		// Token: 0x06000ADF RID: 2783 RVA: 0x0004A0B9 File Offset: 0x000486B9
		public WeakReadOnlyCollection(IList<WeakReference> list)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			this.list = list;
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000AE0 RID: 2784 RVA: 0x0004A0D6 File Offset: 0x000486D6
		public int Count
		{
			get
			{
				return this.list.Count;
			}
		}

		// Token: 0x170001DF RID: 479
		public T this[int index]
		{
			get
			{
				return (T)((object)this.list[index].Target);
			}
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x0004A0FB File Offset: 0x000486FB
		public bool Contains(T value)
		{
			return this.CreateDereferencedList().Contains(value);
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x0004A109 File Offset: 0x00048709
		public void CopyTo(T[] array, int index)
		{
			this.CreateDereferencedList().CopyTo(array, index);
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x0004A118 File Offset: 0x00048718
		public IEnumerator<T> GetEnumerator()
		{
			return new WeakReadOnlyCollection<T>.WeakEnumerator(this.list.GetEnumerator());
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x0004A12A File Offset: 0x0004872A
		public int IndexOf(T value)
		{
			return this.CreateDereferencedList().IndexOf(value);
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000AE6 RID: 2790 RVA: 0x0002537C File Offset: 0x0002397C
		bool ICollection<!0>.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170001E1 RID: 481
		T IList<!0>.this[int index]
		{
			get
			{
				return (T)((object)this.list[index].Target);
			}
			set
			{
				throw new NotSupportedException(SR.Get("NotSupported_ReadOnlyCollection"));
			}
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x0004A138 File Offset: 0x00048738
		void ICollection<!0>.Add(T value)
		{
			throw new NotSupportedException(SR.Get("NotSupported_ReadOnlyCollection"));
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x0004A138 File Offset: 0x00048738
		void ICollection<!0>.Clear()
		{
			throw new NotSupportedException(SR.Get("NotSupported_ReadOnlyCollection"));
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x0004A138 File Offset: 0x00048738
		void IList<!0>.Insert(int index, T value)
		{
			throw new NotSupportedException(SR.Get("NotSupported_ReadOnlyCollection"));
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x0004A138 File Offset: 0x00048738
		bool ICollection<!0>.Remove(T value)
		{
			throw new NotSupportedException(SR.Get("NotSupported_ReadOnlyCollection"));
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x0004A138 File Offset: 0x00048738
		void IList<!0>.RemoveAt(int index)
		{
			throw new NotSupportedException(SR.Get("NotSupported_ReadOnlyCollection"));
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x0004A149 File Offset: 0x00048749
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new WeakReadOnlyCollection<T>.WeakEnumerator(this.list.GetEnumerator());
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000AEF RID: 2799 RVA: 0x000312DA File Offset: 0x0002F8DA
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000AF0 RID: 2800 RVA: 0x0004A15C File Offset: 0x0004875C
		object ICollection.SyncRoot
		{
			get
			{
				if (this._syncRoot == null)
				{
					ICollection collection = this.list as ICollection;
					if (collection != null)
					{
						this._syncRoot = collection.SyncRoot;
					}
					else
					{
						Interlocked.CompareExchange<object>(ref this._syncRoot, new object(), null);
					}
				}
				return this._syncRoot;
			}
		}

		// Token: 0x06000AF1 RID: 2801 RVA: 0x0004A1A8 File Offset: 0x000487A8
		void ICollection.CopyTo(Array array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (array.Rank != 1)
			{
				throw new ArgumentException(SR.Get("Arg_RankMultiDimNotSupported"));
			}
			if (array.GetLowerBound(0) != 0)
			{
				throw new ArgumentException(SR.Get("Arg_NonZeroLowerBound"));
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index", SR.Get("ArgumentOutOfRange_NeedNonNegNum"));
			}
			if (array.Length - index < this.Count)
			{
				throw new ArgumentException(SR.Get("Arg_ArrayPlusOffTooSmall"));
			}
			IList<T> list = this.CreateDereferencedList();
			T[] array2 = array as T[];
			if (array2 != null)
			{
				list.CopyTo(array2, index);
				return;
			}
			Type elementType = array.GetType().GetElementType();
			Type typeFromHandle = typeof(T);
			if (!elementType.IsAssignableFrom(typeFromHandle) && !typeFromHandle.IsAssignableFrom(elementType))
			{
				throw new ArgumentException(SR.Get("Argument_InvalidArrayType"));
			}
			object[] array3 = array as object[];
			if (array3 == null)
			{
				throw new ArgumentException(SR.Get("Argument_InvalidArrayType"));
			}
			int count = list.Count;
			try
			{
				for (int i = 0; i < count; i++)
				{
					array3[index++] = list[i];
				}
			}
			catch (ArrayTypeMismatchException)
			{
				throw new ArgumentException(SR.Get("Argument_InvalidArrayType"));
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000AF2 RID: 2802 RVA: 0x0002537C File Offset: 0x0002397C
		bool IList.IsFixedSize
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000AF3 RID: 2803 RVA: 0x0002537C File Offset: 0x0002397C
		bool IList.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170001E6 RID: 486
		object IList.this[int index]
		{
			get
			{
				return (T)((object)this.list[index].Target);
			}
			set
			{
				throw new NotSupportedException(SR.Get("NotSupported_ReadOnlyCollection"));
			}
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x0004A138 File Offset: 0x00048738
		int IList.Add(object value)
		{
			throw new NotSupportedException(SR.Get("NotSupported_ReadOnlyCollection"));
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x0004A138 File Offset: 0x00048738
		void IList.Clear()
		{
			throw new NotSupportedException(SR.Get("NotSupported_ReadOnlyCollection"));
		}

		// Token: 0x06000AF8 RID: 2808 RVA: 0x0004A310 File Offset: 0x00048910
		private static bool IsCompatibleObject(object value)
		{
			return value is T || (value == null && default(T) == null);
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x0004A33D File Offset: 0x0004893D
		bool IList.Contains(object value)
		{
			return WeakReadOnlyCollection<T>.IsCompatibleObject(value) && this.Contains((T)((object)value));
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x0004A355 File Offset: 0x00048955
		int IList.IndexOf(object value)
		{
			if (WeakReadOnlyCollection<T>.IsCompatibleObject(value))
			{
				return this.IndexOf((T)((object)value));
			}
			return -1;
		}

		// Token: 0x06000AFB RID: 2811 RVA: 0x0004A138 File Offset: 0x00048738
		void IList.Insert(int index, object value)
		{
			throw new NotSupportedException(SR.Get("NotSupported_ReadOnlyCollection"));
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x0004A138 File Offset: 0x00048738
		void IList.Remove(object value)
		{
			throw new NotSupportedException(SR.Get("NotSupported_ReadOnlyCollection"));
		}

		// Token: 0x06000AFD RID: 2813 RVA: 0x0004A138 File Offset: 0x00048738
		void IList.RemoveAt(int index)
		{
			throw new NotSupportedException(SR.Get("NotSupported_ReadOnlyCollection"));
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x0004A370 File Offset: 0x00048970
		private IList<T> CreateDereferencedList()
		{
			int count = this.list.Count;
			List<T> list = new List<T>(count);
			for (int i = 0; i < count; i++)
			{
				list.Add((T)((object)this.list[i].Target));
			}
			return list;
		}

		// Token: 0x0400115D RID: 4445
		private IList<WeakReference> list;

		// Token: 0x0400115E RID: 4446
		[NonSerialized]
		private object _syncRoot;

		// Token: 0x0200030E RID: 782
		private class WeakEnumerator : IEnumerator<T>, IEnumerator, IDisposable
		{
			// Token: 0x0600169F RID: 5791 RVA: 0x000616EB File Offset: 0x0005FCEB
			public WeakEnumerator(IEnumerator ie)
			{
				this.ie = ie;
			}

			// Token: 0x060016A0 RID: 5792 RVA: 0x0002771B File Offset: 0x00025D1B
			public void Dispose()
			{
			}

			// Token: 0x060016A1 RID: 5793 RVA: 0x000616FA File Offset: 0x0005FCFA
			public bool MoveNext()
			{
				return this.ie.MoveNext();
			}

			// Token: 0x1700039A RID: 922
			// (get) Token: 0x060016A2 RID: 5794 RVA: 0x00061708 File Offset: 0x0005FD08
			public T Current
			{
				get
				{
					WeakReference weakReference = this.ie.Current as WeakReference;
					if (weakReference != null)
					{
						return (T)((object)weakReference.Target);
					}
					return default(T);
				}
			}

			// Token: 0x1700039B RID: 923
			// (get) Token: 0x060016A3 RID: 5795 RVA: 0x0006173E File Offset: 0x0005FD3E
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x060016A4 RID: 5796 RVA: 0x0006174B File Offset: 0x0005FD4B
			void IEnumerator.Reset()
			{
				this.ie.Reset();
			}

			// Token: 0x040019FA RID: 6650
			private IEnumerator ie;
		}
	}
}
