using System;

namespace MS.Internal.TextFormatting
{
	// Token: 0x0200022E RID: 558
	internal struct LsTextCell
	{
		// Token: 0x040010B3 RID: 4275
		public int lscpStartCell;

		// Token: 0x040010B4 RID: 4276
		public int lscpEndCell;

		// Token: 0x040010B5 RID: 4277
		public LSPOINT pointUvStartCell;

		// Token: 0x040010B6 RID: 4278
		public int dupCell;

		// Token: 0x040010B7 RID: 4279
		public int cCharsInCell;

		// Token: 0x040010B8 RID: 4280
		public int cGlyphsInCell;

		// Token: 0x040010B9 RID: 4281
		public IntPtr plsCellDetails;
	}
}
