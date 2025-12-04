using System;

namespace System.Windows.Media
{
	// Token: 0x02000589 RID: 1417
	public abstract class ImageMetadata : Freezable
	{
		// Token: 0x060038DE RID: 14558 RVA: 0x000C8DA4 File Offset: 0x000C73A4
		internal ImageMetadata()
		{
		}

		// Token: 0x060038DF RID: 14559 RVA: 0x0014B457 File Offset: 0x00149A57
		public new ImageMetadata Clone()
		{
			return (ImageMetadata)base.Clone();
		}
	}
}
