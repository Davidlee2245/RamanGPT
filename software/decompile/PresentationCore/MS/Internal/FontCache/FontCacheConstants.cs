using System;

namespace MS.Internal.FontCache
{
	// Token: 0x020002D4 RID: 724
	internal static class FontCacheConstants
	{
		// Token: 0x040014D4 RID: 5332
		internal const int InitialSharedCacheSize = 4194304;

		// Token: 0x040014D5 RID: 5333
		internal const int MaximumSharedCacheSize = 67108864;

		// Token: 0x040014D6 RID: 5334
		internal const int InitialLocalCacheSize = 4194304;

		// Token: 0x040014D7 RID: 5335
		internal const int MaximumLocalCacheSize = 67108864;

		// Token: 0x040014D8 RID: 5336
		internal const int CacheGrowthFactor = 2;

		// Token: 0x040014D9 RID: 5337
		internal const int GetCacheNameMessage = 0;

		// Token: 0x040014DA RID: 5338
		internal const int SendMissReportMessage = 1;

		// Token: 0x040014DB RID: 5339
		internal const int ServerShutdownMessage = 2;
	}
}
