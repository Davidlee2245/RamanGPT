using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media
{
	// Token: 0x020006AC RID: 1708
	[StructLayout(LayoutKind.Explicit)]
	internal struct MILCMD_DRAW_IMAGE_ANIMATE
	{
		// Token: 0x0600436E RID: 17262 RVA: 0x0016B342 File Offset: 0x00169942
		public MILCMD_DRAW_IMAGE_ANIMATE(uint hImageSource, Rect rectangle, uint hRectangleAnimations)
		{
			this.hImageSource = hImageSource;
			this.rectangle = rectangle;
			this.hRectangleAnimations = hRectangleAnimations;
		}

		// Token: 0x04002ADD RID: 10973
		[FieldOffset(0)]
		public Rect rectangle;

		// Token: 0x04002ADE RID: 10974
		[FieldOffset(32)]
		public uint hImageSource;

		// Token: 0x04002ADF RID: 10975
		[FieldOffset(36)]
		public uint hRectangleAnimations;
	}
}
