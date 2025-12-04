using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;

namespace System.Windows.Media
{
	// Token: 0x02000627 RID: 1575
	public sealed class GlyphRunDrawing : Drawing
	{
		// Token: 0x06003ED2 RID: 16082 RVA: 0x0011D3F4 File Offset: 0x0011B9F4
		public GlyphRunDrawing()
		{
		}

		// Token: 0x06003ED3 RID: 16083 RVA: 0x0015D40F File Offset: 0x0015BA0F
		public GlyphRunDrawing(Brush foregroundBrush, GlyphRun glyphRun)
		{
			this.GlyphRun = glyphRun;
			this.ForegroundBrush = foregroundBrush;
		}

		// Token: 0x06003ED4 RID: 16084 RVA: 0x0015D425 File Offset: 0x0015BA25
		internal override void WalkCurrentValue(DrawingContextWalker ctx)
		{
			ctx.DrawGlyphRun(this.ForegroundBrush, this.GlyphRun);
		}

		// Token: 0x06003ED5 RID: 16085 RVA: 0x0015D439 File Offset: 0x0015BA39
		public new GlyphRunDrawing Clone()
		{
			return (GlyphRunDrawing)base.Clone();
		}

		// Token: 0x06003ED6 RID: 16086 RVA: 0x0015D446 File Offset: 0x0015BA46
		public new GlyphRunDrawing CloneCurrentValue()
		{
			return (GlyphRunDrawing)base.CloneCurrentValue();
		}

