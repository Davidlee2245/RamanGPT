using System;
using System.Diagnostics;
using System.Threading;

namespace dnlib.Utils
{
	// Token: 0x02000017 RID: 23
	[DebuggerDisplay("Count = {Length}")]
	internal sealed class SimpleLazyList<T> where T : class
	{
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600007F RID: 127 RVA: 0x00003231 File Offset: 0x00001431
		public uint Length
		{
			get
			{
				return this.length;
			}
		}

		// Token: 0x17000018 RID: 24
		public T this[uint index]
		{
			get
			{
				if (index >= this.length)
				{
					return default(T);
				}
				if (this.elements[(int)index] == null)
				{
					Interlocked.CompareExchange<T>(ref this.elements[(int)index], this.readElementByRID(index + 1U), default(T));
				}
				return this.elements[(int)index];
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x000032A4 File Offset: 0x000014A4
		public SimpleLazyList(uint length, Func<uint, T> readElementByRID)
		{
			this.length = length;
			this.readElementByRID = readElementByRID;
			this.elements = new T[length];
		}

		// Token: 0x04000027 RID: 39
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		private readonly T[] elements;

		// Token: 0x04000028 RID: 40
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly Func<uint, T> readElementByRID;

		// Token: 0x04000029 RID: 41
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly uint length;
	}
}
