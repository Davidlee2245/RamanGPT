using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;

namespace System.Windows.Media
{
	// Token: 0x0200061D RID: 1565
	public sealed class DrawingBrush : TileBrush
	{
		// Token: 0x06003DB9 RID: 15801 RVA: 0x00159751 File Offset: 0x00157D51
		public DrawingBrush()
		{
		}

		// Token: 0x06003DBA RID: 15802 RVA: 0x00159759 File Offset: 0x00157D59
		public DrawingBrush(Drawing drawing)
		{
			this.Drawing = drawing;
		}

		// Token: 0x06003DBB RID: 15803 RVA: 0x00159768 File Offset: 0x00157D68
		protected override void GetContentBounds(out Rect contentBounds)
		{
			contentBounds = this.Drawing.GetBounds();
		}

		// Token: 0x06003DBC RID: 15804 RVA: 0x0015977B File Offset: 0x00157D7B
		public new DrawingBrush Clone()
		{
			return (DrawingBrush)base.Clone();
		}

		// Token: 0x06003DBD RID: 15805 RVA: 0x00159788 File Offset: 0x00157D88
		public new DrawingBrush CloneCurrentValue()
		{
			return (DrawingBrush)base.CloneCurrentValue();
		}

		// Token: 0x06003DBE RID: 15806 RVA: 0x00159798 File Offset: 0x00157D98
		private static void DrawingPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			DrawingBrush drawingBrush = (DrawingBrush)d;
			Drawing resource = (Drawing)e.OldValue;
			Drawing resource2 = (Drawing)e.NewValue;
			if (drawingBrush.Dispatcher != null)
			{
				DUCE.IResource resource3 = drawingBrush;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource3.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource3.GetChannel(i);
						drawingBrush.ReleaseResource(resource, channel);
						drawingBrush.AddRefResource(resource2, channel);
					}
				}
			}
			drawingBrush.PropertyChanged(DrawingBrush.DrawingProperty);
		}

		// Token: 0x17000D94 RID: 3476
		// (get) Token: 0x06003DBF RID: 15807 RVA: 0x00159854 File Offset: 0x00157E54
		// (set) Token: 0x06003DC0 RID: 15808 RVA: 0x00159866 File Offset: 0x00157E66
		public Drawing Drawing
		{
			get
			{
				return (Drawing)base.GetValue(DrawingBrush.DrawingProperty);
			}
			set
			{
				base.SetValueInternal(DrawingBrush.DrawingProperty, value);
			}
		}

		// Token: 0x06003DC1 RID: 15809 RVA: 0x00159874 File Offset: 0x00157E74
		protected override Freezable CreateInstanceCore()
		{
			return new DrawingBrush();
		}

		// Token: 0x06003DC2 RID: 15810 RVA: 0x0015987C File Offset: 0x00157E7C
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				Transform transform = base.Transform;
				Transform relativeTransform = base.RelativeTransform;
				Drawing drawing = this.Drawing;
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
				DUCE.ResourceHandle hDrawing = (drawing != null) ? ((DUCE.IResource)drawing).GetHandle(channel) : DUCE.ResourceHandle.Null;
				DUCE.ResourceHandle animationResourceHandle = base.GetAnimationResourceHandle(Brush.OpacityProperty, channel);
				DUCE.ResourceHandle animationResourceHandle2 = base.GetAnimationResourceHandle(TileBrush.ViewportProperty, channel);
				DUCE.ResourceHandle animationResourceHandle3 = base.GetAnimationResourceHandle(TileBrush.ViewboxProperty, channel);
				DUCE.MILCMD_DRAWINGBRUSH milcmd_DRAWINGBRUSH;
				milcmd_DRAWINGBRUSH.Type = MILCMD.MilCmdDrawingBrush;
				milcmd_DRAWINGBRUSH.Handle = this._duceResource.GetHandle(channel);
				if (animationResourceHandle.IsNull)
				{
					milcmd_DRAWINGBRUSH.Opacity = base.Opacity;
				}
				milcmd_DRAWINGBRUSH.hOpacityAnimations = animationResourceHandle;
				milcmd_DRAWINGBRUSH.hTransform = hTransform;
				milcmd_DRAWINGBRUSH.hRelativeTransform = hRelativeTransform;
				milcmd_DRAWINGBRUSH.ViewportUnits = base.ViewportUnits;
				milcmd_DRAWINGBRUSH.ViewboxUnits = base.ViewboxUnits;
				if (animationResourceHandle2.IsNull)
				{
					milcmd_DRAWINGBRUSH.Viewport = base.Viewport;
				}
				milcmd_DRAWINGBRUSH.hViewportAnimations = animationResourceHandle2;
				if (animationResourceHandle3.IsNull)
				{
					milcmd_DRAWINGBRUSH.Viewbox = base.Viewbox;
				}
				milcmd_DRAWINGBRUSH.hViewboxAnimations = animationResourceHandle3;
				milcmd_DRAWINGBRUSH.Stretch = base.Stretch;
				milcmd_DRAWINGBRUSH.TileMode = base.TileMode;
				milcmd_DRAWINGBRUSH.AlignmentX = base.AlignmentX;
				milcmd_DRAWINGBRUSH.AlignmentY = base.AlignmentY;
				milcmd_DRAWINGBRUSH.CachingHint = (CachingHint)base.GetValue(RenderOptions.CachingHintProperty);
				milcmd_DRAWINGBRUSH.CacheInvalidationThresholdMinimum = (double)base.GetValue(RenderOptions.CacheInvalidationThresholdMinimumProperty);
				milcmd_DRAWINGBRUSH.CacheInvalidationThresholdMaximum = (double)base.GetValue(RenderOptions.CacheInvalidationThresholdMaximumProperty);
				milcmd_DRAWINGBRUSH.hDrawing = hDrawing;
				channel.SendCommand((byte*)(&milcmd_DRAWINGBRUSH), sizeof(DUCE.MILCMD_DRAWINGBRUSH));
			}
		}

		// Token: 0x06003DC3 RID: 15811 RVA: 0x00159A68 File Offset: 0x00158068
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_DRAWINGBRUSH))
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

		// Token: 0x06003DC4 RID: 15812 RVA: 0x00159AD8 File Offset: 0x001580D8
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
				Drawing drawing = this.Drawing;
				if (drawing != null)
				{
					((DUCE.IResource)drawing).ReleaseOnChannel(channel);
				}
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x06003DC5 RID: 15813 RVA: 0x00159B2D File Offset: 0x0015812D
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06003DC6 RID: 15814 RVA: 0x00159B3B File Offset: 0x0015813B
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06003DC7 RID: 15815 RVA: 0x00159B48 File Offset: 0x00158148
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x17000D95 RID: 3477
		// (get) Token: 0x06003DC8 RID: 15816 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06003DC9 RID: 15817 RVA: 0x00159B58 File Offset: 0x00158158
		static DrawingBrush()
		{
			Type typeFromHandle = typeof(DrawingBrush);
			DrawingBrush.DrawingProperty = Animatable.RegisterProperty("Drawing", typeof(Drawing), typeFromHandle, null, new PropertyChangedCallback(DrawingBrush.DrawingPropertyChanged), null, false, null);
		}

		// Token: 0x0400281B RID: 10267
		public static readonly DependencyProperty DrawingProperty;

		// Token: 0x0400281C RID: 10268
		internal DUCE.MultiChannelResource _duceResource;
	}
}
