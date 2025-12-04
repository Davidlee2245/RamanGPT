using System;

namespace System.Windows.Media.Imaging
{
	// Token: 0x02000868 RID: 2152
	internal class BitmapCodecInfoInternal : BitmapCodecInfo
	{
		// Token: 0x0600546B RID: 21611 RVA: 0x0019B92E File Offset: 0x00199F2E
		private BitmapCodecInfoInternal()
		{
		}

		// Token: 0x0600546C RID: 21612 RVA: 0x0019B936 File Offset: 0x00199F36
		internal BitmapCodecInfoInternal(SafeMILHandle codecInfoHandle) : base(codecInfoHandle)
		{
		}
	}
}
