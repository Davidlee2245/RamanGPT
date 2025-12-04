using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using System.Windows.Threading;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Utility;
using MS.Win32;
using MS.Win32.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x020003FD RID: 1021
	internal class MediaContext : DispatcherObject, IDisposable, IClock
	{
		// Token: 0x06002B0F RID: 11023 RVA: 0x00119E18 File Offset: 0x00118418
		static MediaContext()
		{
			SafeNativeMethods.QueryPerformanceFrequency(out MediaContext._perfCounterFreq);
			long num;
			if (MediaContext.IsClockSupported)
			{
				SafeNativeMethods.QueryPerformanceCounter(out num);
			}
			else
			{
				num = 0L;
			}
			EventTrace.EasyTraceEvent(EventTrace.Keyword.KeywordGraphics, EventTrace.Event.WClientQPCFrequency, MediaContext._perfCounterFreq, num);
		}

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x06002B10 RID: 11024 RVA: 0x00119E82 File Offset: 0x00118482
		internal static bool IsClockSupported
		{
			get
			{
				return MediaContext._perfCounterFreq != 0L;
			}
		}

		// Token: 0x06002B11 RID: 11025 RVA: 0x00119E8D File Offset: 0x0011848D
		private static long CountsToTicks(long counts)
		{
			return 10000000L * (counts / MediaContext._perfCounterFreq) + 10000000L * (counts % MediaContext._perfCounterFreq) / MediaContext._perfCounterFreq;
		}

		// Token: 0x06002B12 RID: 11026 RVA: 0x00119EB2 File Offset: 0x001184B2
		private static long TicksToCounts(long ticks)
		{
			return MediaContext._perfCounterFreq * (ticks / 10000000L) + MediaContext._perfCounterFreq * (ticks % 10000000L) / 10000000L;
		}

		// Token: 0x06002B13 RID: 11027 RVA: 0x00119ED8 File Offset: 0x001184D8
		private static bool IsPrime(int number)
		{
			if ((number & 1) == 0)
			{
				return false;
			}
			int num = (int)Math.Sqrt((double)number);
			for (int i = 3; i <= num; i += 2)
			{
				if (number % i == 0)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002B14 RID: 11028 RVA: 0x00119F09 File Offset: 0x00118509
		private static int FindNextPrime(int number)
		{
			while (!MediaContext.IsPrime(++number))
			{
			}
			return number;
		}

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x06002B15 RID: 11029 RVA: 0x00119F19 File Offset: 0x00118519
		internal static bool ShouldRenderEvenWhenNoDisplayDevicesAreAvailable { get; } = (!Environment.UserInteractive) ? (!CoreAppContextSwitches.ShouldNotRenderInNonInteractiveWindowStation) : CoreAppContextSwitches.ShouldRenderEvenWhenNoDisplayDevicesAreAvailable;

		// Token: 0x06002B16 RID: 11030 RVA: 0x00119F20 File Offset: 0x00118520
		internal MediaContext(Dispatcher dispatcher)
		{
			if (MediaContext.IsClockSupported)
			{
				SafeNativeMethods.QueryPerformanceCounter(out this._lastPresentationTime);
				this._estimatedNextPresentationTime = TimeSpan.FromTicks(MediaContext.CountsToTicks(this._lastPresentationTime));
			}
			this._contextGuid = Guid.NewGuid();
			this._registeredICompositionTargets = new Dictionary<ICompositionTarget, object>();
			this._renderModeMessage = new DispatcherOperationCallback(this.InvalidateRenderMode);
			this._notificationWindow = new MediaContextNotificationWindow(this);
			if (MediaSystem.Startup(this))
			{
				this._isConnected = MediaSystem.ConnectChannels(this);
			}
			this._destroyHandler = new EventHandler(this.OnDestroyContext);
			base.Dispatcher.ShutdownFinished += this._destroyHandler;
			this._renderMessage = new DispatcherOperationCallback(this.RenderMessageHandler);
			this._animRenderMessage = new DispatcherOperationCallback(this.AnimatedRenderMessageHandler);
			this._inputMarkerMessage = new DispatcherOperationCallback(this.InputMarkerMessageHandler);
			dispatcher.Reserved0 = this;
			this._timeManager = new TimeManager();
			this._timeManager.Start();
			this._timeManager.NeedTickSooner += this.OnNeedTickSooner;
			this._promoteRenderOpToInput = new DispatcherTimer(DispatcherPriority.Render);
			this._promoteRenderOpToInput.Tick += this.PromoteRenderOpToInput;
			this._promoteRenderOpToRender = new DispatcherTimer(DispatcherPriority.Render);
			this._promoteRenderOpToRender.Tick += this.PromoteRenderOpToRender;
			this._estimatedNextVSyncTimer = new DispatcherTimer(DispatcherPriority.Render);
			this._estimatedNextVSyncTimer.Tick += this.EstimatedNextVSyncTimeExpired;
			this._commitPendingAfterRender = false;
		}

		// Token: 0x06002B17 RID: 11031 RVA: 0x0011A0C8 File Offset: 0x001186C8
		internal void NotifySyncChannelMessage(DUCE.Channel channel)
		{
			DUCE.MilMessage.Message message;
			while (channel.PeekNextMessage(out message))
			{
				switch (message.Type)
				{
				case DUCE.MilMessage.Type.Caps:
				case DUCE.MilMessage.Type.SyncModeStatus:
				case DUCE.MilMessage.Type.Presented:
					continue;
				case DUCE.MilMessage.Type.PartitionIsZombie:
					this._channelManager.RemoveSyncChannels();
					this.NotifyPartitionIsZombie(message.HRESULTFailure.HRESULTFailureCode);
					continue;
				}
				this.HandleInvalidPacketNotification();
			}
		}

		// Token: 0x06002B18 RID: 11032 RVA: 0x0011A134 File Offset: 0x00118734
		internal void NotifyChannelMessage()
		{
			if (this.Channel != null)
			{
				DUCE.MilMessage.Message message;
				while (this.Channel.PeekNextMessage(out message))
				{
					DUCE.MilMessage.Type type = message.Type;
					switch (type)
					{
					case DUCE.MilMessage.Type.Caps:
						this.NotifySetCaps(message.Caps.Caps);
						continue;
					case (DUCE.MilMessage.Type)5:
					case (DUCE.MilMessage.Type)7:
					case (DUCE.MilMessage.Type)8:
						break;
					case DUCE.MilMessage.Type.PartitionIsZombie:
						this.NotifyPartitionIsZombie(message.HRESULTFailure.HRESULTFailureCode);
						continue;
					case DUCE.MilMessage.Type.SyncModeStatus:
						this.NotifySyncModeStatus(message.SyncModeStatus.Enabled);
						continue;
					case DUCE.MilMessage.Type.Presented:
						this.NotifyPresented(message.Presented.PresentationResults, message.Presented.PresentationTime, message.Presented.RefreshRate);
						continue;
					default:
						if (type == DUCE.MilMessage.Type.BadPixelShader)
						{
							this.NotifyBadPixelShader();
							continue;
						}
						break;
					}
					this.HandleInvalidPacketNotification();
				}
			}
		}

		// Token: 0x06002B19 RID: 11033 RVA: 0x0011A205 File Offset: 0x00118805
		internal void PostInvalidateRenderMode()
		{
			base.Dispatcher.BeginInvoke(DispatcherPriority.Normal, this._renderModeMessage, null);
		}

		// Token: 0x06002B1A RID: 11034 RVA: 0x0011A21C File Offset: 0x0011881C
		private object InvalidateRenderMode(object dontCare)
		{
			foreach (ICompositionTarget compositionTarget in this._registeredICompositionTargets.Keys)
			{
				HwndTarget hwndTarget = compositionTarget as HwndTarget;
				if (hwndTarget != null)
				{
					hwndTarget.InvalidateRenderMode();
				}
			}
			return null;
		}

		// Token: 0x06002B1B RID: 11035 RVA: 0x0011A27C File Offset: 0x0011887C
		private void NotifySetCaps(MilGraphicsAccelerationCaps caps)
		{
			this.PixelShaderVersion = caps.PixelShaderVersion;
			this.MaxPixelShader30InstructionSlots = caps.MaxPixelShader30InstructionSlots;
			this.HasSSE2Support = Convert.ToBoolean(caps.HasSSE2Support);
			this.MaxTextureSize = new Size(caps.MaxTextureWidth, caps.MaxTextureHeight);
			int tierValue = caps.TierValue;
			if (this._tier != tierValue)
			{
				this._tier = tierValue;
				if (this.TierChanged != null)
				{
					this.TierChanged(null, null);
				}
			}
		}

		// Token: 0x14000174 RID: 372
		// (add) Token: 0x06002B1C RID: 11036 RVA: 0x0011A2FC File Offset: 0x001188FC
		// (remove) Token: 0x06002B1D RID: 11037 RVA: 0x0011A334 File Offset: 0x00118934
		internal event EventHandler InvalidPixelShaderEncountered;

		// Token: 0x06002B1E RID: 11038 RVA: 0x0011A369 File Offset: 0x00118969
		private void NotifyBadPixelShader()
		{
			if (this.InvalidPixelShaderEncountered != null)
			{
				this.InvalidPixelShaderEncountered(null, null);
				return;
			}
			throw new InvalidOperationException(SR.Get("MediaContext_NoBadShaderHandler"));
		}

		// Token: 0x06002B1F RID: 11039 RVA: 0x0011A390 File Offset: 0x00118990
		private void NotifyPartitionIsZombie(int failureCode)
		{
			if (failureCode == -2147024882)
			{
				throw new OutOfMemoryException();
			}
			if (failureCode != -2005532292)
			{
				throw new InvalidOperationException(SR.Get("MediaContext_RenderThreadError"));
			}
			throw new OutOfMemoryException(SR.Get("MediaContext_OutOfVideoMemory"));
		}

		// Token: 0x06002B20 RID: 11040 RVA: 0x00087B63 File Offset: 0x00086163
		private void HandleInvalidPacketNotification()
		{
		}

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x06002B21 RID: 11041 RVA: 0x0011A3C9 File Offset: 0x001189C9
		internal int Tier
		{
			get
			{
				return this._tier;
			}
		}

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x06002B22 RID: 11042 RVA: 0x0011A3D1 File Offset: 0x001189D1
		// (set) Token: 0x06002B23 RID: 11043 RVA: 0x0011A3D9 File Offset: 0x001189D9
		internal uint PixelShaderVersion { get; private set; }

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x06002B24 RID: 11044 RVA: 0x0011A3E2 File Offset: 0x001189E2
		// (set) Token: 0x06002B25 RID: 11045 RVA: 0x0011A3EA File Offset: 0x001189EA
		internal uint MaxPixelShader30InstructionSlots { get; private set; }

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x06002B26 RID: 11046 RVA: 0x0011A3F3 File Offset: 0x001189F3
		// (set) Token: 0x06002B27 RID: 11047 RVA: 0x0011A3FB File Offset: 0x001189FB
		internal bool HasSSE2Support { get; private set; }

		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x06002B28 RID: 11048 RVA: 0x0011A404 File Offset: 0x00118A04
		// (set) Token: 0x06002B29 RID: 11049 RVA: 0x0011A40C File Offset: 0x00118A0C
		internal Size MaxTextureSize { get; private set; }

		// Token: 0x14000175 RID: 373
		// (add) Token: 0x06002B2A RID: 11050 RVA: 0x0011A418 File Offset: 0x00118A18
		// (remove) Token: 0x06002B2B RID: 11051 RVA: 0x0011A450 File Offset: 0x00118A50
		internal event EventHandler TierChanged;

		// Token: 0x06002B2C RID: 11052 RVA: 0x0011A488 File Offset: 0x00118A88
		private unsafe void RequestTier(DUCE.Channel channel)
		{
			DUCE.MILCMD_CHANNEL_REQUESTTIER milcmd_CHANNEL_REQUESTTIER;
			milcmd_CHANNEL_REQUESTTIER.Type = MILCMD.MilCmdChannelRequestTier;
			milcmd_CHANNEL_REQUESTTIER.ReturnCommonMinimum = 0U;
			channel.SendCommand((byte*)(&milcmd_CHANNEL_REQUESTTIER), sizeof(DUCE.MILCMD_CHANNEL_REQUESTTIER));
		}

		// Token: 0x06002B2D RID: 11053 RVA: 0x0011A4B4 File Offset: 0x00118AB4
		private void ScheduleNextRenderOp(TimeSpan minimumDelay)
		{
			if (!this._isDisconnecting && !this._needToCommitChannel)
			{
				TimeSpan timeSpan = TimeSpan.Zero;
				if (this.Rendering == null)
				{
					timeSpan = this._timeManager.GetNextTickNeeded();
				}
				if (timeSpan >= TimeSpan.Zero)
				{
					timeSpan = TimeSpan.FromTicks(Math.Max(timeSpan.Ticks, minimumDelay.Ticks));
					this.EnterInterlockedPresentation();
				}
				else
				{
					this.LeaveInterlockedPresentation();
				}
				if (timeSpan > TimeSpan.FromSeconds(1.0))
				{
					if (this._currentRenderOp == null)
					{
						this._currentRenderOp = base.Dispatcher.BeginInvoke(DispatcherPriority.Inactive, this._animRenderMessage, null);
						this._promoteRenderOpToRender.Interval = timeSpan;
						this._promoteRenderOpToRender.Start();
					}
				}
				else if (timeSpan > TimeSpan.Zero)
				{
					if (this._currentRenderOp == null)
					{
						this._currentRenderOp = base.Dispatcher.BeginInvoke(DispatcherPriority.Inactive, this._animRenderMessage, null);
						this._promoteRenderOpToInput.Interval = timeSpan;
						this._promoteRenderOpToInput.Start();
						this._promoteRenderOpToRender.Interval = TimeSpan.FromSeconds(1.0);
						this._promoteRenderOpToRender.Start();
					}
				}
				else if (timeSpan == TimeSpan.Zero)
				{
					DispatcherPriority priority = DispatcherPriority.Render;
					if (this._inputMarkerOp == null)
					{
						this._inputMarkerOp = base.Dispatcher.BeginInvoke(DispatcherPriority.Input, this._inputMarkerMessage, null);
						this._lastInputMarkerTime = MediaContext.CurrentTicks;
					}
					else if (MediaContext.CurrentTicks - this._lastInputMarkerTime > 5000000L)
					{
						priority = DispatcherPriority.Input;
					}
					if (this._currentRenderOp == null)
					{
						this._currentRenderOp = base.Dispatcher.BeginInvoke(priority, this._animRenderMessage, null);
					}
					else
					{
						this._currentRenderOp.Priority = priority;
					}
					this._promoteRenderOpToInput.Stop();
					this._promoteRenderOpToRender.Stop();
				}
				EventTrace.EasyTraceEvent(EventTrace.Keyword.KeywordGraphics, EventTrace.Event.WClientScheduleRender, timeSpan.TotalMilliseconds);
			}
		}

		// Token: 0x06002B2E RID: 11054 RVA: 0x0011A6A4 File Offset: 0x00118CA4
		private void CommitChannelAfterNextVSync()
		{
			if (this._animationRenderRate != 0)
			{
				long currentTicks = MediaContext.CurrentTicks;
				long num = currentTicks + this.TicksUntilNextVsync(currentTicks) + 10000L;
				this._estimatedNextVSyncTimer.Interval = TimeSpan.FromTicks(num - currentTicks);
				this._estimatedNextVSyncTimer.Tag = num;
			}
			else
			{
				this._estimatedNextVSyncTimer.Interval = TimeSpan.FromMilliseconds(17.0);
			}
			this._estimatedNextVSyncTimer.Start();
			this._interlockState = MediaContext.InterlockState.WaitingForNextFrame;
			this._lastPresentationResults = MIL_PRESENTATION_RESULTS.MIL_PRESENTATION_NOPRESENT;
		}

		// Token: 0x06002B2F RID: 11055 RVA: 0x0011A728 File Offset: 0x00118D28
		private void NotifyPresented(MIL_PRESENTATION_RESULTS presentationResults, long presentationTime, int displayRefreshRate)
		{
			if (this.InterlockIsEnabled)
			{
				TimeSpan minimumDelay = TimeSpan.Zero;
				this._lastPresentationResults = presentationResults;
				this._interlockState = MediaContext.InterlockState.Idle;
				switch (presentationResults)
				{
				case MIL_PRESENTATION_RESULTS.MIL_PRESENTATION_VSYNC:
					if (displayRefreshRate != this._displayRefreshRate)
					{
						this._displayRefreshRate = displayRefreshRate;
						this._adjustedRefreshRate = MediaContext.FindNextPrime(displayRefreshRate + 5);
					}
					this._animationRenderRate = Math.Max(this._adjustedRefreshRate, this._timeManager.GetMaxDesiredFrameRate());
					this._lastPresentationTime = presentationTime;
					break;
				case MIL_PRESENTATION_RESULTS.MIL_PRESENTATION_NOPRESENT:
					this.CommitChannelAfterNextVSync();
					break;
				case MIL_PRESENTATION_RESULTS.MIL_PRESENTATION_VSYNC_UNSUPPORTED:
					minimumDelay = this._timeDelay;
					break;
				case MIL_PRESENTATION_RESULTS.MIL_PRESENTATION_DWM:
					this._animationRenderRate = displayRefreshRate;
					this._lastPresentationTime = presentationTime;
					break;
				}
				this._animationRenderRate = Math.Min(this._animationRenderRate, 1000);
				EventTrace.EasyTraceEvent(EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordGraphics, EventTrace.Event.WClientUceNotifyPresent, this._lastPresentationTime, (long)presentationResults);
				if (presentationResults == MIL_PRESENTATION_RESULTS.MIL_PRESENTATION_NOPRESENT)
				{
					return;
				}
				this._estimatedNextVSyncTimer.Stop();
				if (!this.InterlockIsWaiting && this._needToCommitChannel)
				{
					if (this.HasCommittedThisVBlankInterval)
					{
						this.CommitChannelAfterNextVSync();
						return;
					}
					this.CommitChannel();
				}
				this.ScheduleNextRenderOp(minimumDelay);
			}
		}

		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x06002B30 RID: 11056 RVA: 0x0011A841 File Offset: 0x00118E41
		private bool HasCommittedThisVBlankInterval
		{
			get
			{
				return this._animationRenderRate != 0 && (MediaContext.CurrentTicks - this._lastCommitTime < this.RefreshPeriod && this._lastCommitTime > MediaContext.CountsToTicks(this._lastPresentationTime));
			}
		}

		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x06002B31 RID: 11057 RVA: 0x0011A878 File Offset: 0x00118E78
		internal static long CurrentTicks
		{
			get
			{
				long counts;
				SafeNativeMethods.QueryPerformanceCounter(out counts);
				return MediaContext.CountsToTicks(counts);
			}
		}

		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x06002B32 RID: 11058 RVA: 0x0011A892 File Offset: 0x00118E92
		private long RefreshPeriod
		{
			get
			{
				return 10000000L / (long)this._animationRenderRate;
			}
		}

		// Token: 0x06002B33 RID: 11059 RVA: 0x0011A8A2 File Offset: 0x00118EA2
		private long TicksSinceLastPresent(long currentTime)
		{
			return currentTime - MediaContext.CountsToTicks(this._lastPresentationTime);
		}

		// Token: 0x06002B34 RID: 11060 RVA: 0x0011A8B1 File Offset: 0x00118EB1
		private long TicksSinceLastVsync(long currentTime)
		{
			return this.TicksSinceLastPresent(currentTime) % this.RefreshPeriod;
		}

		// Token: 0x06002B35 RID: 11061 RVA: 0x0011A8C1 File Offset: 0x00118EC1
		private long TicksUntilNextVsync(long currentTime)
		{
			return this.RefreshPeriod - this.TicksSinceLastVsync(currentTime);
		}

		// Token: 0x06002B36 RID: 11062 RVA: 0x0011A8D4 File Offset: 0x00118ED4
		private void NotifySyncModeStatus(int enabledResult)
		{
			if (this._interlockState == MediaContext.InterlockState.RequestedStart)
			{
				if (enabledResult >= 0)
				{
					this._interlockState = MediaContext.InterlockState.Idle;
					if (this.Channel != null)
					{
						if (this.CommittingBatch != null)
						{
							this.CommittingBatch(this.Channel, new EventArgs());
						}
						this.Channel.SyncFlush();
						return;
					}
				}
				else
				{
					this._interlockState = MediaContext.InterlockState.Disabled;
				}
			}
		}

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x06002B37 RID: 11063 RVA: 0x0011A930 File Offset: 0x00118F30
		TimeSpan IClock.CurrentTime
		{
			get
			{
				long counts;
				SafeNativeMethods.QueryPerformanceCounter(out counts);
				long num = MediaContext.CountsToTicks(counts);
				if (this._interlockState != MediaContext.InterlockState.Disabled)
				{
					if (this._animationRenderRate != 0 && this._lastPresentationResults != MIL_PRESENTATION_RESULTS.MIL_PRESENTATION_VSYNC_UNSUPPORTED)
					{
						this._averagePresentationInterval = this.RefreshPeriod;
						long num2 = 0L;
						if (this.InterlockIsWaiting)
						{
							num2 = 1L;
						}
						long num3 = num + this.TicksUntilNextVsync(num) + num2 * this.RefreshPeriod;
						if ((num3 - this._estimatedNextPresentationTime.Ticks) * (long)this._animationRenderRate > TimeSpan.FromMilliseconds(500.0).Ticks)
						{
							this._estimatedNextPresentationTime = TimeSpan.FromTicks(num3);
						}
					}
					else
					{
						this._estimatedNextPresentationTime = TimeSpan.FromTicks(num);
					}
				}
				else
				{
					this._estimatedNextPresentationTime = TimeSpan.FromTicks(num);
				}
				return this._estimatedNextPresentationTime;
			}
		}

		// Token: 0x06002B38 RID: 11064 RVA: 0x0011A9F0 File Offset: 0x00118FF0
		internal void CreateChannels()
		{
			this._channelManager.CreateChannels();
			DUCE.NotifyPolicyChangeForNonInteractiveMode(MediaContext.ShouldRenderEvenWhenNoDisplayDevicesAreAvailable, this.Channel);
			this.HookNotifications();
			this._uceEtwEvent.CreateOrAddRefOnChannel(this, this.Channel, DUCE.ResourceType.TYPE_ETWEVENTRESOURCE);
			this.RequestTier(this.Channel);
			this.Channel.CloseBatch();
			this.Channel.Commit();
			this.CompleteRender();
			this.NotifyChannelMessage();
		}

		// Token: 0x06002B39 RID: 11065 RVA: 0x0011AA61 File Offset: 0x00119061
		private void RemoveChannels()
		{
			if (this.Channel != null)
			{
				this._uceEtwEvent.ReleaseOnChannel(this.Channel);
				this.LeaveInterlockedPresentation();
			}
			this._channelManager.RemoveChannels();
		}

		// Token: 0x06002B3A RID: 11066 RVA: 0x0011AA90 File Offset: 0x00119090
		private unsafe void EnterInterlockedPresentation()
		{
			if (!this.InterlockIsEnabled && MediaSystem.AnimationSmoothing && this.Channel.MarshalType == ChannelMarshalType.ChannelMarshalTypeCrossThread && MediaContext.IsClockSupported)
			{
				DUCE.MILCMD_PARTITION_SETVBLANKSYNCMODE milcmd_PARTITION_SETVBLANKSYNCMODE;
				milcmd_PARTITION_SETVBLANKSYNCMODE.Type = MILCMD.MilCmdPartitionSetVBlankSyncMode;
				milcmd_PARTITION_SETVBLANKSYNCMODE.Enable = 1U;
				this.Channel.SendCommand((byte*)(&milcmd_PARTITION_SETVBLANKSYNCMODE), sizeof(DUCE.MILCMD_PARTITION_SETVBLANKSYNCMODE), true);
				this._interlockState = MediaContext.InterlockState.RequestedStart;
			}
		}

		// Token: 0x06002B3B RID: 11067 RVA: 0x0011AAF0 File Offset: 0x001190F0
		private unsafe void LeaveInterlockedPresentation()
		{
			bool flag = this._interlockState == MediaContext.InterlockState.Disabled;
			if (this._interlockState == MediaContext.InterlockState.WaitingForResponse)
			{
				this.CompleteRender();
			}
			this._estimatedNextVSyncTimer.Stop();
			if (!flag)
			{
				this._interlockState = MediaContext.InterlockState.Disabled;
				DUCE.MILCMD_PARTITION_SETVBLANKSYNCMODE milcmd_PARTITION_SETVBLANKSYNCMODE;
				milcmd_PARTITION_SETVBLANKSYNCMODE.Type = MILCMD.MilCmdPartitionSetVBlankSyncMode;
				milcmd_PARTITION_SETVBLANKSYNCMODE.Enable = 0U;
				this.Channel.SendCommand((byte*)(&milcmd_PARTITION_SETVBLANKSYNCMODE), sizeof(DUCE.MILCMD_PARTITION_SETVBLANKSYNCMODE), true);
				this._needToCommitChannel = true;
				this.CommitChannel();
			}
		}

		// Token: 0x06002B3C RID: 11068 RVA: 0x0011AB5B File Offset: 0x0011915B
		private void HookNotifications()
		{
			this._notificationWindow.SetAsChannelNotificationWindow();
			this.RegisterForNotifications(this.Channel);
		}

		// Token: 0x06002B3D RID: 11069 RVA: 0x0011AB74 File Offset: 0x00119174
		internal static MediaContext From(Dispatcher dispatcher)
		{
			MediaContext mediaContext = (MediaContext)dispatcher.Reserved0;
			if (mediaContext == null)
			{
				mediaContext = new MediaContext(dispatcher);
			}
			return mediaContext;
		}

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x06002B3E RID: 11070 RVA: 0x0011AB98 File Offset: 0x00119198
		internal static MediaContext CurrentMediaContext
		{
			get
			{
				return MediaContext.From(Dispatcher.CurrentDispatcher);
			}
		}

		// Token: 0x06002B3F RID: 11071 RVA: 0x0011ABA4 File Offset: 0x001191A4
		private void OnDestroyContext(object sender, EventArgs e)
		{
			this.Dispose();
		}

		// Token: 0x06002B40 RID: 11072 RVA: 0x0011ABAC File Offset: 0x001191AC
		public virtual void Dispose()
		{
			if (!this._isDisposed)
			{
				ICompositionTarget[] array = new ICompositionTarget[this._registeredICompositionTargets.Count];
				this._registeredICompositionTargets.Keys.CopyTo(array, 0);
				ICompositionTarget[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].Dispose();
				}
				this._registeredICompositionTargets = null;
				this._notificationWindow.Dispose();
				base.Dispatcher.ShutdownFinished -= this._destroyHandler;
				this._destroyHandler = null;
				this._timeManager.NeedTickSooner -= this.OnNeedTickSooner;
				this._timeManager.Stop();
				this._isDisposed = true;
				this.RemoveChannels();
				MediaSystem.Shutdown(this);
				this._timeManager = null;
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x06002B41 RID: 11073 RVA: 0x0011AC6B File Offset: 0x0011926B
		internal static void RegisterICompositionTarget(Dispatcher dispatcher, ICompositionTarget iv)
		{
			MediaContext.From(dispatcher).RegisterICompositionTargetInternal(iv);
		}

		// Token: 0x06002B42 RID: 11074 RVA: 0x0011AC7C File Offset: 0x0011927C
		private void RegisterICompositionTargetInternal(ICompositionTarget iv)
		{
			if (this.Channel != null)
			{
				DUCE.ChannelSet channelSet = (this._currentRenderingChannel == null) ? this.GetChannels() : this._currentRenderingChannel.Value;
				iv.AddRefOnChannel(channelSet.Channel, channelSet.OutOfBandChannel);
			}
			this._registeredICompositionTargets.Add(iv, null);
		}

		// Token: 0x06002B43 RID: 11075 RVA: 0x0011ACD1 File Offset: 0x001192D1
		internal static void UnregisterICompositionTarget(Dispatcher dispatcher, ICompositionTarget iv)
		{
			MediaContext.From(dispatcher).UnregisterICompositionTargetInternal(iv);
		}

		// Token: 0x06002B44 RID: 11076 RVA: 0x0011ACE0 File Offset: 0x001192E0
		private void UnregisterICompositionTargetInternal(ICompositionTarget iv)
		{
			if (this._isDisposed)
			{
				return;
			}
			if (this.Channel != null)
			{
				DUCE.ChannelSet channelSet = (this._currentRenderingChannel == null) ? this.GetChannels() : this._currentRenderingChannel.Value;
				iv.ReleaseOnChannel(channelSet.Channel, channelSet.OutOfBandChannel);
			}
			this._registeredICompositionTargets.Remove(iv);
		}

		// Token: 0x06002B45 RID: 11077 RVA: 0x0011AD3E File Offset: 0x0011933E
		internal void BeginInvokeOnRender(DispatcherOperationCallback callback, object arg)
		{
			if (this._invokeOnRenderCallbacks == null)
			{
				this._invokeOnRenderCallbacks = new FrugalObjectList<MediaContext.InvokeOnRenderCallback>();
			}
			this._invokeOnRenderCallbacks.Add(new MediaContext.InvokeOnRenderCallback(callback, arg));
			if (!this._isRendering)
			{
				this.PostRender();
			}
		}

		// Token: 0x06002B46 RID: 11078 RVA: 0x0011AD74 File Offset: 0x00119374
		[FriendAccessAllowed]
		internal LoadedOrUnloadedOperation AddLoadedOrUnloadedCallback(DispatcherOperationCallback callback, DependencyObject target)
		{
			LoadedOrUnloadedOperation loadedOrUnloadedOperation = new LoadedOrUnloadedOperation(callback, target);
			if (this._loadedOrUnloadedPendingOperations == null)
			{
				this._loadedOrUnloadedPendingOperations = new FrugalObjectList<LoadedOrUnloadedOperation>(1);
			}
			this._loadedOrUnloadedPendingOperations.Add(loadedOrUnloadedOperation);
			return loadedOrUnloadedOperation;
		}

		// Token: 0x06002B47 RID: 11079 RVA: 0x0011ADAC File Offset: 0x001193AC
		[FriendAccessAllowed]
		internal void RemoveLoadedOrUnloadedCallback(LoadedOrUnloadedOperation op)
		{
			op.Cancel();
			if (this._loadedOrUnloadedPendingOperations != null)
			{
				for (int i = 0; i < this._loadedOrUnloadedPendingOperations.Count; i++)
				{
					if (this._loadedOrUnloadedPendingOperations[i] == op)
					{
						this._loadedOrUnloadedPendingOperations.RemoveAt(i);
						return;
					}
				}
			}
		}

		// Token: 0x06002B48 RID: 11080 RVA: 0x0011ADFC File Offset: 0x001193FC
		internal void PostRender()
		{
			if (this._isDisposed)
			{
				return;
			}
			if (!this._isRendering)
			{
				EventTrace.EasyTraceEvent(EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordGraphics, EventTrace.Event.WClientPostRender);
				if (this._currentRenderOp != null)
				{
					this._currentRenderOp.Priority = DispatcherPriority.Render;
				}
				else
				{
					this._currentRenderOp = base.Dispatcher.BeginInvoke(DispatcherPriority.Render, this._renderMessage, null);
				}
				this._promoteRenderOpToInput.Stop();
				this._promoteRenderOpToRender.Stop();
			}
		}

		// Token: 0x06002B49 RID: 11081 RVA: 0x0011AE6E File Offset: 0x0011946E
		internal void Resize(ICompositionTarget resizedCompositionTarget)
		{
			if (this._currentRenderOp != null)
			{
				this._currentRenderOp.Abort();
				this._currentRenderOp = null;
			}
			this._promoteRenderOpToInput.Stop();
			this._promoteRenderOpToRender.Stop();
			this.RenderMessageHandler(resizedCompositionTarget);
		}

		// Token: 0x06002B4A RID: 11082 RVA: 0x0011AEAC File Offset: 0x001194AC
		private object RenderMessageHandler(object resizedCompositionTarget)
		{
			if (EventTrace.IsEnabled(EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordGraphics, EventTrace.Level.Info))
			{
				EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientRenderHandlerBegin, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordGraphics, EventTrace.Level.Info, PerfService.GetPerfElementID(this));
			}
			this.RenderMessageHandlerCore(resizedCompositionTarget);
			EventTrace.EasyTraceEvent(EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordGraphics, EventTrace.Event.WClientRenderHandlerEnd);
			return null;
		}

		// Token: 0x06002B4B RID: 11083 RVA: 0x0011AF00 File Offset: 0x00119500
		private object AnimatedRenderMessageHandler(object resizedCompositionTarget)
		{
			if (EventTrace.IsEnabled(EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordGraphics, EventTrace.Level.Info))
			{
				EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientAnimRenderHandlerBegin, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordGraphics, EventTrace.Level.Info, PerfService.GetPerfElementID(this));
			}
			this.RenderMessageHandlerCore(resizedCompositionTarget);
			EventTrace.EasyTraceEvent(EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordGraphics, EventTrace.Event.WClientAnimRenderHandlerEnd);
			return null;
		}

		// Token: 0x06002B4C RID: 11084 RVA: 0x0011AF52 File Offset: 0x00119552
		private object InputMarkerMessageHandler(object arg)
		{
			this._inputMarkerOp = null;
			return null;
		}

		// Token: 0x06002B4D RID: 11085 RVA: 0x0011AF5C File Offset: 0x0011955C
		private void RenderMessageHandlerCore(object resizedCompositionTarget)
		{
			if (this.Channel == null)
			{
				return;
			}
			this._isRendering = true;
			this._promoteRenderOpToInput.Stop();
			this._promoteRenderOpToRender.Stop();
			bool flag = true;
			try
			{
				int num = 0;
				for (;;)
				{
					num++;
					if (num > 153)
					{
						break;
					}
					this._timeManager.Tick();
					this._timeManager.LockTickTime();
					this.FireInvokeOnRenderCallbacks();
					if (this.Rendering != null && num == 1)
					{
						this.Rendering(base.Dispatcher, new RenderingEventArgs(this._timeManager.LastTickTime));
						this.FireInvokeOnRenderCallbacks();
					}
					if (!this._timeManager.IsDirty)
					{
						goto Block_7;
					}
				}
				throw new InvalidOperationException(SR.Get("MediaContext_InfiniteTickLoop"));
				Block_7:
				this._timeManager.UnlockTickTime();
				InputManager.UnsecureCurrent.InvalidateInputDevices();
				bool flag2 = !this.InterlockIsWaiting;
				this.Render((ICompositionTarget)resizedCompositionTarget);
				if (this._currentRenderOp != null)
				{
					this._currentRenderOp.Abort();
					this._currentRenderOp = null;
				}
				if (!this.InterlockIsEnabled)
				{
					this.ScheduleNextRenderOp(this._timeDelay);
				}
				else if (flag2)
				{
					this.ScheduleNextRenderOp(TimeSpan.Zero);
				}
				flag = false;
			}
			finally
			{
				if (flag && this._currentRenderOp != null)
				{
					this._currentRenderOp.Abort();
					this._currentRenderOp = null;
				}
				this._isRendering = false;
			}
		}

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x06002B4E RID: 11086 RVA: 0x0011B0B0 File Offset: 0x001196B0
		private int InvokeOnRenderCallbacksCount
		{
			get
			{
				if (this._invokeOnRenderCallbacks == null)
				{
					return 0;
				}
				return this._invokeOnRenderCallbacks.Count;
			}
		}

		// Token: 0x06002B4F RID: 11087 RVA: 0x0011B0C8 File Offset: 0x001196C8
		private void FireInvokeOnRenderCallbacks()
		{
			int num = 0;
			int invokeOnRenderCallbacksCount = this.InvokeOnRenderCallbacksCount;
			for (;;)
			{
				if (invokeOnRenderCallbacksCount <= 0)
				{
					this.FireLoadedPendingCallbacks();
					invokeOnRenderCallbacksCount = this.InvokeOnRenderCallbacksCount;
					if (invokeOnRenderCallbacksCount <= 0)
					{
						return;
					}
				}
				else
				{
					num++;
					if (num > 153)
					{
						break;
					}
					FrugalObjectList<MediaContext.InvokeOnRenderCallback> invokeOnRenderCallbacks = this._invokeOnRenderCallbacks;
					this._invokeOnRenderCallbacks = null;
					for (int i = 0; i < invokeOnRenderCallbacksCount; i++)
					{
						invokeOnRenderCallbacks[i].DoWork();
					}
					invokeOnRenderCallbacksCount = this.InvokeOnRenderCallbacksCount;
				}
			}
			throw new InvalidOperationException(SR.Get("MediaContext_InfiniteLayoutLoop"));
		}

		// Token: 0x06002B50 RID: 11088 RVA: 0x0011B140 File Offset: 0x00119740
		private void FireLoadedPendingCallbacks()
		{
			if (this._loadedOrUnloadedPendingOperations != null)
			{
				int count = this._loadedOrUnloadedPendingOperations.Count;
				if (count == 0)
				{
					return;
				}
				FrugalObjectList<LoadedOrUnloadedOperation> loadedOrUnloadedPendingOperations = this._loadedOrUnloadedPendingOperations;
				this._loadedOrUnloadedPendingOperations = null;
				for (int i = 0; i < count; i++)
				{
					loadedOrUnloadedPendingOperations[i].DoWork();
				}
			}
		}

		// Token: 0x06002B51 RID: 11089 RVA: 0x0011B18C File Offset: 0x0011978C
		private void Render(ICompositionTarget resizedCompositionTarget)
		{
			using (base.Dispatcher.DisableProcessing())
			{
				bool flag = false;
				uint num = (uint)Interlocked.Increment(ref MediaContext._contextRenderID);
				if (EventTrace.IsEnabled(EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordGraphics, EventTrace.Level.Info))
				{
					flag = true;
					DUCE.ETWEvent.RaiseEvent(this._uceEtwEvent.Handle, num, this.Channel);
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientMediaRenderBegin, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordGraphics, EventTrace.Level.Info, new object[]
					{
						num,
						MediaContext.TicksToCounts(this._estimatedNextPresentationTime.Ticks)
					});
				}
				foreach (ICompositionTarget compositionTarget in this._registeredICompositionTargets.Keys)
				{
					DUCE.ChannelSet channelSet;
					channelSet.Channel = this._channelManager.Channel;
					channelSet.OutOfBandChannel = this._channelManager.OutOfBandChannel;
					this._currentRenderingChannel = new DUCE.ChannelSet?(channelSet);
					compositionTarget.Render(compositionTarget == resizedCompositionTarget, channelSet.Channel);
					this._currentRenderingChannel = null;
				}
				this.RaiseResourcesUpdated();
				if (this.Channel != null)
				{
					this.Channel.CloseBatch();
				}
				this._needToCommitChannel = true;
				this._commitPendingAfterRender = true;
				if (!this.InterlockIsWaiting)
				{
					if (this.HasCommittedThisVBlankInterval)
					{
						this.CommitChannelAfterNextVSync();
					}
					else
					{
						this.CommitChannel();
					}
				}
				if (flag)
				{
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientMediaRenderEnd, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordGraphics, EventTrace.Level.Info);
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientUIResponse, EventTrace.Keyword.KeywordGraphics, EventTrace.Level.Info, new object[]
					{
						this.GetHashCode(),
						num
					});
				}
			}
		}

		// Token: 0x06002B52 RID: 11090 RVA: 0x0011B36C File Offset: 0x0011996C
		private void CommitChannel()
		{
			if (this.Channel != null)
			{
				if (this.InterlockIsEnabled)
				{
					long currentTicks = MediaContext.CurrentTicks;
					long num = this._estimatedNextPresentationTime.Ticks;
					if (this._animationRenderRate > 0)
					{
						long num2 = currentTicks + this.TicksUntilNextVsync(currentTicks);
						if (num2 > num)
						{
							num = num2;
						}
					}
					this.RequestPresentedNotification(this.Channel, MediaContext.TicksToCounts(num));
					this._interlockState = MediaContext.InterlockState.WaitingForResponse;
					this._lastCommitTime = currentTicks;
				}
				if (this.CommittingBatch != null)
				{
					this.CommittingBatch(this.Channel, new EventArgs());
				}
				this.Channel.Commit();
				if (this._commitPendingAfterRender)
				{
					if (this._renderCompleteHandlers != null)
					{
						this._renderCompleteHandlers(this, null);
					}
					this._commitPendingAfterRender = false;
				}
				EventTrace.EasyTraceEvent(EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordGraphics, EventTrace.Event.WClientUICommitChannel, MediaContext._contextRenderID);
			}
			this._needToCommitChannel = false;
		}

		// Token: 0x06002B53 RID: 11091 RVA: 0x0011B444 File Offset: 0x00119A44
		private unsafe void RequestPresentedNotification(DUCE.Channel channel, long estimatedFrameTime)
		{
			DUCE.MILCMD_PARTITION_NOTIFYPRESENT milcmd_PARTITION_NOTIFYPRESENT;
			milcmd_PARTITION_NOTIFYPRESENT.Type = MILCMD.MilCmdPartitionNotifyPresent;
			milcmd_PARTITION_NOTIFYPRESENT.FrameTime = (ulong)estimatedFrameTime;
			channel.SendCommand((byte*)(&milcmd_PARTITION_NOTIFYPRESENT), sizeof(DUCE.MILCMD_PARTITION_NOTIFYPRESENT), true);
		}

		// Token: 0x06002B54 RID: 11092 RVA: 0x0011B474 File Offset: 0x00119A74
		internal void CompleteRender()
		{
			if (this.Channel != null)
			{
				if (this.InterlockIsEnabled)
				{
					if (this._interlockState == MediaContext.InterlockState.WaitingForResponse)
					{
						do
						{
							if (this.CommittingBatch != null)
							{
								this.CommittingBatch(this.Channel, new EventArgs());
							}
							this.Channel.WaitForNextMessage();
							this.NotifyChannelMessage();
						}
						while (this._interlockState == MediaContext.InterlockState.WaitingForResponse);
					}
					this._estimatedNextVSyncTimer.Stop();
					this._interlockState = MediaContext.InterlockState.Idle;
					if (this._needToCommitChannel)
					{
						this.CommitChannel();
						if (this._interlockState == MediaContext.InterlockState.WaitingForResponse)
						{
							do
							{
								this.Channel.WaitForNextMessage();
								this.NotifyChannelMessage();
							}
							while (this._interlockState == MediaContext.InterlockState.WaitingForResponse);
							this._estimatedNextVSyncTimer.Stop();
							this._interlockState = MediaContext.InterlockState.Idle;
							return;
						}
					}
				}
				else
				{
					if (this.CommittingBatch != null)
					{
						this.CommittingBatch(this.Channel, new EventArgs());
					}
					this.Channel.SyncFlush();
				}
			}
		}

		// Token: 0x06002B55 RID: 11093 RVA: 0x0011B557 File Offset: 0x00119B57
		private void OnNeedTickSooner(object sender, EventArgs e)
		{
			this.PostRender();
		}

		// Token: 0x06002B56 RID: 11094 RVA: 0x0011B55F File Offset: 0x00119B5F
		internal void VerifyWriteAccess()
		{
			if (!this.WriteAccessEnabled)
			{
				throw new InvalidOperationException(SR.Get("MediaContext_APINotAllowed"));
			}
		}

		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x06002B57 RID: 11095 RVA: 0x0011B579 File Offset: 0x00119B79
		internal bool WriteAccessEnabled
		{
			get
			{
				return this._readOnlyAccessCounter <= 0;
			}
		}

		// Token: 0x06002B58 RID: 11096 RVA: 0x0011B587 File Offset: 0x00119B87
		internal void PushReadOnlyAccess()
		{
			this._readOnlyAccessCounter++;
		}

		// Token: 0x06002B59 RID: 11097 RVA: 0x0011B597 File Offset: 0x00119B97
		internal void PopReadOnlyAccess()
		{
			this._readOnlyAccessCounter--;
		}

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x06002B5A RID: 11098 RVA: 0x0011B5A7 File Offset: 0x00119BA7
		internal TimeManager TimeManager
		{
			get
			{
				return this._timeManager;
			}
		}

		// Token: 0x14000176 RID: 374
		// (add) Token: 0x06002B5B RID: 11099 RVA: 0x0011B5AF File Offset: 0x00119BAF
		// (remove) Token: 0x06002B5C RID: 11100 RVA: 0x0011B5C7 File Offset: 0x00119BC7
		internal event EventHandler RenderComplete
		{
			add
			{
				if (this._commitPendingAfterRender)
				{
					this._commitPendingAfterRender = false;
				}
				this._renderCompleteHandlers += value;
			}
			remove
			{
				this._renderCompleteHandlers -= value;
			}
		}

		// Token: 0x14000177 RID: 375
		// (add) Token: 0x06002B5D RID: 11101 RVA: 0x0011B5D0 File Offset: 0x00119BD0
		// (remove) Token: 0x06002B5E RID: 11102 RVA: 0x0011B5D9 File Offset: 0x00119BD9
		internal event MediaContext.ResourcesUpdatedHandler ResourcesUpdated
		{
			add
			{
				this._resourcesUpdatedHandlers += value;
			}
			remove
			{
				this._resourcesUpdatedHandlers -= value;
			}
		}

		// Token: 0x06002B5F RID: 11103 RVA: 0x0011B5E4 File Offset: 0x00119BE4
		private void RaiseResourcesUpdated()
		{
			if (this._resourcesUpdatedHandlers != null)
			{
				DUCE.ChannelSet channels = this.GetChannels();
				this._resourcesUpdatedHandlers(channels.Channel, false);
				this._resourcesUpdatedHandlers = null;
			}
		}

		// Token: 0x06002B60 RID: 11104 RVA: 0x0011B619 File Offset: 0x00119C19
		internal DUCE.Channel AllocateSyncChannel()
		{
			return this._channelManager.AllocateSyncChannel();
		}

		// Token: 0x06002B61 RID: 11105 RVA: 0x0011B626 File Offset: 0x00119C26
		internal void ReleaseSyncChannel(DUCE.Channel channel)
		{
			this._channelManager.ReleaseSyncChannel(channel);
		}

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x06002B62 RID: 11106 RVA: 0x0011B634 File Offset: 0x00119C34
		internal DUCE.Channel Channel
		{
			get
			{
				return this._channelManager.Channel;
			}
		}

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x06002B63 RID: 11107 RVA: 0x0011B641 File Offset: 0x00119C41
		internal DUCE.Channel OutOfBandChannel
		{
			get
			{
				return this._channelManager.OutOfBandChannel;
			}
		}

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x06002B64 RID: 11108 RVA: 0x0011B64E File Offset: 0x00119C4E
		internal bool IsConnected
		{
			get
			{
				return this._isConnected;
			}
		}

		// Token: 0x06002B65 RID: 11109 RVA: 0x0011B656 File Offset: 0x00119C56
		internal BoundsDrawingContextWalker AcquireBoundsDrawingContextWalker()
		{
			if (this._cachedBoundsDrawingContextWalker == null)
			{
				return new BoundsDrawingContextWalker();
			}
			BoundsDrawingContextWalker cachedBoundsDrawingContextWalker = this._cachedBoundsDrawingContextWalker;
			this._cachedBoundsDrawingContextWalker = null;
			cachedBoundsDrawingContextWalker.ClearState();
			return cachedBoundsDrawingContextWalker;
		}

		// Token: 0x06002B66 RID: 11110 RVA: 0x0011B679 File Offset: 0x00119C79
		internal void ReleaseBoundsDrawingContextWalker(BoundsDrawingContextWalker ctx)
		{
			this._cachedBoundsDrawingContextWalker = ctx;
		}

		// Token: 0x06002B67 RID: 11111 RVA: 0x0011B682 File Offset: 0x00119C82
		private void PromoteRenderOpToInput(object sender, EventArgs e)
		{
			if (this._currentRenderOp != null)
			{
				this._currentRenderOp.Priority = DispatcherPriority.Input;
			}
			((DispatcherTimer)sender).Stop();
		}

		// Token: 0x06002B68 RID: 11112 RVA: 0x0011B6A3 File Offset: 0x00119CA3
		private void PromoteRenderOpToRender(object sender, EventArgs e)
		{
			if (this._currentRenderOp != null)
			{
				this._currentRenderOp.Priority = DispatcherPriority.Render;
			}
			((DispatcherTimer)sender).Stop();
		}

		// Token: 0x06002B69 RID: 11113 RVA: 0x0011B6C4 File Offset: 0x00119CC4
		private void EstimatedNextVSyncTimeExpired(object sender, EventArgs e)
		{
			long currentTicks = MediaContext.CurrentTicks;
			DispatcherTimer dispatcherTimer = (DispatcherTimer)sender;
			long num = 0L;
			if (dispatcherTimer.Tag != null)
			{
				num = (long)dispatcherTimer.Tag;
			}
			if (num > currentTicks)
			{
				dispatcherTimer.Stop();
				dispatcherTimer.Interval = TimeSpan.FromTicks(num - currentTicks);
				dispatcherTimer.Start();
				return;
			}
			this._interlockState = MediaContext.InterlockState.Idle;
			if (this._needToCommitChannel)
			{
				this.CommitChannel();
				this.ScheduleNextRenderOp(TimeSpan.Zero);
			}
			dispatcherTimer.Stop();
		}

		// Token: 0x06002B6A RID: 11114 RVA: 0x0011B73C File Offset: 0x00119D3C
		private unsafe void RegisterForNotifications(DUCE.Channel channel)
		{
			DUCE.MILCMD_PARTITION_REGISTERFORNOTIFICATIONS milcmd_PARTITION_REGISTERFORNOTIFICATIONS;
			milcmd_PARTITION_REGISTERFORNOTIFICATIONS.Type = MILCMD.MilCmdPartitionRegisterForNotifications;
			milcmd_PARTITION_REGISTERFORNOTIFICATIONS.Enable = 1U;
			channel.SendCommand((byte*)(&milcmd_PARTITION_REGISTERFORNOTIFICATIONS), sizeof(DUCE.MILCMD_PARTITION_REGISTERFORNOTIFICATIONS));
		}

		// Token: 0x06002B6B RID: 11115 RVA: 0x0011B768 File Offset: 0x00119D68
		internal DUCE.ChannelSet GetChannels()
		{
			DUCE.ChannelSet result;
			result.Channel = this._channelManager.Channel;
			result.OutOfBandChannel = this._channelManager.OutOfBandChannel;
			return result;
		}

		// Token: 0x14000178 RID: 376
		// (add) Token: 0x06002B6C RID: 11116 RVA: 0x0011B79C File Offset: 0x00119D9C
		// (remove) Token: 0x06002B6D RID: 11117 RVA: 0x0011B7D4 File Offset: 0x00119DD4
		private event EventHandler _renderCompleteHandlers;

		// Token: 0x14000179 RID: 377
		// (add) Token: 0x06002B6E RID: 11118 RVA: 0x0011B80C File Offset: 0x00119E0C
		// (remove) Token: 0x06002B6F RID: 11119 RVA: 0x0011B844 File Offset: 0x00119E44
		private event MediaContext.ResourcesUpdatedHandler _resourcesUpdatedHandlers;

		// Token: 0x1400017A RID: 378
		// (add) Token: 0x06002B70 RID: 11120 RVA: 0x0011B87C File Offset: 0x00119E7C
		// (remove) Token: 0x06002B71 RID: 11121 RVA: 0x0011B8B4 File Offset: 0x00119EB4
		internal event EventHandler Rendering;

		// Token: 0x1400017B RID: 379
		// (add) Token: 0x06002B72 RID: 11122 RVA: 0x0011B8EC File Offset: 0x00119EEC
		// (remove) Token: 0x06002B73 RID: 11123 RVA: 0x0011B924 File Offset: 0x00119F24
		internal event EventHandler CommittingBatch;

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x06002B74 RID: 11124 RVA: 0x0011B959 File Offset: 0x00119F59
		private bool InterlockIsWaiting
		{
			get
			{
				return this._interlockState == MediaContext.InterlockState.WaitingForNextFrame || this._interlockState == MediaContext.InterlockState.WaitingForResponse;
			}
		}

		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x06002B75 RID: 11125 RVA: 0x0011B96F File Offset: 0x00119F6F
		private bool InterlockIsEnabled
		{
			get
			{
				return this._interlockState != MediaContext.InterlockState.Disabled && this._interlockState != MediaContext.InterlockState.RequestedStart;
			}
		}

		// Token: 0x04001D9B RID: 7579
		private TimeManager _timeManager;

		// Token: 0x04001D9C RID: 7580
		private bool _isDisposed;

		// Token: 0x04001D9D RID: 7581
		private EventHandler _destroyHandler;

		// Token: 0x04001DA0 RID: 7584
		private Guid _contextGuid;

		// Token: 0x04001DA1 RID: 7585
		private DispatcherOperation _currentRenderOp;

		// Token: 0x04001DA2 RID: 7586
		private DispatcherOperation _inputMarkerOp;

		// Token: 0x04001DA3 RID: 7587
		private DispatcherOperationCallback _renderMessage;

		// Token: 0x04001DA4 RID: 7588
		private DispatcherOperationCallback _animRenderMessage;

		// Token: 0x04001DA5 RID: 7589
		private DispatcherOperationCallback _inputMarkerMessage;

		// Token: 0x04001DA6 RID: 7590
		private DispatcherOperationCallback _renderModeMessage;

		// Token: 0x04001DA7 RID: 7591
		private DispatcherTimer _promoteRenderOpToInput;

		// Token: 0x04001DA8 RID: 7592
		private DispatcherTimer _promoteRenderOpToRender;

		// Token: 0x04001DA9 RID: 7593
		private DispatcherTimer _estimatedNextVSyncTimer;

		// Token: 0x04001DAA RID: 7594
		private MediaContext.ChannelManager _channelManager;

		// Token: 0x04001DAB RID: 7595
		private DUCE.Resource _uceEtwEvent;

		// Token: 0x04001DAC RID: 7596
		private bool _isRendering;

		// Token: 0x04001DAD RID: 7597
		private bool _isDisconnecting;

		// Token: 0x04001DAE RID: 7598
		private bool _isConnected;

		// Token: 0x04001DAF RID: 7599
		private FrugalObjectList<MediaContext.InvokeOnRenderCallback> _invokeOnRenderCallbacks;

		// Token: 0x04001DB0 RID: 7600
		private Dictionary<ICompositionTarget, object> _registeredICompositionTargets;

		// Token: 0x04001DB1 RID: 7601
		private int _readOnlyAccessCounter;

		// Token: 0x04001DB2 RID: 7602
		private BoundsDrawingContextWalker _cachedBoundsDrawingContextWalker = new BoundsDrawingContextWalker();

		// Token: 0x04001DB3 RID: 7603
		private static int _contextRenderID = 0;

		// Token: 0x04001DB4 RID: 7604
		private int _tier;

		// Token: 0x04001DB7 RID: 7607
		private FrugalObjectList<LoadedOrUnloadedOperation> _loadedOrUnloadedPendingOperations;

		// Token: 0x04001DB8 RID: 7608
		private TimeSpan _timeDelay = TimeSpan.FromMilliseconds(10.0);

		// Token: 0x04001DB9 RID: 7609
		private bool _commitPendingAfterRender;

		// Token: 0x04001DBA RID: 7610
		private MediaContextNotificationWindow _notificationWindow;

		// Token: 0x04001DBB RID: 7611
		private DUCE.ChannelSet? _currentRenderingChannel;

		// Token: 0x04001DBC RID: 7612
		private MediaContext.InterlockState _interlockState;

		// Token: 0x04001DBD RID: 7613
		private bool _needToCommitChannel;

		// Token: 0x04001DBE RID: 7614
		private long _lastPresentationTime;

		// Token: 0x04001DBF RID: 7615
		private long _lastCommitTime;

		// Token: 0x04001DC0 RID: 7616
		private long _lastInputMarkerTime;

		// Token: 0x04001DC1 RID: 7617
		private long _averagePresentationInterval;

		// Token: 0x04001DC2 RID: 7618
		private TimeSpan _estimatedNextPresentationTime;

		// Token: 0x04001DC3 RID: 7619
		private int _displayRefreshRate;

		// Token: 0x04001DC4 RID: 7620
		private int _adjustedRefreshRate;

		// Token: 0x04001DC5 RID: 7621
		private int _animationRenderRate;

		// Token: 0x04001DC6 RID: 7622
		private MIL_PRESENTATION_RESULTS _lastPresentationResults = MIL_PRESENTATION_RESULTS.MIL_PRESENTATION_VSYNC_UNSUPPORTED;

		// Token: 0x04001DC7 RID: 7623
		private static long _perfCounterFreq;

		// Token: 0x04001DC8 RID: 7624
		private const long MaxTicksWithoutInput = 5000000L;

		// Token: 0x020005D9 RID: 1497
		// (Invoke) Token: 0x06003C32 RID: 15410
		internal delegate void ResourcesUpdatedHandler(DUCE.Channel channel, bool skipOnChannelCheck);

		// Token: 0x020005EF RID: 1519
		private struct ChannelManager
		{
			// Token: 0x06003CF9 RID: 15609 RVA: 0x00157B44 File Offset: 0x00156144
			internal void CreateChannels()
			{
				Invariant.Assert(this._asyncChannel == null);
				Invariant.Assert(this._asyncOutOfBandChannel == null);
				this._asyncChannel = new DUCE.Channel(MediaSystem.ServiceChannel, false, MediaSystem.Connection, false);
				this._asyncOutOfBandChannel = new DUCE.Channel(MediaSystem.ServiceChannel, true, MediaSystem.Connection, false);
			}

			// Token: 0x06003CFA RID: 15610 RVA: 0x00157B9C File Offset: 0x0015619C
			internal void RemoveSyncChannels()
			{
				if (this._freeSyncChannels != null)
				{
					while (this._freeSyncChannels.Count > 0)
					{
						this._freeSyncChannels.Dequeue().Close();
					}
					this._freeSyncChannels = null;
				}
				if (this._syncServiceChannel != null)
				{
					this._syncServiceChannel.Close();
					this._syncServiceChannel = null;
				}
			}

			// Token: 0x06003CFB RID: 15611 RVA: 0x00157BF4 File Offset: 0x001561F4
			internal void RemoveChannels()
			{
				if (this._asyncChannel != null)
				{
					this._asyncChannel.Close();
					this._asyncChannel = null;
				}
				if (this._asyncOutOfBandChannel != null)
				{
					this._asyncOutOfBandChannel.Close();
					this._asyncOutOfBandChannel = null;
				}
				this.RemoveSyncChannels();
				if (this._pSyncConnection != IntPtr.Zero)
				{
					HRESULT.Check(UnsafeNativeMethods.MilCoreApi.WgxConnection_Disconnect(this._pSyncConnection));
					this._pSyncConnection = IntPtr.Zero;
				}
			}

			// Token: 0x06003CFC RID: 15612 RVA: 0x00157C68 File Offset: 0x00156268
			internal DUCE.Channel AllocateSyncChannel()
			{
				if (this._pSyncConnection == IntPtr.Zero)
				{
					HRESULT.Check(UnsafeNativeMethods.MilCoreApi.WgxConnection_Create(true, out this._pSyncConnection));
				}
				if (this._freeSyncChannels == null)
				{
					this._freeSyncChannels = new Queue<DUCE.Channel>(3);
				}
				if (this._freeSyncChannels.Count > 0)
				{
					return this._freeSyncChannels.Dequeue();
				}
				if (this._syncServiceChannel == null)
				{
					this._syncServiceChannel = new DUCE.Channel(null, false, this._pSyncConnection, true);
				}
				return new DUCE.Channel(this._syncServiceChannel, false, this._pSyncConnection, true);
			}

			// Token: 0x06003CFD RID: 15613 RVA: 0x00157CF5 File Offset: 0x001562F5
			internal void ReleaseSyncChannel(DUCE.Channel channel)
			{
				Invariant.Assert(this._freeSyncChannels != null);
				if (this._freeSyncChannels.Count <= 3)
				{
					this._freeSyncChannels.Enqueue(channel);
					return;
				}
				channel.Close();
			}

			// Token: 0x17000D52 RID: 3410
			// (get) Token: 0x06003CFE RID: 15614 RVA: 0x00157D26 File Offset: 0x00156326
			internal DUCE.Channel Channel
			{
				get
				{
					return this._asyncChannel;
				}
			}

			// Token: 0x17000D53 RID: 3411
			// (get) Token: 0x06003CFF RID: 15615 RVA: 0x00157D2E File Offset: 0x0015632E
			internal DUCE.Channel OutOfBandChannel
			{
				get
				{
					return this._asyncOutOfBandChannel;
				}
			}

			// Token: 0x04002768 RID: 10088
			private DUCE.Channel _asyncChannel;

			// Token: 0x04002769 RID: 10089
			private DUCE.Channel _asyncOutOfBandChannel;

			// Token: 0x0400276A RID: 10090
			private Queue<DUCE.Channel> _freeSyncChannels;

			// Token: 0x0400276B RID: 10091
			private DUCE.Channel _syncServiceChannel;

			// Token: 0x0400276C RID: 10092
			private IntPtr _pSyncConnection;
		}

		// Token: 0x020005F0 RID: 1520
		private class InvokeOnRenderCallback
		{
			// Token: 0x06003D00 RID: 15616 RVA: 0x00157D36 File Offset: 0x00156336
			public InvokeOnRenderCallback(DispatcherOperationCallback callback, object arg)
			{
				this._callback = callback;
				this._arg = arg;
			}

			// Token: 0x06003D01 RID: 15617 RVA: 0x00157D4C File Offset: 0x0015634C
			public void DoWork()
			{
				this._callback(this._arg);
			}

			// Token: 0x0400276D RID: 10093
			private DispatcherOperationCallback _callback;

			// Token: 0x0400276E RID: 10094
			private object _arg;
		}

		// Token: 0x020005F1 RID: 1521
		private enum InterlockState
		{
			// Token: 0x04002770 RID: 10096
			Disabled,
			// Token: 0x04002771 RID: 10097
			RequestedStart,
			// Token: 0x04002772 RID: 10098
			Idle,
			// Token: 0x04002773 RID: 10099
			WaitingForResponse,
			// Token: 0x04002774 RID: 10100
			WaitingForNextFrame
		}
	}
}
