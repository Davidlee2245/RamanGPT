using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using dnlib.Threading;

namespace dnlib.Utils
{
	// Token: 0x02000015 RID: 21
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(CollectionDebugView<>))]
	public class LazyList<TValue> : ILazyList<TValue>, IList<TValue>, ICollection<TValue>, IEnumerable<TValue>, IEnumerable where TValue : class
	{
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00002B6C File Offset: 0x00000D6C
		public int Count
		{
			get
			{
				this.theLock.EnterReadLock();
				int count_NoLock;
				try
				{
					count_NoLock = this.Count_NoLock;
				}
				finally
				{
					this.theLock.ExitReadLock();
				}
				return count_NoLock;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00002BAC File Offset: 0x00000DAC
		internal int Count_NoLock
		{
			get
			{
				return this.list.Count;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00002BB9 File Offset: 0x00000DB9
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000016 RID: 22
		public TValue this[int index]
		{
			get
			{
				this.theLock.EnterWriteLock();
				TValue result;
				try
				{
					result = this.Get_NoLock(index);
				}
				finally
				{
					this.theLock.ExitWriteLock();
				}
				return result;
			}
			set
			{
				this.theLock.EnterWriteLock();
				try
				{
					this.Set_NoLock(index, value);
				}
				finally
				{
					this.theLock.ExitWriteLock();
				}
			}
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00002C3C File Offset: 0x00000E3C
		internal TValue Get_NoLock(int index)
		{
			return this.list[index].GetValue_NoLock(index);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00002C50 File Offset: 0x00000E50
		private void Set_NoLock(int index, TValue value)
		{
			if (this.listener != null)
			{
				this.listener.OnRemove(index, this.list[index].GetValue_NoLock(index));
				this.listener.OnAdd(index, value);
			}
			this.list[index].SetValue_NoLock(index, value);
			this.id++;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00002CB1 File Offset: 0x00000EB1
		public LazyList() : this(null)
		{
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00002CBA File Offset: 0x00000EBA
		public LazyList(IListListener<TValue> listener)
		{
			this.theLock = Lock.Create();
			base..ctor();
			this.listener = listener;
			this.list = new List<LazyList<TValue>.Element>();
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00002CDF File Offset: 0x00000EDF
		private protected LazyList(int length, IListListener<TValue> listener)
		{
			this.theLock = Lock.Create();
			base..ctor();
			this.listener = listener;
			this.list = new List<LazyList<TValue>.Element>(length);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00002D08 File Offset: 0x00000F08
		public int IndexOf(TValue item)
		{
			this.theLock.EnterWriteLock();
			int result;
			try
			{
				result = this.IndexOf_NoLock(item);
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
			return result;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00002D48 File Offset: 0x00000F48
		private int IndexOf_NoLock(TValue item)
		{
			for (int i = 0; i < this.list.Count; i++)
			{
				if (this.list[i].GetValue_NoLock(i) == item)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00002D90 File Offset: 0x00000F90
		public void Insert(int index, TValue item)
		{
			this.theLock.EnterWriteLock();
			try
			{
				this.Insert_NoLock(index, item);
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00002DD0 File Offset: 0x00000FD0
		private void Insert_NoLock(int index, TValue item)
		{
			if (this.listener != null)
			{
				this.listener.OnAdd(index, item);
			}
			this.list.Insert(index, new LazyList<TValue>.Element(item));
			if (this.listener != null)
			{
				this.listener.OnResize(index);
			}
			this.id++;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00002E28 File Offset: 0x00001028
		public void RemoveAt(int index)
		{
			this.theLock.EnterWriteLock();
			try
			{
				this.RemoveAt_NoLock(index);
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00002E68 File Offset: 0x00001068
		private void RemoveAt_NoLock(int index)
		{
			if (this.listener != null)
			{
				this.listener.OnRemove(index, this.list[index].GetValue_NoLock(index));
			}
			this.list.RemoveAt(index);
			if (this.listener != null)
			{
				this.listener.OnResize(index);
			}
			this.id++;
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00002ECC File Offset: 0x000010CC
		public void Add(TValue item)
		{
			this.theLock.EnterWriteLock();
			try
			{
				this.Add_NoLock(item);
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00002F0C File Offset: 0x0000110C
		private void Add_NoLock(TValue item)
		{
			int count = this.list.Count;
			if (this.listener != null)
			{
				this.listener.OnAdd(count, item);
			}
			this.list.Add(new LazyList<TValue>.Element(item));
			if (this.listener != null)
			{
				this.listener.OnResize(count);
			}
			this.id++;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00002F70 File Offset: 0x00001170
		public void Clear()
		{
			this.theLock.EnterWriteLock();
			try
			{
				this.Clear_NoLock();
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00002FAC File Offset: 0x000011AC
		private void Clear_NoLock()
		{
			if (this.listener != null)
			{
				this.listener.OnClear();
			}
			this.list.Clear();
			if (this.listener != null)
			{
				this.listener.OnResize(0);
			}
			this.id++;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00002FF9 File Offset: 0x000011F9
		public bool Contains(TValue item)
		{
			return this.IndexOf(item) >= 0;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00003008 File Offset: 0x00001208
		public void CopyTo(TValue[] array, int arrayIndex)
		{
			this.theLock.EnterWriteLock();
			try
			{
				this.CopyTo_NoLock(array, arrayIndex);
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00003048 File Offset: 0x00001248
		private void CopyTo_NoLock(TValue[] array, int arrayIndex)
		{
			for (int i = 0; i < this.list.Count; i++)
			{
				array[arrayIndex + i] = this.list[i].GetValue_NoLock(i);
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00003088 File Offset: 0x00001288
		public bool Remove(TValue item)
		{
			this.theLock.EnterWriteLock();
			bool result;
			try
			{
				result = this.Remove_NoLock(item);
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
			return result;
		}

		// Token: 0x06000072 RID: 114 RVA: 0x000030C8 File Offset: 0x000012C8
		private bool Remove_NoLock(TValue item)
		{
			int num = this.IndexOf_NoLock(item);
			if (num < 0)
			{
				return false;
			}
			this.RemoveAt_NoLock(num);
			return true;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000030EC File Offset: 0x000012EC
		internal bool IsInitialized(int index)
		{
			this.theLock.EnterReadLock();
			bool result;
			try
			{
				result = this.IsInitialized_NoLock(index);
			}
			finally
			{
				this.theLock.ExitReadLock();
			}
			return result;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x0000312C File Offset: 0x0000132C
		private bool IsInitialized_NoLock(int index)
		{
			return index < this.list.Count && this.list[index].IsInitialized_NoLock;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x0000314F File Offset: 0x0000134F
		public LazyList<TValue>.Enumerator GetEnumerator()
		{
			return new LazyList<TValue>.Enumerator(this);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00003157 File Offset: 0x00001357
		IEnumerator<TValue> IEnumerable<!0>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00003164 File Offset: 0x00001364
		internal IEnumerable<TValue> GetEnumerable_NoLock()
		{
			int id2 = this.id;
			int num;
			for (int i = 0; i < this.list.Count; i = num + 1)
			{
				if (this.id != id2)
				{
					throw new InvalidOperationException("List was modified");
				}
				yield return this.list[i].GetValue_NoLock(i);
				num = i;
			}
			yield break;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00003174 File Offset: 0x00001374
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04000021 RID: 33
		private protected readonly List<LazyList<TValue>.Element> list;

		// Token: 0x04000022 RID: 34
		private int id;

		// Token: 0x04000023 RID: 35
		private protected readonly IListListener<TValue> listener;

		// Token: 0x04000024 RID: 36
		private readonly Lock theLock;

		// Token: 0x020002CB RID: 715
		internal class Element
		{
			// Token: 0x1700099E RID: 2462
			// (get) Token: 0x06002127 RID: 8487 RVA: 0x00068187 File Offset: 0x00066387
			public virtual bool IsInitialized_NoLock
			{
				get
				{
					return true;
				}
			}

			// Token: 0x06002128 RID: 8488 RVA: 0x0006818A File Offset: 0x0006638A
			protected Element()
			{
			}

			// Token: 0x06002129 RID: 8489 RVA: 0x00068192 File Offset: 0x00066392
			public Element(TValue data)
			{
				this.value = data;
			}

			// Token: 0x0600212A RID: 8490 RVA: 0x000681A1 File Offset: 0x000663A1
			public virtual TValue GetValue_NoLock(int index)
			{
				return this.value;
			}

			// Token: 0x0600212B RID: 8491 RVA: 0x000681A9 File Offset: 0x000663A9
			public virtual void SetValue_NoLock(int index, TValue value)
			{
				this.value = value;
			}

			// Token: 0x0600212C RID: 8492 RVA: 0x000681B2 File Offset: 0x000663B2
			public override string ToString()
			{
				TValue tvalue = this.value;
				return ((tvalue != null) ? tvalue.ToString() : null) ?? string.Empty;
			}

			// Token: 0x04000FA1 RID: 4001
			protected TValue value;
		}

		// Token: 0x020002CC RID: 716
		public struct Enumerator : IEnumerator<!0>, IEnumerator, IDisposable
		{
			// Token: 0x0600212D RID: 8493 RVA: 0x000681D4 File Offset: 0x000663D4
			internal Enumerator(LazyList<TValue> list)
			{
				this.list = list;
				this.index = 0;
				this.current = default(TValue);
				list.theLock.EnterReadLock();
				try
				{
					this.id = list.id;
				}
				finally
				{
					list.theLock.ExitReadLock();
				}
			}

			// Token: 0x1700099F RID: 2463
			// (get) Token: 0x0600212E RID: 8494 RVA: 0x00068230 File Offset: 0x00066430
			public TValue Current
			{
				get
				{
					return this.current;
				}
			}

			// Token: 0x170009A0 RID: 2464
			// (get) Token: 0x0600212F RID: 8495 RVA: 0x00068238 File Offset: 0x00066438
			object IEnumerator.Current
			{
				get
				{
					return this.current;
				}
			}

			// Token: 0x06002130 RID: 8496 RVA: 0x00068248 File Offset: 0x00066448
			public bool MoveNext()
			{
				this.list.theLock.EnterWriteLock();
				bool result;
				try
				{
					if (this.list.id == this.id && this.index < this.list.Count_NoLock)
					{
						this.current = this.list.list[this.index].GetValue_NoLock(this.index);
						this.index++;
						result = true;
					}
					else
					{
						result = this.MoveNextDoneOrThrow_NoLock();
					}
				}
				finally
				{
					this.list.theLock.ExitWriteLock();
				}
				return result;
			}

			// Token: 0x06002131 RID: 8497 RVA: 0x000682F0 File Offset: 0x000664F0
			private bool MoveNextDoneOrThrow_NoLock()
			{
				if (this.list.id != this.id)
				{
					throw new InvalidOperationException("List was modified");
				}
				this.current = default(TValue);
				return false;
			}

			// Token: 0x06002132 RID: 8498 RVA: 0x0006831D File Offset: 0x0006651D
			public void Dispose()
			{
			}

			// Token: 0x06002133 RID: 8499 RVA: 0x0006831F File Offset: 0x0006651F
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			// Token: 0x04000FA2 RID: 4002
			private readonly LazyList<TValue> list;

			// Token: 0x04000FA3 RID: 4003
			private readonly int id;

			// Token: 0x04000FA4 RID: 4004
			private int index;

			// Token: 0x04000FA5 RID: 4005
			private TValue current;
		}
	}
}
