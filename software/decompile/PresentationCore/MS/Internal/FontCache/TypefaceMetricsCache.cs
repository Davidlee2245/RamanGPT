using System;
using System.Collections;

namespace MS.Internal.FontCache
{
	// Token: 0x020002C4 RID: 708
	internal static class TypefaceMetricsCache
	{
		// Token: 0x06001E3B RID: 7739 RVA: 0x000E3B0F File Offset: 0x000E210F
		internal static object ReadonlyLookup(object key)
		{
			return TypefaceMetricsCache._hashTable[key];
		}

		// Token: 0x06001E3C RID: 7740 RVA: 0x000E3B1C File Offset: 0x000E211C
		internal static void Add(object key, object value)
		{
			object @lock = TypefaceMetricsCache._lock;
			lock (@lock)
			{
				if (TypefaceMetricsCache._hashTable.Count >= 64)
				{
					TypefaceMetricsCache._hashTable = new Hashtable(64);
				}
				TypefaceMetricsCache._hashTable[key] = value;
			}
		}

		// Token: 0x0400148D RID: 5261
		private static Hashtable _hashTable = new Hashtable(64);

		// Token: 0x0400148E RID: 5262
		private static object _lock = new object();

		// Token: 0x0400148F RID: 5263
		private const int MaxCacheCapacity = 64;
	}
}
