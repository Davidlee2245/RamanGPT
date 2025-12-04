using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;

namespace System.Windows.Media
{
	// Token: 0x02000626 RID: 1574
	public sealed class VideoDrawing : Drawing
	{
		// Token: 0x06003EC1 RID: 16065 RVA: 0x0015D113 File Offset: 0x0015B713
		internal override void WalkCurrentValue(DrawingContextWalker ctx)
		{
			ctx.DrawVideo(this.Player, this.Rect);
		}

		// Token: 0x06003EC2 RID: 16066 RVA: 0x0015D127 File Offset: 0x0015B727
		public new VideoDrawing Clone()
		{
			return (VideoDrawing)base.Clone();
		}

		// Token: 0x06003EC3 RID: 16067 RVA: 0x0015D134 File Offset: 0x0015B734
		public new VideoDrawing CloneCurrentValue()
		{
			return (VideoDrawing)base.CloneCurrentValue();
		}

		// Token: 0x06003EC4 RID: 16068 RVA: 0x0015D144 File Offset: 0x0015B744
		private static void PlayerPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			VideoDrawing videoDrawing = (VideoDrawing)d;
			MediaPlayer resource = (MediaPlayer)e.OldValue;
			MediaPlayer resource2 = (MediaPlayer)e.NewValue;
			if (videoDrawing.Dispatcher != null)
			{
				DUCE.IResource resource3 = videoDrawing;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource3.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource3.GetChannel(i);
						videoDrawing.ReleaseResource(resource, channel);
						videoDrawing.AddRefResource(resource2, channel);
					}
				}
			}
			videoDrawing.PropertyChanged(VideoDrawing.PlayerProperty);
		}

		// Token: 0x06003EC5 RID: 16069 RVA: 0x0015D1E4 File Offset: 0x0015B7E4
		private static void RectPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((VideoDrawing)d).PropertyChanged(VideoDrawing.RectProperty);
		}

		// Token: 0x17000DC0 RID: 3520
		// (get) Token: 0x06003EC6 RID: 16070 RVA: 0x0015D1F6 File Offset: 0x0015B7F6
		// (set) Token: 0x06003EC7 RID: 16071 RVA: 0x0015D208 File Offset: 0x0015B808
		public MediaPlayer Player
		{
			get
			{
				return (MediaPlayer)base.GetValue(VideoDrawing.PlayerProperty);
			}
			set
			{
				base.SetValueInternal(VideoDrawing.PlayerProperty, value);
			}
		}

		// Token: 0x17000DC1 RID: 3521
		// (get) Token: 0x06003EC8 RID: 16072 RVA: 0x0015D216 File Offset: 0x0015B816
		// (set) Token: 0x06003EC9 RID: 16073 RVA: 0x0015D228 File Offset: 0x0015B828
		public Rect Rect
		{
			get
			{
				return (Rect)base.GetValue(VideoDrawing.RectProperty);
			}
			set
			{
				base.SetValueInternal(VideoDrawing.RectProperty, value);
			}
		}

		// Token: 0x06003ECA RID: 16074 RVA: 0x0015D23B File Offset: 0x0015B83B
		protected override Freezable CreateInstanceCore()
		{
			return new VideoDrawing();
		}

		// Token: 0x06003ECB RID: 16075 RVA: 0x0015D244 File Offset: 0x0015B844
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				MediaPlayer player = this.Player;
				DUCE.ResourceHandle hPlayer = (player != null) ? ((DUCE.IResource)player).GetHandle(channel) : DUCE.ResourceHandle.Null;
				DUCE.ResourceHandle animationResourceHandle = base.GetAnimationResourceHandle(VideoDrawing.RectProperty, channel);
				DUCE.MILCMD_VIDEODRAWING milcmd_VIDEODRAWING;
				milcmd_VIDEODRAWING.Type = MILCMD.MilCmdVideoDrawing;
				milcmd_VIDEODRAWING.Handle = this._duceResource.GetHandle(channel);
				milcmd_VIDEODRAWING.hPlayer = hPlayer;
				if (animationResourceHandle.IsNull)
				{
					milcmd_VIDEODRAWING.Rect = this.Rect;
				}
				milcmd_VIDEODRAWING.hRectAnimations = animationResourceHandle;
				channel.SendCommand((byte*)(&milcmd_VIDEODRAWING), sizeof(DUCE.MILCMD_VIDEODRAWING));
			}
		}

		// Token: 0x06003ECC RID: 16076 RVA: 0x0015D2E8 File Offset: 0x0015B8E8
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_VIDEODRAWING))
			{
				MediaPlayer player = this.Player;
				if (player != null)
				{
					((DUCE.IResource)player).AddRefOnChannel(channel);
				}
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06003ECD RID: 16077 RVA: 0x0015D334 File Offset: 0x0015B934
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				MediaPlayer player = this.Player;
				if (player != null)
				{
					((DUCE.IResource)player).ReleaseOnChannel(channel);
				}
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x06003ECE RID: 16078 RVA: 0x0015D367 File Offset: 0x0015B967
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06003ECF RID: 16079 RVA: 0x0015D375 File Offset: 0x0015B975
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06003ED0 RID: 16080 RVA: 0x0015D382 File Offset: 0x0015B982
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x06003ED1 RID: 16081 RVA: 0x0015D390 File Offset: 0x0015B990
		static VideoDrawing()
		{
			Type typeFromHandle = typeof(VideoDrawing);
			VideoDrawing.PlayerProperty = Animatable.RegisterProperty("Player", typeof(MediaPlayer), typeFromHandle, null, new PropertyChangedCallback(VideoDrawing.PlayerPropertyChanged), null, false, null);
			VideoDrawing.RectProperty = Animatable.RegisterProperty("Rect", typeof(Rect), typeFromHandle, Rect.Empty, new PropertyChangedCallback(VideoDrawing.RectPropertyChanged), null, true, null);
		}

		// Token: 0x04002866 RID: 10342
		public static readonly DependencyProperty PlayerProperty;

		// Token: 0x04002867 RID: 10343
		public static readonly DependencyProperty RectProperty;

		// Token: 0x04002868 RID: 10344
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04002869 RID: 10345
		internal static Rect s_Rect = Rect.Empty;
	}
}
