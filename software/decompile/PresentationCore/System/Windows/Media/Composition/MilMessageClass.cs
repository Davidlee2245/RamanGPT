using System;

namespace System.Windows.Media.Composition
{
	// Token: 0x020008E6 RID: 2278
	internal enum MilMessageClass
	{
		// Token: 0x040031A1 RID: 12705
		Invalid,
		// Token: 0x040031A2 RID: 12706
		SyncFlushReply,
		// Token: 0x040031A3 RID: 12707
		Tier = 4,
		// Token: 0x040031A4 RID: 12708
		CompositionDeviceStateChange,
		// Token: 0x040031A5 RID: 12709
		PartitionIsZombie,
		// Token: 0x040031A6 RID: 12710
		SyncModeStatus = 9,
		// Token: 0x040031A7 RID: 12711
		Presented,
		// Token: 0x040031A8 RID: 12712
		RenderStatus = 14,
		// Token: 0x040031A9 RID: 12713
		BadPixelShader = 16,
		// Token: 0x040031AA RID: 12714
		Last,
		// Token: 0x040031AB RID: 12715
		FORCE_DWORD = -1
	}
}
