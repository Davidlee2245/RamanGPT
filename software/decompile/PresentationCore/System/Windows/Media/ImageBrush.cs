using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;

namespace System.Windows.Media
{
	// Token: 0x02000663 RID: 1635
	public sealed class ImageBrush : TileBrush
	{
		// Token: 0x060040DD RID: 16605 RVA: 0x00159751 File Offset: 0x00157D51
		public ImageBrush()
		{
		}

		// Token: 0x060040DE RID: 16606 RVA: 0x001632F5 File Offset: 0x001618F5
		public ImageBrush(ImageSource image)
		{
			this.ImageSource = image;
		}

		// Token: 0x060040DF RID: 16607 RVA: 0x00163304 File Offset: 0x00161904
		protected override void GetContentBounds(out Rect contentBounds)
		{
			contentBounds = Rect.Empty;
			DrawingImage drawingImage = this.ImageSource as DrawingImage;
			if (drawingImage != null)
			{
				Drawing drawing = drawingImage.Drawing;
				if (drawing != null)
				{
					contentBounds = drawing.Bounds;
				}
			}
		}

		// Token: 0x060040E0 RID: 16608 RVA: 0x00163341 File Offset: 0x00161941
		public new ImageBrush Clone()
		{
			return (ImageBrush)base.Clone();
		}

		// Token: 0x060040E1 RID: 16609 RVA: 0x0016334E File Offset: 0x0016194E
		public new ImageBrush CloneCurrentValue()
		{
			return (ImageBrush)base.CloneCurrentValue();
		}

