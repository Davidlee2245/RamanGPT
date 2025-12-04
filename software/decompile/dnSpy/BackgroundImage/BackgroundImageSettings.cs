using System;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Media;
using dnSpy.Contracts.BackgroundImage;

namespace dnSpy.BackgroundImage
{
	// Token: 0x0200074C RID: 1868
	internal sealed class BackgroundImageSettings : IBackgroundImageSettings
	{
		// Token: 0x140000EF RID: 239
		// (add) Token: 0x06003852 RID: 14418 RVA: 0x000DB7E8 File Offset: 0x000D99E8
		// (remove) Token: 0x06003853 RID: 14419 RVA: 0x000DB820 File Offset: 0x000D9A20
		public event EventHandler SettingsChanged;

		// Token: 0x17000F4A RID: 3914
		// (get) Token: 0x06003854 RID: 14420 RVA: 0x000DB855 File Offset: 0x000D9A55
		public string[] Images
		{
			get
			{
				return this.rawSettings.Images.ToArray<string>();
			}
		}

		// Token: 0x17000F4B RID: 3915
		// (get) Token: 0x06003855 RID: 14421 RVA: 0x000DB867 File Offset: 0x000D9A67
		public Stretch Stretch
		{
			get
			{
				return this.rawSettings.Stretch;
			}
		}

		// Token: 0x17000F4C RID: 3916
		// (get) Token: 0x06003856 RID: 14422 RVA: 0x000DB874 File Offset: 0x000D9A74
		public StretchDirection StretchDirection
		{
			get
			{
				return this.rawSettings.StretchDirection;
			}
		}

		// Token: 0x17000F4D RID: 3917
		// (get) Token: 0x06003857 RID: 14423 RVA: 0x000DB881 File Offset: 0x000D9A81
		public double Opacity
		{
			get
			{
				return this.rawSettings.Opacity;
			}
		}

		// Token: 0x17000F4E RID: 3918
		// (get) Token: 0x06003858 RID: 14424 RVA: 0x000DB88E File Offset: 0x000D9A8E
		public double HorizontalOffset
		{
			get
			{
				return this.rawSettings.HorizontalOffset;
			}
		}

		// Token: 0x17000F4F RID: 3919
		// (get) Token: 0x06003859 RID: 14425 RVA: 0x000DB89B File Offset: 0x000D9A9B
		public double VerticalOffset
		{
			get
			{
				return this.rawSettings.VerticalOffset;
			}
		}

		// Token: 0x17000F50 RID: 3920
		// (get) Token: 0x0600385A RID: 14426 RVA: 0x000DB8A8 File Offset: 0x000D9AA8
		public double LeftMarginWidthPercent
		{
			get
			{
				return this.rawSettings.LeftMarginWidthPercent;
			}
		}

		// Token: 0x17000F51 RID: 3921
		// (get) Token: 0x0600385B RID: 14427 RVA: 0x000DB8B5 File Offset: 0x000D9AB5
		public double RightMarginWidthPercent
		{
			get
			{
				return this.rawSettings.RightMarginWidthPercent;
			}
		}

		// Token: 0x17000F52 RID: 3922
		// (get) Token: 0x0600385C RID: 14428 RVA: 0x000DB8C2 File Offset: 0x000D9AC2
		public double TopMarginHeightPercent
		{
			get
			{
				return this.rawSettings.TopMarginHeightPercent;
			}
		}

		// Token: 0x17000F53 RID: 3923
		// (get) Token: 0x0600385D RID: 14429 RVA: 0x000DB8CF File Offset: 0x000D9ACF
		public double BottomMarginHeightPercent
		{
			get
			{
				return this.rawSettings.BottomMarginHeightPercent;
			}
		}

		// Token: 0x17000F54 RID: 3924
		// (get) Token: 0x0600385E RID: 14430 RVA: 0x000DB8DC File Offset: 0x000D9ADC
		public double MaxHeight
		{
			get
			{
				return this.rawSettings.MaxHeight;
			}
		}

		// Token: 0x17000F55 RID: 3925
		// (get) Token: 0x0600385F RID: 14431 RVA: 0x000DB8E9 File Offset: 0x000D9AE9
		public double MaxWidth
		{
			get
			{
				return this.rawSettings.MaxWidth;
			}
		}

		// Token: 0x17000F56 RID: 3926
		// (get) Token: 0x06003860 RID: 14432 RVA: 0x000DB8F6 File Offset: 0x000D9AF6
		public double Zoom
		{
			get
			{
				return this.rawSettings.Zoom;
			}
		}

		// Token: 0x17000F57 RID: 3927
		// (get) Token: 0x06003861 RID: 14433 RVA: 0x000DB903 File Offset: 0x000D9B03
		public ImagePlacement ImagePlacement
		{
			get
			{
				return this.rawSettings.ImagePlacement;
			}
		}

		// Token: 0x17000F58 RID: 3928
		// (get) Token: 0x06003862 RID: 14434 RVA: 0x000DB910 File Offset: 0x000D9B10
		public bool IsRandom
		{
			get
			{
				return this.rawSettings.IsRandom;
			}
		}

		// Token: 0x17000F59 RID: 3929
		// (get) Token: 0x06003863 RID: 14435 RVA: 0x000DB91D File Offset: 0x000D9B1D
		public bool IsEnabled
		{
			get
			{
				return this.rawSettings.IsEnabled;
			}
		}

		// Token: 0x17000F5A RID: 3930
		// (get) Token: 0x06003864 RID: 14436 RVA: 0x000DB92A File Offset: 0x000D9B2A
		public TimeSpan Interval
		{
			get
			{
				return this.rawSettings.Interval;
			}
		}

		// Token: 0x06003865 RID: 14437 RVA: 0x000DB937 File Offset: 0x000D9B37
		public BackgroundImageSettings(RawSettings rawSettings)
		{
			if (rawSettings == null)
			{
				throw new ArgumentNullException("rawSettings");
			}
			this.rawSettings = rawSettings;
		}

		// Token: 0x06003866 RID: 14438 RVA: 0x000DB955 File Offset: 0x000D9B55
		public void RaiseSettingsChanged()
		{
			EventHandler settingsChanged = this.SettingsChanged;
			if (settingsChanged == null)
			{
				return;
			}
			settingsChanged(this, EventArgs.Empty);
		}

		// Token: 0x0400157F RID: 5503
		private readonly RawSettings rawSettings;
	}
}
