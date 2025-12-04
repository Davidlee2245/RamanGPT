using System;
using System.Runtime.InteropServices;
using System.Windows.Media.Composition;

namespace System.Windows.Media
{
	// Token: 0x020006B2 RID: 1714
	[StructLayout(LayoutKind.Explicit)]
	internal struct MILCMD_PUSH_OPACITY_MASK
	{
		// Token: 0x06004374 RID: 17268 RVA: 0x0016B3B7 File Offset: 0x001699B7
		public MILCMD_PUSH_OPACITY_MASK(uint hOpacityMask)
		{
			this.hOpacityMask = hOpacityMask;
			this.boundingBoxCacheLocalSpace = default(MilRectF);
			this.QuadWordPad0 = 0U;
		}

		// Token: 0x04002AEC RID: 10988
		[FieldOffset(0)]
		public MilRectF boundingBoxCacheLocalSpace;

		// Token: 0x04002AED RID: 10989
		[FieldOffset(16)]
		public uint hOpacityMask;

		// Token: 0x04002AEE RID: 10990
		[FieldOffset(20)]
		private uint QuadWordPad0;
	}
}
