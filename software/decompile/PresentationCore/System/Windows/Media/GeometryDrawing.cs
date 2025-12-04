using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;

namespace System.Windows.Media
{
	// Token: 0x02000628 RID: 1576
	public sealed class GeometryDrawing : Drawing
	{
		// Token: 0x06003EE5 RID: 16101 RVA: 0x0011D3F4 File Offset: 0x0011B9F4
		public GeometryDrawing()
		{
		}

		// Token: 0x06003EE6 RID: 16102 RVA: 0x0015D7CC File Offset: 0x0015BDCC
		public GeometryDrawing(Brush brush, Pen pen, Geometry geometry)
		{
			this.Brush = brush;
			this.Pen = pen;
			this.Geometry = geometry;
		}

		// Token: 0x06003EE7 RID: 16103 RVA: 0x0015D7E9 File Offset: 0x0015BDE9
		internal override void WalkCurrentValue(DrawingContextWalker ctx)
		{
			ctx.DrawGeometry(this.Brush, this.Pen, this.Geometry);
		}

		// Token: 0x06003EE8 RID: 16104 RVA: 0x0015D803 File Offset: 0x0015BE03
		public new GeometryDrawing Clone()
		{
			return (GeometryDrawing)base.Clone();
		}

		// Token: 0x06003EE9 RID: 16105 RVA: 0x0015D810 File Offset: 0x0015BE10
		public new GeometryDrawing CloneCurrentValue()
		{
			return (GeometryDrawing)base.CloneCurrentValue();
		}

