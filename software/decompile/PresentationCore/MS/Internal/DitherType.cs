using System;

namespace MS.Internal
{
	// Token: 0x0200003D RID: 61
	internal enum DitherType
	{
		// Token: 0x04000095 RID: 149
		DitherTypeNone,
		// Token: 0x04000096 RID: 150
		DitherTypeSolid = 0,
		// Token: 0x04000097 RID: 151
		DitherTypeOrdered4x4,
		// Token: 0x04000098 RID: 152
		DitherTypeOrdered8x8,
		// Token: 0x04000099 RID: 153
		DitherTypeOrdered16x16,
		// Token: 0x0400009A RID: 154
		DitherTypeSpiral4x4,
		// Token: 0x0400009B RID: 155
		DitherTypeSpiral8x8,
		// Token: 0x0400009C RID: 156
		DitherTypeDualSpiral4x4,
		// Token: 0x0400009D RID: 157
		DitherTypeDualSpiral8x8,
		// Token: 0x0400009E RID: 158
		DitherTypeErrorDiffusion
	}
}
