using System;

namespace MS.Internal
{
	// Token: 0x02000100 RID: 256
	internal enum SynchronizedInputStates
	{
		// Token: 0x0400077A RID: 1914
		NoOpportunity = 1,
		// Token: 0x0400077B RID: 1915
		HadOpportunity,
		// Token: 0x0400077C RID: 1916
		Handled = 4,
		// Token: 0x0400077D RID: 1917
		Discarded = 8
	}
}
