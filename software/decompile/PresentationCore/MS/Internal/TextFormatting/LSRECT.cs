using System;

namespace MS.Internal.TextFormatting
{
	// Token: 0x02000229 RID: 553
	internal struct LSRECT
	{
		// Token: 0x06001AF4 RID: 6900 RVA: 0x000D844C File Offset: 0x000D6A4C
		internal LSRECT(int x1, int y1, int x2, int y2)
		{
			this.left = x1;
			this.top = y1;
			this.right = x2;
			this.bottom = y2;
		}

		// Token: 0x040010A8 RID: 4264
		public int left;

		// Token: 0x040010A9 RID: 4265
		public int top;

		// Token: 0x040010AA RID: 4266
		public int right;

		// Token: 0x040010AB RID: 4267
		public int bottom;
	}
}
