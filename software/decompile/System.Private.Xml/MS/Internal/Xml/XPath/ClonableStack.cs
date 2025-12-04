using System;
using System.Collections.Generic;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000014 RID: 20
	internal sealed class ClonableStack<T> : List<T>
	{
		// Token: 0x06000062 RID: 98 RVA: 0x00070CF1 File Offset: 0x0006F8F1
		public ClonableStack()
		{
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00070CF9 File Offset: 0x0006F8F9
		private ClonableStack(IEnumerable<T> collection) : base(collection)
		{
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00070D02 File Offset: 0x0006F902
		public void Push(T value)
		{
			base.Add(value);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00070D0C File Offset: 0x0006F90C
		public T Pop()
		{
			int index = base.Count - 1;
			T result = base[index];
			base.RemoveAt(index);
			return result;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00070D32 File Offset: 0x0006F932
		public T Peek()
		{
			return base[base.Count - 1];
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00070D42 File Offset: 0x0006F942
		public ClonableStack<T> Clone()
		{
			return new ClonableStack<T>(this);
		}
	}
}
