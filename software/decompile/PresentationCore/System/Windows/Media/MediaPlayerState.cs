using System;
using System.IO.Packaging;
using System.Windows.Media.Composition;
using System.Windows.Navigation;
using System.Windows.Threading;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x02000680 RID: 1664
	internal class MediaPlayerState
	{
		// Token: 0x0600427C RID: 17020 RVA: 0x00168C08 File Offset: 0x00167208
		internal MediaPlayerState(MediaPlayer mediaPlayer)
		{
			this._dispatcher = mediaPlayer.Dispatcher;
			this.Init();
			this.CreateMedia(mediaPlayer);
			this._mediaEventsHelper.NewFrame += this.OnNewFrame;
			this._mediaEventsHelper.MediaPrerolled += this.OnMediaOpened;
		}

		// Token: 0x0600427D RID: 17021 RVA: 0x00168C78 File Offset: 0x00167278
		private void Init()
		{
			this._volume = 0.5;
			this._balance = 0.0;
			this._speedRatio = 1.0;
			this._paused = false;
			this._muted = false;
			this._sourceUri = null;
			this._scrubbingEnabled = false;
		}

		// Token: 0x0600427E RID: 17022 RVA: 0x00168CD0 File Offset: 0x001672D0
		~MediaPlayerState()
		{
			if (this._helper != null)
			{
				AppDomain.CurrentDomain.ProcessExit -= this._helper.ProcessExitHandler;
			}
		}

		// Token: 0x17000E76 RID: 3702
		// (get) Token: 0x0600427F RID: 17023 RVA: 0x00168D1C File Offset: 0x0016731C
		internal bool IsBuffering
		{
			get
			{
				this.VerifyAPI();
				bool result = false;
				HRESULT.Check(MILMedia.IsBuffering(this._nativeMedia, ref result));
				return result;
			}
		}

		// Token: 0x17000E77 RID: 3703
		// (get) Token: 0x06004280 RID: 17024 RVA: 0x00168D44 File Offset: 0x00167344
		internal bool CanPause
		{
			get
			{
				this.VerifyAPI();
				bool result = false;
				HRESULT.Check(MILMedia.CanPause(this._nativeMedia, ref result));
				return result;
			}
		}

		// Token: 0x17000E78 RID: 3704
		// (get) Token: 0x06004281 RID: 17025 RVA: 0x00168D6C File Offset: 0x0016736C
		internal double DownloadProgress
		{
			get
			{
				this.VerifyAPI();
				double result = 0.0;
				HRESULT.Check(MILMedia.GetDownloadProgress(this._nativeMedia, ref result));
				return result;
			}
		}

		// Token: 0x17000E79 RID: 3705
		// (get) Token: 0x06004282 RID: 17026 RVA: 0x00168D9C File Offset: 0x0016739C
		internal double BufferingProgress
		{
			get
			{
				this.VerifyAPI();
				double result = 0.0;
				HRESULT.Check(MILMedia.GetBufferingProgress(this._nativeMedia, ref result));
				return result;
			}
		}

		// Token: 0x17000E7A RID: 3706
		// (get) Token: 0x06004283 RID: 17027 RVA: 0x00168DCC File Offset: 0x001673CC
		internal int NaturalVideoHeight
		{
			get
			{
				this.VerifyAPI();
				uint result = 0U;
				HRESULT.Check(MILMedia.GetNaturalHeight(this._nativeMedia, ref result));
				return (int)result;
			}
		}

		// Token: 0x17000E7B RID: 3707
		// (get) Token: 0x06004284 RID: 17028 RVA: 0x00168DF4 File Offset: 0x001673F4
		internal int NaturalVideoWidth
		{
			get
			{
				this.VerifyAPI();
				uint result = 0U;
				HRESULT.Check(MILMedia.GetNaturalWidth(this._nativeMedia, ref result));
				return (int)result;
			}
		}

		// Token: 0x17000E7C RID: 3708
		// (get) Token: 0x06004285 RID: 17029 RVA: 0x00168E1C File Offset: 0x0016741C
		internal bool HasAudio
		{
			get
			{
				this.VerifyAPI();
				bool result = true;
				HRESULT.Check(MILMedia.HasAudio(this._nativeMedia, ref result));
				return result;
			}
		}

		// Token: 0x17000E7D RID: 3709
		// (get) Token: 0x06004286 RID: 17030 RVA: 0x00168E44 File Offset: 0x00167444
		internal bool HasVideo
		{
			get
			{
				this.VerifyAPI();
				bool result = false;
				HRESULT.Check(MILMedia.HasVideo(this._nativeMedia, ref result));
				return result;
			}
		}

		// Token: 0x17000E7E RID: 3710
		// (get) Token: 0x06004287 RID: 17031 RVA: 0x00168E6C File Offset: 0x0016746C
		internal Uri Source
		{
			get
			{
				this.VerifyAPI();
				return this._sourceUri;
			}
		}

		// Token: 0x17000E7F RID: 3711
		// (get) Token: 0x06004288 RID: 17032 RVA: 0x00168E7A File Offset: 0x0016747A
		// (set) Token: 0x06004289 RID: 17033 RVA: 0x00168E88 File Offset: 0x00167488
		internal double Volume
		{
			get
			{
				this.VerifyAPI();
				return this._volume;
			}
			set
			{
				this.VerifyAPI();
				if (double.IsNaN(value))
				{
					throw new ArgumentException(SR.Get("ParameterValueCannotBeNaN"), "value");
				}
				if (DoubleUtil.GreaterThanOrClose(value, 1.0))
				{
					value = 1.0;
				}
				else if (DoubleUtil.LessThanOrClose(value, 0.0))
				{
					value = 0.0;
				}
				if (!DoubleUtil.AreClose(this._volume, value))
				{
					if (!this._muted)
					{
						HRESULT.Check(MILMedia.SetVolume(this._nativeMedia, value));
						this._volume = value;
						return;
					}
					this._volume = value;
				}
			}
		}

		// Token: 0x17000E80 RID: 3712
		// (get) Token: 0x0600428A RID: 17034 RVA: 0x00168F28 File Offset: 0x00167528
		// (set) Token: 0x0600428B RID: 17035 RVA: 0x00168F38 File Offset: 0x00167538
		internal double Balance
		{
			get
			{
				this.VerifyAPI();
				return this._balance;
			}
			set
			{
				this.VerifyAPI();
				if (double.IsNaN(value))
				{
					throw new ArgumentException(SR.Get("ParameterValueCannotBeNaN"), "value");
				}
				if (DoubleUtil.GreaterThanOrClose(value, 1.0))
				{
					value = 1.0;
				}
				else if (DoubleUtil.LessThanOrClose(value, -1.0))
				{
					value = -1.0;
				}
				if (!DoubleUtil.AreClose(this._balance, value))
				{
					HRESULT.Check(MILMedia.SetBalance(this._nativeMedia, value));
					this._balance = value;
				}
			}
		}

		// Token: 0x17000E81 RID: 3713
		// (get) Token: 0x0600428C RID: 17036 RVA: 0x00168FC8 File Offset: 0x001675C8
		// (set) Token: 0x0600428D RID: 17037 RVA: 0x00168FD6 File Offset: 0x001675D6
		internal bool ScrubbingEnabled
		{
			get
			{
				this.VerifyAPI();
				return this._scrubbingEnabled;
			}
			set
			{
				this.VerifyAPI();
				if (value != this._scrubbingEnabled)
				{
					HRESULT.Check(MILMedia.SetIsScrubbingEnabled(this._nativeMedia, value));
					this._scrubbingEnabled = value;
				}
			}
		}

		// Token: 0x17000E82 RID: 3714
		// (get) Token: 0x0600428E RID: 17038 RVA: 0x00168FFF File Offset: 0x001675FF
		// (set) Token: 0x0600428F RID: 17039 RVA: 0x00169010 File Offset: 0x00167610
		internal bool IsMuted
		{
			get
			{
				this.VerifyAPI();
				return this._muted;
			}
			set
			{
				this.VerifyAPI();
				double volume = this._volume;
				if (value && !this._muted)
				{
					this.Volume = 0.0;
					this._muted = true;
					this._volume = volume;
					return;
				}
				if (!value && this._muted)
				{
					this._muted = false;
					this._volume = 0.0;
					this.Volume = volume;
				}
			}
		}

		// Token: 0x17000E83 RID: 3715
		// (get) Token: 0x06004290 RID: 17040 RVA: 0x0016907C File Offset: 0x0016767C
		internal Duration NaturalDuration
		{
			get
			{
				this.VerifyAPI();
				long num = 0L;
				HRESULT.Check(MILMedia.GetMediaLength(this._nativeMedia, ref num));
				if (num == 0L)
				{
					return Duration.Automatic;
				}
				return new Duration(TimeSpan.FromTicks(num));
			}
		}

		// Token: 0x17000E84 RID: 3716
		// (get) Token: 0x06004292 RID: 17042 RVA: 0x001690CD File Offset: 0x001676CD
		// (set) Token: 0x06004291 RID: 17041 RVA: 0x001690B8 File Offset: 0x001676B8
		internal TimeSpan Position
		{
			get
			{
				this.VerifyAPI();
				return this.GetPosition();
			}
			set
			{
				this.VerifyAPI();
				this.VerifyNotControlledByClock();
				this.SetPosition(value);
			}
		}

		// Token: 0x17000E85 RID: 3717
		// (get) Token: 0x06004293 RID: 17043 RVA: 0x001690DB File Offset: 0x001676DB
		// (set) Token: 0x06004294 RID: 17044 RVA: 0x001690E9 File Offset: 0x001676E9
		internal double SpeedRatio
		{
			get
			{
				this.VerifyAPI();
				return this._speedRatio;
			}
			set
			{
				this.VerifyAPI();
				this.VerifyNotControlledByClock();
				if (value < 0.0)
				{
					value = 0.0;
				}
				this.SetSpeedRatio(value);
			}
		}

		// Token: 0x17000E86 RID: 3718
		// (get) Token: 0x06004295 RID: 17045 RVA: 0x00169115 File Offset: 0x00167715
		internal Dispatcher Dispatcher
		{
			get
			{
				return this._dispatcher;
			}
		}

		// Token: 0x140001C2 RID: 450
		// (add) Token: 0x06004296 RID: 17046 RVA: 0x0016911D File Offset: 0x0016771D
		// (remove) Token: 0x06004297 RID: 17047 RVA: 0x00169131 File Offset: 0x00167731
		internal event EventHandler<ExceptionEventArgs> MediaFailed
		{
			add
			{
				this.VerifyAPI();
				this._mediaEventsHelper.MediaFailed += value;
			}
			remove
			{
				this.VerifyAPI();
				this._mediaEventsHelper.MediaFailed -= value;
			}
		}

		// Token: 0x140001C3 RID: 451
		// (add) Token: 0x06004298 RID: 17048 RVA: 0x00169145 File Offset: 0x00167745
		// (remove) Token: 0x06004299 RID: 17049 RVA: 0x00169159 File Offset: 0x00167759
		internal event EventHandler MediaOpened
		{
			add
			{
				this.VerifyAPI();
				this._mediaOpenedHelper.AddEvent(value);
			}
			remove
			{
				this.VerifyAPI();
				this._mediaOpenedHelper.RemoveEvent(value);
			}
		}

		// Token: 0x140001C4 RID: 452
		// (add) Token: 0x0600429A RID: 17050 RVA: 0x0016916D File Offset: 0x0016776D
		// (remove) Token: 0x0600429B RID: 17051 RVA: 0x00169181 File Offset: 0x00167781
		internal event EventHandler MediaEnded
		{
			add
			{
				this.VerifyAPI();
				this._mediaEventsHelper.MediaEnded += value;
			}
			remove
			{
				this.VerifyAPI();
				this._mediaEventsHelper.MediaEnded -= value;
			}
		}

		// Token: 0x140001C5 RID: 453
		// (add) Token: 0x0600429C RID: 17052 RVA: 0x00169195 File Offset: 0x00167795
		// (remove) Token: 0x0600429D RID: 17053 RVA: 0x001691A9 File Offset: 0x001677A9
		internal event EventHandler BufferingStarted
		{
			add
			{
				this.VerifyAPI();
				this._mediaEventsHelper.BufferingStarted += value;
			}
			remove
			{
				this.VerifyAPI();
				this._mediaEventsHelper.BufferingStarted -= value;
			}
		}

		// Token: 0x140001C6 RID: 454
		// (add) Token: 0x0600429E RID: 17054 RVA: 0x001691BD File Offset: 0x001677BD
		// (remove) Token: 0x0600429F RID: 17055 RVA: 0x001691D1 File Offset: 0x001677D1
		internal event EventHandler BufferingEnded
		{
			add
			{
				this.VerifyAPI();
				this._mediaEventsHelper.BufferingEnded += value;
			}
			remove
			{
				this.VerifyAPI();
				this._mediaEventsHelper.BufferingEnded -= value;
			}
		}

		// Token: 0x140001C7 RID: 455
		// (add) Token: 0x060042A0 RID: 17056 RVA: 0x001691E5 File Offset: 0x001677E5
		// (remove) Token: 0x060042A1 RID: 17057 RVA: 0x001691F9 File Offset: 0x001677F9
		internal event EventHandler<MediaScriptCommandEventArgs> ScriptCommand
		{
			add
			{
				this.VerifyAPI();
				this._mediaEventsHelper.ScriptCommand += value;
			}
			remove
			{
				this.VerifyAPI();
				this._mediaEventsHelper.ScriptCommand -= value;
			}
		}

		// Token: 0x140001C8 RID: 456
		// (add) Token: 0x060042A2 RID: 17058 RVA: 0x0016920D File Offset: 0x0016780D
		// (remove) Token: 0x060042A3 RID: 17059 RVA: 0x00169221 File Offset: 0x00167821
		internal event EventHandler NewFrame
		{
			add
			{
				this.VerifyAPI();
				this._newFrameHelper.AddEvent(value);
			}
			remove
			{
				this.VerifyAPI();
				this._newFrameHelper.RemoveEvent(value);
			}
		}

		// Token: 0x17000E87 RID: 3719
		// (get) Token: 0x060042A4 RID: 17060 RVA: 0x00169235 File Offset: 0x00167835
		internal MediaClock Clock
		{
			get
			{
				this.VerifyAPI();
				return this._mediaClock;
			}
		}

		// Token: 0x060042A5 RID: 17061 RVA: 0x00169244 File Offset: 0x00167844
		internal void SetClock(MediaClock clock, MediaPlayer player)
		{
			this.VerifyAPI();
			MediaClock mediaClock = this._mediaClock;
			if (mediaClock != clock)
			{
				this._mediaClock = clock;
				if (mediaClock != null)
				{
					mediaClock.Player = null;
				}
				if (clock != null)
				{
					clock.Player = player;
				}
				if (clock == null)
				{
					this.Open(null);
				}
			}
		}

		// Token: 0x060042A6 RID: 17062 RVA: 0x00169289 File Offset: 0x00167889
		internal void Open(Uri source)
		{
			this.VerifyAPI();
			this.VerifyNotControlledByClock();
			this.SetSource(source);
			this.SetPosition(TimeSpan.Zero);
		}

		// Token: 0x060042A7 RID: 17063 RVA: 0x001692A9 File Offset: 0x001678A9
		internal void Play()
		{
			this.VerifyAPI();
			this.VerifyNotControlledByClock();
			this._paused = false;
			this.PrivateSpeedRatio = this.SpeedRatio;
		}

		// Token: 0x060042A8 RID: 17064 RVA: 0x001692CA File Offset: 0x001678CA
		internal void Pause()
		{
			this.VerifyAPI();
			this.VerifyNotControlledByClock();
			this._paused = true;
			this.PrivateSpeedRatio = 0.0;
		}

		// Token: 0x060042A9 RID: 17065 RVA: 0x001692EE File Offset: 0x001678EE
		internal void Stop()
		{
			this.VerifyAPI();
			this.VerifyNotControlledByClock();
			this.Pause();
			this.Position = TimeSpan.FromTicks(0L);
		}

		// Token: 0x060042AA RID: 17066 RVA: 0x0016930F File Offset: 0x0016790F
		internal void Close()
		{
			this.VerifyAPI();
			this.VerifyNotControlledByClock();
			HRESULT.Check(MILMedia.Close(this._nativeMedia));
			this.SetClock(null, null);
			this.Init();
		}

		// Token: 0x060042AB RID: 17067 RVA: 0x0016933B File Offset: 0x0016793B
		internal void SendCommandMedia(DUCE.Channel channel, DUCE.ResourceHandle handle, bool notifyUceDirectly)
		{
			this.SendMediaPlayerCommand(channel, handle, notifyUceDirectly);
			if (!notifyUceDirectly)
			{
				this.NeedUIFrameUpdate();
			}
		}

		// Token: 0x060042AC RID: 17068 RVA: 0x0016934F File Offset: 0x0016794F
		private void NeedUIFrameUpdate()
		{
			this.VerifyAPI();
			HRESULT.Check(MILMedia.NeedUIFrameUpdate(this._nativeMedia));
		}

		// Token: 0x060042AD RID: 17069 RVA: 0x00169368 File Offset: 0x00167968
		private void CreateMedia(MediaPlayer mediaPlayer)
		{
			SafeMILHandle pEventProxy = null;
			MediaEventsHelper.CreateMediaEventsHelper(mediaPlayer, out this._mediaEventsHelper, out pEventProxy);
			try
			{
				using (FactoryMaker factoryMaker = new FactoryMaker())
				{
					HRESULT.Check(UnsafeNativeMethods.MILFactory2.CreateMediaPlayer(factoryMaker.FactoryPtr, pEventProxy, true, out this._nativeMedia));
				}
			}
			catch
			{
				if (this._nativeMedia != null && !this._nativeMedia.IsInvalid)
				{
					this._nativeMedia.Close();
				}
				throw;
			}
			this._helper = new MediaPlayerState.Helper(this._nativeMedia);
			AppDomain.CurrentDomain.ProcessExit += this._helper.ProcessExitHandler;
		}

		// Token: 0x060042AE RID: 17070 RVA: 0x0016941C File Offset: 0x00167A1C
		private void OpenMedia(Uri source)
		{
			if (source != null && source.IsAbsoluteUri && source.Scheme == PackUriHelper.UriSchemePack)
			{
				try
				{
					source = BaseUriHelper.ConvertPackUriToAbsoluteExternallyVisibleUri(source);
				}
				catch (InvalidOperationException)
				{
					source = null;
					this._mediaEventsHelper.RaiseMediaFailed(new NotSupportedException(SR.Get("Media_PackURIsAreNotSupported", null)));
				}
			}
			string src;
			if (source != null)
			{
				Uri baseDirectory = SecurityHelper.GetBaseDirectory(AppDomain.CurrentDomain);
				Uri absoluteUri = this.ResolveUri(source, baseDirectory);
				src = this.DemandPermissions(absoluteUri);
			}
			else
			{
				src = null;
			}
			HRESULT.Check(MILMedia.Open(this._nativeMedia, src));
		}

		// Token: 0x060042AF RID: 17071 RVA: 0x001694C4 File Offset: 0x00167AC4
		private Uri ResolveUri(Uri uri, Uri appBase)
		{
			if (uri.IsAbsoluteUri)
			{
				return uri;
			}
			return new Uri(appBase, uri);
		}

		// Token: 0x060042B0 RID: 17072 RVA: 0x001694D8 File Offset: 0x00167AD8
		private string DemandPermissions(Uri absoluteUri)
		{
			string result = BindUriHelper.UriToString(absoluteUri);
			if (SecurityHelper.MapUrlToZoneWrapper(absoluteUri) == 0 && absoluteUri.IsFile)
			{
				result = absoluteUri.LocalPath;
			}
			return result;
		}

		// Token: 0x060042B1 RID: 17073 RVA: 0x00169504 File Offset: 0x00167B04
		internal void SetPosition(TimeSpan value)
		{
			this.VerifyAPI();
			HRESULT.Check(MILMedia.SetPosition(this._nativeMedia, value.Ticks));
		}

		// Token: 0x060042B2 RID: 17074 RVA: 0x00169524 File Offset: 0x00167B24
		private TimeSpan GetPosition()
		{
			this.VerifyAPI();
			long value = 0L;
			HRESULT.Check(MILMedia.GetPosition(this._nativeMedia, ref value));
			return TimeSpan.FromTicks(value);
		}

		// Token: 0x17000E88 RID: 3720
		// (set) Token: 0x060042B3 RID: 17075 RVA: 0x00169552 File Offset: 0x00167B52
		private double PrivateSpeedRatio
		{
			set
			{
				this.VerifyAPI();
				if (double.IsNaN(value))
				{
					throw new ArgumentException(SR.Get("ParameterValueCannotBeNaN"), "value");
				}
				HRESULT.Check(MILMedia.SetRate(this._nativeMedia, value));
			}
		}

		// Token: 0x060042B4 RID: 17076 RVA: 0x00169588 File Offset: 0x00167B88
		internal void SetSpeedRatio(double value)
		{
			this._speedRatio = value;
			if (!this._paused || this._mediaClock != null)
			{
				this.PrivateSpeedRatio = this._speedRatio;
			}
		}

		// Token: 0x060042B5 RID: 17077 RVA: 0x001695AD File Offset: 0x00167BAD
		internal void SetSource(Uri source)
		{
			if (source != this._sourceUri)
			{
				this.OpenMedia(source);
				this._sourceUri = source;
			}
		}

		// Token: 0x060042B6 RID: 17078 RVA: 0x001695CB File Offset: 0x00167BCB
		private void VerifyAPI()
		{
			this._dispatcher.VerifyAccess();
			if (this._nativeMedia == null || this._nativeMedia.IsInvalid)
			{
				throw new NotSupportedException(SR.Get("Image_BadVersion"));
			}
		}

		// Token: 0x060042B7 RID: 17079 RVA: 0x001695FD File Offset: 0x00167BFD
		private void VerifyNotControlledByClock()
		{
			if (this.Clock != null)
			{
				throw new InvalidOperationException(SR.Get("Media_NotAllowedWhileTimingEngineInControl"));
			}
		}

		// Token: 0x060042B8 RID: 17080 RVA: 0x00169617 File Offset: 0x00167C17
		private void SendMediaPlayerCommand(DUCE.Channel channel, DUCE.ResourceHandle handle, bool notifyUceDirectly)
		{
			UnsafeNativeMethods.MILUnknown.AddRef(this._nativeMedia);
			channel.SendCommandMedia(handle, this._nativeMedia, notifyUceDirectly);
		}

		// Token: 0x060042B9 RID: 17081 RVA: 0x00169633 File Offset: 0x00167C33
		private void OnNewFrame(object sender, EventArgs args)
		{
			this._newFrameHelper.InvokeEvents(sender, args);
		}

		// Token: 0x060042BA RID: 17082 RVA: 0x00169642 File Offset: 0x00167C42
		private void OnMediaOpened(object sender, EventArgs args)
		{
			this._mediaOpenedHelper.InvokeEvents(sender, args);
		}

		// Token: 0x040029F0 RID: 10736
		private double _volume;

		// Token: 0x040029F1 RID: 10737
		private double _balance;

		// Token: 0x040029F2 RID: 10738
		private bool _muted;

		// Token: 0x040029F3 RID: 10739
		private bool _scrubbingEnabled;

		// Token: 0x040029F4 RID: 10740
		private SafeMediaHandle _nativeMedia;

		// Token: 0x040029F5 RID: 10741
		private MediaEventsHelper _mediaEventsHelper;

		// Token: 0x040029F6 RID: 10742
		private const double DEFAULT_VOLUME = 0.5;

		// Token: 0x040029F7 RID: 10743
		private const double DEFAULT_BALANCE = 0.0;

		// Token: 0x040029F8 RID: 10744
		private double _speedRatio;

		// Token: 0x040029F9 RID: 10745
		private bool _paused;

		// Token: 0x040029FA RID: 10746
		private Uri _sourceUri;

		// Token: 0x040029FB RID: 10747
		private MediaClock _mediaClock;

		// Token: 0x040029FC RID: 10748
		private Dispatcher _dispatcher;

		// Token: 0x040029FD RID: 10749
		private UniqueEventHelper _newFrameHelper = new UniqueEventHelper();

		// Token: 0x040029FE RID: 10750
		private UniqueEventHelper _mediaOpenedHelper = new UniqueEventHelper();

		// Token: 0x040029FF RID: 10751
		private const float _defaultDevicePixelsPerInch = 96f;

		// Token: 0x04002A00 RID: 10752
		private MediaPlayerState.Helper _helper;

		// Token: 0x02000682 RID: 1666
		private class Helper
		{
			// Token: 0x060042BC RID: 17084 RVA: 0x00169651 File Offset: 0x00167C51
			internal Helper(SafeMediaHandle nativeMedia)
			{
				this._nativeMedia = new WeakReference(nativeMedia);
			}

			// Token: 0x060042BD RID: 17085 RVA: 0x00169668 File Offset: 0x00167C68
			internal void ProcessExitHandler(object sender, EventArgs args)
			{
				SafeMediaHandle safeMediaHandle = (SafeMediaHandle)this._nativeMedia.Target;
				if (safeMediaHandle != null)
				{
					MILMedia.ProcessExitHandler(safeMediaHandle);
				}
			}

			// Token: 0x04002A02 RID: 10754
			private WeakReference _nativeMedia;
		}
	}
}
