using System;

namespace MS.Internal.TextFormatting
{
	// Token: 0x0200022A RID: 554
	internal struct LSPOINT
	{
		// Token: 0x06001AF5 RID: 6901 RVA: 0x000D846B File Offset: 0x000D6A6B
		public LSPOINT(int horizontalPosition, int verticalPosition)
		{
			this.x = horizontalPosition;
			this.y = verticalPosition;
		}

		// Token: 0x040010AC RID: 4268
		public int x;

		// Token: 0x040010AD RID: 4269
		public int y;
	}
}
