using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

namespace dnlib.Utils
{
	// Token: 0x02000016 RID: 22
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(CollectionDebugView<, >))]
	public class LazyList<TValue, TContext> : LazyList<TValue>, ILazyList<TValue>, IList<TValue>, ICollection<TValue>, IEnumerable<TValue>, IEnumerable where TValue : class
	{
		// Token: 0x06000079 RID: 121 RVA: 0x00003181 File Offset: 0x00001381
		public LazyList() : this(null)
		{
		}

		// Token: 0x0600007A RID: 122 RVA: 0x0000318A File Offset: 0x0000138A
		public LazyList(IListListener<TValue> listener) : base(listener)
		{
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00003193 File Offset: 0x00001393
		public LazyList(int length, TContext context, Func<TContext, int, TValue> readOriginalValue) : this(length, null, context, readOriginalValue)
		{
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000031A0 File Offset: 0x000013A0
		public LazyList(int length, IListListener<TValue> listener, TContext context, Func<TContext, int, TValue> readOriginalValue) : base(length, listener)
		{
			this.context = context;
			this.readOriginalValue = readOriginalValue;
			for (int i = 0; i < length; i++)
			{
				this.list.Add(new LazyList<TValue, TContext>.LazyElement(i, this));
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x000031E2 File Offset: 0x000013E2
		private TValue ReadOriginalValue_NoLock(LazyList<TValue, TContext>.LazyElement elem)
		{
			return this.ReadOriginalValue_NoLock(this.list.IndexOf(elem), elem.origIndex);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x000031FC File Offset: 0x000013FC
		private TValue ReadOriginalValue_NoLock(int index, int origIndex)
		{
			TValue result = this.readOriginalValue(this.context, origIndex);
			IListListener<TValue> listener = this.listener;
			if (listener != null)
			{
				listener.OnLazyAdd(index, ref result);
			}
			return result;
		}

		// Token: 0x04000025 RID: 37
		private TContext context;

		// Token: 0x04000026 RID: 38
		private readonly Func<TContext, int, TValue> readOriginalValue;

		// Token: 0x020002CE RID: 718
		private sealed class LazyElement : LazyList<TValue>.Element
		{
			// Token: 0x170009A3 RID: 2467
			// (get) Token: 0x0600213C RID: 8508 RVA: 0x0006845B File Offset: 0x0006665B
			public override bool IsInitialized_NoLock
			{
				get
				{
					return this.lazyList == null;
				}
			}

			// Token: 0x0600213D RID: 8509 RVA: 0x00068466 File Offset: 0x00066666
			public override TValue GetValue_NoLock(int index)
			{
				if (this.lazyList != null)
				{
					this.value = this.lazyList.ReadOriginalValue_NoLock(index, this.origIndex);
					this.lazyList = null;
				}
				return this.value;
			}

			// Token: 0x0600213E RID: 8510 RVA: 0x00068495 File Offset: 0x00066695
			public override void SetValue_NoLock(int index, TValue value)
			{
				this.value = value;
				this.lazyList = null;
			}

			// Token: 0x0600213F RID: 8511 RVA: 0x000684A5 File Offset: 0x000666A5
			public LazyElement(int origIndex, LazyList<TValue, TContext> lazyList)
			{
				this.origIndex = origIndex;
				this.lazyList = lazyList;
			}

			// Token: 0x06002140 RID: 8512 RVA: 0x000684BC File Offset: 0x000666BC
			public override string ToString()
			{
				if (this.lazyList != null)
				{
					this.value = this.lazyList.ReadOriginalValue_NoLock(this);
					this.lazyList = null;
				}
				if (this.value != null)
				{
					return this.value.ToString();
				}
				return string.Empty;
			}

			// Token: 0x04000FAC RID: 4012
			internal readonly int origIndex;

			// Token: 0x04000FAD RID: 4013
			private LazyList<TValue, TContext> lazyList;
		}
	}
}