		// Token: 0x06003ED7 RID: 16087 RVA: 0x0015D454 File Offset: 0x0015BA54
		private static void GlyphRunPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			GlyphRunDrawing glyphRunDrawing = (GlyphRunDrawing)d;
			GlyphRun resource = (GlyphRun)e.OldValue;
			GlyphRun resource2 = (GlyphRun)e.NewValue;
			if (glyphRunDrawing.Dispatcher != null)
			{
				DUCE.IResource resource3 = glyphRunDrawing;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource3.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource3.GetChannel(i);
						glyphRunDrawing.ReleaseResource(resource, channel);
						glyphRunDrawing.AddRefResource(resource2, channel);
					}
				}
			}
			glyphRunDrawing.PropertyChanged(GlyphRunDrawing.GlyphRunProperty);
		}

		// Token: 0x06003ED8 RID: 16088 RVA: 0x0015D4F4 File Offset: 0x0015BAF4
		private static void ForegroundBrushPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			GlyphRunDrawing glyphRunDrawing = (GlyphRunDrawing)d;
			Brush resource = (Brush)e.OldValue;
			Brush resource2 = (Brush)e.NewValue;
			if (glyphRunDrawing.Dispatcher != null)
			{
				DUCE.IResource resource3 = glyphRunDrawing;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource3.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource3.GetChannel(i);
						glyphRunDrawing.ReleaseResource(resource, channel);
						glyphRunDrawing.AddRefResource(resource2, channel);
					}
				}
			}
			glyphRunDrawing.PropertyChanged(GlyphRunDrawing.ForegroundBrushProperty);
		}

		// Token: 0x17000DC2 RID: 3522
		// (get) Token: 0x06003ED9 RID: 16089 RVA: 0x0015D5B0 File Offset: 0x0015BBB0
		// (set) Token: 0x06003EDA RID: 16090 RVA: 0x0015D5C2 File Offset: 0x0015BBC2
		public GlyphRun GlyphRun
		{
			get
			{
				return (GlyphRun)base.GetValue(GlyphRunDrawing.GlyphRunProperty);
			}
			set
			{
				base.SetValueInternal(GlyphRunDrawing.GlyphRunProperty, value);
			}
		}

		// Token: 0x17000DC3 RID: 3523
		// (get) Token: 0x06003EDB RID: 16091 RVA: 0x0015D5D0 File Offset: 0x0015BBD0
		// (set) Token: 0x06003EDC RID: 16092 RVA: 0x0015D5E2 File Offset: 0x0015BBE2
		public Brush ForegroundBrush
		{
			get
			{
				return (Brush)base.GetValue(GlyphRunDrawing.ForegroundBrushProperty);
			}
			set
			{
				base.SetValueInternal(GlyphRunDrawing.ForegroundBrushProperty, value);
			}
		}

		// Token: 0x06003EDD RID: 16093 RVA: 0x0015D5F0 File Offset: 0x0015BBF0
		protected override Freezable CreateInstanceCore()
		{
			return new GlyphRunDrawing();
		}

		// Token: 0x06003EDE RID: 16094 RVA: 0x0015D5F8 File Offset: 0x0015BBF8
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				GlyphRun glyphRun = this.GlyphRun;
				Brush foregroundBrush = this.ForegroundBrush;
				DUCE.ResourceHandle hGlyphRun = (glyphRun != null) ? ((DUCE.IResource)glyphRun).GetHandle(channel) : DUCE.ResourceHandle.Null;
				DUCE.ResourceHandle hForegroundBrush = (foregroundBrush != null) ? ((DUCE.IResource)foregroundBrush).GetHandle(channel) : DUCE.ResourceHandle.Null;
				DUCE.MILCMD_GLYPHRUNDRAWING milcmd_GLYPHRUNDRAWING;
				milcmd_GLYPHRUNDRAWING.Type = MILCMD.MilCmdGlyphRunDrawing;
				milcmd_GLYPHRUNDRAWING.Handle = this._duceResource.GetHandle(channel);
				milcmd_GLYPHRUNDRAWING.hGlyphRun = hGlyphRun;
				milcmd_GLYPHRUNDRAWING.hForegroundBrush = hForegroundBrush;
				channel.SendCommand((byte*)(&milcmd_GLYPHRUNDRAWING), sizeof(DUCE.MILCMD_GLYPHRUNDRAWING));
			}
		}

		// Token: 0x06003EDF RID: 16095 RVA: 0x0015D690 File Offset: 0x0015BC90
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_GLYPHRUNDRAWING))
			{
				GlyphRun glyphRun = this.GlyphRun;
				if (glyphRun != null)
				{
					((DUCE.IResource)glyphRun).AddRefOnChannel(channel);
				}
				Brush foregroundBrush = this.ForegroundBrush;
				if (foregroundBrush != null)
				{
					((DUCE.IResource)foregroundBrush).AddRefOnChannel(channel);
				}
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06003EE0 RID: 16096 RVA: 0x0015D6F0 File Offset: 0x0015BCF0
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				GlyphRun glyphRun = this.GlyphRun;
				if (glyphRun != null)
				{
					((DUCE.IResource)glyphRun).ReleaseOnChannel(channel);
				}
				Brush foregroundBrush = this.ForegroundBrush;
				if (foregroundBrush != null)
				{
					((DUCE.IResource)foregroundBrush).ReleaseOnChannel(channel);
				}
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x06003EE1 RID: 16097 RVA: 0x0015D734 File Offset: 0x0015BD34
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06003EE2 RID: 16098 RVA: 0x0015D742 File Offset: 0x0015BD42
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06003EE3 RID: 16099 RVA: 0x0015D74F File Offset: 0x0015BD4F
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x06003EE4 RID: 16100 RVA: 0x0015D760 File Offset: 0x0015BD60
		static GlyphRunDrawing()
		{
			Type typeFromHandle = typeof(GlyphRunDrawing);
			GlyphRunDrawing.GlyphRunProperty = Animatable.RegisterProperty("GlyphRun", typeof(GlyphRun), typeFromHandle, null, new PropertyChangedCallback(GlyphRunDrawing.GlyphRunPropertyChanged), null, false, null);
			GlyphRunDrawing.ForegroundBrushProperty = Animatable.RegisterProperty("ForegroundBrush", typeof(Brush), typeFromHandle, null, new PropertyChangedCallback(GlyphRunDrawing.ForegroundBrushPropertyChanged), null, false, null);
		}

		// Token: 0x0400286A RID: 10346
		public static readonly DependencyProperty GlyphRunProperty;

		// Token: 0x0400286B RID: 10347
		public static readonly DependencyProperty ForegroundBrushProperty;

		// Token: 0x0400286C RID: 10348
		internal DUCE.MultiChannelResource _duceResource;
	}
}
