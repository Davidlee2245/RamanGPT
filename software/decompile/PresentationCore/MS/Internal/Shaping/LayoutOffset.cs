using System;

namespace MS.Internal.Shaping
{
	// Token: 0x02000156 RID: 342
	internal struct LayoutOffset
	{
		// Token: 0x060011A0 RID: 4512 RVA: 0x000B35F0 File Offset: 0x000B1BF0
		public LayoutOffset(int dx, int dy)
		{
			this.dx = dx;
			this.dy = dy;
		}

		// Token: 0x04000C08 RID: 3080
		public int dx;

		// Token: 0x04000C09 RID: 3081
		public int dy;
	}
}
