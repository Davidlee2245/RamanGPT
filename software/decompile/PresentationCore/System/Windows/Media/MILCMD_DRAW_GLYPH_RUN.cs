using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media
{
	// Token: 0x020006AD RID: 1709
	[StructLayout(LayoutKind.Explicit)]
	internal struct MILCMD_DRAW_GLYPH_RUN
	{
		// Token: 0x0600436F RID: 17263 RVA: 0x0016B359 File Offset: 0x00169959
		public MILCMD_DRAW_GLYPH_RUN(uint hForegroundBrush, uint hGlyphRun)
		{
			this.hForegroundBrush = hForegroundBrush;
			this.hGlyphRun = hGlyphRun;
		}

		// Token: 0x04002AE0 RID: 10976
		[FieldOffset(0)]
		public uint hForegroundBrush;

		// Token: 0x04002AE1 RID: 10977
		[FieldOffset(4)]
		public uint hGlyphRun;
	}
}
