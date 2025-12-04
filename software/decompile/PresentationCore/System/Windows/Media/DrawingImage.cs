using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;

namespace System.Windows.Media
{
	// Token: 0x0200062B RID: 1579
	public sealed class DrawingImage : ImageSource
	{
		// Token: 0x06003EFD RID: 16125 RVA: 0x0015DD1F File Offset: 0x0015C31F
		public DrawingImage()
		{
		}

		// Token: 0x06003EFE RID: 16126 RVA: 0x0015DD27 File Offset: 0x0015C327
		public DrawingImage(Drawing drawing)
		{
			this.Drawing = drawing;
		}

		// Token: 0x17000DC7 RID: 3527
		// (get) Token: 0x06003EFF RID: 16127 RVA: 0x0015DD38 File Offset: 0x0015C338
		public override double Width
		{
			get
			{
				base.ReadPreamble();
				return this.Size.Width;
			}
		}

		// Token: 0x17000DC8 RID: 3528
		// (get) Token: 0x06003F00 RID: 16128 RVA: 0x0015DD5C File Offset: 0x0015C35C
		public override double Height
		{
			get
			{
				base.ReadPreamble();
				return this.Size.Height;
			}
		}

		// Token: 0x17000DC9 RID: 3529
		// (get) Token: 0x06003F01 RID: 16129 RVA: 0x00122D9D File Offset: 0x0012139D
		public override ImageMetadata Metadata
		{
			get
			{
				base.ReadPreamble();
				return null;
			}
		}

		// Token: 0x17000DCA RID: 3530
		// (get) Token: 0x06003F02 RID: 16130 RVA: 0x0015DD80 File Offset: 0x0015C380
		internal override Size Size
		{
			get
			{
				Drawing drawing = this.Drawing;
				if (drawing == null)
				{
					return default(Size);
				}
				Size size = drawing.GetBounds().Size;
				if (!size.IsEmpty)
				{
					return size;
				}
				return default(Size);
			}
		}

		// Token: 0x06003F03 RID: 16131 RVA: 0x0015DDC4 File Offset: 0x0015C3C4
		public new DrawingImage Clone()
		{
			return (DrawingImage)base.Clone();
		}

		// Token: 0x06003F04 RID: 16132 RVA: 0x0015DDD1 File Offset: 0x0015C3D1
		public new DrawingImage CloneCurrentValue()
		{
			return (DrawingImage)base.CloneCurrentValue();
		}

		// Token: 0x06003F05 RID: 16133 RVA: 0x0015DDE0 File Offset: 0x0015C3E0
		private static void DrawingPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			DrawingImage drawingImage = (DrawingImage)d;
			Drawing resource = (Drawing)e.OldValue;
			Drawing resource2 = (Drawing)e.NewValue;
			if (drawingImage.Dispatcher != null)
			{
				DUCE.IResource resource3 = drawingImage;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource3.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource3.GetChannel(i);
						drawingImage.ReleaseResource(resource, channel);
						drawingImage.AddRefResource(resource2, channel);
					}
				}
			}
			drawingImage.PropertyChanged(DrawingImage.DrawingProperty);
		}

		// Token: 0x17000DCB RID: 3531
		// (get) Token: 0x06003F06 RID: 16134 RVA: 0x0015DE9C File Offset: 0x0015C49C
		// (set) Token: 0x06003F07 RID: 16135 RVA: 0x0015DEAE File Offset: 0x0015C4AE
		public Drawing Drawing
		{
			get
			{
				return (Drawing)base.GetValue(DrawingImage.DrawingProperty);
			}
			set
			{
				base.SetValueInternal(DrawingImage.DrawingProperty, value);
			}
		}

		// Token: 0x06003F08 RID: 16136 RVA: 0x0015DEBC File Offset: 0x0015C4BC
		protected override Freezable CreateInstanceCore()
		{
			return new DrawingImage();
		}

		// Token: 0x06003F09 RID: 16137 RVA: 0x0015DEC4 File Offset: 0x0015C4C4
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				Drawing drawing = this.Drawing;
				DUCE.ResourceHandle hDrawing = (drawing != null) ? ((DUCE.IResource)drawing).GetHandle(channel) : DUCE.ResourceHandle.Null;
				DUCE.MILCMD_DRAWINGIMAGE milcmd_DRAWINGIMAGE;
				milcmd_DRAWINGIMAGE.Type = MILCMD.MilCmdDrawingImage;
				milcmd_DRAWINGIMAGE.Handle = this._duceResource.GetHandle(channel);
				milcmd_DRAWINGIMAGE.hDrawing = hDrawing;
				channel.SendCommand((byte*)(&milcmd_DRAWINGIMAGE), sizeof(DUCE.MILCMD_DRAWINGIMAGE));
			}
		}

		// Token: 0x06003F0A RID: 16138 RVA: 0x0015DF38 File Offset: 0x0015C538
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_DRAWINGIMAGE))
			{
				Drawing drawing = this.Drawing;
				if (drawing != null)
				{
					((DUCE.IResource)drawing).AddRefOnChannel(channel);
				}
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06003F0B RID: 16139 RVA: 0x0015DF84 File Offset: 0x0015C584
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				Drawing drawing = this.Drawing;
				if (drawing != null)
				{
					((DUCE.IResource)drawing).ReleaseOnChannel(channel);
				}
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x06003F0C RID: 16140 RVA: 0x0015DFB7 File Offset: 0x0015C5B7
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06003F0D RID: 16141 RVA: 0x0015DFC5 File Offset: 0x0015C5C5
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06003F0E RID: 16142 RVA: 0x0015DFD2 File Offset: 0x0015C5D2
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x17000DCC RID: 3532
		// (get) Token: 0x06003F0F RID: 16143 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06003F10 RID: 16144 RVA: 0x0015DFE0 File Offset: 0x0015C5E0
		static DrawingImage()
		{
			Type typeFromHandle = typeof(DrawingImage);
			DrawingImage.DrawingProperty = Animatable.RegisterProperty("Drawing", typeof(Drawing), typeFromHandle, null, new PropertyChangedCallback(DrawingImage.DrawingPropertyChanged), null, false, null);
		}

		// Token: 0x0400287E RID: 10366
		public static readonly DependencyProperty DrawingProperty;

		// Token: 0x0400287F RID: 10367
		internal DUCE.MultiChannelResource _duceResource;
	}
}
