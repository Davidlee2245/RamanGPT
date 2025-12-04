using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using dnSpy.Contracts.BackgroundImage;

namespace dnSpy.BackgroundImage
{
	// Token: 0x0200074A RID: 1866
	internal abstract class BackgroundImageService : IImageSourceServiceListener
	{
		// Token: 0x06003828 RID: 14376 RVA: 0x000DB163 File Offset: 0x000D9363
		protected BackgroundImageService(IImageSourceService imageSourceService)
		{
			if (imageSourceService == null)
			{
				throw new ArgumentNullException("imageSourceService");
			}
			this.imageSourceService = imageSourceService;
		}

		// Token: 0x06003829 RID: 14377 RVA: 0x000DB181 File Offset: 0x000D9381
		protected void Initialize()
		{
			this.imageSourceService.Register(this);
		}

		// Token: 0x17000F37 RID: 3895
		// (get) Token: 0x0600382A RID: 14378
		protected abstract double ViewportWidth { get; }

		// Token: 0x17000F38 RID: 3896
		// (get) Token: 0x0600382B RID: 14379
		protected abstract double ViewportHeight { get; }

		// Token: 0x0600382C RID: 14380
		protected abstract void OnEnabledCore();

		// Token: 0x0600382D RID: 14381
		protected abstract void OnDisabledCore();

		// Token: 0x0600382E RID: 14382 RVA: 0x000DB18F File Offset: 0x000D938F
		public void OnEnabled()
		{
			this.OnEnabledCore();
		}

		// Token: 0x0600382F RID: 14383 RVA: 0x000DB197 File Offset: 0x000D9397
		public void OnDisabled()
		{
			this.OnDisabledCore();
			this.currentImage = null;
		}

		// Token: 0x06003830 RID: 14384 RVA: 0x000DB1A6 File Offset: 0x000D93A6
		private static Stretch Filter(Stretch value)
		{
			if (value < Stretch.None || value > Stretch.UniformToFill)
			{
				return Stretch.None;
			}
			return value;
		}

		// Token: 0x06003831 RID: 14385 RVA: 0x000DB1B3 File Offset: 0x000D93B3
		private static StretchDirection Filter(StretchDirection value)
		{
			if (value < StretchDirection.UpOnly || value > StretchDirection.Both)
			{
				return StretchDirection.Both;
			}
			return value;
		}

		// Token: 0x06003832 RID: 14386 RVA: 0x000DB1C0 File Offset: 0x000D93C0
		private static double FilterOpacity(double value)
		{
			if (double.IsNaN(value))
			{
				return 0.35;
			}
			if (value < 0.0 || value > 1.0)
			{
				return 0.35;
			}
			return value;
		}

		// Token: 0x06003833 RID: 14387 RVA: 0x000DB1F7 File Offset: 0x000D93F7
		private static double FilterLength(double value)
		{
			if (double.IsNaN(value))
			{
				return double.PositiveInfinity;
			}
			if (value <= 0.0)
			{
				return double.PositiveInfinity;
			}
			return value;
		}

		// Token: 0x06003834 RID: 14388 RVA: 0x000DB222 File Offset: 0x000D9422
		private static double FilterZoom(double value)
		{
			if (double.IsNaN(value))
			{
				return 100.0;
			}
			return value;
		}

		// Token: 0x06003835 RID: 14389 RVA: 0x000DB237 File Offset: 0x000D9437
		private static double FilterOffset(double value)
		{
			if (double.IsNaN(value))
			{
				return 0.0;
			}
			return value;
		}

		// Token: 0x06003836 RID: 14390 RVA: 0x000DB24C File Offset: 0x000D944C
		private static double FilterMargin(double value)
		{
			if (double.IsNaN(value))
			{
				return 0.0;
			}
			if (value < 0.0)
			{
				return 0.0;
			}
			return value;
		}

		// Token: 0x06003837 RID: 14391 RVA: 0x000DB278 File Offset: 0x000D9478
		private Image InitializeImage(Image image)
		{
			image.Stretch = BackgroundImageService.Filter(this.imageSourceService.Stretch);
			image.StretchDirection = BackgroundImageService.Filter(this.imageSourceService.StretchDirection);
			image.Opacity = BackgroundImageService.FilterOpacity(this.imageSourceService.Opacity);
			image.Source = this.imageSourceService.ImageSource;
			image.MaxHeight = BackgroundImageService.FilterLength(this.imageSourceService.MaxHeight);
			image.MaxWidth = BackgroundImageService.FilterLength(this.imageSourceService.MaxWidth);
			image.ClearValue(FrameworkElement.HeightProperty);
			image.ClearValue(FrameworkElement.WidthProperty);
			double scale = BackgroundImageService.FilterZoom(this.imageSourceService.Zoom) / 100.0;
			if (scale == 1.0)
			{
				image.LayoutTransform = Transform.Identity;
			}
			else
			{
				ScaleTransform scaleTransform = new ScaleTransform(scale, scale);
				scaleTransform.Freeze();
				image.LayoutTransform = scaleTransform;
			}
			this.UpdateImagePosition(image);
			return image;
		}

		// Token: 0x06003838 RID: 14392 RVA: 0x000DB36B File Offset: 0x000D956B
		public void OnImageChanged()
		{
			if (this.currentImage == null)
			{
				this.currentImage = this.InitializeImage(new Image());
				this.AddImageToAdornmentLayer();
				return;
			}
			this.InitializeImage(this.currentImage);
		}

