using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media
{
	// Token: 0x020006A2 RID: 1698
	[StructLayout(LayoutKind.Explicit)]
	internal struct MILCMD_DRAW_LINE
	{
		// Token: 0x06004364 RID: 17252 RVA: 0x0016B194 File Offset: 0x00169794
		public MILCMD_DRAW_LINE(uint hPen, Point point0, Point point1)
		{
			this.hPen = hPen;
			this.point0 = point0;
			this.point1 = point1;
			this.QuadWordPad0 = 0U;
		}

		// Token: 0x04002AA8 RID: 10920
		[FieldOffset(0)]
		public Point point0;

		// Token: 0x04002AA9 RID: 10921
		[FieldOffset(16)]
		public Point point1;

		// Token: 0x04002AAA RID: 10922
		[FieldOffset(32)]
		public uint hPen;

		// Token: 0x04002AAB RID: 10923
		[FieldOffset(36)]
		private uint QuadWordPad0;
	}
}
