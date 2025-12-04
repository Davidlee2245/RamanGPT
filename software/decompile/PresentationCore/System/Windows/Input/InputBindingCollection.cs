using System;
using System.Collections;
using System.Collections.Generic;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x0200039F RID: 927
	public sealed class InputBindingCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x06002654 RID: 9812 RVA: 0x00084533 File Offset: 0x00082B33
		public InputBindingCollection()
		{
		}

		// Token: 0x06002655 RID: 9813 RVA: 0x0010A923 File Offset: 0x00108F23
		public InputBindingCollection(IList inputBindings)
		{
			if (inputBindings != null && inputBindings.Count > 0)
			{
				this.AddRange(inputBindings);
			}
		}

		// Token: 0x06002656 RID: 9814 RVA: 0x0010A93E File Offset: 0x00108F3E
		internal InputBindingCollection(DependencyObject owner)
		{
			this._owner = owner;
		}

		// Token: 0x06002657 RID: 9815 RVA: 0x0010A94D File Offset: 0x00108F4D
		void ICollection.CopyTo(Array array, int index)
		{
			if (this._innerBindingList != null)
			{
				((ICollection)this._innerBindingList).CopyTo(array, index);
			}
		}

		// Token: 0x06002658 RID: 9816 RVA: 0x0010A964 File Offset: 0x00108F64
		bool IList.Contains(object key)
		{
			return this.Contains(key as InputBinding);
		}

		// Token: 0x06002659 RID: 9817 RVA: 0x0010A974 File Offset: 0x00108F74
		int IList.IndexOf(object value)
		{
			InputBinding inputBinding = value as InputBinding;
			if (inputBinding == null)
			{
				return -1;
			}
			return this.IndexOf(inputBinding);
		}

		// Token: 0x0600265A RID: 9818 RVA: 0x0010A994 File Offset: 0x00108F94
		void IList.Insert(int index, object value)
		{
			this.Insert(index, value as InputBinding);
		}

		// Token: 0x0600265B RID: 9819 RVA: 0x0010A9A3 File Offset: 0x00108FA3
		int IList.Add(object inputBinding)
		{
			this.Add(inputBinding as InputBinding);
			return 0;
		}

		// Token: 0x0600265C RID: 9820 RVA: 0x0010A9B3 File Offset: 0x00108FB3
		void IList.Remove(object inputBinding)
		{
			this.Remove(inputBinding as InputBinding);
		}

		// Token: 0x17000763 RID: 1891
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				InputBinding inputBinding = value as InputBinding;
				if (inputBinding == null)
				{
					throw new NotSupportedException(SR.Get("CollectionOnlyAcceptsInputBindings"));
				}
				this[index] = inputBinding;
			}
		}

		// Token: 0x17000764 RID: 1892
		public InputBinding this[int index]
		{
			get
			{
				if (this._innerBindingList != null)
				{
					return this._innerBindingList[index];
				}
				throw new ArgumentOutOfRangeException("index");
			}
			set
			{
				if (this._innerBindingList != null)
				{
					InputBinding inputBinding = null;
					if (index >= 0 && index < this._innerBindingList.Count)
					{
						inputBinding = this._innerBindingList[index];
					}
					this._innerBindingList[index] = value;
					if (inputBinding != null)
					{
						InheritanceContextHelper.RemoveContextFromObject(this._owner, inputBinding);
					}
					InheritanceContextHelper.ProvideContextForObject(this._owner, value);
					return;
				}
				throw new ArgumentOutOfRangeException("index");
			}
		}

		// Token: 0x06002661 RID: 9825 RVA: 0x0010AA88 File Offset: 0x00109088
		public int Add(InputBinding inputBinding)
		{
			if (inputBinding != null)
			{
				if (this._innerBindingList == null)
				{
					this._innerBindingList = new List<InputBinding>(1);
				}
				this._innerBindingList.Add(inputBinding);
				InheritanceContextHelper.ProvideContextForObject(this._owner, inputBinding);
				return 0;
			}
			throw new NotSupportedException(SR.Get("CollectionOnlyAcceptsInputBindings"));
		}

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x06002662 RID: 9826 RVA: 0x0010AAD5 File Offset: 0x001090D5
		public bool IsSynchronized
		{
			get
			{
				return this._innerBindingList != null && ((ICollection)this._innerBindingList).IsSynchronized;
			}
		}

		// Token: 0x06002663 RID: 9827 RVA: 0x0010AAEC File Offset: 0x001090EC
		public int IndexOf(InputBinding value)
		{
			if (this._innerBindingList == null)
			{
				return -1;
			}
			return this._innerBindingList.IndexOf(value);
		}

		// Token: 0x06002664 RID: 9828 RVA: 0x0010AB04 File Offset: 0x00109104
		public void AddRange(ICollection collection)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			if (collection.Count > 0)
			{
				if (this._innerBindingList == null)
				{
					this._innerBindingList = new List<InputBinding>(collection.Count);
				}
				foreach (object obj in collection)
				{
					InputBinding inputBinding = obj as InputBinding;
					if (inputBinding == null)
					{
						throw new NotSupportedException(SR.Get("CollectionOnlyAcceptsInputBindings"));
					}
					this._innerBindingList.Add(inputBinding);
					InheritanceContextHelper.ProvideContextForObject(this._owner, inputBinding);
				}
			}
		}

		// Token: 0x06002665 RID: 9829 RVA: 0x0010AB8B File Offset: 0x0010918B
		public void Insert(int index, InputBinding inputBinding)
		{
			if (inputBinding == null)
			{
				throw new NotSupportedException(SR.Get("CollectionOnlyAcceptsInputBindings"));
			}
			if (this._innerBindingList != null)
			{
				this._innerBindingList.Insert(index, inputBinding);
				InheritanceContextHelper.ProvideContextForObject(this._owner, inputBinding);
			}
		}

		// Token: 0x06002666 RID: 9830 RVA: 0x0010ABC1 File Offset: 0x001091C1
		public void Remove(InputBinding inputBinding)
		{
			if (this._innerBindingList != null && inputBinding != null && this._innerBindingList.Remove(inputBinding))
			{
				InheritanceContextHelper.RemoveContextFromObject(this._owner, inputBinding);
			}
		}

		// Token: 0x06002667 RID: 9831 RVA: 0x0010ABE8 File Offset: 0x001091E8
		public void RemoveAt(int index)
		{
			if (this._innerBindingList != null)
			{
				InputBinding inputBinding = null;
				if (index >= 0 && index < this._innerBindingList.Count)
				{
					inputBinding = this._innerBindingList[index];
				}
				this._innerBindingList.RemoveAt(index);
				if (inputBinding != null)
				{
					InheritanceContextHelper.RemoveContextFromObject(this._owner, inputBinding);
				}
			}
		}

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x06002668 RID: 9832 RVA: 0x0010AC39 File Offset: 0x00109239
		public bool IsFixedSize
		{
			get
			{
				return this.IsReadOnly;
			}
		}

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x06002669 RID: 9833 RVA: 0x0010AC41 File Offset: 0x00109241
		public int Count
		{
			get
			{
				if (this._innerBindingList == null)
				{
					return 0;
				}
				return this._innerBindingList.Count;
			}
		}

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x0600266A RID: 9834 RVA: 0x0008C1AE File Offset: 0x0008A7AE
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x0600266B RID: 9835 RVA: 0x0010AC58 File Offset: 0x00109258
		public void Clear()
		{
			if (this._innerBindingList != null)
			{
				List<InputBinding> list = new List<InputBinding>(this._innerBindingList);
				this._innerBindingList.Clear();
				this._innerBindingList = null;
				foreach (InputBinding oldValue in list)
				{
					InheritanceContextHelper.RemoveContextFromObject(this._owner, oldValue);
				}
			}
		}

		// Token: 0x0600266C RID: 9836 RVA: 0x0010ACD0 File Offset: 0x001092D0
		public IEnumerator GetEnumerator()
		{
			if (this._innerBindingList != null)
			{
				return this._innerBindingList.GetEnumerator();
			}
			return new List<InputBinding>(0).GetEnumerator();
		}

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x0600266D RID: 9837 RVA: 0x0010ACFB File Offset: 0x001092FB
		public bool IsReadOnly
		{
			get
			{
				return this._isReadOnly;
			}
		}

		// Token: 0x0600266E RID: 9838 RVA: 0x0010AD03 File Offset: 0x00109303
		public bool Contains(InputBinding key)
		{
			return this._innerBindingList != null && key != null && this._innerBindingList.Contains(key);
		}

		// Token: 0x0600266F RID: 9839 RVA: 0x0010AD1E File Offset: 0x0010931E
		public void CopyTo(InputBinding[] inputBindings, int index)
		{
			if (this._innerBindingList != null)
			{
				this._innerBindingList.CopyTo(inputBindings, index);
			}
		}

		// Token: 0x06002670 RID: 9840 RVA: 0x0010AD38 File Offset: 0x00109338
		internal InputBinding FindMatch(object targetElement, InputEventArgs inputEventArgs)
		{
			for (int i = this.Count - 1; i >= 0; i--)
			{
				InputBinding inputBinding = this[i];
				if (inputBinding.Command != null && inputBinding.Gesture != null && inputBinding.Gesture.Matches(targetElement, inputEventArgs))
				{
					return inputBinding;
				}
			}
			return null;
		}

		// Token: 0x04001C04 RID: 7172
		private List<InputBinding> _innerBindingList;

		// Token: 0x04001C05 RID: 7173
		private bool _isReadOnly;

		// Token: 0x04001C06 RID: 7174
		private DependencyObject _owner;
	}
}
