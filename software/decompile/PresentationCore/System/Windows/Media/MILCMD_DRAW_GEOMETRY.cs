using System;
using System.Runtime.InteropServices;

namespace System.Windows.Media
{
	// Token: 0x020006AA RID: 1706
	[StructLayout(LayoutKind.Explicit)]
	internal struct MILCMD_DRAW_GEOMETRY
	{
		// Token: 0x0600436C RID: 17260 RVA: 0x0016B30D File Offset: 0x0016990D
		public MILCMD_DRAW_GEOMETRY(uint hBrush, uint hPen, uint hGeometry)
		{
			this.hBrush = hBrush;
			this.hPen = hPen;
			this.hGeometry = hGeometry;
			this.QuadWordPad0 = 0U;
		}

		// Token: 0x04002AD6 RID: 10966
		[FieldOffset(0)]
		public uint hBrush;

		// Token: 0x04002AD7 RID: 10967
		[FieldOffset(4)]
		public uint hPen;

		// Token: 0x04002AD8 RID: 10968
		[FieldOffset(8)]
		public uint hGeometry;

		// Token: 0x04002AD9 RID: 10969
		[FieldOffset(12)]
		private uint QuadWordPad0;
	}
}
