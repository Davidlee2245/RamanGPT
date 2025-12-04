using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media
{
	// Token: 0x020006AB RID: 1707
	[StructLayout(LayoutKind.Explicit)]
	internal struct MILCMD_DRAW_IMAGE
	{
		// Token: 0x0600436D RID: 17261 RVA: 0x0016B32B File Offset: 0x0016992B
		public MILCMD_DRAW_IMAGE(uint hImageSource, Rect rectangle)
		{
			this.hImageSource = hImageSource;
			this.rectangle = rectangle;
			this.QuadWordPad0 = 0U;
		}

		// Token: 0x04002ADA RID: 10970
		[FieldOffset(0)]
		public Rect rectangle;

		// Token: 0x04002ADB RID: 10971
		[FieldOffset(32)]
		public uint hImageSource;

		// Token: 0x04002ADC RID: 10972
		[FieldOffset(36)]
		private uint QuadWordPad0;
	}
}
