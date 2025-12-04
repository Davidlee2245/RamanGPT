using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media
{
	// Token: 0x020006A3 RID: 1699
	[StructLayout(LayoutKind.Explicit)]
	internal struct MILCMD_DRAW_LINE_ANIMATE
	{
		// Token: 0x06004365 RID: 17253 RVA: 0x0016B1B2 File Offset: 0x001697B2
		public MILCMD_DRAW_LINE_ANIMATE(uint hPen, Point point0, uint hPoint0Animations, Point point1, uint hPoint1Animations)
		{
			this.hPen = hPen;
			this.point0 = point0;
			this.hPoint0Animations = hPoint0Animations;
			this.point1 = point1;
			this.hPoint1Animations = hPoint1Animations;
			this.QuadWordPad0 = 0U;
		}

		// Token: 0x04002AAC RID: 10924
		[FieldOffset(0)]
		public Point point0;

		// Token: 0x04002AAD RID: 10925
		[FieldOffset(16)]
		public Point point1;

		// Token: 0x04002AAE RID: 10926
		[FieldOffset(32)]
		public uint hPen;

		// Token: 0x04002AAF RID: 10927
		[FieldOffset(36)]
		public uint hPoint0Animations;

		// Token: 0x04002AB0 RID: 10928
		[FieldOffset(40)]
		public uint hPoint1Animations;

		// Token: 0x04002AB1 RID: 10929
		[FieldOffset(44)]
		private uint QuadWordPad0;
	}
}
