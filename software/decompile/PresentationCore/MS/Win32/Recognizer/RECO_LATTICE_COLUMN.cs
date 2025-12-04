using System;

namespace MS.Win32.Recognizer
{
	// Token: 0x0200005C RID: 92
	internal struct RECO_LATTICE_COLUMN
	{
		// Token: 0x0400010C RID: 268
		public uint key;

		// Token: 0x0400010D RID: 269
		public RECO_LATTICE_PROPERTIES cpProp;

		// Token: 0x0400010E RID: 270
		public uint cStrokes;

		// Token: 0x0400010F RID: 271
		public IntPtr pStrokes;

		// Token: 0x04000110 RID: 272
		public uint cLatticeElements;

		// Token: 0x04000111 RID: 273
		public IntPtr pLatticeElements;
	}
}
