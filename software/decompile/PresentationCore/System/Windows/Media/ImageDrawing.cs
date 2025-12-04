using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;

namespace System.Windows.Media
{
	// Token: 0x02000625 RID: 1573
	public sealed class ImageDrawing : Drawing
	{
		// Token: 0x06003EAD RID: 16045 RVA: 0x0011D3F4 File Offset: 0x0011B9F4
		public ImageDrawing()
		{
		}

		// Token: 0x06003EAE RID: 16046 RVA: 0x0015CDE8 File Offset: 0x0015B3E8
		public ImageDrawing(ImageSource imageSource, Rect rect)
		{
			this.ImageSource = imageSource;
			this.Rect = rect;
		}

		// Token: 0x06003EAF RID: 16047 RVA: 0x0015CDFE File Offset: 0x0015B3FE
		internal override void WalkCurrentValue(DrawingContextWalker ctx)
		{
			ctx.DrawImage(this.ImageSource, this.Rect);
		}

		// Token: 0x06003EB0 RID: 16048 RVA: 0x0015CE12 File Offset: 0x0015B412
		public new ImageDrawing Clone()
		{
			return (ImageDrawing)base.Clone();
		}

		// Token: 0x06003EB1 RID: 16049 RVA: 0x0015CE1F File Offset: 0x0015B41F
		public new ImageDrawing CloneCurrentValue()
		{
			return (ImageDrawing)base.CloneCurrentValue();
		}

		// Token: 0x06003EB2 RID: 16050 RVA: 0x0015CE2C File Offset: 0x0015B42C
		private static void ImageSourcePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			ImageDrawing imageDrawing = (ImageDrawing)d;
			ImageSource resource = (ImageSource)e.OldValue;
			ImageSource resource2 = (ImageSource)e.NewValue;
			if (imageDrawing.Dispatcher != null)
			{
				DUCE.IResource resource3 = imageDrawing;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource3.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource3.GetChannel(i);
						imageDrawing.ReleaseResource(resource, channel);
						imageDrawing.AddRefResource(resource2, channel);
					}
				}
			}
			imageDrawing.PropertyChanged(ImageDrawing.ImageSourceProperty);
		}

		// Token: 0x06003EB3 RID: 16051 RVA: 0x0015CEE8 File Offset: 0x0015B4E8
		private static void RectPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((ImageDrawing)d).PropertyChanged(ImageDrawing.RectProperty);
		}

		// Token: 0x17000DBE RID: 3518
		// (get) Token: 0x06003EB4 RID: 16052 RVA: 0x0015CEFA File Offset: 0x0015B4FA
		// (set) Token: 0x06003EB5 RID: 16053 RVA: 0x0015CF0C File Offset: 0x0015B50C
		public ImageSource ImageSource
		{
			get
			{
				return (ImageSource)base.GetValue(ImageDrawing.ImageSourceProperty);
			}
			set
			{
				base.SetValueInternal(ImageDrawing.ImageSourceProperty, value);
			}
		}

		// Token: 0x17000DBF RID: 3519
		// (get) Token: 0x06003EB6 RID: 16054 RVA: 0x0015CF1A File Offset: 0x0015B51A
		// (set) Token: 0x06003EB7 RID: 16055 RVA: 0x0015CF2C File Offset: 0x0015B52C
		public Rect Rect
		{
			get
			{
				return (Rect)base.GetValue(ImageDrawing.RectProperty);
			}
			set
			{
				base.SetValueInternal(ImageDrawing.RectProperty, value);
			}
		}

		// Token: 0x06003EB8 RID: 16056 RVA: 0x0015CF3F File Offset: 0x0015B53F
		protected override Freezable CreateInstanceCore()
		{
			return new ImageDrawing();
		}

		// Token: 0x06003EB9 RID: 16057 RVA: 0x0015CF48 File Offset: 0x0015B548
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				ImageSource imageSource = this.ImageSource;
				DUCE.ResourceHandle hImageSource = (imageSource != null) ? ((DUCE.IResource)imageSource).GetHandle(channel) : DUCE.ResourceHandle.Null;
				DUCE.ResourceHandle animationResourceHandle = base.GetAnimationResourceHandle(ImageDrawing.RectProperty, channel);
				DUCE.MILCMD_IMAGEDRAWING milcmd_IMAGEDRAWING;
				milcmd_IMAGEDRAWING.Type = MILCMD.MilCmdImageDrawing;
				milcmd_IMAGEDRAWING.Handle = this._duceResource.GetHandle(channel);
				milcmd_IMAGEDRAWING.hImageSource = hImageSource;
				if (animationResourceHandle.IsNull)
				{
					milcmd_IMAGEDRAWING.Rect = this.Rect;
				}
				milcmd_IMAGEDRAWING.hRectAnimations = animationResourceHandle;
				channel.SendCommand((byte*)(&milcmd_IMAGEDRAWING), sizeof(DUCE.MILCMD_IMAGEDRAWING));
			}
		}

		// Token: 0x06003EBA RID: 16058 RVA: 0x0015CFEC File Offset: 0x0015B5EC
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_IMAGEDRAWING))
			{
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

		// Token: 0x06003EBB RID: 16059 RVA: 0x0015D038 File Offset: 0x0015B638
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				ImageSource imageSource = this.ImageSource;
				if (imageSource != null)
				{
					((DUCE.IResource)imageSource).ReleaseOnChannel(channel);
				}
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x06003EBC RID: 16060 RVA: 0x0015D06B File Offset: 0x0015B66B
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06003EBD RID: 16061 RVA: 0x0015D079 File Offset: 0x0015B679
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06003EBE RID: 16062 RVA: 0x0015D086 File Offset: 0x0015B686
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x06003EBF RID: 16063 RVA: 0x0015D094 File Offset: 0x0015B694
		static ImageDrawing()
		{
			Type typeFromHandle = typeof(ImageDrawing);
			ImageDrawing.ImageSourceProperty = Animatable.RegisterProperty("ImageSource", typeof(ImageSource), typeFromHandle, null, new PropertyChangedCallback(ImageDrawing.ImageSourcePropertyChanged), null, false, null);
			ImageDrawing.RectProperty = Animatable.RegisterProperty("Rect", typeof(Rect), typeFromHandle, Rect.Empty, new PropertyChangedCallback(ImageDrawing.RectPropertyChanged), null, true, null);
		}

		// Token: 0x04002862 RID: 10338
		public static readonly DependencyProperty ImageSourceProperty;

		// Token: 0x04002863 RID: 10339
		public static readonly DependencyProperty RectProperty;

		// Token: 0x04002864 RID: 10340
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04002865 RID: 10341
		internal static Rect s_Rect = Rect.Empty;
	}
}
