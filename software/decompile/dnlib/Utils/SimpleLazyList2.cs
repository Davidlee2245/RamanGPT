using System;
using System.Diagnostics;
using System.Threading;
using dnlib.DotNet;

namespace dnlib.Utils
{
	// Token: 0x02000018 RID: 24
	[DebuggerDisplay("Count = {Length}")]
	internal sealed class SimpleLazyList2<T> where T : class, IContainsGenericParameter2
	{
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000082 RID: 130 RVA: 0x000032C6 File Offset: 0x000014C6
		public uint Length
		{
			get
			{
				return this.length;
			}
		}

		// Token: 0x1700001A RID: 26
		public T this[uint index, GenericParamContext gpContext]
		{
			get
			{
				if (index >= this.length)
				{
					return default(T);
				}
				if (this.elements[(int)index] == null)
				{
					T t = this.readElementByRID(index + 1U, gpContext);
					if (t.ContainsGenericParameter)
					{
						return t;
					}
					Interlocked.CompareExchange<T>(ref this.elements[(int)index], t, default(T));
				}
				return this.elements[(int)index];
			}
		}

		// Token: 0x06000084 RID: 132 RVA: 0x0000334A File Offset: 0x0000154A
		public SimpleLazyList2(uint length, Func<uint, GenericParamContext, T> readElementByRID)
		{
			this.length = length;
			this.readElementByRID = readElementByRID;
			this.elements = new T[length];
		}

		// Token: 0x0400002A RID: 42
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		private readonly T[] elements;

		// Token: 0x0400002B RID: 43
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly Func<uint, GenericParamContext, T> readElementByRID;

		// Token: 0x0400002C RID: 44
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly uint length;
	}
}
