using System;

namespace MS.Internal.TextFormatting
{
	// Token: 0x0200024F RID: 591
	internal struct LsChp
	{
		// Token: 0x0400114C RID: 4428
		public ushort idObj;

		// Token: 0x0400114D RID: 4429
		public ushort dcpMaxContent;

		// Token: 0x0400114E RID: 4430
		public uint effectsFlags;

		// Token: 0x0400114F RID: 4431
		public LsChp.Flags flags;

		// Token: 0x04001150 RID: 4432
		public int dvpPos;

		// Token: 0x02000283 RID: 643
		[Flags]
		public enum Flags : uint
		{
			// Token: 0x04001295 RID: 4757
			None = 0U,
			// Token: 0x04001296 RID: 4758
			fApplyKern = 1U,
			// Token: 0x04001297 RID: 4759
			fModWidthOnRun = 2U,
			// Token: 0x04001298 RID: 4760
			fModWidthSpace = 4U,
			// Token: 0x04001299 RID: 4761
			fModWidthPairs = 8U,
			// Token: 0x0400129A RID: 4762
			fCompressOnRun = 16U,
			// Token: 0x0400129B RID: 4763
			fCompressSpace = 32U,
			// Token: 0x0400129C RID: 4764
			fCompressTable = 64U,
			// Token: 0x0400129D RID: 4765
			fExpandOnRun = 128U,
			// Token: 0x0400129E RID: 4766
			fExpandSpace = 256U,
			// Token: 0x0400129F RID: 4767
			fExpandTable = 512U,
			// Token: 0x040012A0 RID: 4768
			fGlyphBased = 1024U,
			// Token: 0x040012A1 RID: 4769
			fInvisible = 65536U,
			// Token: 0x040012A2 RID: 4770
			fUnderline = 131072U,
			// Token: 0x040012A3 RID: 4771
			fStrike = 262144U,
			// Token: 0x040012A4 RID: 4772
			fShade = 524288U,
			// Token: 0x040012A5 RID: 4773
			fBorder = 1048576U,
			// Token: 0x040012A6 RID: 4774
			fSymbol = 2097152U,
			// Token: 0x040012A7 RID: 4775
			fHyphen = 4194304U,
			// Token: 0x040012A8 RID: 4776
			fCheckForReplaceChar = 8388608U
		}
	}
}