		// Token: 0x06003839 RID: 14393 RVA: 0x000DB39A File Offset: 0x000D959A
		protected void UpdateImagePosition()
		{
			if (this.currentImage == null)
			{
				return;
			}
			this.UpdateImagePosition(this.currentImage);
		}

		// Token: 0x0600383A RID: 14394 RVA: 0x000DB3B4 File Offset: 0x000D95B4
		private void UpdateImagePosition(Image image)
		{
			double leftMargin = BackgroundImageService.FilterMargin(this.imageSourceService.LeftMarginWidthPercent) / 100.0;
			double rightMargin = BackgroundImageService.FilterMargin(this.imageSourceService.RightMarginWidthPercent) / 100.0;
			double topMargin = BackgroundImageService.FilterMargin(this.imageSourceService.TopMarginHeightPercent) / 100.0;
			double bottomMargin = BackgroundImageService.FilterMargin(this.imageSourceService.BottomMarginHeightPercent) / 100.0;
			if (double.IsNaN(leftMargin) || double.IsNaN(rightMargin) || leftMargin < 0.0 || rightMargin < 0.0 || leftMargin + rightMargin > 1.0)
			{
				leftMargin = 0.0;
				rightMargin = 0.0;
			}
			if (double.IsNaN(topMargin) || double.IsNaN(bottomMargin) || topMargin < 0.0 || bottomMargin < 0.0 || topMargin + bottomMargin > 1.0)
			{
				topMargin = 0.0;
				bottomMargin = 0.0;
			}
			double viewportWidth = (1.0 - leftMargin - rightMargin) * this.ViewportWidth;
			double viewportHeight = (1.0 - topMargin - bottomMargin) * this.ViewportHeight;
			double xOffs = leftMargin * this.ViewportWidth;
			double yOffs = topMargin * this.ViewportHeight;
			image.ClearValue(FrameworkElement.HeightProperty);
			image.ClearValue(FrameworkElement.WidthProperty);
			Size size;
			if (this.imageSourceService.Stretch == Stretch.None)
			{
				image.Stretch = BackgroundImageService.Filter(this.imageSourceService.Stretch);
				image.StretchDirection = BackgroundImageService.Filter(this.imageSourceService.StretchDirection);
				image.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				size = image.DesiredSize;
				if (viewportWidth != 0.0 && viewportHeight != 0.0 && (size.Width > viewportWidth || size.Height > viewportHeight))
				{
					image.Stretch = Stretch.Uniform;
					image.StretchDirection = StretchDirection.Both;
					image.Measure(new Size(viewportWidth, viewportHeight));
					size = image.DesiredSize;
					image.Width = size.Width;
					image.Height = size.Height;
				}
			}
			else
			{
				image.Measure(new Size(viewportWidth, viewportHeight));
				size = image.DesiredSize;
				image.Width = size.Width;
				image.Height = size.Height;
			}
			switch (this.imageSourceService.ImagePlacement)
			{
			case ImagePlacement.TopRight:
				xOffs += viewportWidth - size.Width;
				break;
			case ImagePlacement.BottomLeft:
				yOffs += viewportHeight - size.Height;
				break;
			case ImagePlacement.BottomRight:
				xOffs += viewportWidth - size.Width;
				yOffs += viewportHeight - size.Height;
				break;
			case ImagePlacement.Top:
				xOffs += (viewportWidth - size.Width) / 2.0;
				break;
			case ImagePlacement.Left:
				yOffs += (viewportHeight - size.Height) / 2.0;
				break;
			case ImagePlacement.Right:
				xOffs += viewportWidth - size.Width;
				yOffs += (viewportHeight - size.Height) / 2.0;
				break;
			case ImagePlacement.Bottom:
				xOffs += (viewportWidth - size.Width) / 2.0;
				yOffs += viewportHeight - size.Height;
				break;
			case ImagePlacement.Center:
				xOffs += (viewportWidth - size.Width) / 2.0;
				yOffs += (viewportHeight - size.Height) / 2.0;
				break;
			}
			Canvas.SetLeft(image, BackgroundImageService.FilterOffset(this.imageSourceService.HorizontalOffset) + xOffs);
			Canvas.SetTop(image, BackgroundImageService.FilterOffset(this.imageSourceService.VerticalOffset) + yOffs);
		}

		// Token: 0x0600383B RID: 14395 RVA: 0x000DB79C File Offset: 0x000D999C
		public void OnSettingsChanged()
		{
			if (this.currentImage == null)
			{
				this.currentImage = new Image();
				this.AddImageToAdornmentLayer();
			}
			this.InitializeImage(this.currentImage);
		}

		// Token: 0x0600383C RID: 14396 RVA: 0x000DB7C4 File Offset: 0x000D99C4
		private void AddImageToAdornmentLayer()
		{
			this.AddImageToAdornmentLayerCore(this.currentImage);
		}

		// Token: 0x0600383D RID: 14397
		protected abstract void AddImageToAdornmentLayerCore(Image image);

		// Token: 0x0600383E RID: 14398 RVA: 0x000DB7D2 File Offset: 0x000D99D2
		protected void ViewClosed()
		{
			this.OnDisabled();
			this.imageSourceService.Unregister(this);
		}

		// Token: 0x0400157C RID: 5500
		private readonly IImageSourceService imageSourceService;

		// Token: 0x0400157D RID: 5501
		private Image currentImage;

		// Token: 0x0400157E RID: 5502
		private const bool resizeTooBigImages = true;
	}
}
