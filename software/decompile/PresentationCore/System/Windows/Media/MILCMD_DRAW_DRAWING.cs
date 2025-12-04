using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media
{
	// Token: 0x020006AE RID: 1710
	[StructLayout(LayoutKind.Explicit)]
	internal struct MILCMD_DRAW_DRAWING
	{
		// Token: 0x06004370 RID: 17264 RVA: 0x0016B369 File Offset: 0x00169969
		public MILCMD_DRAW_DRAWING(uint hDrawing)
		{
			this.hDrawing = hDrawing;
			this.QuadWordPad0 = 0U;
		}

		// Token: 0x04002AE2 RID: 10978
		[FieldOffset(0)]
		public uint hDrawing;

		// Token: 0x04002AE3 RID: 10979
		[FieldOffset(4)]
		private uint QuadWordPad0;
	}
}
