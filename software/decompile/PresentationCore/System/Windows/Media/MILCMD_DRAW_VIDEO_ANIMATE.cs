using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media
{
	// Token: 0x020006B0 RID: 1712
	[StructLayout(LayoutKind.Explicit)]
	internal struct MILCMD_DRAW_VIDEO_ANIMATE
	{
		// Token: 0x06004372 RID: 17266 RVA: 0x0016B390 File Offset: 0x00169990
		public MILCMD_DRAW_VIDEO_ANIMATE(uint hPlayer, Rect rectangle, uint hRectangleAnimations)
		{
			this.hPlayer = hPlayer;
			this.rectangle = rectangle;
			this.hRectangleAnimations = hRectangleAnimations;
		}

		// Token: 0x04002AE7 RID: 10983
		[FieldOffset(0)]
		public Rect rectangle;

		// Token: 0x04002AE8 RID: 10984
		[FieldOffset(32)]
		public uint hPlayer;

		// Token: 0x04002AE9 RID: 10985
		[FieldOffset(36)]
		public uint hRectangleAnimations;
	}
}