		// Token: 0x060040E2 RID: 16610 RVA: 0x0016335C File Offset: 0x0016195C
		private static void ImageSourcePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			ImageBrush imageBrush = (ImageBrush)d;
			ImageSource resource = (ImageSource)e.OldValue;
			ImageSource resource2 = (ImageSource)e.NewValue;
			if (imageBrush.Dispatcher != null)
			{
				DUCE.IResource resource3 = imageBrush;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource3.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource3.GetChannel(i);
						imageBrush.ReleaseResource(resource, channel);
						imageBrush.AddRefResource(resource2, channel);
					}
				}
			}
			imageBrush.PropertyChanged(ImageBrush.ImageSourceProperty);
		}

		// Token: 0x17000E21 RID: 3617
		// (get) Token: 0x060040E3 RID: 16611 RVA: 0x00163418 File Offset: 0x00161A18
		// (set) Token: 0x060040E4 RID: 16612 RVA: 0x0016342A File Offset: 0x00161A2A
		public ImageSource ImageSource
		{
			get
			{
				return (ImageSource)base.GetValue(ImageBrush.ImageSourceProperty);
			}
			set
			{
				base.SetValueInternal(ImageBrush.ImageSourceProperty, value);
			}
		}

		// Token: 0x060040E5 RID: 16613 RVA: 0x00163438 File Offset: 0x00161A38
		protected override Freezable CreateInstanceCore()
		{
			return new ImageBrush();
		}

		// Token: 0x060040E6 RID: 16614 RVA: 0x00163440 File Offset: 0x00161A40
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				Transform transform = base.Transform;
				Transform relativeTransform = base.RelativeTransform;
				ImageSource imageSource = this.ImageSource;
				DUCE.ResourceHandle hTransform;
				if (transform == null || transform == Transform.Identity)
				{
					hTransform = DUCE.ResourceHandle.Null;
				}
				else
				{
					hTransform = ((DUCE.IResource)transform).GetHandle(channel);
				}
				DUCE.ResourceHandle hRelativeTransform;
				if (relativeTransform == null || relativeTransform == Transform.Identity)
				{
					hRelativeTransform = DUCE.ResourceHandle.Null;
				}
				else
				{
					hRelativeTransform = ((DUCE.IResource)relativeTransform).GetHandle(channel);
				}
				DUCE.ResourceHandle hImageSource = (imageSource != null) ? ((DUCE.IResource)imageSource).GetHandle(channel) : DUCE.ResourceHandle.Null;
				DUCE.ResourceHandle animationResourceHandle = base.GetAnimationResourceHandle(Brush.OpacityProperty, channel);
				DUCE.ResourceHandle animationResourceHandle2 = base.GetAnimationResourceHandle(TileBrush.ViewportProperty, channel);
				DUCE.ResourceHandle animationResourceHandle3 = base.GetAnimationResourceHandle(TileBrush.ViewboxProperty, channel);
				DUCE.MILCMD_IMAGEBRUSH milcmd_IMAGEBRUSH;
				milcmd_IMAGEBRUSH.Type = MILCMD.MilCmdImageBrush;
				milcmd_IMAGEBRUSH.Handle = this._duceResource.GetHandle(channel);
				if (animationResourceHandle.IsNull)
				{
					milcmd_IMAGEBRUSH.Opacity = base.Opacity;
				}
				milcmd_IMAGEBRUSH.hOpacityAnimations = animationResourceHandle;
				milcmd_IMAGEBRUSH.hTransform = hTransform;
				milcmd_IMAGEBRUSH.hRelativeTransform = hRelativeTransform;
				milcmd_IMAGEBRUSH.ViewportUnits = base.ViewportUnits;
				milcmd_IMAGEBRUSH.ViewboxUnits = base.ViewboxUnits;
				if (animationResourceHandle2.IsNull)
				{
					milcmd_IMAGEBRUSH.Viewport = base.Viewport;
				}
				milcmd_IMAGEBRUSH.hViewportAnimations = animationResourceHandle2;
				if (animationResourceHandle3.IsNull)
				{
					milcmd_IMAGEBRUSH.Viewbox = base.Viewbox;
				}
				milcmd_IMAGEBRUSH.hViewboxAnimations = animationResourceHandle3;
				milcmd_IMAGEBRUSH.Stretch = base.Stretch;
				milcmd_IMAGEBRUSH.TileMode = base.TileMode;
				milcmd_IMAGEBRUSH.AlignmentX = base.AlignmentX;
				milcmd_IMAGEBRUSH.AlignmentY = base.AlignmentY;
				milcmd_IMAGEBRUSH.CachingHint = (CachingHint)base.GetValue(RenderOptions.CachingHintProperty);
				milcmd_IMAGEBRUSH.CacheInvalidationThresholdMinimum = (double)base.GetValue(RenderOptions.CacheInvalidationThresholdMinimumProperty);
				milcmd_IMAGEBRUSH.CacheInvalidationThresholdMaximum = (double)base.GetValue(RenderOptions.CacheInvalidationThresholdMaximumProperty);
				milcmd_IMAGEBRUSH.hImageSource = hImageSource;
				channel.SendCommand((byte*)(&milcmd_IMAGEBRUSH), sizeof(DUCE.MILCMD_IMAGEBRUSH));
			}
		}

		// Token: 0x060040E7 RID: 16615 RVA: 0x0016362C File Offset: 0x00161C2C
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_IMAGEBRUSH))
			{
				Transform transform = base.Transform;
				if (transform != null)
				{
					((DUCE.IResource)transform).AddRefOnChannel(channel);
				}
				Transform relativeTransform = base.RelativeTransform;
				if (relativeTransform != null)
				{
					((DUCE.IResource)relativeTransform).AddRefOnChannel(channel);
				}
				ImageSource imageSource = this.ImageSource;
				if (imageSource != null)
				{
					((DUCE.IResource)imageSource).AddRefOnChannel(channel);
				}
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x060040E8 RID: 16616 RVA: 0x0016369C File Offset: 0x00161C9C
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				Transform transform = base.Transform;
				if (transform != null)
				{
					((DUCE.IResource)transform).ReleaseOnChannel(channel);
				}
				Transform relativeTransform = base.RelativeTransform;
				if (relativeTransform != null)
				{
					((DUCE.IResource)relativeTransform).ReleaseOnChannel(channel);
				}
				ImageSource imageSource = this.ImageSource;
				if (imageSource != null)
				{
					((DUCE.IResource)imageSource).ReleaseOnChannel(channel);
				}
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x060040E9 RID: 16617 RVA: 0x001636F1 File Offset: 0x00161CF1
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x060040EA RID: 16618 RVA: 0x001636FF File Offset: 0x00161CFF
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x060040EB RID: 16619 RVA: 0x0016370C File Offset: 0x00161D0C
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x17000E22 RID: 3618
		// (get) Token: 0x060040EC RID: 16620 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x060040ED RID: 16621 RVA: 0x0016371C File Offset: 0x00161D1C
		static ImageBrush()
		{
			Type typeFromHandle = typeof(ImageBrush);
			ImageBrush.ImageSourceProperty = Animatable.RegisterProperty("ImageSource", typeof(ImageSource), typeFromHandle, null, new PropertyChangedCallback(ImageBrush.ImageSourcePropertyChanged), null, false, null);
		}

		// Token: 0x04002943 RID: 10563
		public static readonly DependencyProperty ImageSourceProperty;

		// Token: 0x04002944 RID: 10564
		internal DUCE.MultiChannelResource _duceResource;
	}
}
