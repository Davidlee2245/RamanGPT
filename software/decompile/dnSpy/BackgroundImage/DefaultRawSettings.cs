using System;
using System.Windows.Controls;
using System.Windows.Media;
using dnSpy.Contracts.BackgroundImage;

namespace dnSpy.BackgroundImage
{
	// Token: 0x02000750 RID: 1872
	internal static class DefaultRawSettings
	{
		// Token: 0x04001588 RID: 5512
		public const Stretch DefaultStretch = Stretch.None;

		// Token: 0x04001589 RID: 5513
		public const StretchDirection DefaultStretchDirection = StretchDirection.Both;

		// Token: 0x0400158A RID: 5514
		public const double Opacity = 0.35;

		// Token: 0x0400158B RID: 5515
		public const double HorizontalOffset = 0.0;

		// Token: 0x0400158C RID: 5516
		public const double VerticalOffset = 0.0;

		// Token: 0x0400158D RID: 5517
		public const double LeftMarginWidthPercent = 0.0;

		// Token: 0x0400158E RID: 5518
		public const double RightMarginWidthPercent = 0.0;

		// Token: 0x0400158F RID: 5519
		public const double TopMarginHeightPercent = 0.0;

		// Token: 0x04001590 RID: 5520
		public const double BottomMarginHeightPercent = 0.0;

		// Token: 0x04001591 RID: 5521
		public const double MaxHeight = 0.0;

		// Token: 0x04001592 RID: 5522
		public const double MaxWidth = 0.0;

		// Token: 0x04001593 RID: 5523
		public const double Zoom = 100.0;

		// Token: 0x04001594 RID: 5524
		public const ImagePlacement DefaultImagePlacement = ImagePlacement.BottomRight;

		// Token: 0x04001595 RID: 5525
		public const bool IsRandom = false;

		// Token: 0x04001596 RID: 5526
		public const bool IsEnabled = true;

		// Token: 0x04001597 RID: 5527
		public static readonly TimeSpan Interval = TimeSpan.FromMinutes(5.0);
	}
}
