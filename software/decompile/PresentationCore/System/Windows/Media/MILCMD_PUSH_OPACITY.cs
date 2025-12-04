using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media
{
	// Token: 0x020006B3 RID: 1715
	[StructLayout(LayoutKind.Explicit)]
	internal struct MILCMD_PUSH_OPACITY
	{
		// Token: 0x06004375 RID: 17269 RVA: 0x0016B3D3 File Offset: 0x001699D3
		public MILCMD_PUSH_OPACITY(double opacity)
		{
			this.opacity = opacity;
		}

		// Token: 0x04002AEF RID: 10991
		[FieldOffset(0)]
		public double opacity;
	}
}
