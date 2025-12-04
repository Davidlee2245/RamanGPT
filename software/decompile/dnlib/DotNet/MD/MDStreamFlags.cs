using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000269 RID: 617
	[Flags]
	public enum MDStreamFlags : byte
	{
		// Token: 0x04000BB4 RID: 2996
		BigStrings = 1,
		// Token: 0x04000BB5 RID: 2997
		BigGUID = 2,
		// Token: 0x04000BB6 RID: 2998
		BigBlob = 4,
		// Token: 0x04000BB7 RID: 2999
		Padding = 8,
		// Token: 0x04000BB8 RID: 3000
		DeltaOnly = 32,
		// Token: 0x04000BB9 RID: 3001
		ExtraData = 64,
		// Token: 0x04000BBA RID: 3002
		HasDelete = 128
	}
}
