using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x020005E1 RID: 1505
	public class MediaPlayer : Animatable, DUCE.IResource
	{
		// Token: 0x17000D3C RID: 3388
		// (get) Token: 0x06003C82 RID: 15490 RVA: 0x00156685 File Offset: 0x00154C85
		public bool IsBuffering
		{
			get
			{
				this.ReadPreamble();
				return this._mediaPlayerState.IsBuffering;
			}
		}

		// Token: 0x17000D3D RID: 3389
		// (get) Token: 0x06003C83 RID: 15491 RVA: 0x00156698 File Offset: 0x00154C98
		public bool CanPause
		{
			get
			{
				this.ReadPreamble();
				return this._mediaPlayerState.CanPause;
			}
		}

		// Token: 0x17000D3E RID: 3390
		// (get) Token: 0x06003C84 RID: 15492 RVA: 0x001566AB File Offset: 0x00154CAB
		public double DownloadProgress
		{
			get
			{
				this.ReadPreamble();
				return this._mediaPlayerState.DownloadProgress;
			}
		}

		// Token: 0x17000D3F RID: 3391
		// (get) Token: 0x06003C85 RID: 15493 RVA: 0x001566BE File Offset: 0x00154CBE
		public double BufferingProgress
		{
			get
			{
				this.ReadPreamble();
				return this._mediaPlayerState.BufferingProgress;
			}
		}

		// Token: 0x17000D40 RID: 3392
		// (get) Token: 0x06003C86 RID: 15494 RVA: 0x001566D1 File Offset: 0x00154CD1
		public int NaturalVideoHeight
		{
			get
			{
				this.ReadPreamble();
				return this._mediaPlayerState.NaturalVideoHeight;
			}
		}

		// Token: 0x17000D41 RID: 3393
		// (get) Token: 0x06003C87 RID: 15495 RVA: 0x001566E4 File Offset: 0x00154CE4
		public int NaturalVideoWidth
		{
			get
			{
				this.ReadPreamble();
				return this._mediaPlayerState.NaturalVideoWidth;
			}
		}

		// Token: 0x17000D42 RID: 3394
		// (get) Token: 0x06003C88 RID: 15496 RVA: 0x001566F7 File Offset: 0x00154CF7
		public bool HasAudio
		{
			get
			{
				this.ReadPreamble();
				return this._mediaPlayerState.HasAudio;
			}
		}

		// Token: 0x17000D43 RID: 3395
		// (get) Token: 0x06003C89 RID: 15497 RVA: 0x0015670A File Offset: 0x00154D0A
		public bool HasVideo
		{
			get
			{
				this.ReadPreamble();
				return this._mediaPlayerState.HasVideo;
			}
		}

		// Token: 0x17000D44 RID: 3396
		// (get) Token: 0x06003C8A RID: 15498 RVA: 0x0015671D File Offset: 0x00154D1D
		public Uri Source
		{
			get
			{
				this.ReadPreamble();
				return this._mediaPlayerState.Source;
			}
		}

		// Token: 0x17000D45 RID: 3397
		// (get) Token: 0x06003C8B RID: 15499 RVA: 0x00156730 File Offset: 0x00154D30
		// (set) Token: 0x06003C8C RID: 15500 RVA: 0x00156743 File Offset: 0x00154D43
		public double Volume
		{
			get
			{
				this.ReadPreamble();
				return this._mediaPlayerState.Volume;
			}
			set
			{
				this.WritePreamble();
				this._mediaPlayerState.Volume = value;
			}
		}

		// Token: 0x17000D46 RID: 3398
		// (get) Token: 0x06003C8D RID: 15501 RVA: 0x00156757 File Offset: 0x00154D57
		// (set) Token: 0x06003C8E RID: 15502 RVA: 0x0015676A File Offset: 0x00154D6A
		public double Balance
		{
			get
			{
				this.ReadPreamble();
				return this._mediaPlayerState.Balance;
			}
			set
			{
				this.WritePreamble();
				this._mediaPlayerState.Balance = value;
			}
		}

		// Token: 0x17000D47 RID: 3399
		// (get) Token: 0x06003C8F RID: 15503 RVA: 0x0015677E File Offset: 0x00154D7E
		// (set) Token: 0x06003C90 RID: 15504 RVA: 0x00156791 File Offset: 0x00154D91
		public bool ScrubbingEnabled
		{
			get
			{
				this.ReadPreamble();
				return this._mediaPlayerState.ScrubbingEnabled;
			}
			set
			{
				this.WritePreamble();
				this._mediaPlayerState.ScrubbingEnabled = value;
			}
		}

		// Token: 0x17000D48 RID: 3400
		// (get) Token: 0x06003C91 RID: 15505 RVA: 0x001567A5 File Offset: 0x00154DA5
		// (set) Token: 0x06003C92 RID: 15506 RVA: 0x001567B8 File Offset: 0x00154DB8
		public bool IsMuted
		{
			get
			{
				this.ReadPreamble();
				return this._mediaPlayerState.IsMuted;
			}
			set
			{
				this.WritePreamble();
				this._mediaPlayerState.IsMuted = value;
			}
		}

		// Token: 0x17000D49 RID: 3401
		// (get) Token: 0x06003C93 RID: 15507 RVA: 0x001567CC File Offset: 0x00154DCC
		public Duration NaturalDuration
		{
			get
			{
				this.ReadPreamble();
				return this._mediaPlayerState.NaturalDuration;
			}
		}

		// Token: 0x17000D4A RID: 3402
		// (get) Token: 0x06003C95 RID: 15509 RVA: 0x001567F3 File Offset: 0x00154DF3
		// (set) Token: 0x06003C94 RID: 15508 RVA: 0x001567DF File Offset: 0x00154DDF
		public TimeSpan Position
		{
			get
			{
				this.ReadPreamble();
				return this._mediaPlayerState.Position;
			}
			set
			{
				this.WritePreamble();
				this._mediaPlayerState.Position = value;
			}
		}

		// Token: 0x17000D4B RID: 3403
		// (get) Token: 0x06003C96 RID: 15510 RVA: 0x00156806 File Offset: 0x00154E06
		// (set) Token: 0x06003C97 RID: 15511 RVA: 0x00156819 File Offset: 0x00154E19
		public double SpeedRatio
		{
			get
			{
				this.ReadPreamble();
				return this._mediaPlayerState.SpeedRatio;
			}
			set
			{
				this.WritePreamble();
				this._mediaPlayerState.SpeedRatio = value;
			}
		}

		// Token: 0x1400019D RID: 413
		// (add) Token: 0x06003C98 RID: 15512 RVA: 0x0015682D File Offset: 0x00154E2D
		// (remove) Token: 0x06003C99 RID: 15513 RVA: 0x00156841 File Offset: 0x00154E41
		public event EventHandler<ExceptionEventArgs> MediaFailed
		{
			add
			{
				this.WritePreamble();
				this._mediaPlayerState.MediaFailed += value;
			}
			remove
			{
				this.WritePreamble();
				this._mediaPlayerState.MediaFailed -= value;
			}
		}

		// Token: 0x1400019E RID: 414
		// (add) Token: 0x06003C9A RID: 15514 RVA: 0x00156855 File Offset: 0x00154E55
		// (remove) Token: 0x06003C9B RID: 15515 RVA: 0x00156869 File Offset: 0x00154E69
		public event EventHandler MediaOpened
		{
			add
			{
				this.WritePreamble();
				this._mediaPlayerState.MediaOpened += value;
			}
			remove
			{
				this.WritePreamble();
				this._mediaPlayerState.MediaOpened -= value;
			}
		}

		// Token: 0x1400019F RID: 415
		// (add) Token: 0x06003C9C RID: 15516 RVA: 0x0015687D File Offset: 0x00154E7D
		// (remove) Token: 0x06003C9D RID: 15517 RVA: 0x00156891 File Offset: 0x00154E91
		public event EventHandler MediaEnded
		{
			add
			{
				this.WritePreamble();
				this._mediaPlayerState.MediaEnded += value;
			}
			remove
			{
				this.WritePreamble();
				this._mediaPlayerState.MediaEnded -= value;
			}
		}

		// Token: 0x140001A0 RID: 416
		// (add) Token: 0x06003C9E RID: 15518 RVA: 0x001568A5 File Offset: 0x00154EA5
		// (remove) Token: 0x06003C9F RID: 15519 RVA: 0x001568B9 File Offset: 0x00154EB9
		public event EventHandler BufferingStarted
		{
			add
			{
				this.WritePreamble();
				this._mediaPlayerState.BufferingStarted += value;
			}
			remove
			{
				this.WritePreamble();
				this._mediaPlayerState.BufferingStarted -= value;
			}
		}

		// Token: 0x140001A1 RID: 417
		// (add) Token: 0x06003CA0 RID: 15520 RVA: 0x001568CD File Offset: 0x00154ECD
		// (remove) Token: 0x06003CA1 RID: 15521 RVA: 0x001568E1 File Offset: 0x00154EE1
		public event EventHandler BufferingEnded
		{
			add
			{
				this.WritePreamble();
				this._mediaPlayerState.BufferingEnded += value;
			}
			remove
			{
				this.WritePreamble();
				this._mediaPlayerState.BufferingEnded -= value;
			}
		}

		// Token: 0x140001A2 RID: 418
		// (add) Token: 0x06003CA2 RID: 15522 RVA: 0x001568F5 File Offset: 0x00154EF5
		// (remove) Token: 0x06003CA3 RID: 15523 RVA: 0x00156909 File Offset: 0x00154F09
		public event EventHandler<MediaScriptCommandEventArgs> ScriptCommand
		{
			add
			{
				this.WritePreamble();
				this._mediaPlayerState.ScriptCommand += value;
			}
			remove
			{
				this.WritePreamble();
				this._mediaPlayerState.ScriptCommand -= value;
			}
		}

		// Token: 0x17000D4C RID: 3404
		// (get) Token: 0x06003CA4 RID: 15524 RVA: 0x0015691D File Offset: 0x00154F1D
		// (set) Token: 0x06003CA5 RID: 15525 RVA: 0x00156930 File Offset: 0x00154F30
		public MediaClock Clock
		{
			get
			{
				this.ReadPreamble();
				return this._mediaPlayerState.Clock;
			}
			set
			{
				this.WritePreamble();
				this._mediaPlayerState.SetClock(value, this);
			}
		}

		// Token: 0x06003CA6 RID: 15526 RVA: 0x00156945 File Offset: 0x00154F45
		public void Open(Uri source)
		{
			this.WritePreamble();
			this._mediaPlayerState.Open(source);
		}

		// Token: 0x06003CA7 RID: 15527 RVA: 0x00156959 File Offset: 0x00154F59
		public void Play()
		{
			this.WritePreamble();
			this._mediaPlayerState.Play();
		}

		// Token: 0x06003CA8 RID: 15528 RVA: 0x0015696C File Offset: 0x00154F6C
		public void Pause()
		{
			this.WritePreamble();
			this._mediaPlayerState.Pause();
		}

		// Token: 0x06003CA9 RID: 15529 RVA: 0x0015697F File Offset: 0x00154F7F
		public void Stop()
		{
			this.WritePreamble();
			this._mediaPlayerState.Stop();
		}

		// Token: 0x06003CAA RID: 15530 RVA: 0x00156992 File Offset: 0x00154F92
		public void Close()
		{
			this.WritePreamble();
			this._mediaPlayerState.Close();
		}

		// Token: 0x06003CAB RID: 15531 RVA: 0x001569A8 File Offset: 0x00154FA8
		DUCE.ResourceHandle DUCE.IResource.AddRefOnChannel(DUCE.Channel channel)
		{
			this.EnsureState();
			DUCE.ResourceHandle result;
			using (CompositionEngineLock.Acquire())
			{
				result = this.AddRefOnChannelCore(channel);
			}
			return result;
		}

		// Token: 0x06003CAC RID: 15532 RVA: 0x001569EC File Offset: 0x00154FEC
		internal DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_MEDIAPLAYER))
			{
				this._needsUpdate = true;
				this.UpdateResource(channel, true);
			}
			return this._duceResource._duceResource.GetHandle(channel);
		}

		// Token: 0x06003CAD RID: 15533 RVA: 0x00156A24 File Offset: 0x00155024
		void DUCE.IResource.ReleaseOnChannel(DUCE.Channel channel)
		{
			this.EnsureState();
			using (CompositionEngineLock.Acquire())
			{
				this.ReleaseOnChannelCore(channel);
			}
		}

		// Token: 0x06003CAE RID: 15534 RVA: 0x00156A64 File Offset: 0x00155064
		internal void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			this._duceResource._duceResource.ReleaseOnChannel(channel);
		}

		// Token: 0x06003CAF RID: 15535 RVA: 0x00156A78 File Offset: 0x00155078
		DUCE.ResourceHandle DUCE.IResource.GetHandle(DUCE.Channel channel)
		{
			this.EnsureState();
			DUCE.ResourceHandle handleCore;
			using (CompositionEngineLock.Acquire())
			{
				handleCore = this.GetHandleCore(channel);
			}
			return handleCore;
		}

		// Token: 0x06003CB0 RID: 15536 RVA: 0x00156ABC File Offset: 0x001550BC
		internal DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource._duceResource.GetHandle(channel);
		}

		// Token: 0x06003CB1 RID: 15537 RVA: 0x00156ACF File Offset: 0x001550CF
		int DUCE.IResource.GetChannelCount()
		{
			return this._duceResource._duceResource.GetChannelCount();
		}

		// Token: 0x06003CB2 RID: 15538 RVA: 0x00156AE1 File Offset: 0x001550E1
		DUCE.Channel DUCE.IResource.GetChannel(int index)
		{
			return this._duceResource._duceResource.GetChannel(index);
		}

		// Token: 0x06003CB3 RID: 15539 RVA: 0x00156AF4 File Offset: 0x001550F4
		internal override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, true);
				if (this._needsUpdate)
				{
					this.UpdateResourceInternal(channel);
				}
			}
		}

		// Token: 0x06003CB4 RID: 15540 RVA: 0x00156B23 File Offset: 0x00155123
		protected override Freezable CreateInstanceCore()
		{
			return new MediaPlayer();
		}

		// Token: 0x06003CB5 RID: 15541 RVA: 0x00156B2A File Offset: 0x0015512A
		protected override void CloneCore(Freezable sourceFreezable)
		{
			base.CloneCore(sourceFreezable);
			this.CloneCommon(sourceFreezable);
		}

		// Token: 0x06003CB6 RID: 15542 RVA: 0x00156B3A File Offset: 0x0015513A
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			base.CloneCurrentValueCore(sourceFreezable);
			this.CloneCommon(sourceFreezable);
		}

		// Token: 0x06003CB7 RID: 15543 RVA: 0x00156B4A File Offset: 0x0015514A
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			base.GetAsFrozenCore(sourceFreezable);
			this.CloneCommon(sourceFreezable);
		}

		// Token: 0x06003CB8 RID: 15544 RVA: 0x00156B5C File Offset: 0x0015515C
		private void CloneCommon(Freezable sourceFreezable)
		{
			MediaPlayer mediaPlayer = (MediaPlayer)sourceFreezable;
			this._mediaPlayerState = mediaPlayer._mediaPlayerState;
			this._duceResource = mediaPlayer._duceResource;
		}

		// Token: 0x06003CB9 RID: 15545 RVA: 0x00156B88 File Offset: 0x00155188
		private void EnsureState()
		{
			if (this._mediaPlayerState == null)
			{
				this._mediaPlayerState = new MediaPlayerState(this);
			}
		}

		// Token: 0x06003CBA RID: 15546 RVA: 0x00156B9E File Offset: 0x0015519E
		protected new void ReadPreamble()
		{
			base.ReadPreamble();
			this.EnsureState();
		}

		// Token: 0x06003CBB RID: 15547 RVA: 0x00156BAC File Offset: 0x001551AC
		protected new void WritePreamble()
		{
			base.WritePreamble();
			this.EnsureState();
		}

		// Token: 0x06003CBC RID: 15548 RVA: 0x00156BBA File Offset: 0x001551BA
		private void OnNewFrame(object sender, EventArgs args)
		{
			this._needsUpdate = true;
			base.RegisterForAsyncUpdateResource();
			base.FireChanged();
		}

		// Token: 0x06003CBD RID: 15549 RVA: 0x00156BD0 File Offset: 0x001551D0
		private void UpdateResourceInternal(DUCE.Channel channel)
		{
			bool flag = false;
			ChannelMarshalType marshalType = channel.MarshalType;
			if (marshalType != ChannelMarshalType.ChannelMarshalTypeSameThread)
			{
				if (marshalType != ChannelMarshalType.ChannelMarshalTypeCrossThread)
				{
					throw new NotSupportedException(SR.Get("Media_UnknownChannelType"));
				}
				flag = true;
			}
			if (!flag)
			{
				if (this._newFrameHandler == null)
				{
					this._newFrameHandler = new EventHandler(this.OnNewFrame);
					this._mediaPlayerState.NewFrame += this._newFrameHandler;
				}
			}
			else if (this._newFrameHandler != null)
			{
				this._mediaPlayerState.NewFrame -= this._newFrameHandler;
				this._newFrameHandler = null;
			}
			this._mediaPlayerState.SendCommandMedia(channel, this._duceResource._duceResource.GetHandle(channel), flag);
			this._needsUpdate = false;
		}

		// Token: 0x06003CBE RID: 15550 RVA: 0x00156C77 File Offset: 0x00155277
		internal void SetSpeedRatio(double value)
		{
			this._mediaPlayerState.SetSpeedRatio(value);
		}

		// Token: 0x06003CBF RID: 15551 RVA: 0x00156C85 File Offset: 0x00155285
		internal void SetSource(Uri source)
		{
			this._mediaPlayerState.SetSource(source);
		}

		// Token: 0x06003CC0 RID: 15552 RVA: 0x00156C93 File Offset: 0x00155293
		internal void SetPosition(TimeSpan value)
		{
			this._mediaPlayerState.SetPosition(value);
		}

		// Token: 0x04002713 RID: 10003
		private MediaPlayerState _mediaPlayerState;

		// Token: 0x04002714 RID: 10004
		internal DUCE.ShareableDUCEMultiChannelResource _duceResource = new DUCE.ShareableDUCEMultiChannelResource();

		// Token: 0x04002715 RID: 10005
		private EventHandler _newFrameHandler;

		// Token: 0x04002716 RID: 10006
		private bool _needsUpdate;
	}
}