		// Token: 0x06003EEA RID: 16106 RVA: 0x0015D820 File Offset: 0x0015BE20
		private static void BrushPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			GeometryDrawing geometryDrawing = (GeometryDrawing)d;
			Brush resource = (Brush)e.OldValue;
			Brush resource2 = (Brush)e.NewValue;
			if (geometryDrawing.Dispatcher != null)
			{
				DUCE.IResource resource3 = geometryDrawing;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource3.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource3.GetChannel(i);
						geometryDrawing.ReleaseResource(resource, channel);
						geometryDrawing.AddRefResource(resource2, channel);
					}
				}
			}
			geometryDrawing.PropertyChanged(GeometryDrawing.BrushProperty);
		}

		// Token: 0x06003EEB RID: 16107 RVA: 0x0015D8DC File Offset: 0x0015BEDC
		private static void PenPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			GeometryDrawing geometryDrawing = (GeometryDrawing)d;
			Pen resource = (Pen)e.OldValue;
			Pen resource2 = (Pen)e.NewValue;
			if (geometryDrawing.Dispatcher != null)
			{
				DUCE.IResource resource3 = geometryDrawing;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource3.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource3.GetChannel(i);
						geometryDrawing.ReleaseResource(resource, channel);
						geometryDrawing.AddRefResource(resource2, channel);
					}
				}
			}
			geometryDrawing.PropertyChanged(GeometryDrawing.PenProperty);
		}

		// Token: 0x06003EEC RID: 16108 RVA: 0x0015D998 File Offset: 0x0015BF98
		private static void GeometryPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			GeometryDrawing geometryDrawing = (GeometryDrawing)d;
			Geometry resource = (Geometry)e.OldValue;
			Geometry resource2 = (Geometry)e.NewValue;
			if (geometryDrawing.Dispatcher != null)
			{
				DUCE.IResource resource3 = geometryDrawing;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource3.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource3.GetChannel(i);
						geometryDrawing.ReleaseResource(resource, channel);
						geometryDrawing.AddRefResource(resource2, channel);
					}
				}
			}
			geometryDrawing.PropertyChanged(GeometryDrawing.GeometryProperty);
		}

		// Token: 0x17000DC4 RID: 3524
		// (get) Token: 0x06003EED RID: 16109 RVA: 0x0015DA54 File Offset: 0x0015C054
		// (set) Token: 0x06003EEE RID: 16110 RVA: 0x0015DA66 File Offset: 0x0015C066
		public Brush Brush
		{
			get
			{
				return (Brush)base.GetValue(GeometryDrawing.BrushProperty);
			}
			set
			{
				base.SetValueInternal(GeometryDrawing.BrushProperty, value);
			}
		}

		// Token: 0x17000DC5 RID: 3525
		// (get) Token: 0x06003EEF RID: 16111 RVA: 0x0015DA74 File Offset: 0x0015C074
		// (set) Token: 0x06003EF0 RID: 16112 RVA: 0x0015DA86 File Offset: 0x0015C086
		public Pen Pen
		{
			get
			{
				return (Pen)base.GetValue(GeometryDrawing.PenProperty);
			}
			set
			{
				base.SetValueInternal(GeometryDrawing.PenProperty, value);
			}
		}

		// Token: 0x17000DC6 RID: 3526
		// (get) Token: 0x06003EF1 RID: 16113 RVA: 0x0015DA94 File Offset: 0x0015C094
		// (set) Token: 0x06003EF2 RID: 16114 RVA: 0x0015DAA6 File Offset: 0x0015C0A6
		public Geometry Geometry
		{
			get
			{
				return (Geometry)base.GetValue(GeometryDrawing.GeometryProperty);
			}
			set
			{
				base.SetValueInternal(GeometryDrawing.GeometryProperty, value);
			}
		}

		// Token: 0x06003EF3 RID: 16115 RVA: 0x0015DAB4 File Offset: 0x0015C0B4
		protected override Freezable CreateInstanceCore()
		{
			return new GeometryDrawing();
		}

		// Token: 0x06003EF4 RID: 16116 RVA: 0x0015DABC File Offset: 0x0015C0BC
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				Brush brush = this.Brush;
				Pen pen = this.Pen;
				Geometry geometry = this.Geometry;
				DUCE.ResourceHandle hBrush = (brush != null) ? ((DUCE.IResource)brush).GetHandle(channel) : DUCE.ResourceHandle.Null;
				DUCE.ResourceHandle hPen = (pen != null) ? ((DUCE.IResource)pen).GetHandle(channel) : DUCE.ResourceHandle.Null;
				DUCE.ResourceHandle hGeometry = (geometry != null) ? ((DUCE.IResource)geometry).GetHandle(channel) : DUCE.ResourceHandle.Null;
				DUCE.MILCMD_GEOMETRYDRAWING milcmd_GEOMETRYDRAWING;
				milcmd_GEOMETRYDRAWING.Type = MILCMD.MilCmdGeometryDrawing;
				milcmd_GEOMETRYDRAWING.Handle = this._duceResource.GetHandle(channel);
				milcmd_GEOMETRYDRAWING.hBrush = hBrush;
				milcmd_GEOMETRYDRAWING.hPen = hPen;
				milcmd_GEOMETRYDRAWING.hGeometry = hGeometry;
				channel.SendCommand((byte*)(&milcmd_GEOMETRYDRAWING), sizeof(DUCE.MILCMD_GEOMETRYDRAWING));
			}
		}

		// Token: 0x06003EF5 RID: 16117 RVA: 0x0015DB7C File Offset: 0x0015C17C
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_GEOMETRYDRAWING))
			{
				Brush brush = this.Brush;
				if (brush != null)
				{
					((DUCE.IResource)brush).AddRefOnChannel(channel);
				}
				Pen pen = this.Pen;
				if (pen != null)
				{
					((DUCE.IResource)pen).AddRefOnChannel(channel);
				}
				Geometry geometry = this.Geometry;
				if (geometry != null)
				{
					((DUCE.IResource)geometry).AddRefOnChannel(channel);
				}
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06003EF6 RID: 16118 RVA: 0x0015DBEC File Offset: 0x0015C1EC
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				Brush brush = this.Brush;
				if (brush != null)
				{
					((DUCE.IResource)brush).ReleaseOnChannel(channel);
				}
				Pen pen = this.Pen;
				if (pen != null)
				{
					((DUCE.IResource)pen).ReleaseOnChannel(channel);
				}
				Geometry geometry = this.Geometry;
				if (geometry != null)
				{
					((DUCE.IResource)geometry).ReleaseOnChannel(channel);
				}
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x06003EF7 RID: 16119 RVA: 0x0015DC41 File Offset: 0x0015C241
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06003EF8 RID: 16120 RVA: 0x0015DC4F File Offset: 0x0015C24F
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06003EF9 RID: 16121 RVA: 0x0015DC5C File Offset: 0x0015C25C
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x06003EFA RID: 16122 RVA: 0x0015DC6C File Offset: 0x0015C26C
		static GeometryDrawing()
		{
			Type typeFromHandle = typeof(GeometryDrawing);
			GeometryDrawing.BrushProperty = Animatable.RegisterProperty("Brush", typeof(Brush), typeFromHandle, null, new PropertyChangedCallback(GeometryDrawing.BrushPropertyChanged), null, false, null);
			GeometryDrawing.PenProperty = Animatable.RegisterProperty("Pen", typeof(Pen), typeFromHandle, null, new PropertyChangedCallback(GeometryDrawing.PenPropertyChanged), null, false, null);
			GeometryDrawing.GeometryProperty = Animatable.RegisterProperty("Geometry", typeof(Geometry), typeFromHandle, null, new PropertyChangedCallback(GeometryDrawing.GeometryPropertyChanged), null, false, null);
		}

		// Token: 0x0400286D RID: 10349
		public static readonly DependencyProperty BrushProperty;

		// Token: 0x0400286E RID: 10350
		public static readonly DependencyProperty PenProperty;

		// Token: 0x0400286F RID: 10351
		public static readonly DependencyProperty GeometryProperty;

		// Token: 0x04002870 RID: 10352
		internal DUCE.MultiChannelResource _duceResource;
	}
}
