using System;

namespace MS.Win32.Recognizer
{
	// Token: 0x0200005D RID: 93
	internal struct RECO_LATTICE
	{
		// Token: 0x04000112 RID: 274
		public uint ulColumnCount;

		// Token: 0x04000113 RID: 275
		public IntPtr pLatticeColumns;

		// Token: 0x04000114 RID: 276
		public uint ulPropertyCount;

		// Token: 0x04000115 RID: 277
		public IntPtr pGuidProperties;

		// Token: 0x04000116 RID: 278
		public uint ulBestResultColumnCount;

		// Token: 0x04000117 RID: 279
		public IntPtr pulBestResultColumns;

		// Token: 0x04000118 RID: 280
		public IntPtr pulBestResultIndexes;
	}
}
