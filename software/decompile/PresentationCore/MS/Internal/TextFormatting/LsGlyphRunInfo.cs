using System;
using MS.Internal.Text.TextInterface;

namespace MS.Internal.TextFormatting
{
	// Token: 0x0200026E RID: 622
	internal struct LsGlyphRunInfo
	{
		// Token: 0x0400117F RID: 4479
		public Plsrun plsrun;

		// Token: 0x04001180 RID: 4480
		public unsafe char* pwch;

		// Token: 0x04001181 RID: 4481
		public unsafe ushort* rggmap;

		// Token: 0x04001182 RID: 4482
		public unsafe ushort* rgchprop;

		// Token: 0x04001183 RID: 4483
		public int cwch;

		// Token: 0x04001184 RID: 4484
		public int duChangeRight;

		// Token: 0x04001185 RID: 4485
		public unsafe ushort* rggindex;

		// Token: 0x04001186 RID: 4486
		public unsafe uint* rggprop;

		// Token: 0x04001187 RID: 4487
		public unsafe int* rgduWidth;

		// Token: 0x04001188 RID: 4488
		public unsafe GlyphOffset* rggoffset;

		// Token: 0x04001189 RID: 4489
		public int cgindex;
	}
}
