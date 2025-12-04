using System;

namespace MS.Internal.Shaping
{
	// Token: 0x02000153 RID: 339
	internal struct LayoutMetrics
	{
		// Token: 0x06001186 RID: 4486 RVA: 0x000B3267 File Offset: 0x000B1867
		public LayoutMetrics(TextFlowDirection Direction, ushort DesignEmHeight, ushort PixelsEmWidth, ushort PixelsEmHeight)
		{
			this.Direction = Direction;
			this.DesignEmHeight = DesignEmHeight;
			this.PixelsEmWidth = PixelsEmWidth;
			this.PixelsEmHeight = PixelsEmHeight;
		}

		// Token: 0x04000BFD RID: 3069
		public TextFlowDirection Direction;

		// Token: 0x04000BFE RID: 3070
		public ushort DesignEmHeight;

		// Token: 0x04000BFF RID: 3071
		public ushort PixelsEmWidth;

		// Token: 0x04000C00 RID: 3072
		public ushort PixelsEmHeight;
	}
}
