using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media
{
	// Token: 0x020006A8 RID: 1704
	[StructLayout(LayoutKind.Explicit)]
	internal struct MILCMD_DRAW_ELLIPSE
	{
		// Token: 0x0600436A RID: 17258 RVA: 0x0016B295 File Offset: 0x00169895
		public MILCMD_DRAW_ELLIPSE(uint hBrush, uint hPen, Point center, double radiusX, double radiusY)
		{
			this.hBrush = hBrush;
			this.hPen = hPen;
			this.center = center;
			this.radiusX = radiusX;
			this.radiusY = radiusY;
		}

		// Token: 0x04002AC8 RID: 10952
		[FieldOffset(0)]
		public Point center;

		// Token: 0x04002AC9 RID: 10953
		[FieldOffset(16)]
		public double radiusX;

		// Token: 0x04002ACA RID: 10954
		[FieldOffset(24)]
		public double radiusY;

		// Token: 0x04002ACB RID: 10955
		[FieldOffset(32)]
		public uint hBrush;

		// Token: 0x04002ACC RID: 10956
		[FieldOffset(36)]
		public uint hPen;
	}
}
