using System;
using System.Windows.Controls;
using System.Windows.Media;
using dnSpy.Contracts.BackgroundImage;

namespace dnSpy.BackgroundImage
{
	// Token: 0x0200074B RID: 1867
	internal interface IBackgroundImageSettings
	{
		// Token: 0x140000EE RID: 238
		// (add) Token: 0x0600383F RID: 14399
		// (remove) Token: 0x06003840 RID: 14400
		event EventHandler SettingsChanged;

		// Token: 0x17000F39 RID: 3897
		// (get) Token: 0x06003841 RID: 14401
		string[] Images { get; }

		// Token: 0x17000F3A RID: 3898
		// (get) Token: 0x06003842 RID: 14402
		Stretch Stretch { get; }

		// Token: 0x17000F3B RID: 3899
		// (get) Token: 0x06003843 RID: 14403
		StretchDirection StretchDirection { get; }

		// Token: 0x17000F3C RID: 3900
		// (get) Token: 0x06003844 RID: 14404
		double Opacity { get; }

		// Token: 0x17000F3D RID: 3901
		// (get) Token: 0x06003845 RID: 14405
		double HorizontalOffset { get; }

		// Token: 0x17000F3E RID: 3902
		// (get) Token: 0x06003846 RID: 14406
		double VerticalOffset { get; }

		// Token: 0x17000F3F RID: 3903
		// (get) Token: 0x06003847 RID: 14407
		double LeftMarginWidthPercent { get; }

		// Token: 0x17000F40 RID: 3904
		// (get) Token: 0x06003848 RID: 14408
		double RightMarginWidthPercent { get; }

		// Token: 0x17000F41 RID: 3905
		// (get) Token: 0x06003849 RID: 14409
		double TopMarginHeightPercent { get; }

		// Token: 0x17000F42 RID: 3906
		// (get) Token: 0x0600384A RID: 14410
		double BottomMarginHeightPercent { get; }

		// Token: 0x17000F43 RID: 3907
		// (get) Token: 0x0600384B RID: 14411
		double MaxHeight { get; }

		// Token: 0x17000F44 RID: 3908
		// (get) Token: 0x0600384C RID: 14412
		double MaxWidth { get; }

		// Token: 0x17000F45 RID: 3909
		// (get) Token: 0x0600384D RID: 14413
		double Zoom { get; }

		// Token: 0x17000F46 RID: 3910
		// (get) Token: 0x0600384E RID: 14414
		ImagePlacement ImagePlacement { get; }

		// Token: 0x17000F47 RID: 3911
		// (get) Token: 0x0600384F RID: 14415
		bool IsRandom { get; }

		// Token: 0x17000F48 RID: 3912
		// (get) Token: 0x06003850 RID: 14416
		bool IsEnabled { get; }

		// Token: 0x17000F49 RID: 3913
		// (get) Token: 0x06003851 RID: 14417
		TimeSpan Interval { get; }
	}
}
