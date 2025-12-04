using System;
using System.Windows.Controls;
using System.Windows.Media;
using dnSpy.Contracts.BackgroundImage;

namespace dnSpy.BackgroundImage
{
	// Token: 0x02000753 RID: 1875
	internal interface IImageSourceService
	{
		// Token: 0x06003884 RID: 14468
		void Register(IImageSourceServiceListener listener);

		// Token: 0x06003885 RID: 14469
		void Unregister(IImageSourceServiceListener listener);

		// Token: 0x17000F61 RID: 3937
		// (get) Token: 0x06003886 RID: 14470
		ImageSource ImageSource { get; }

		// Token: 0x17000F62 RID: 3938
		// (get) Token: 0x06003887 RID: 14471
		Stretch Stretch { get; }

		// Token: 0x17000F63 RID: 3939
		// (get) Token: 0x06003888 RID: 14472
		StretchDirection StretchDirection { get; }

		// Token: 0x17000F64 RID: 3940
		// (get) Token: 0x06003889 RID: 14473
		double Opacity { get; }

		// Token: 0x17000F65 RID: 3941
		// (get) Token: 0x0600388A RID: 14474
		double HorizontalOffset { get; }

		// Token: 0x17000F66 RID: 3942
		// (get) Token: 0x0600388B RID: 14475
		double VerticalOffset { get; }

		// Token: 0x17000F67 RID: 3943
		// (get) Token: 0x0600388C RID: 14476
		double LeftMarginWidthPercent { get; }

		// Token: 0x17000F68 RID: 3944
		// (get) Token: 0x0600388D RID: 14477
		double RightMarginWidthPercent { get; }

		// Token: 0x17000F69 RID: 3945
		// (get) Token: 0x0600388E RID: 14478
		double TopMarginHeightPercent { get; }

		// Token: 0x17000F6A RID: 3946
		// (get) Token: 0x0600388F RID: 14479
		double BottomMarginHeightPercent { get; }

		// Token: 0x17000F6B RID: 3947
		// (get) Token: 0x06003890 RID: 14480
		double MaxHeight { get; }

		// Token: 0x17000F6C RID: 3948
		// (get) Token: 0x06003891 RID: 14481
		double MaxWidth { get; }

		// Token: 0x17000F6D RID: 3949
		// (get) Token: 0x06003892 RID: 14482
		double Zoom { get; }

		// Token: 0x17000F6E RID: 3950
		// (get) Token: 0x06003893 RID: 14483
		ImagePlacement ImagePlacement { get; }
	}
}
