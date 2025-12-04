using System;

namespace MS.Internal.TextFormatting
{
	// Token: 0x0200022F RID: 559
	internal struct LsQSubInfo
	{
		// Token: 0x040010BA RID: 4282
		public LsTFlow lstflowSubLine;

		// Token: 0x040010BB RID: 4283
		public int lscpFirstSubLine;

		// Token: 0x040010BC RID: 4284
		public int lsdcpSubLine;

		// Token: 0x040010BD RID: 4285
		public LSPOINT pointUvStartSubLine;

		// Token: 0x040010BE RID: 4286
		public LsHeights lsHeightsPresSubLine;

		// Token: 0x040010BF RID: 4287
		public int dupSubLine;

		// Token: 0x040010C0 RID: 4288
		public uint idobj;

		// Token: 0x040010C1 RID: 4289
		public IntPtr plsrun;

		// Token: 0x040010C2 RID: 4290
		public int lscpFirstRun;

		// Token: 0x040010C3 RID: 4291
		public int lsdcpRun;

		// Token: 0x040010C4 RID: 4292
		public LSPOINT pointUvStartRun;

		// Token: 0x040010C5 RID: 4293
		public LsHeights lsHeightsPresRun;

		// Token: 0x040010C6 RID: 4294
		public int dupRun;

		// Token: 0x040010C7 RID: 4295
		public int dvpPosRun;

		// Token: 0x040010C8 RID: 4296
		public int dupBorderBefore;

		// Token: 0x040010C9 RID: 4297
		public int dupBorderAfter;

		// Token: 0x040010CA RID: 4298
		public LSPOINT pointUvStartObj;

		// Token: 0x040010CB RID: 4299
		public LsHeights lsHeightsPresObj;

		// Token: 0x040010CC RID: 4300
		public int dupObj;
	}
}
