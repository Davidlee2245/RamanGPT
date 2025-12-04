using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media
{
	// Token: 0x020006B7 RID: 1719
	[StructLayout(LayoutKind.Explicit)]
	internal struct MILCMD_PUSH_GUIDELINE_Y1
	{
		// Token: 0x06004379 RID: 17273 RVA: 0x0016B413 File Offset: 0x00169A13
		public MILCMD_PUSH_GUIDELINE_Y1(double coordinate)
		{
			this.coordinate = coordinate;
		}

		// Token: 0x04002AF7 RID: 10999
		[FieldOffset(0)]
		public double coordinate;
	}
}
