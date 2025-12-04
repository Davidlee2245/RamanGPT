using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media
{
	// Token: 0x020006A4 RID: 1700
	[StructLayout(LayoutKind.Explicit)]
	internal struct MILCMD_DRAW_RECTANGLE
	{
		// Token: 0x06004366 RID: 17254 RVA: 0x0016B1E0 File Offset: 0x001697E0
		public MILCMD_DRAW_RECTANGLE(uint hBrush, uint hPen, Rect rectangle)
		{
			this.hBrush = hBrush;
			this.hPen = hPen;
			this.rectangle = rectangle;
		}

		// Token: 0x04002AB2 RID: 10930
		[FieldOffset(0)]
		public Rect rectangle;

		// Token: 0x04002AB3 RID: 10931
		[FieldOffset(32)]
		public uint hBrush;

		// Token: 0x04002AB4 RID: 10932
		[FieldOffset(36)]
		public uint hPen;
	}
}
