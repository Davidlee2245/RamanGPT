using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media
{
	// Token: 0x020006B1 RID: 1713
	[StructLayout(LayoutKind.Explicit)]
	internal struct MILCMD_PUSH_CLIP
	{
		// Token: 0x06004373 RID: 17267 RVA: 0x0016B3A7 File Offset: 0x001699A7
		public MILCMD_PUSH_CLIP(uint hClipGeometry)
		{
			this.hClipGeometry = hClipGeometry;
			this.QuadWordPad0 = 0U;
		}

		// Token: 0x04002AEA RID: 10986
		[FieldOffset(0)]
		public uint hClipGeometry;

		// Token: 0x04002AEB RID: 10987
		[FieldOffset(4)]
		private uint QuadWordPad0;
	}
}
