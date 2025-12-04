using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media
{
	// Token: 0x020006B8 RID: 1720
	[StructLayout(LayoutKind.Explicit)]
	internal struct MILCMD_PUSH_GUIDELINE_Y2
	{
		// Token: 0x0600437A RID: 17274 RVA: 0x0016B41C File Offset: 0x00169A1C
		public MILCMD_PUSH_GUIDELINE_Y2(double leadingCoordinate, double offsetToDrivenCoordinate)
		{
			this.leadingCoordinate = leadingCoordinate;
			this.offsetToDrivenCoordinate = offsetToDrivenCoordinate;
		}

		// Token: 0x04002AF8 RID: 11000
		[FieldOffset(0)]
		public double leadingCoordinate;

		// Token: 0x04002AF9 RID: 11001
		[FieldOffset(8)]
		public double offsetToDrivenCoordinate;
	}
}
