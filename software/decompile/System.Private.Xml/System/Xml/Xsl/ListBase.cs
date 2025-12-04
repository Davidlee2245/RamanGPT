using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Xml.Xsl
{
	// Token: 0x020003E9 RID: 1001
	internal abstract class ListBase<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IList, ICollection
	{
		// Token: 0x17000BF8 RID: 3064
		// (get) Token: 0x0600293F RID: 10559
		public abstract int Count { get; }

		// Token: 0x17000BF9 RID: 3065
		public abstract T this[int index]
		{
			get;
			set;
		}

		// Token: 0x06002942 RID: 10562 RVA: 0x001410CB File Offset: 0x0013FCCB
		public virtual bool Contains(T value)
		{
			return this.IndexOf(value) != -1;
		}

		// Token: 0x06002943 RID: 10563 RVA: 0x001410DC File Offset: 0x0013FCDC
		public virtual int IndexOf(T value)
		{
			for (int i = 0; i < this.Count; i++)
			{
				if (value.Equals(this[i]))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06002944 RID: 10564 RVA: 0x00141118 File Offset: 0x0013FD18
		public virtual void CopyTo(T[] array, int index)
		{
			for (int i = 0; i < this.Count; i++)
			{
				array[index + i] = this[i];
			}
		}

		// Token: 0x06002945 RID: 10565 RVA: 0x00141146 File Offset: 0x0013FD46
		public virtual IListEnumerator<T> GetEnumerator()
		{
			return new IListEnumerator<T>(this);
		}

		// Token: 0x17000BFA RID: 3066
		// (get) Token: 0x06002946 RID: 10566 RVA: 0x0007108E File Offset: 0x0006FC8E
		public virtual bool IsFixedSize
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000BFB RID: 3067
		// (get) Token: 0x06002947 RID: 10567 RVA: 0x0007108E File Offset: 0x0006FC8E
		public virtual bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06002948 RID: 10568 RVA: 0x0014114E File Offset: 0x0013FD4E
		public virtual void Add(T value)
		{
			this.Insert(this.Count, value);
		}

		// Token: 0x06002949 RID: 10569 RVA: 0x0007F49A File Offset: 0x0007E09A
		public virtual void Insert(int index, T value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600294A RID: 10570 RVA: 0x00141160 File Offset: 0x0013FD60
		public virtual bool Remove(T value)
		{
			int num = this.IndexOf(value);
			if (num >= 0)
			{
				this.RemoveAt(num);
				return true;
			}
			return false;
		}

		// Token: 0x0600294B RID: 10571 RVA: 0x0007F49A File Offset: 0x0007E09A
		public virtual void RemoveAt(int index)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600294C RID: 10572 RVA: 0x00141184 File Offset: 0x0013FD84
		public virtual void Clear()
		{
			for (int i = this.Count - 1; i >= 0; i--)
			{
				this.RemoveAt(i);
			}
		}

		// Token: 0x0600294D RID: 10573 RVA: 0x001411AB File Offset: 0x0013FDAB
		IEnumerator<T> IEnumerable<!0>.GetEnumerator()
		{
			return new IListEnumerator<T>(this);
		}

		// Token: 0x0600294E RID: 10574 RVA: 0x001411AB File Offset: 0x0013FDAB
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new IListEnumerator<T>(this);
		}

		// Token: 0x17000BFC RID: 3068
		// (get) Token: 0x0600294F RID: 10575 RVA: 0x001411B8 File Offset: 0x0013FDB8
		bool ICollection.IsSynchronized
		{
			get
			{
				return this.IsReadOnly;
			}
		}

		// Token: 0x17000BFD RID: 3069
		// (get) Token: 0x06002950 RID: 10576 RVA: 0x0007140D File Offset: 0x0007000D
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06002951 RID: 10577 RVA: 0x001411C0 File Offset: 0x0013FDC0
		void ICollection.CopyTo(Array array, int index)
		{
			for (int i = 0; i < this.Count; i++)
			{
				array.SetValue(this[i], index);
			}
		}

		// Token: 0x17000BFE RID: 3070
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				if (!ListBase<T>.IsCompatibleType(value.GetType()))
				{
					throw new ArgumentException(SR.Arg_IncompatibleParamType, "value");
				}
				this[index] = (T)((object)value);
			}
		}

		// Token: 0x06002954 RID: 10580 RVA: 0x0014122B File Offset: 0x0013FE2B
		int IList.Add(object value)
		{
			if (!ListBase<T>.IsCompatibleType(value.GetType()))
			{
				throw new ArgumentException(SR.Arg_IncompatibleParamType, "value");
			}
			this.Add((T)((object)value));
			return this.Count - 1;
		}

		// Token: 0x06002955 RID: 10581 RVA: 0x0014125E File Offset: 0x0013FE5E
		void IList.Clear()
		{
			this.Clear();
		}

		// Token: 0x06002956 RID: 10582 RVA: 0x00141266 File Offset: 0x0013FE66
		bool IList.Contains(object value)
		{
			return ListBase<T>.IsCompatibleType(value.GetType()) && this.Contains((T)((object)value));
		}

		// Token: 0x06002957 RID: 10583 RVA: 0x00141283 File Offset: 0x0013FE83
		int IList.IndexOf(object value)
		{
			if (!ListBase<T>.IsCompatibleType(value.GetType()))
			{
				return -1;
			}
			return this.IndexOf((T)((object)value));
		}

		// Token: 0x06002958 RID: 10584 RVA: 0x001412A0 File Offset: 0x0013FEA0
		void IList.Insert(int index, object value)
		{
			if (!ListBase<T>.IsCompatibleType(value.GetType()))
			{
				throw new ArgumentException(SR.Arg_IncompatibleParamType, "value");
			}
			this.Insert(index, (T)((object)value));
		}

		// Token: 0x06002959 RID: 10585 RVA: 0x001412CC File Offset: 0x0013FECC
		void IList.Remove(object value)
		{
			if (ListBase<T>.IsCompatibleType(value.GetType()))
			{
				this.Remove((T)((object)value));
			}
		}

		// Token: 0x0600295A RID: 10586 RVA: 0x001412E8 File Offset: 0x0013FEE8
		private static bool IsCompatibleType(object value)
		{
			return (value == null && !typeof(T).IsValueType) || value is T;
		}
	}
}
