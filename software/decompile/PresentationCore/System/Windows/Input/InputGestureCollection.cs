using System;
using System.Collections;
using System.Collections.Generic;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x020004E3 RID: 1251
	public sealed class InputGestureCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x06003318 RID: 13080 RVA: 0x00084533 File Offset: 0x00082B33
		public InputGestureCollection()
		{
		}

		// Token: 0x06003319 RID: 13081 RVA: 0x00134F1E File Offset: 0x0013351E
		public InputGestureCollection(IList inputGestures)
		{
			if (inputGestures != null && inputGestures.Count > 0)
			{
				this.AddRange(inputGestures);
			}
		}

		// Token: 0x0600331A RID: 13082 RVA: 0x00134F39 File Offset: 0x00133539
		void ICollection.CopyTo(Array array, int index)
		{
			if (this._innerGestureList != null)
			{
				((ICollection)this._innerGestureList).CopyTo(array, index);
			}
		}

		// Token: 0x0600331B RID: 13083 RVA: 0x00134F50 File Offset: 0x00133550
		bool IList.Contains(object key)
		{
			return this.Contains(key as InputGesture);
		}

		// Token: 0x0600331C RID: 13084 RVA: 0x00134F60 File Offset: 0x00133560
		int IList.IndexOf(object value)
		{
			InputGesture inputGesture = value as InputGesture;
			if (inputGesture == null)
			{
				return -1;
			}
			return this.IndexOf(inputGesture);
		}

		// Token: 0x0600331D RID: 13085 RVA: 0x00134F80 File Offset: 0x00133580
		void IList.Insert(int index, object value)
		{
			if (this.IsReadOnly)
			{
				throw new NotSupportedException(SR.Get("ReadOnlyInputGesturesCollection"));
			}
			this.Insert(index, value as InputGesture);
		}

		// Token: 0x0600331E RID: 13086 RVA: 0x00134FA7 File Offset: 0x001335A7
		int IList.Add(object inputGesture)
		{
			if (this.IsReadOnly)
			{
				throw new NotSupportedException(SR.Get("ReadOnlyInputGesturesCollection"));
			}
			return this.Add(inputGesture as InputGesture);
		}

		// Token: 0x0600331F RID: 13087 RVA: 0x00134FCD File Offset: 0x001335CD
		void IList.Remove(object inputGesture)
		{
			if (this.IsReadOnly)
			{
				throw new NotSupportedException(SR.Get("ReadOnlyInputGesturesCollection"));
			}
			this.Remove(inputGesture as InputGesture);
		}

		// Token: 0x17000A2A RID: 2602
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				InputGesture inputGesture = value as InputGesture;
				if (inputGesture == null)
				{
					throw new NotSupportedException(SR.Get("CollectionOnlyAcceptsInputGestures"));
				}
				this[index] = inputGesture;
			}
		}

		// Token: 0x06003322 RID: 13090 RVA: 0x0013502B File Offset: 0x0013362B
		public IEnumerator GetEnumerator()
		{
			if (this._innerGestureList != null)
			{
				return this._innerGestureList.GetEnumerator();
			}
			return new List<InputGesture>(0).GetEnumerator();
		}

		// Token: 0x17000A2B RID: 2603
		public InputGesture this[int index]
		{
			get
			{
				if (this._innerGestureList == null)
				{
					return null;
				}
				return this._innerGestureList[index];
			}
			set
			{
				if (this.IsReadOnly)
				{
					throw new NotSupportedException(SR.Get("ReadOnlyInputGesturesCollection"));
				}
				this.EnsureList();
				if (this._innerGestureList != null)
				{
					this._innerGestureList[index] = value;
				}
			}
		}

		// Token: 0x17000A2C RID: 2604
		// (get) Token: 0x06003325 RID: 13093 RVA: 0x001350A3 File Offset: 0x001336A3
		public bool IsSynchronized
		{
			get
			{
				return this._innerGestureList != null && ((ICollection)this._innerGestureList).IsSynchronized;
			}
		}

		// Token: 0x17000A2D RID: 2605
		// (get) Token: 0x06003326 RID: 13094 RVA: 0x001350BA File Offset: 0x001336BA
		public object SyncRoot
		{
			get
			{
				if (this._innerGestureList == null)
				{
					return this;
				}
				return ((ICollection)this._innerGestureList).SyncRoot;
			}
		}

		// Token: 0x06003327 RID: 13095 RVA: 0x001350D1 File Offset: 0x001336D1
		public int IndexOf(InputGesture value)
		{
			if (this._innerGestureList == null)
			{
				return -1;
			}
			return this._innerGestureList.IndexOf(value);
		}

		// Token: 0x06003328 RID: 13096 RVA: 0x001350E9 File Offset: 0x001336E9
		public void RemoveAt(int index)
		{
			if (this.IsReadOnly)
			{
				throw new NotSupportedException(SR.Get("ReadOnlyInputGesturesCollection"));
			}
			if (this._innerGestureList != null)
			{
				this._innerGestureList.RemoveAt(index);
			}
		}

		// Token: 0x17000A2E RID: 2606
		// (get) Token: 0x06003329 RID: 13097 RVA: 0x00135117 File Offset: 0x00133717
		public bool IsFixedSize
		{
			get
			{
				return this.IsReadOnly;
			}
		}

		// Token: 0x0600332A RID: 13098 RVA: 0x0013511F File Offset: 0x0013371F
		public int Add(InputGesture inputGesture)
		{
			if (this.IsReadOnly)
			{
				throw new NotSupportedException(SR.Get("ReadOnlyInputGesturesCollection"));
			}
			if (inputGesture == null)
			{
				throw new ArgumentNullException("inputGesture");
			}
			this.EnsureList();
			this._innerGestureList.Add(inputGesture);
			return 0;
		}

		// Token: 0x0600332B RID: 13099 RVA: 0x0013515C File Offset: 0x0013375C
		public void AddRange(ICollection collection)
		{
			if (this.IsReadOnly)
			{
				throw new NotSupportedException(SR.Get("ReadOnlyInputGesturesCollection"));
			}
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			if (collection.Count > 0)
			{
				if (this._innerGestureList == null)
				{
					this._innerGestureList = new List<InputGesture>(collection.Count);
				}
				foreach (object obj in collection)
				{
					InputGesture inputGesture = obj as InputGesture;
					if (inputGesture == null)
					{
						throw new NotSupportedException(SR.Get("CollectionOnlyAcceptsInputGestures"));
					}
					this._innerGestureList.Add(inputGesture);
				}
			}
		}

		// Token: 0x0600332C RID: 13100 RVA: 0x001351F0 File Offset: 0x001337F0
		public void Insert(int index, InputGesture inputGesture)
		{
			if (this.IsReadOnly)
			{
				throw new NotSupportedException(SR.Get("ReadOnlyInputGesturesCollection"));
			}
			if (inputGesture == null)
			{
				throw new NotSupportedException(SR.Get("CollectionOnlyAcceptsInputGestures"));
			}
			if (this._innerGestureList != null)
			{
				this._innerGestureList.Insert(index, inputGesture);
			}
		}

		// Token: 0x17000A2F RID: 2607
		// (get) Token: 0x0600332D RID: 13101 RVA: 0x0013523D File Offset: 0x0013383D
		public bool IsReadOnly
		{
			get
			{
				return this._isReadOnly;
			}
		}

		// Token: 0x0600332E RID: 13102 RVA: 0x00135248 File Offset: 0x00133848
		public void Remove(InputGesture inputGesture)
		{
			if (this.IsReadOnly)
			{
				throw new NotSupportedException(SR.Get("ReadOnlyInputGesturesCollection"));
			}
			if (inputGesture == null)
			{
				throw new ArgumentNullException("inputGesture");
			}
			if (this._innerGestureList != null && this._innerGestureList.Contains(inputGesture))
			{
				this._innerGestureList.Remove(inputGesture);
			}
		}

		// Token: 0x17000A30 RID: 2608
		// (get) Token: 0x0600332F RID: 13103 RVA: 0x0013529E File Offset: 0x0013389E
		public int Count
		{
			get
			{
				if (this._innerGestureList == null)
				{
					return 0;
				}
				return this._innerGestureList.Count;
			}
		}

		// Token: 0x06003330 RID: 13104 RVA: 0x001352B5 File Offset: 0x001338B5
		public void Clear()
		{
			if (this.IsReadOnly)
			{
				throw new NotSupportedException(SR.Get("ReadOnlyInputGesturesCollection"));
			}
			if (this._innerGestureList != null)
			{
				this._innerGestureList.Clear();
				this._innerGestureList = null;
			}
		}

		// Token: 0x06003331 RID: 13105 RVA: 0x001352E9 File Offset: 0x001338E9
		public bool Contains(InputGesture key)
		{
			return this._innerGestureList != null && key != null && this._innerGestureList.Contains(key);
		}

		// Token: 0x06003332 RID: 13106 RVA: 0x00135304 File Offset: 0x00133904
		public void CopyTo(InputGesture[] inputGestures, int index)
		{
			if (this._innerGestureList != null)
			{
				this._innerGestureList.CopyTo(inputGestures, index);
			}
		}

		// Token: 0x06003333 RID: 13107 RVA: 0x0013531B File Offset: 0x0013391B
		public void Seal()
		{
			this._isReadOnly = true;
		}

		// Token: 0x06003334 RID: 13108 RVA: 0x00135324 File Offset: 0x00133924
		private void EnsureList()
		{
			if (this._innerGestureList == null)
			{
				this._innerGestureList = new List<InputGesture>(1);
			}
		}

		// Token: 0x06003335 RID: 13109 RVA: 0x0013533C File Offset: 0x0013393C
		internal InputGesture FindMatch(object targetElement, InputEventArgs inputEventArgs)
		{
			for (int i = 0; i < this.Count; i++)
			{
				InputGesture inputGesture = this[i];
				if (inputGesture.Matches(targetElement, inputEventArgs))
				{
					return inputGesture;
				}
			}
			return null;
		}

		// Token: 0x04002156 RID: 8534
		private List<InputGesture> _innerGestureList;

		// Token: 0x04002157 RID: 8535
		private bool _isReadOnly;
	}
}
