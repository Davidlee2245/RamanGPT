using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace System.Linq
{
	// Token: 0x0200004C RID: 76
	[DebuggerDisplay("Count = 0")]
	internal sealed class EmptyPartition<TElement> : IPartition<TElement>, IIListProvider<TElement>, IEnumerable<!0>, IEnumerable, IEnumerator<!0>, IEnumerator, IDisposable
	{
		// Token: 0x0600034F RID: 847 RVA: 0x000162E2 File Offset: 0x000152E2
		private EmptyPartition()
		{
		}

		// Token: 0x06000350 RID: 848 RVA: 0x0000B310 File Offset: 0x0000A310
		public IEnumerator<TElement> GetEnumerator()
		{
			return this;
		}

		// Token: 0x06000351 RID: 849 RVA: 0x0000B310 File Offset: 0x0000A310
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this;
		}

		// Token: 0x06000352 RID: 850 RVA: 0x000162EA File Offset: 0x000152EA
		public bool MoveNext()
		{
			return false;
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000353 RID: 851 RVA: 0x000162F0 File Offset: 0x000152F0
		[ExcludeFromCodeCoverage(Justification = "Shouldn't be called, and as undefined can return or throw anything anyway")]
		public TElement Current
		{
			get
			{
				return default(TElement);
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000354 RID: 852 RVA: 0x00016306 File Offset: 0x00015306
		[ExcludeFromCodeCoverage(Justification = "Shouldn't be called, and as undefined can return or throw anything anyway")]
		object IEnumerator.Current
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000355 RID: 853 RVA: 0x000149AD File Offset: 0x000139AD
		void IEnumerator.Reset()
		{
		}

		// Token: 0x06000356 RID: 854 RVA: 0x000149AD File Offset: 0x000139AD
		void IDisposable.Dispose()
		{
		}

		// Token: 0x06000357 RID: 855 RVA: 0x0000B310 File Offset: 0x0000A310
		public IPartition<TElement> Skip(int count)
		{
			return this;
		}

		// Token: 0x06000358 RID: 856 RVA: 0x0000B310 File Offset: 0x0000A310
		public IPartition<TElement> Take(int count)
		{
			return this;
		}

		// Token: 0x06000359 RID: 857 RVA: 0x0001630C File Offset: 0x0001530C
		public TElement TryGetElementAt(int index, out bool found)
		{
			found = false;
			return default(TElement);
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00016328 File Offset: 0x00015328
		public TElement TryGetFirst(out bool found)
		{
			found = false;
			return default(TElement);
		}

		// Token: 0x0600035B RID: 859 RVA: 0x00016328 File Offset: 0x00015328
		public TElement TryGetLast(out bool found)
		{
			found = false;
			return default(TElement);
		}

		// Token: 0x0600035C RID: 860 RVA: 0x00016341 File Offset: 0x00015341
		public TElement[] ToArray()
		{
			return Array.Empty<TElement>();
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00016348 File Offset: 0x00015348
		public List<TElement> ToList()
		{
			return new List<TElement>();
		}

		// Token: 0x0600035E RID: 862 RVA: 0x000162EA File Offset: 0x000152EA
		public int GetCount(bool onlyIfCheap)
		{
			return 0;
		}

		// Token: 0x04000161 RID: 353
		public static readonly IPartition<TElement> Instance = new EmptyPartition<TElement>();
	}
}
