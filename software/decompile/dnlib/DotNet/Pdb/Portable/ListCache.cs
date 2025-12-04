using System;
using System.Collections.Generic;
using System.Threading;

namespace dnlib.DotNet.Pdb.Portable
{
	// Token: 0x02000211 RID: 529
	internal static class ListCache<T>
	{
		// Token: 0x06001A50 RID: 6736 RVA: 0x0005219A File Offset: 0x0005039A
		public static List<T> AllocList()
		{
			return Interlocked.Exchange<List<T>>(ref ListCache<T>.cachedList, null) ?? new List<T>();
		}

		// Token: 0x06001A51 RID: 6737 RVA: 0x000521B0 File Offset: 0x000503B0
		public static void Free(ref List<T> list)
		{
			list.Clear();
			ListCache<T>.cachedList = list;
		}

		// Token: 0x06001A52 RID: 6738 RVA: 0x000521C2 File Offset: 0x000503C2
		public static T[] FreeAndToArray(ref List<T> list)
		{
			T[] result = list.ToArray();
			ListCache<T>.Free(ref list);
			return result;
		}

		// Token: 0x04000985 RID: 2437
		private static volatile List<T> cachedList;
	}
}
