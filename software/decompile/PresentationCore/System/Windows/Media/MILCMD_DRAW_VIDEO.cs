using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media
{
	// Token: 0x020006AF RID: 1711
	[StructLayout(LayoutKind.Explicit)]
	internal struct MILCMD_DRAW_VIDEO
	{
		// Token: 0x06004371 RID: 17265 RVA: 0x0016B379 File Offset: 0x00169979
		public MILCMD_DRAW_VIDEO(uint hPlayer, Rect rectangle)
		{
			this.hPlayer = hPlayer;
			this.rectangle = rectangle;
			this.QuadWordPad0 = 0U;
		}

		// Token: 0x04002AE4 RID: 10980
		[FieldOffset(0)]
		public Rect rectangle;

		// Token: 0x04002AE5 RID: 10981
		[FieldOffset(32)]
		public uint hPlayer;

		// Token: 0x04002AE6 RID: 10982
		[FieldOffset(36)]
		private uint QuadWordPad0;
	}
}
