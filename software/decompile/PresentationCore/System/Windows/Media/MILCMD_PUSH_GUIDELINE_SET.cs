using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media
{
	// Token: 0x020006B6 RID: 1718
	[StructLayout(LayoutKind.Explicit)]
	internal struct MILCMD_PUSH_GUIDELINE_SET
	{
		// Token: 0x06004378 RID: 17272 RVA: 0x0016B403 File Offset: 0x00169A03
		public MILCMD_PUSH_GUIDELINE_SET(uint hGuidelines)
		{
			this.hGuidelines = hGuidelines;
			this.QuadWordPad0 = 0U;
		}

		// Token: 0x04002AF5 RID: 10997
		[FieldOffset(0)]
		public uint hGuidelines;

		// Token: 0x04002AF6 RID: 10998
		[FieldOffset(4)]
		private uint QuadWordPad0;
	}
}
