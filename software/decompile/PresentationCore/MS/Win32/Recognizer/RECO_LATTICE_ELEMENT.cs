using System;

namespace MS.Win32.Recognizer
{
	// Token: 0x0200005B RID: 91
	internal struct RECO_LATTICE_ELEMENT
	{
		// Token: 0x04000106 RID: 262
		public int score;

		// Token: 0x04000107 RID: 263
		public ushort type;

		// Token: 0x04000108 RID: 264
		public IntPtr pData;

		// Token: 0x04000109 RID: 265
		public uint ulNextColumn;

		// Token: 0x0400010A RID: 266
		public uint ulStrokeNumber;

		// Token: 0x0400010B RID: 267
		public RECO_LATTICE_PROPERTIES epProp;
	}
}
