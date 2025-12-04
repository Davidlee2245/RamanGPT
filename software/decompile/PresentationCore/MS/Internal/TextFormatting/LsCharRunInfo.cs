using System;

namespace MS.Internal.TextFormatting
{
	// Token: 0x0200026A RID: 618
	internal struct LsCharRunInfo
	{
		// Token: 0x04001171 RID: 4465
		public Plsrun plsrun;

		// Token: 0x04001172 RID: 4466
		public unsafe char* pwch;

		// Token: 0x04001173 RID: 4467
		public unsafe int* rgduNominalWidth;

		// Token: 0x04001174 RID: 4468
		public unsafe int* rgduChangeLeft;

		// Token: 0x04001175 RID: 4469
		public unsafe int* rgduChangeRight;

		// Token: 0x04001176 RID: 4470
		public int cwch;
	}
}
