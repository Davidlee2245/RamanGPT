using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media
{
	// Token: 0x020006A9 RID: 1705
	[StructLayout(LayoutKind.Explicit)]
	internal struct MILCMD_DRAW_ELLIPSE_ANIMATE
	{
		// Token: 0x0600436B RID: 17259 RVA: 0x0016B2BC File Offset: 0x001698BC
		public MILCMD_DRAW_ELLIPSE_ANIMATE(uint hBrush, uint hPen, Point center, uint hCenterAnimations, double radiusX, uint hRadiusXAnimations, double radiusY, uint hRadiusYAnimations)
		{
			this.hBrush = hBrush;
			this.hPen = hPen;
			this.center = center;
			this.hCenterAnimations = hCenterAnimations;
			this.radiusX = radiusX;
			this.hRadiusXAnimations = hRadiusXAnimations;
			this.radiusY = radiusY;
			this.hRadiusYAnimations = hRadiusYAnimations;
			this.QuadWordPad0 = 0U;
		}

		// Token: 0x04002ACD RID: 10957
		[FieldOffset(0)]
		public Point center;

		// Token: 0x04002ACE RID: 10958
		[FieldOffset(16)]
		public double radiusX;

		// Token: 0x04002ACF RID: 10959
		[FieldOffset(24)]
		public double radiusY;

		// Token: 0x04002AD0 RID: 10960
		[FieldOffset(32)]
		public uint hBrush;

		// Token: 0x04002AD1 RID: 10961
		[FieldOffset(36)]
		public uint hPen;

		// Token: 0x04002AD2 RID: 10962
		[FieldOffset(40)]
		public uint hCenterAnimations;

		// Token: 0x04002AD3 RID: 10963
		[FieldOffset(44)]
		public uint hRadiusXAnimations;

		// Token: 0x04002AD4 RID: 10964
		[FieldOffset(48)]
		public uint hRadiusYAnimations;

		// Token: 0x04002AD5 RID: 10965
		[FieldOffset(52)]
		private uint QuadWordPad0;
	}
}
