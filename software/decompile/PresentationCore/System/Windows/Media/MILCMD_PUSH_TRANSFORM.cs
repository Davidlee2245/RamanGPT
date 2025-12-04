using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media
{
	// Token: 0x020006B5 RID: 1717
	[StructLayout(LayoutKind.Explicit)]
	internal struct MILCMD_PUSH_TRANSFORM
	{
		// Token: 0x06004377 RID: 17271 RVA: 0x0016B3F3 File Offset: 0x001699F3
		public MILCMD_PUSH_TRANSFORM(uint hTransform)
		{
			this.hTransform = hTransform;
			this.QuadWordPad0 = 0U;
		}

		// Token: 0x04002AF3 RID: 10995
		[FieldOffset(0)]
		public uint hTransform;

		// Token: 0x04002AF4 RID: 10996
		[FieldOffset(4)]
		private uint QuadWordPad0;
	}
}
