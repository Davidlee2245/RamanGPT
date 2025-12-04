using System;

namespace System.Windows.Media.Imaging
{
	// Token: 0x0200066D RID: 1645
	[Flags]
	public enum BitmapCreateOptions
	{
		// Token: 0x04002976 RID: 10614
		None = 0,
		// Token: 0x04002977 RID: 10615
		PreservePixelFormat = 1,
		// Token: 0x04002978 RID: 10616
		DelayCreation = 2,
		// Token: 0x04002979 RID: 10617
		IgnoreColorProfile = 4,
		// Token: 0x0400297A RID: 10618
		IgnoreImageCache = 8
	}
}
