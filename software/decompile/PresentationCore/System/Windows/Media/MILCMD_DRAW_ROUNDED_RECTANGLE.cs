using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media
{
	// Token: 0x020006A6 RID: 1702
	[StructLayout(LayoutKind.Explicit)]
	internal struct MILCMD_DRAW_ROUNDED_RECTANGLE
	{
		// Token: 0x06004368 RID: 17256 RVA: 0x0016B21D File Offset: 0x0016981D
		public MILCMD_DRAW_ROUNDED_RECTANGLE(uint hBrush, uint hPen, Rect rectangle, double radiusX, double radiusY)
		{
			this.hBrush = hBrush;
			this.hPen = hPen;
			this.rectangle = rectangle;
			this.radiusX = radiusX;
			this.radiusY = radiusY;
		}

		// Token: 0x04002ABA RID: 10938
		[FieldOffset(0)]
		public Rect rectangle;

		// Token: 0x04002ABB RID: 10939
		[FieldOffset(32)]
		public double radiusX;

		// Token: 0x04002ABC RID: 10940
		[FieldOffset(40)]
		public double radiusY;

		// Token: 0x04002ABD RID: 10941
		[FieldOffset(48)]
		public uint hBrush;

		// Token: 0x04002ABE RID: 10942
		[FieldOffset(52)]
		public uint hPen;
	}
}
