using System;

namespace System.Windows.Input
{
	// Token: 0x0200051B RID: 1307
	internal struct TabletDeviceSizeInfo
	{
		// Token: 0x0600353E RID: 13630 RVA: 0x0013EB8D File Offset: 0x0013D18D
		internal TabletDeviceSizeInfo(Size tabletSize, Size screenSize)
		{
			this.TabletSize = tabletSize;
			this.ScreenSize = screenSize;
		}

		// Token: 0x040022E8 RID: 8936
		public Size TabletSize;

		// Token: 0x040022E9 RID: 8937
		public Size ScreenSize;
	}
}
