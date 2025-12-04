using System;

namespace MS.Internal
{
	// Token: 0x02000031 RID: 49
	[Flags]
	internal enum MatrixTypes
	{
		// Token: 0x04000822 RID: 2082
		TRANSFORM_IS_IDENTITY = 0,
		// Token: 0x04000823 RID: 2083
		TRANSFORM_IS_TRANSLATION = 1,
		// Token: 0x04000824 RID: 2084
		TRANSFORM_IS_SCALING = 2,
		// Token: 0x04000825 RID: 2085
		TRANSFORM_IS_UNKNOWN = 4
	}
}
