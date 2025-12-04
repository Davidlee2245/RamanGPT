using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media
{
	// Token: 0x020006A5 RID: 1701
	[StructLayout(LayoutKind.Explicit)]
	internal struct MILCMD_DRAW_RECTANGLE_ANIMATE
	{
		// Token: 0x06004367 RID: 17255 RVA: 0x0016B1F7 File Offset: 0x001697F7
		public MILCMD_DRAW_RECTANGLE_ANIMATE(uint hBrush, uint hPen, Rect rectangle, uint hRectangleAnimations)
		{
			this.hBrush = hBrush;
			this.hPen = hPen;
			this.rectangle = rectangle;
			this.hRectangleAnimations = hRectangleAnimations;
			this.QuadWordPad0 = 0U;
		}

		// Token: 0x04002AB5 RID: 10933
		[FieldOffset(0)]
		public Rect rectangle;

		// Token: 0x04002AB6 RID: 10934
		[FieldOffset(32)]
		public uint hBrush;

		// Token: 0x04002AB7 RID: 10935
		[FieldOffset(36)]
		public uint hPen;

		// Token: 0x04002AB8 RID: 10936
		[FieldOffset(40)]
		public uint hRectangleAnimations;

		// Token: 0x04002AB9 RID: 10937
		[FieldOffset(44)]
		private uint QuadWordPad0;
	}
}
