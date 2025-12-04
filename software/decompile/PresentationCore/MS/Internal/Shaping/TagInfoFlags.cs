using System;

namespace MS.Internal.Shaping
{
	// Token: 0x0200018D RID: 397
	[Flags]
	internal enum TagInfoFlags : uint
	{
		// Token: 0x04000D3C RID: 3388
		Substitution = 1U,
		// Token: 0x04000D3D RID: 3389
		Positioning = 2U,
		// Token: 0x04000D3E RID: 3390
		Both = 3U,
		// Token: 0x04000D3F RID: 3391
		None = 0U
	}
}
