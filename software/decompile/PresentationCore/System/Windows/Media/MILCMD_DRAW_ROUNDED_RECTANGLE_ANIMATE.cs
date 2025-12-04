using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media
{
	// Token: 0x020006A7 RID: 1703
	[StructLayout(LayoutKind.Explicit)]
	internal struct MILCMD_DRAW_ROUNDED_RECTANGLE_ANIMATE
	{
		// Token: 0x06004369 RID: 17257 RVA: 0x0016B244 File Offset: 0x00169844
		public MILCMD_DRAW_ROUNDED_RECTANGLE_ANIMATE(uint hBrush, uint hPen, Rect rectangle, uint hRectangleAnimations, double radiusX, uint hRadiusXAnimations, double radiusY, uint hRadiusYAnimations)
		{
			this.hBrush = hBrush;
			this.hPen = hPen;
			this.rectangle = rectangle;
			this.hRectangleAnimations = hRectangleAnimations;
			this.radiusX = radiusX;
			this.hRadiusXAnimations = hRadiusXAnimations;
			this.radiusY = radiusY;
			this.hRadiusYAnimations = hRadiusYAnimations;
			this.QuadWordPad0 = 0U;
		}

		// Token: 0x04002ABF RID: 10943
		[FieldOffset(0)]
		public Rect rectangle;

		// Token: 0x04002AC0 RID: 10944
		[FieldOffset(32)]
		public double radiusX;

		// Token: 0x04002AC1 RID: 10945
		[FieldOffset(40)]
		public double radiusY;

		// Token: 0x04002AC2 RID: 10946
		[FieldOffset(48)]
		public uint hBrush;

		// Token: 0x04002AC3 RID: 10947
		[FieldOffset(52)]
		public uint hPen;

		// Token: 0x04002AC4 RID: 10948
		[FieldOffset(56)]
		public uint hRectangleAnimations;

		// Token: 0x04002AC5 RID: 10949
		[FieldOffset(60)]
		public uint hRadiusXAnimations;

		// Token: 0x04002AC6 RID: 10950
		[FieldOffset(64)]
		public uint hRadiusYAnimations;

		// Token: 0x04002AC7 RID: 10951
		[FieldOffset(68)]
		private uint QuadWordPad0;
	}
}
