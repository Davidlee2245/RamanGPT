using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace dnSpy.Text.AvalonEdit
{
	// Token: 0x020001CB RID: 459
	[Serializable]
	internal sealed class ImmutableStack<T> : IEnumerable<T>, IEnumerable
	{
		// Token: 0x06000F3E RID: 3902 RVA: 0x00045295 File Offset: 0x00043495
		private ImmutableStack()
		{
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x0004529D File Offset: 0x0004349D
		private ImmutableStack(T value, ImmutableStack<T> next)
		{
			this.value = value;
			this.next = next;
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x000452B3 File Offset: 0x000434B3
		public ImmutableStack<T> Push(T item)
		{
			return new ImmutableStack<T>(item, this);
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x000452BC File Offset: 0x000434BC
		public T Peek()
		{
			if (this.IsEmpty)
			{
				throw new InvalidOperationException("Operation not valid on empty stack.");
			}
			return this.value;
		}

		// Token: 0x06000F42 RID: 3906 RVA: 0x000452D7 File Offset: 0x000434D7
		public T PeekOrDefault()
		{
			return this.value;
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x000452DF File Offset: 0x000434DF
		public ImmutableStack<T> Pop()
		{
			if (this.IsEmpty)
			{
				throw new InvalidOperationException("Operation not valid on empty stack.");
			}
			return this.next;
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06000F44 RID: 3908 RVA: 0x000452FA File Offset: 0x000434FA
		public bool IsEmpty
		{
			get
			{
				return this.next == null;
			}
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x00045305 File Offset: 0x00043505
		public IEnumerator<T> GetEnumerator()
		{
			ImmutableStack<T> t = this;
			while (!t.IsEmpty)
			{
				yield return t.value;
				t = t.next;
			}
			yield break;
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x00045314 File Offset: 0x00043514
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x0004531C File Offset: 0x0004351C
		public override string ToString()
		{
			StringBuilder b = new StringBuilder("[Stack");
			foreach (T val in this)
			{
				b.Append(' ');
				b.Append(val);
			}
			b.Append(']');
			return b.ToString();
		}

		// Token: 0x0400069D RID: 1693
		public static readonly ImmutableStack<T> Empty = new ImmutableStack<T>();

		// Token: 0x0400069E RID: 1694
		private readonly T value;

		// Token: 0x0400069F RID: 1695
		private readonly ImmutableStack<T> next;
	}
}
