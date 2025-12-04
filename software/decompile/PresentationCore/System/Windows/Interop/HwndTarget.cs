using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Media;
using System.Windows.Media.Composition;
using System.Windows.Threading;
using MS.Internal;
using MS.Internal.Automation;
using MS.Internal.Interop;
using MS.Internal.PresentationCore;
using MS.Utility;
using MS.Win32;

namespace System.Windows.Interop
{
	// Token: 0x0200048B RID: 1163
	public class HwndTarget : CompositionTarget
	{
		// Token: 0x060030BE RID: 12478 RVA: 0x0012DE3C File Offset: 0x0012C43C
		static HwndTarget()
		{
			HwndTarget.s_updateWindowSettings = UnsafeNativeMethods.RegisterWindowMessage("UpdateWindowSettings");
			HwndTarget.s_needsRePresentOnWake = UnsafeNativeMethods.RegisterWindowMessage("NeedsRePresentOnWake");
			HwndTarget.s_DisplayDevicesAvailabilityChanged = UnsafeNativeMethods.RegisterWindowMessage("DisplayDevicesAvailabilityChanged");
		}

		// Token: 0x060030BF RID: 12479 RVA: 0x0012DEAC File Offset: 0x0012C4AC
		public HwndTarget(IntPtr hwnd)
		{
			bool flag = true;
			this._sessionId = SafeNativeMethods.GetCurrentSessionId();
			this._isSessionDisconnected = !SafeNativeMethods.IsCurrentSessionConnectStateWTSActive(this._sessionId, true);
			if (this._isSessionDisconnected)
			{
				this._needsRePresentOnWake = true;
			}
			this.AttachToHwnd(hwnd);
			try
			{
				if (EventTrace.IsEnabled(EventTrace.Keyword.KeywordGeneral, EventTrace.Level.Info))
				{
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientCreateVisual, EventTrace.Keyword.KeywordGeneral, EventTrace.Level.Info, new object[]
					{
						base.Dispatcher.GetHashCode(),
						hwnd.ToInt64()
					});
				}
				this._hWnd = NativeMethods.HWND.Cast(hwnd);
				this.UpdateWindowAndClientCoordinates();
				this._lastWakeOrUnlockEvent = DateTime.MinValue;
				this.InitializeDpiAwarenessAndDpiScales();
				this._worldTransform = new MatrixTransform(new Matrix(this._currentDpiScale.DpiScaleX, 0.0, 0.0, this._currentDpiScale.DpiScaleY, 0.0, 0.0));
				MediaContext.RegisterICompositionTarget(base.Dispatcher, this);
				this._restoreDT = new DispatcherTimer();
				this._restoreDT.Tick += this.InvalidateSelf;
				this._restoreDT.Interval = TimeSpan.FromMilliseconds(100.0);
				flag = false;
			}
			finally
			{
				if (flag)
				{
					HwndTarget.VisualTarget_DetachFromHwnd(hwnd);
				}
			}
		}

		// Token: 0x060030C0 RID: 12480 RVA: 0x0012E038 File Offset: 0x0012C638
		private void InitializeDpiAwarenessAndDpiScales()
		{
			object obj = HwndTarget.s_lockObject;
			lock (obj)
			{
				if (HwndTarget.AppManifestProcessDpiAwareness == null)
				{
					NativeMethods.PROCESS_DPI_AWARENESS value;
					NativeMethods.PROCESS_DPI_AWARENESS value2;
					HwndTarget.GetProcessDpiAwareness(this._hWnd, out value, out value2);
					HwndTarget.AppManifestProcessDpiAwareness = new NativeMethods.PROCESS_DPI_AWARENESS?(value);
					HwndTarget.ProcessDpiAwareness = new NativeMethods.PROCESS_DPI_AWARENESS?(value2);
					DpiUtil.UpdateUIElementCacheForSystemDpi(DpiUtil.GetSystemDpi());
				}
			}
			this.DpiAwarenessContext = (DpiAwarenessContextValue)DpiUtil.GetDpiAwarenessContext(this._hWnd);
			this._currentDpiScale = HwndTarget.GetDpiScaleForWindow(this._hWnd);
		}

		// Token: 0x060030C1 RID: 12481 RVA: 0x0012E0E8 File Offset: 0x0012C6E8
		private static void GetProcessDpiAwareness(IntPtr hWnd, out NativeMethods.PROCESS_DPI_AWARENESS appManifestProcessDpiAwareness, out NativeMethods.PROCESS_DPI_AWARENESS processDpiAwareness)
		{
			appManifestProcessDpiAwareness = DpiUtil.GetProcessDpiAwareness(hWnd);
			if (HwndTarget.IsPerMonitorDpiScalingEnabled)
			{
				processDpiAwareness = appManifestProcessDpiAwareness;
				return;
			}
			processDpiAwareness = DpiUtil.GetLegacyProcessDpiAwareness();
		}

		// Token: 0x060030C2 RID: 12482 RVA: 0x0012E108 File Offset: 0x0012C708
		private static DpiScale2 GetDpiScaleForWindow(IntPtr hWnd)
		{
			DpiScale2 dpiScale = null;
			if (HwndTarget.IsPerMonitorDpiScalingEnabled)
			{
				dpiScale = DpiUtil.GetWindowDpi(hWnd, false);
			}
			else if (HwndTarget.ProcessDpiAwareness != null)
			{
				bool? flag = HwndTarget.IsProcessSystemAware;
				bool flag2 = true;
				if (flag.GetValueOrDefault() == flag2 & flag != null)
				{
					dpiScale = DpiUtil.GetSystemDpiFromUIElementCache();
				}
				else
				{
					flag = HwndTarget.IsProcessUnaware;
					flag2 = true;
					if (flag.GetValueOrDefault() == flag2 & flag != null)
					{
						dpiScale = DpiScale2.FromPixelsPerInch(96.0, 96.0);
					}
				}
			}
			if (dpiScale == null)
			{
				switch (DpiUtil.GetLegacyProcessDpiAwareness())
				{
				case NativeMethods.PROCESS_DPI_AWARENESS.PROCESS_SYSTEM_DPI_AWARE:
					return DpiUtil.GetSystemDpi();
				case NativeMethods.PROCESS_DPI_AWARENESS.PROCESS_PER_MONITOR_DPI_AWARE:
					return HwndTarget.IsPerMonitorDpiScalingEnabled ? DpiUtil.GetWindowDpi(hWnd, false) : DpiUtil.GetSystemDpi();
				}
				dpiScale = DpiScale2.FromPixelsPerInch(96.0, 96.0);
			}
			return dpiScale;
		}

		// Token: 0x060030C3 RID: 12483 RVA: 0x0012E1F0 File Offset: 0x0012C7F0
		private static HandleRef NormalizeWindow(HandleRef hWnd, bool normalizeChildWindows, bool normalizePopups)
		{
			HandleRef handleRef = hWnd;
			object wrapper = hWnd.Wrapper;
			int num = (normalizeChildWindows ? 1073741824 : 0) | (normalizePopups ? int.MinValue : 0);
			if ((NativeMethods.IntPtrToInt32((IntPtr)SafeNativeMethods.GetWindowStyle(hWnd, false)) & num) != 0)
			{
				IntPtr intPtr = IntPtr.Zero;
				do
				{
					try
					{
						intPtr = UnsafeNativeMethods.GetParent(handleRef);
					}
					catch (Win32Exception)
					{
						intPtr = UnsafeNativeMethods.GetWindow(handleRef, 4);
					}
					if (intPtr != IntPtr.Zero)
					{
						handleRef = new HandleRef(wrapper, intPtr);
					}
				}
				while (intPtr != IntPtr.Zero);
			}
			return handleRef;
		}

		// Token: 0x060030C4 RID: 12484 RVA: 0x0012E284 File Offset: 0x0012C884
		private void AttachToHwnd(IntPtr hwnd)
		{
			int num = 0;
			int windowThreadProcessId = UnsafeNativeMethods.GetWindowThreadProcessId(new HandleRef(this, hwnd), out num);
			if (!UnsafeNativeMethods.IsWindow(new HandleRef(this, hwnd)))
			{
				throw new ArgumentException(SR.Get("HwndTarget_InvalidWindowHandle"), "hwnd");
			}
			if (num != SafeNativeMethods.GetCurrentProcessId())
			{
				throw new ArgumentException(SR.Get("HwndTarget_InvalidWindowProcess"), "hwnd");
			}
			if (windowThreadProcessId != SafeNativeMethods.GetCurrentThreadId())
			{
				throw new ArgumentException(SR.Get("HwndTarget_InvalidWindowThread"), "hwnd");
			}
			int num2 = HwndTarget.VisualTarget_AttachToHwnd(hwnd);
			if (HRESULT.Failed(num2))
			{
				if (num2 == -2147024891)
				{
					throw new InvalidOperationException(SR.Get("HwndTarget_WindowAlreadyHasContent"));
				}
				HRESULT.Check(num2);
			}
			this.EnsureNotificationWindow();
			HwndTarget._notificationWindowHelper.AttachHwndTarget(this);
			UnsafeNativeMethods.WTSRegisterSessionNotification(hwnd, 0U);
		}

		// Token: 0x060030C5 RID: 12485
		[DllImport("wpfgfx_cor3.dll", EntryPoint = "MilVisualTarget_AttachToHwnd")]
		internal static extern int VisualTarget_AttachToHwnd(IntPtr hwnd);

		// Token: 0x060030C6 RID: 12486
		[DllImport("wpfgfx_cor3.dll", EntryPoint = "MilVisualTarget_DetachFromHwnd")]
		internal static extern int VisualTarget_DetachFromHwnd(IntPtr hwnd);

		// Token: 0x060030C7 RID: 12487 RVA: 0x0012E348 File Offset: 0x0012C948
		internal void InvalidateRenderMode()
		{
			RenderingMode renderingMode = (this.RenderMode == RenderMode.SoftwareOnly) ? RenderingMode.Software : RenderingMode.Default;
			if (MediaSystem.ForceSoftwareRendering)
			{
				if (renderingMode == RenderingMode.Hardware || renderingMode == RenderingMode.HardwareReference)
				{
					throw new InvalidOperationException(SR.Get("HwndTarget_HardwareNotSupportDueToProtocolMismatch"));
				}
				renderingMode = RenderingMode.Software;
			}
			bool? enableMultiMonitorDisplayClipping = CoreCompatibilityPreferences.EnableMultiMonitorDisplayClipping;
			if (enableMultiMonitorDisplayClipping != null)
			{
				renderingMode |= RenderingMode.IsDisableMultimonDisplayClippingValid;
				if (!enableMultiMonitorDisplayClipping.Value)
				{
					renderingMode |= RenderingMode.DisableMultimonDisplayClipping;
				}
			}
			DUCE.Channel channel = MediaContext.From(base.Dispatcher).GetChannels().Channel;
			DUCE.CompositionTarget.SetRenderingMode(this._compositionTarget.GetHandle(channel), (MILRTInitializationFlags)renderingMode, channel);
		}

		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x060030C8 RID: 12488 RVA: 0x0012E3D9 File Offset: 0x0012C9D9
		// (set) Token: 0x060030C9 RID: 12489 RVA: 0x0012E3E6 File Offset: 0x0012C9E6
		public RenderMode RenderMode
		{
			get
			{
				return this._renderModePreference.Value;
			}
			set
			{
				if (value != RenderMode.Default && value != RenderMode.SoftwareOnly)
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(RenderMode));
				}
				this._renderModePreference.Value = value;
				this.InvalidateRenderMode();
			}
		}

		// Token: 0x060030CA RID: 12490 RVA: 0x0012E418 File Offset: 0x0012CA18
		public override void Dispose()
		{
			base.VerifyAccess();
			try
			{
				if (!base.IsDisposed)
				{
					this.RootVisual = null;
					HRESULT.Check(HwndTarget.VisualTarget_DetachFromHwnd(this._hWnd));
					MediaContext.UnregisterICompositionTarget(base.Dispatcher, this);
					if (HwndTarget._notificationWindowHelper != null && HwndTarget._notificationWindowHelper.DetachHwndTarget(this))
					{
						HwndTarget._notificationWindowHelper.Dispose();
						HwndTarget._notificationWindowHelper = null;
					}
					UnsafeNativeMethods.WTSUnRegisterSessionNotification(this._hWnd);
				}
			}
			finally
			{
				base.Dispose();
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x060030CB RID: 12491 RVA: 0x0012E4B0 File Offset: 0x0012CAB0
		internal override void CreateUCEResources(DUCE.Channel channel, DUCE.Channel outOfBandChannel)
		{
			base.CreateUCEResources(channel, outOfBandChannel);
			this._compositionTarget.CreateOrAddRefOnChannel(this, outOfBandChannel, DUCE.ResourceType.TYPE_HWNDRENDERTARGET);
			this._compositionTarget.DuplicateHandle(outOfBandChannel, channel);
			outOfBandChannel.CloseBatch();
			outOfBandChannel.Commit();
			DUCE.CompositionTarget.HwndInitialize(this._compositionTarget.GetHandle(channel), this._hWnd, this._hwndClientRectInScreenCoords.right - this._hwndClientRectInScreenCoords.left, this._hwndClientRectInScreenCoords.bottom - this._hwndClientRectInScreenCoords.top, MediaSystem.ForceSoftwareRendering, (int)this.DpiAwarenessContext, this._currentDpiScale, channel);
			DUCE.ResourceHandle hTransform = ((DUCE.IResource)this._worldTransform).AddRefOnChannel(channel);
			DUCE.CompositionNode.SetTransform(this._contentRoot.GetHandle(channel), hTransform, channel);
			DUCE.CompositionTarget.SetClearColor(this._compositionTarget.GetHandle(channel), this._backgroundColor, channel);
			Rect rect = new Rect(0.0, 0.0, (double)((float)Math.Ceiling((double)(this._hwndClientRectInScreenCoords.right - this._hwndClientRectInScreenCoords.left))), (double)((float)Math.Ceiling((double)(this._hwndClientRectInScreenCoords.bottom - this._hwndClientRectInScreenCoords.top))));
			base.StateChangedCallback(new object[]
			{
				(CompositionTarget.HostStateFlags)3U,
				this._worldTransform.Matrix,
				rect
			});
			DUCE.CompositionTarget.SetRoot(this._compositionTarget.GetHandle(channel), this._contentRoot.GetHandle(channel), channel);
			this._disableCookie = 0;
			DUCE.ChannelSet value;
			value.Channel = channel;
			value.OutOfBandChannel = outOfBandChannel;
			this.UpdateWindowSettings(this._isRenderTargetEnabled, new DUCE.ChannelSet?(value));
		}

		// Token: 0x060030CC RID: 12492 RVA: 0x0012E658 File Offset: 0x0012CC58
		internal override void ReleaseUCEResources(DUCE.Channel channel, DUCE.Channel outOfBandChannel)
		{
			if (this._compositionTarget.IsOnChannel(channel))
			{
				DUCE.CompositionTarget.SetRoot(this._compositionTarget.GetHandle(channel), DUCE.ResourceHandle.Null, channel);
				this._compositionTarget.ReleaseOnChannel(channel);
			}
			if (this._compositionTarget.IsOnChannel(outOfBandChannel))
			{
				this._compositionTarget.ReleaseOnChannel(outOfBandChannel);
			}
			if (!((DUCE.IResource)this._worldTransform).GetHandle(channel).IsNull)
			{
				((DUCE.IResource)this._worldTransform).ReleaseOnChannel(channel);
			}
			base.ReleaseUCEResources(channel, outOfBandChannel);
		}

		// Token: 0x060030CD RID: 12493 RVA: 0x0012E6DC File Offset: 0x0012CCDC
		private bool HandleDpiChangedMessage(IntPtr wParam, IntPtr lParam)
		{
			bool result = false;
			if (HwndTarget.IsPerMonitorDpiScalingEnabled)
			{
				HwndSource hwndSource = HwndSource.FromHwnd(this._hWnd);
				if (hwndSource != null)
				{
					DpiScale2 currentDpiScale = this._currentDpiScale;
					DpiScale2 dpiScale = DpiScale2.FromPixelsPerInch((double)NativeMethods.SignedLOWORD(wParam), (double)NativeMethods.SignedHIWORD(wParam));
					if (currentDpiScale != dpiScale)
					{
						NativeMethods.RECT rect = UnsafeNativeMethods.PtrToStructure<NativeMethods.RECT>(lParam);
						Rect suggestedRect = new Rect((double)rect.left, (double)rect.top, (double)rect.Width, (double)rect.Height);
						hwndSource.ChangeDpi(new HwndDpiChangedEventArgs(currentDpiScale, dpiScale, suggestedRect));
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x060030CE RID: 12494 RVA: 0x0012E778 File Offset: 0x0012CD78
		private bool HandleDpiChangedAfterParentMessage()
		{
			bool result = false;
			if (HwndTarget.IsPerMonitorDpiScalingEnabled)
			{
				DpiScale2 currentDpiScale = this._currentDpiScale;
				DpiScale2 dpiScaleForWindow = HwndTarget.GetDpiScaleForWindow(this._hWnd);
				if (currentDpiScale != dpiScaleForWindow)
				{
					HwndSource hwndSource = HwndSource.FromHwnd(this._hWnd);
					if (hwndSource != null)
					{
						NativeMethods.RECT clientRect = SafeNativeMethods.GetClientRect(this._hWnd.MakeHandleRef(this));
						Rect suggestedRect = new Rect((double)clientRect.left, (double)clientRect.top, (double)(clientRect.right - clientRect.left), (double)(clientRect.bottom - clientRect.top));
						hwndSource.ChangeDpi(new HwndDpiChangedAfterParentEventArgs(currentDpiScale, dpiScaleForWindow, suggestedRect));
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x060030CF RID: 12495 RVA: 0x0012E82C File Offset: 0x0012CE2C
		internal unsafe IntPtr HandleMessage(WindowMessage msg, IntPtr wparam, IntPtr lparam)
		{
			IntPtr result = HwndTarget.Unhandled;
			if (msg == HwndTarget.s_DisplayDevicesAvailabilityChanged)
			{
				this._displayDevicesAvailable = (wparam.ToInt32() != 0);
				if (this._displayDevicesAvailable && this._wasWmPaintProcessingDeferred)
				{
					UnsafeNativeMethods.InvalidateRect(this._hWnd.MakeHandleRef(this), IntPtr.Zero, true);
					this.DoPaint();
				}
			}
			else if (msg == HwndTarget.s_updateWindowSettings)
			{
				if (SafeNativeMethods.IsWindowVisible(this._hWnd.MakeHandleRef(this)))
				{
					this.UpdateWindowSettings(true);
				}
			}
			else if (msg == HwndTarget.s_needsRePresentOnWake)
			{
				bool flag = (DateTime.Now - this._lastWakeOrUnlockEvent).TotalSeconds < 10.0;
				bool flag2 = this._displayDevicesAvailable || MediaContext.ShouldRenderEvenWhenNoDisplayDevicesAreAvailable;
				if (this._isSessionDisconnected || this._isSuspended || (this._hasRePresentedSinceWake && !flag) || !flag2)
				{
					this._needsRePresentOnWake = true;
				}
				else if (!this._hasRePresentedSinceWake || flag)
				{
					UnsafeNativeMethods.InvalidateRect(this._hWnd.MakeHandleRef(this), IntPtr.Zero, true);
					this.DoPaint();
					this._hasRePresentedSinceWake = true;
				}
				return HwndTarget.Handled;
			}
			if (base.IsDisposed)
			{
				return result;
			}
			if (msg <= WindowMessage.WM_WINDOWPOSCHANGED)
			{
				if (msg <= WindowMessage.WM_SHOWWINDOW)
				{
					if (msg <= WindowMessage.WM_PAINT)
					{
						if (msg != WindowMessage.WM_SIZE)
						{
							if (msg == WindowMessage.WM_PAINT)
							{
								if (this._displayDevicesAvailable || MediaContext.ShouldRenderEvenWhenNoDisplayDevicesAreAvailable)
								{
									this._wasWmPaintProcessingDeferred = false;
									this.DoPaint();
									result = HwndTarget.Handled;
								}
								else
								{
									this._wasWmPaintProcessingDeferred = true;
								}
							}
						}
						else if (NativeMethods.IntPtrToInt32(wparam) != 1)
						{
							if (this._isMinimized)
							{
								this._restoreDT.Start();
							}
							this._isMinimized = false;
							this.DoPaint();
							this.OnResize();
						}
						else
						{
							this._isMinimized = true;
						}
					}
					else if (msg != WindowMessage.WM_ERASEBKGND)
					{
						if (msg == WindowMessage.WM_SHOWWINDOW)
						{
							bool flag3 = wparam != IntPtr.Zero;
							this.OnShowWindow(flag3);
							if (flag3)
							{
								this.DoPaint();
							}
						}
					}
					else
					{
						result = HwndTarget.Handled;
					}
				}
				else if (msg <= WindowMessage.WM_GETOBJECT)
				{
					if (msg != WindowMessage.WM_WININICHANGE)
					{
						if (msg == WindowMessage.WM_GETOBJECT)
						{
							result = HwndTarget.CriticalHandleWMGetobject(wparam, lparam, this.RootVisual, this._hWnd);
						}
					}
					else if (this.OnSettingChange(NativeMethods.IntPtrToInt32(wparam)))
					{
						UnsafeNativeMethods.InvalidateRect(this._hWnd.MakeHandleRef(this), IntPtr.Zero, true);
					}
				}
				else if (msg != WindowMessage.WM_WINDOWPOSCHANGING)
				{
					if (msg == WindowMessage.WM_WINDOWPOSCHANGED)
					{
						this.OnWindowPosChanged(lparam);
					}
				}
				else
				{
					this.OnWindowPosChanging(lparam);
				}
			}
			else if (msg <= WindowMessage.WM_POWERBROADCAST)
			{
				if (msg <= WindowMessage.WM_STYLECHANGED)
				{
					if (msg != WindowMessage.WM_STYLECHANGING)
					{
						if (msg == WindowMessage.WM_STYLECHANGED)
						{
							NativeMethods.STYLESTRUCT* ptr = (NativeMethods.STYLESTRUCT*)((void*)lparam);
							bool flag6;
							if ((int)wparam == -16)
							{
								bool flag4 = (ptr->styleOld & 1073741824) == 1073741824;
								bool flag5 = (ptr->styleNew & 1073741824) == 1073741824;
								flag6 = (flag4 != flag5);
							}
							else
							{
								bool flag7 = (ptr->styleOld & 4194304) == 4194304;
								bool flag8 = (ptr->styleNew & 4194304) == 4194304;
								flag6 = (flag7 != flag8);
							}
							if (flag6)
							{
								this.UpdateWindowSettings();
							}
						}
					}
					else
					{
						NativeMethods.STYLESTRUCT* ptr2 = (NativeMethods.STYLESTRUCT*)((void*)lparam);
						if ((int)wparam == -20)
						{
							if (this.UsesPerPixelOpacity)
							{
								ptr2->styleNew |= 524288;
							}
							else
							{
								ptr2->styleNew &= -524289;
							}
						}
					}
				}
				else if (msg != WindowMessage.WM_NCCREATE)
				{
					if (msg == WindowMessage.WM_POWERBROADCAST)
					{
						int num = NativeMethods.IntPtrToInt32(wparam);
						if (num != 4)
						{
							if (num - 6 <= 1 || num == 18)
							{
								this._isSuspended = false;
								if (this._needsRePresentOnWake)
								{
									UnsafeNativeMethods.InvalidateRect(this._hWnd.MakeHandleRef(this), IntPtr.Zero, true);
									this._needsRePresentOnWake = false;
								}
								this.DoPaint();
								this._lastWakeOrUnlockEvent = DateTime.Now;
							}
						}
						else
						{
							this._isSuspended = true;
							this._hasRePresentedSinceWake = false;
							this._lastWakeOrUnlockEvent = DateTime.MinValue;
						}
					}
				}
				else
				{
					bool? isProcessPerMonitorDpiAware = HwndTarget.IsProcessPerMonitorDpiAware;
					bool flag9 = true;
					if (isProcessPerMonitorDpiAware.GetValueOrDefault() == flag9 & isProcessPerMonitorDpiAware != null)
					{
						UnsafeNativeMethods.EnableNonClientDpiScaling(HwndTarget.NormalizeWindow(new HandleRef(this, this._hWnd), false, true));
					}
				}
			}
			else if (msg <= WindowMessage.WM_EXITSIZEMOVE)
			{
				if (msg != WindowMessage.WM_ENTERSIZEMOVE)
				{
					if (msg == WindowMessage.WM_EXITSIZEMOVE)
					{
						this.OnExitSizeMove();
					}
				}
				else
				{
					this.OnEnterSizeMove();
				}
			}
			else if (msg != WindowMessage.WM_WTSSESSION_CHANGE)
			{
				if (msg != WindowMessage.WM_DPICHANGED)
				{
					if (msg == WindowMessage.WM_DPICHANGED_AFTERPARENT)
					{
						result = (this.HandleDpiChangedAfterParentMessage() ? HwndTarget.Handled : HwndTarget.Unhandled);
					}
				}
				else
				{
					result = (this.HandleDpiChangedMessage(wparam, lparam) ? HwndTarget.Handled : HwndTarget.Unhandled);
				}
			}
			else if (this._sessionId == null || this._sessionId.Value == lparam.ToInt32())
			{
				switch (NativeMethods.IntPtrToInt32(wparam))
				{
				case 1:
				case 3:
				case 8:
					this._isSessionDisconnected = false;
					if (this._needsRePresentOnWake || this._wasWmPaintProcessingDeferred)
					{
						UnsafeNativeMethods.InvalidateRect(this._hWnd.MakeHandleRef(this), IntPtr.Zero, true);
						this._needsRePresentOnWake = false;
					}
					this.DoPaint();
					this._lastWakeOrUnlockEvent = DateTime.Now;
					break;
				case 2:
				case 4:
				case 7:
					this._hasRePresentedSinceWake = false;
					this._isSessionDisconnected = true;
					this._lastWakeOrUnlockEvent = DateTime.MinValue;
					break;
				}
			}
			return result;
		}

		// Token: 0x060030D0 RID: 12496 RVA: 0x0012EDF2 File Offset: 0x0012D3F2
		private void OnMonitorPowerEvent(object sender, HwndTarget.MonitorPowerEventArgs eventArgs)
		{
			this.OnMonitorPowerEvent(sender, eventArgs.PowerOn, true);
		}

		// Token: 0x060030D1 RID: 12497 RVA: 0x0012EE04 File Offset: 0x0012D404
		private void OnMonitorPowerEvent(object sender, bool powerOn, bool paintOnWake)
		{
			if (powerOn)
			{
				this._isSuspended = false;
				if (paintOnWake)
				{
					if (this._needsRePresentOnWake)
					{
						UnsafeNativeMethods.InvalidateRect(this._hWnd.MakeHandleRef(this), IntPtr.Zero, true);
						this._needsRePresentOnWake = false;
					}
					this.DoPaint();
				}
				this._lastWakeOrUnlockEvent = DateTime.Now;
				return;
			}
			this._isSuspended = true;
			this._hasRePresentedSinceWake = false;
			this._lastWakeOrUnlockEvent = DateTime.MinValue;
		}

		// Token: 0x060030D2 RID: 12498 RVA: 0x0012EE70 File Offset: 0x0012D470
		private void InvalidateSelf(object s, EventArgs args)
		{
			UnsafeNativeMethods.InvalidateRect(this._hWnd.MakeHandleRef(this), IntPtr.Zero, true);
			DispatcherTimer dispatcherTimer = (DispatcherTimer)s;
			if (dispatcherTimer != null)
			{
				dispatcherTimer.Stop();
			}
		}

		// Token: 0x060030D3 RID: 12499 RVA: 0x0012EEA8 File Offset: 0x0012D4A8
		private void DoPaint()
		{
			NativeMethods.PAINTSTRUCT paintstruct = default(NativeMethods.PAINTSTRUCT);
			HandleRef handleRef = new HandleRef(this, this._hWnd);
			NativeMethods.HDC hdc;
			hdc.h = UnsafeNativeMethods.BeginPaint(handleRef, ref paintstruct);
			int windowLong = UnsafeNativeMethods.GetWindowLong(handleRef, -20);
			NativeMethods.RECT rcDirty = new NativeMethods.RECT(paintstruct.rcPaint_left, paintstruct.rcPaint_top, paintstruct.rcPaint_right, paintstruct.rcPaint_bottom);
			if (rcDirty.IsEmpty && (windowLong & 524288) != 0 && !UnsafeNativeMethods.GetLayeredWindowAttributes(this._hWnd.MakeHandleRef(this), IntPtr.Zero, IntPtr.Zero, IntPtr.Zero) && !this._isSessionDisconnected && !this._isMinimized && (!this._isSuspended || UnsafeNativeMethods.GetSystemMetrics(SM.REMOTESESSION) != 0))
			{
				rcDirty = new NativeMethods.RECT(0, 0, this._hwndClientRectInScreenCoords.right - this._hwndClientRectInScreenCoords.left, this._hwndClientRectInScreenCoords.bottom - this._hwndClientRectInScreenCoords.top);
			}
			this.AdjustForRightToLeft(ref rcDirty, handleRef);
			if (!rcDirty.IsEmpty)
			{
				this.InvalidateRect(rcDirty);
			}
			UnsafeNativeMethods.EndPaint(this._hWnd.MakeHandleRef(this), ref paintstruct);
		}

		// Token: 0x060030D4 RID: 12500 RVA: 0x0012EFC7 File Offset: 0x0012D5C7
		internal AutomationPeer EnsureAutomationPeer(Visual root)
		{
			return HwndTarget.EnsureAutomationPeer(root, this._hWnd);
		}

		// Token: 0x060030D5 RID: 12501 RVA: 0x0012EFDC File Offset: 0x0012D5DC
		internal static AutomationPeer EnsureAutomationPeer(Visual root, IntPtr handle)
		{
			AutomationPeer automationPeer = null;
			if (root.CheckFlagsAnd(VisualFlags.IsUIElement))
			{
				UIElement uielement = (UIElement)root;
				automationPeer = UIElementAutomationPeer.CreatePeerForElement(uielement);
				if (automationPeer == null)
				{
					automationPeer = uielement.CreateGenericRootAutomationPeer();
				}
				if (automationPeer != null)
				{
					automationPeer.Hwnd = handle;
				}
			}
			if (automationPeer == null)
			{
				automationPeer = UIElementAutomationPeer.GetRootAutomationPeer(root, handle);
			}
			if (automationPeer != null)
			{
				automationPeer.AddToAutomationEventList();
			}
			return automationPeer;
		}

		// Token: 0x060030D6 RID: 12502 RVA: 0x0012F02C File Offset: 0x0012D62C
		private static IntPtr CriticalHandleWMGetobject(IntPtr wparam, IntPtr lparam, Visual root, IntPtr handle)
		{
			IntPtr result;
			try
			{
				if (root == null)
				{
					result = IntPtr.Zero;
				}
				else
				{
					AutomationPeer automationPeer = HwndTarget.EnsureAutomationPeer(root, handle);
					if (automationPeer == null)
					{
						result = IntPtr.Zero;
					}
					else
					{
						IRawElementProviderSimple el = ElementProxy.StaticWrap(automationPeer, automationPeer);
						result = AutomationInteropProvider.ReturnRawElementProvider(handle, wparam, lparam, el);
					}
				}
			}
			catch (Exception ex)
			{
				if (CriticalExceptions.IsCriticalException(ex))
				{
					throw;
				}
				result = new IntPtr(Marshal.GetHRForException(ex));
			}
			return result;
		}

		// Token: 0x060030D7 RID: 12503 RVA: 0x0012F094 File Offset: 0x0012D694
		internal void AdjustForRightToLeft(ref NativeMethods.RECT rc, HandleRef handleRef)
		{
			if ((SafeNativeMethods.GetWindowStyle(handleRef, true) & 4194304) == 4194304)
			{
				NativeMethods.RECT rect = default(NativeMethods.RECT);
				SafeNativeMethods.GetClientRect(handleRef, ref rect);
				int num = rc.right - rc.left;
				rc.right = rect.right - rc.left;
				rc.left = rc.right - num;
			}
		}

		// Token: 0x060030D8 RID: 12504 RVA: 0x0012F0F4 File Offset: 0x0012D6F4
		private bool OnSettingChange(int firstParam)
		{
			if (firstParam == 75 || firstParam == 8203 || firstParam == 8205 || firstParam == 8211 || firstParam == 8213 || firstParam == 8215 || firstParam == 8217 || firstParam == 8219)
			{
				HRESULT.Check(MILUpdateSystemParametersInfo.Update());
				return true;
			}
			return false;
		}

		// Token: 0x060030D9 RID: 12505 RVA: 0x0012F14C File Offset: 0x0012D74C
		private void InvalidateRect(NativeMethods.RECT rcDirty)
		{
			DUCE.ChannelSet channels = MediaContext.From(base.Dispatcher).GetChannels();
			DUCE.Channel channel = channels.Channel;
			DUCE.Channel outOfBandChannel = channels.OutOfBandChannel;
			if (this._compositionTarget.IsOnChannel(channel))
			{
				DUCE.CompositionTarget.Invalidate(this._compositionTarget.GetHandle(outOfBandChannel), ref rcDirty, outOfBandChannel);
			}
		}

		// Token: 0x060030DA RID: 12506 RVA: 0x0012F198 File Offset: 0x0012D798
		private void OnResize()
		{
			if (this._compositionTarget.IsOnAnyChannel)
			{
				MediaContext mediaContext = MediaContext.From(base.Dispatcher);
				this.UpdateWindowSettings();
				Rect rect = new Rect(0.0, 0.0, (double)((float)Math.Ceiling((double)(this._hwndClientRectInScreenCoords.right - this._hwndClientRectInScreenCoords.left))), (double)((float)Math.Ceiling((double)(this._hwndClientRectInScreenCoords.bottom - this._hwndClientRectInScreenCoords.top))));
				base.StateChangedCallback(new object[]
				{
					CompositionTarget.HostStateFlags.ClipBounds,
					null,
					rect
				});
				mediaContext.Resize(this);
				int windowLong = UnsafeNativeMethods.GetWindowLong(this._hWnd.MakeHandleRef(this), -16);
				if (this._userInputResize || this._usesPerPixelOpacity || ((windowLong & 1073741824) != 0 && Utilities.IsCompositionEnabled))
				{
					mediaContext.CompleteRender();
				}
			}
		}

		// Token: 0x060030DB RID: 12507 RVA: 0x0012F280 File Offset: 0x0012D880
		private void UpdateWindowAndClientCoordinates()
		{
			HandleRef hWnd = this._hWnd.MakeHandleRef(this);
			SafeNativeMethods.GetWindowRect(hWnd, ref this._hwndWindowRectInScreenCoords);
			NativeMethods.RECT rect = default(NativeMethods.RECT);
			SafeNativeMethods.GetClientRect(hWnd, ref rect);
			NativeMethods.POINT point = new NativeMethods.POINT(rect.left, rect.top);
			UnsafeNativeMethods.ClientToScreen(hWnd, point);
			NativeMethods.POINT point2 = new NativeMethods.POINT(rect.right, rect.bottom);
			UnsafeNativeMethods.ClientToScreen(hWnd, point2);
			if (point2.x >= point.x)
			{
				this._hwndClientRectInScreenCoords.left = point.x;
				this._hwndClientRectInScreenCoords.right = point2.x;
			}
			else
			{
				this._hwndClientRectInScreenCoords.left = point2.x;
				this._hwndClientRectInScreenCoords.right = point.x;
			}
			if (point2.y >= point.y)
			{
				this._hwndClientRectInScreenCoords.top = point.y;
				this._hwndClientRectInScreenCoords.bottom = point2.y;
				return;
			}
			this._hwndClientRectInScreenCoords.top = point2.y;
			this._hwndClientRectInScreenCoords.bottom = point.y;
		}

		// Token: 0x060030DC RID: 12508 RVA: 0x0012F390 File Offset: 0x0012D990
		private void UpdateWorldTransform(DpiScale2 dpiScale)
		{
			this._worldTransform = new MatrixTransform(new Matrix(dpiScale.DpiScaleX, 0.0, 0.0, dpiScale.DpiScaleY, 0.0, 0.0));
			DUCE.Channel channel = MediaContext.From(base.Dispatcher).GetChannels().Channel;
			DUCE.ResourceHandle hTransform = ((DUCE.IResource)this._worldTransform).AddRefOnChannel(channel);
			DUCE.CompositionNode.SetTransform(this._contentRoot.GetHandle(channel), hTransform, channel);
		}

		// Token: 0x060030DD RID: 12509 RVA: 0x0012F414 File Offset: 0x0012DA14
		private void PropagateDpiChangeToRootVisual(DpiScale2 oldDpi, DpiScale2 newDpi)
		{
			DpiFlags dpiFlags = DpiUtil.UpdateDpiScalesAndGetIndex(newDpi.PixelsPerInchX, newDpi.PixelsPerInchY);
			if (this.RootVisual != null)
			{
				this.RecursiveUpdateDpiFlagAndInvalidateMeasure(this.RootVisual, new DpiRecursiveChangeArgs(dpiFlags, oldDpi, newDpi));
			}
		}

		// Token: 0x060030DE RID: 12510 RVA: 0x0012F45C File Offset: 0x0012DA5C
		private void NotifyListenersOfWorldTransformAndClipBoundsChanged()
		{
			Rect rect = new Rect(0.0, 0.0, (double)(this._hwndClientRectInScreenCoords.right - this._hwndClientRectInScreenCoords.left), (double)(this._hwndClientRectInScreenCoords.bottom - this._hwndClientRectInScreenCoords.top));
			base.StateChangedCallback(new object[]
			{
				(CompositionTarget.HostStateFlags)3U,
				this._worldTransform.Matrix,
				rect
			});
		}

		// Token: 0x060030DF RID: 12511 RVA: 0x0012F4E4 File Offset: 0x0012DAE4
		internal void OnDpiChanged(HwndDpiChangedEventArgs e)
		{
			DpiScale2 currentDpiScale = this._currentDpiScale;
			DpiScale2 dpiScale = new DpiScale2(e.NewDpi);
			this._currentDpiScale = dpiScale;
			this.UpdateWorldTransform(dpiScale);
			this.PropagateDpiChangeToRootVisual(currentDpiScale, dpiScale);
			this.NotifyListenersOfWorldTransformAndClipBoundsChanged();
			this.NotifyRendererOfDpiChange(false);
			UnsafeNativeMethods.SetWindowPos(this._hWnd.MakeHandleRef(this), new HandleRef(null, IntPtr.Zero), (int)e.SuggestedRect.Left, (int)e.SuggestedRect.Top, (int)e.SuggestedRect.Width, (int)e.SuggestedRect.Height, 16388);
		}

		// Token: 0x060030E0 RID: 12512 RVA: 0x0012F588 File Offset: 0x0012DB88
		internal void OnDpiChangedAfterParent(HwndDpiChangedAfterParentEventArgs e)
		{
			DpiScale2 currentDpiScale = this._currentDpiScale;
			DpiScale2 dpiScale = new DpiScale2(e.NewDpi);
			this._currentDpiScale = dpiScale;
			this.UpdateWorldTransform(dpiScale);
			this.PropagateDpiChangeToRootVisual(currentDpiScale, dpiScale);
			this.NotifyListenersOfWorldTransformAndClipBoundsChanged();
			this.NotifyRendererOfDpiChange(true);
			UnsafeNativeMethods.SetWindowPos(this._hWnd.MakeHandleRef(this), new HandleRef(null, IntPtr.Zero), (int)e.SuggestedRect.Left, (int)e.SuggestedRect.Top, (int)e.SuggestedRect.Width, (int)e.SuggestedRect.Height, 20);
			UnsafeNativeMethods.InvalidateRect(new HandleRef(this, this._hWnd), IntPtr.Zero, true);
			this.DoPaint();
		}

		// Token: 0x060030E1 RID: 12513 RVA: 0x0012F64C File Offset: 0x0012DC4C
		private void NotifyRendererOfDpiChange(bool afterParent)
		{
			DUCE.Channel channel = MediaContext.From(base.Dispatcher).GetChannels().Channel;
			DUCE.CompositionTarget.ProcessDpiChanged(this._compositionTarget.GetHandle(channel), this._currentDpiScale, afterParent, channel);
		}

		// Token: 0x060030E2 RID: 12514 RVA: 0x0012F690 File Offset: 0x0012DC90
		private void RecursiveUpdateDpiFlagAndInvalidateMeasure(DependencyObject d, DpiRecursiveChangeArgs args)
		{
			int childrenCount = VisualTreeHelper.GetChildrenCount(d);
			for (int i = 0; i < childrenCount; i++)
			{
				DependencyObject child = VisualTreeHelper.GetChild(d, i);
				if (child != null)
				{
					this.RecursiveUpdateDpiFlagAndInvalidateMeasure(child, args);
				}
			}
			Visual visual = d as Visual;
			if (visual != null)
			{
				visual.SetDpiScaleVisualFlags(args);
				UIElement uielement = d as UIElement;
				if (uielement == null)
				{
					return;
				}
				uielement.InvalidateMeasure();
			}
		}

		// Token: 0x060030E3 RID: 12515 RVA: 0x0012F6E4 File Offset: 0x0012DCE4
		private void OnWindowPosChanging(IntPtr lParam)
		{
			this._windowPosChanging = true;
			this.UpdateWindowPos(lParam);
		}

		// Token: 0x060030E4 RID: 12516 RVA: 0x0012F6F4 File Offset: 0x0012DCF4
		private void OnWindowPosChanged(IntPtr lParam)
		{
			this._windowPosChanging = false;
			this.UpdateWindowPos(lParam);
		}

		// Token: 0x060030E5 RID: 12517 RVA: 0x0012F704 File Offset: 0x0012DD04
		private void UpdateWindowPos(IntPtr lParam)
		{
			NativeMethods.WINDOWPOS windowpos = (NativeMethods.WINDOWPOS)UnsafeNativeMethods.PtrToStructure(lParam, typeof(NativeMethods.WINDOWPOS));
			bool flag = (windowpos.flags & 2) == 0;
			bool flag2 = (windowpos.flags & 1) == 0;
			bool flag3 = flag || flag2;
			if (flag3)
			{
				if (!flag)
				{
					windowpos.x = (windowpos.y = 0);
				}
				if (!flag2)
				{
					windowpos.cx = (windowpos.cy = 0);
				}
				NativeMethods.RECT rect = new NativeMethods.RECT(windowpos.x, windowpos.y, windowpos.x + windowpos.cx, windowpos.y + windowpos.cy);
				IntPtr parent = UnsafeNativeMethods.GetParent(new HandleRef(null, windowpos.hwnd));
				if (parent != IntPtr.Zero)
				{
					SafeSecurityHelper.TransformLocalRectToScreen(new HandleRef(null, parent), ref rect);
				}
				if (!flag)
				{
					int num = rect.right - rect.left;
					int num2 = rect.bottom - rect.top;
					rect.left = this._hwndWindowRectInScreenCoords.left;
					rect.right = rect.left + num;
					rect.top = this._hwndWindowRectInScreenCoords.top;
					rect.bottom = rect.top + num2;
				}
				if (!flag2)
				{
					int num3 = this._hwndWindowRectInScreenCoords.right - this._hwndWindowRectInScreenCoords.left;
					int num4 = this._hwndWindowRectInScreenCoords.bottom - this._hwndWindowRectInScreenCoords.top;
					rect.right = rect.left + num3;
					rect.bottom = rect.top + num4;
				}
				flag3 = (this._hwndWindowRectInScreenCoords.left != rect.left || this._hwndWindowRectInScreenCoords.top != rect.top || this._hwndWindowRectInScreenCoords.right != rect.right || this._hwndWindowRectInScreenCoords.bottom != rect.bottom);
			}
			bool flag4 = SafeNativeMethods.IsWindowVisible(this._hWnd.MakeHandleRef(this));
			if (flag4 && (this._windowPosChanging && flag3))
			{
				flag4 = false;
			}
			if (flag3 || flag4 != this._isRenderTargetEnabled)
			{
				this.UpdateWindowSettings(flag4);
			}
		}

		// Token: 0x060030E6 RID: 12518 RVA: 0x0012F926 File Offset: 0x0012DF26
		private void OnShowWindow(bool enableRenderTarget)
		{
			if (enableRenderTarget != this._isRenderTargetEnabled)
			{
				this.UpdateWindowSettings(enableRenderTarget);
			}
		}

		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x060030E7 RID: 12519 RVA: 0x0012F938 File Offset: 0x0012DF38
		// (set) Token: 0x060030E8 RID: 12520 RVA: 0x0012F93F File Offset: 0x0012DF3F
		private static NativeMethods.PROCESS_DPI_AWARENESS? ProcessDpiAwareness { get; set; } = null;

		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x060030E9 RID: 12521 RVA: 0x0012F947 File Offset: 0x0012DF47
		// (set) Token: 0x060030EA RID: 12522 RVA: 0x0012F94E File Offset: 0x0012DF4E
		private static NativeMethods.PROCESS_DPI_AWARENESS? AppManifestProcessDpiAwareness { get; set; } = null;

		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x060030EB RID: 12523 RVA: 0x0012F956 File Offset: 0x0012DF56
		// (set) Token: 0x060030EC RID: 12524 RVA: 0x0012F95E File Offset: 0x0012DF5E
		private DpiAwarenessContextValue DpiAwarenessContext { get; set; }

		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x060030ED RID: 12525 RVA: 0x0012F967 File Offset: 0x0012DF67
		internal static bool IsPerMonitorDpiScalingSupportedOnCurrentPlatform
		{
			get
			{
				return OSVersionHelper.IsOsWindows10RS1OrGreater;
			}
		}

		// Token: 0x17000960 RID: 2400
		// (get) Token: 0x060030EE RID: 12526 RVA: 0x0012F96E File Offset: 0x0012DF6E
		internal static bool IsPerMonitorDpiScalingEnabled
		{
			get
			{
				return !CoreAppContextSwitches.DoNotScaleForDpiChanges && HwndTarget.IsPerMonitorDpiScalingSupportedOnCurrentPlatform;
			}
		}

		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x060030EF RID: 12527 RVA: 0x0012F980 File Offset: 0x0012DF80
		internal static bool? IsProcessPerMonitorDpiAware
		{
			get
			{
				if (HwndTarget.ProcessDpiAwareness != null)
				{
					return new bool?(HwndTarget.ProcessDpiAwareness.Value == NativeMethods.PROCESS_DPI_AWARENESS.PROCESS_PER_MONITOR_DPI_AWARE);
				}
				return null;
			}
		}

		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x060030F0 RID: 12528 RVA: 0x0012F9BC File Offset: 0x0012DFBC
		internal static bool? IsProcessSystemAware
		{
			get
			{
				if (HwndTarget.ProcessDpiAwareness != null)
				{
					return new bool?(HwndTarget.ProcessDpiAwareness.Value == NativeMethods.PROCESS_DPI_AWARENESS.PROCESS_SYSTEM_DPI_AWARE);
				}
				return null;
			}
		}

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x060030F1 RID: 12529 RVA: 0x0012F9F8 File Offset: 0x0012DFF8
		internal static bool? IsProcessUnaware
		{
			get
			{
				if (HwndTarget.ProcessDpiAwareness != null)
				{
					return new bool?(HwndTarget.ProcessDpiAwareness.Value == NativeMethods.PROCESS_DPI_AWARENESS.PROCESS_DPI_UNAWARE);
				}
				return null;
			}
		}

		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x060030F2 RID: 12530 RVA: 0x0012FA33 File Offset: 0x0012E033
		internal bool IsWindowPerMonitorDpiAware
		{
			get
			{
				return this.DpiAwarenessContext == DpiAwarenessContextValue.PerMonitorAware || this.DpiAwarenessContext == DpiAwarenessContextValue.PerMonitorAwareVersion2;
			}
		}

		// Token: 0x060030F3 RID: 12531 RVA: 0x0012FA4B File Offset: 0x0012E04B
		private void OnEnterSizeMove()
		{
			this._userInputResize = true;
		}

		// Token: 0x060030F4 RID: 12532 RVA: 0x0012FA54 File Offset: 0x0012E054
		private void OnExitSizeMove()
		{
			if (this._windowPosChanging)
			{
				this._windowPosChanging = false;
				this.UpdateWindowSettings(true);
			}
			this._userInputResize = false;
		}

		// Token: 0x060030F5 RID: 12533 RVA: 0x0012FA74 File Offset: 0x0012E074
		private void UpdateWindowSettings()
		{
			this.UpdateWindowSettings(this._isRenderTargetEnabled, null);
		}

		// Token: 0x060030F6 RID: 12534 RVA: 0x0012FA98 File Offset: 0x0012E098
		private void UpdateWindowSettings(bool enableRenderTarget)
		{
			this.UpdateWindowSettings(enableRenderTarget, null);
		}

		// Token: 0x060030F7 RID: 12535 RVA: 0x0012FAB8 File Offset: 0x0012E0B8
		private void UpdateWindowSettings(bool enableRenderTarget, DUCE.ChannelSet? channelSet)
		{
			MediaContext mediaContext = MediaContext.From(base.Dispatcher);
			bool flag = false;
			bool flag2 = false;
			if (this._isRenderTargetEnabled != enableRenderTarget)
			{
				this._isRenderTargetEnabled = enableRenderTarget;
				flag = !enableRenderTarget;
				flag2 = enableRenderTarget;
			}
			if (!this._compositionTarget.IsOnAnyChannel)
			{
				return;
			}
			this.UpdateWindowAndClientCoordinates();
			int windowLong = UnsafeNativeMethods.GetWindowLong(this._hWnd.MakeHandleRef(this), -16);
			int windowLong2 = UnsafeNativeMethods.GetWindowLong(this._hWnd.MakeHandleRef(this), -20);
			bool flag3 = (windowLong2 & 524288) != 0;
			bool isChild = (windowLong & 1073741824) != 0;
			bool isRTL = (windowLong2 & 4194304) != 0;
			int num = this._hwndClientRectInScreenCoords.right - this._hwndClientRectInScreenCoords.left;
			int num2 = this._hwndClientRectInScreenCoords.bottom - this._hwndClientRectInScreenCoords.top;
			MILTransparencyFlags miltransparencyFlags = MILTransparencyFlags.Opaque;
			if (this._usesPerPixelOpacity)
			{
				miltransparencyFlags |= MILTransparencyFlags.PerPixelAlpha;
			}
			if (!flag3 && miltransparencyFlags != MILTransparencyFlags.Opaque)
			{
				UnsafeNativeMethods.SetWindowLong(this._hWnd.MakeHandleRef(this), -20, new IntPtr(windowLong2 | 524288));
			}
			else if (flag3 && miltransparencyFlags == MILTransparencyFlags.Opaque)
			{
				UnsafeNativeMethods.SetWindowLong(this._hWnd.MakeHandleRef(this), -20, new IntPtr(windowLong2 & -524289));
			}
			else if (flag3 && miltransparencyFlags != MILTransparencyFlags.Opaque && this._isRenderTargetEnabled && (num == 0 || num2 == 0))
			{
				NativeMethods.BLENDFUNCTION blendfunction = default(NativeMethods.BLENDFUNCTION);
				blendfunction.BlendOp = 0;
				blendfunction.SourceConstantAlpha = 0;
				UnsafeNativeMethods.UpdateLayeredWindow(this._hWnd.h, IntPtr.Zero, null, null, IntPtr.Zero, null, 0, ref blendfunction, 2);
			}
			flag3 = (miltransparencyFlags > MILTransparencyFlags.Opaque);
			if (channelSet == null)
			{
				channelSet = new DUCE.ChannelSet?(mediaContext.GetChannels());
			}
			DUCE.Channel outOfBandChannel = channelSet.Value.OutOfBandChannel;
			if (flag2)
			{
				outOfBandChannel.Commit();
				outOfBandChannel.SyncFlush();
			}
			if (!this._isRenderTargetEnabled)
			{
				this._disableCookie++;
			}
			DUCE.Channel channel = channelSet.Value.Channel;
			DUCE.CompositionTarget.UpdateWindowSettings(this._isRenderTargetEnabled ? this._compositionTarget.GetHandle(channel) : this._compositionTarget.GetHandle(outOfBandChannel), this._hwndClientRectInScreenCoords, Colors.Transparent, 1f, flag3 ? (this._usesPerPixelOpacity ? MILWindowLayerType.ApplicationManagedLayer : MILWindowLayerType.SystemManagedLayer) : MILWindowLayerType.NotLayered, miltransparencyFlags, isChild, isRTL, this._isRenderTargetEnabled, this._disableCookie, this._isRenderTargetEnabled ? channel : outOfBandChannel);
			if (this._isRenderTargetEnabled)
			{
				mediaContext.PostRender();
				return;
			}
			if (flag)
			{
				outOfBandChannel.CloseBatch();
				outOfBandChannel.Commit();
				outOfBandChannel.SyncFlush();
			}
			UnsafeNativeMethods.PostMessage(new HandleRef(this, this._hWnd), HwndTarget.s_updateWindowSettings, IntPtr.Zero, IntPtr.Zero);
		}

		// Token: 0x17000965 RID: 2405
		// (set) Token: 0x060030F8 RID: 12536 RVA: 0x0012FD4C File Offset: 0x0012E34C
		public override Visual RootVisual
		{
			set
			{
				base.RootVisual = value;
				if (value != null)
				{
					bool? isProcessPerMonitorDpiAware = HwndTarget.IsProcessPerMonitorDpiAware;
					bool flag = true;
					if (isProcessPerMonitorDpiAware.GetValueOrDefault() == flag & isProcessPerMonitorDpiAware != null)
					{
						DpiFlags dpiFlags = DpiUtil.UpdateDpiScalesAndGetIndex(this._currentDpiScale.PixelsPerInchX, this._currentDpiScale.PixelsPerInchY);
						DpiScale newDpiScale = new DpiScale(UIElement.DpiScaleXValues[dpiFlags.Index], UIElement.DpiScaleYValues[dpiFlags.Index]);
						this.RootVisual.RecursiveSetDpiScaleVisualFlags(new DpiRecursiveChangeArgs(dpiFlags, this.RootVisual.GetDpi(), newDpiScale));
					}
					UnsafeNativeMethods.NotifyWinEvent(1879048191, this._hWnd.MakeHandleRef(this), 0, 0);
				}
			}
		}

		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x060030F9 RID: 12537 RVA: 0x0012FDFC File Offset: 0x0012E3FC
		public override Matrix TransformToDevice
		{
			get
			{
				base.VerifyAPIReadOnly();
				Matrix identity = Matrix.Identity;
				identity.Scale(this._currentDpiScale.DpiScaleX, this._currentDpiScale.DpiScaleY);
				return identity;
			}
		}

		// Token: 0x17000967 RID: 2407
		// (get) Token: 0x060030FA RID: 12538 RVA: 0x0012FE34 File Offset: 0x0012E434
		public override Matrix TransformFromDevice
		{
			get
			{
				base.VerifyAPIReadOnly();
				Matrix identity = Matrix.Identity;
				identity.Scale(1.0 / this._currentDpiScale.DpiScaleX, 1.0 / this._currentDpiScale.DpiScaleY);
				return identity;
			}
		}

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x060030FB RID: 12539 RVA: 0x0012FE7F File Offset: 0x0012E47F
		// (set) Token: 0x060030FC RID: 12540 RVA: 0x0012FE90 File Offset: 0x0012E490
		public Color BackgroundColor
		{
			get
			{
				base.VerifyAPIReadOnly();
				return this._backgroundColor;
			}
			set
			{
				base.VerifyAPIReadWrite();
				if (this._backgroundColor != value)
				{
					this._backgroundColor = value;
					MediaContext mediaContext = MediaContext.From(base.Dispatcher);
					DUCE.Channel channel = mediaContext.GetChannels().Channel;
					if (channel != null)
					{
						DUCE.CompositionTarget.SetClearColor(this._compositionTarget.GetHandle(channel), this._backgroundColor, channel);
						mediaContext.PostRender();
					}
				}
			}
		}

		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x060030FD RID: 12541 RVA: 0x0012FEF1 File Offset: 0x0012E4F1
		// (set) Token: 0x060030FE RID: 12542 RVA: 0x0012FEFF File Offset: 0x0012E4FF
		public bool UsesPerPixelOpacity
		{
			get
			{
				base.VerifyAPIReadOnly();
				return this._usesPerPixelOpacity;
			}
			internal set
			{
				base.VerifyAPIReadWrite();
				if (this._usesPerPixelOpacity != value)
				{
					this._usesPerPixelOpacity = value;
					this.UpdateWindowSettings();
				}
			}
		}

		// Token: 0x060030FF RID: 12543 RVA: 0x0012FF1D File Offset: 0x0012E51D
		private void EnsureNotificationWindow()
		{
			if (HwndTarget._notificationWindowHelper == null)
			{
				HwndTarget._notificationWindowHelper = new HwndTarget.NotificationWindowHelper();
			}
		}

		// Token: 0x04001F9B RID: 8091
		private static readonly object s_lockObject = new object();

		// Token: 0x04001F9C RID: 8092
		private static WindowMessage s_updateWindowSettings;

		// Token: 0x04001F9D RID: 8093
		private static WindowMessage s_needsRePresentOnWake;

		// Token: 0x04001F9E RID: 8094
		private static WindowMessage s_DisplayDevicesAvailabilityChanged;

		// Token: 0x04001F9F RID: 8095
		private static readonly IntPtr Handled = new IntPtr(1);

		// Token: 0x04001FA0 RID: 8096
		private static readonly IntPtr Unhandled = IntPtr.Zero;

		// Token: 0x04001FA1 RID: 8097
		private MatrixTransform _worldTransform;

		// Token: 0x04001FA2 RID: 8098
		private DpiScale2 _currentDpiScale;

		// Token: 0x04001FA3 RID: 8099
		private SecurityCriticalDataForSet<RenderMode> _renderModePreference = new SecurityCriticalDataForSet<RenderMode>(RenderMode.Default);

		// Token: 0x04001FA4 RID: 8100
		private NativeMethods.HWND _hWnd;

		// Token: 0x04001FA5 RID: 8101
		private NativeMethods.RECT _hwndClientRectInScreenCoords;

		// Token: 0x04001FA6 RID: 8102
		private NativeMethods.RECT _hwndWindowRectInScreenCoords;

		// Token: 0x04001FA7 RID: 8103
		private Color _backgroundColor = Color.FromRgb(0, 0, 0);

		// Token: 0x04001FA8 RID: 8104
		private DUCE.MultiChannelResource _compositionTarget;

		// Token: 0x04001FA9 RID: 8105
		private bool _isRenderTargetEnabled = true;

		// Token: 0x04001FAA RID: 8106
		private bool _usesPerPixelOpacity;

		// Token: 0x04001FAB RID: 8107
		private int _disableCookie;

		// Token: 0x04001FAC RID: 8108
		private bool _isMinimized;

		// Token: 0x04001FAD RID: 8109
		private bool _isSessionDisconnected;

		// Token: 0x04001FAE RID: 8110
		private bool _isSuspended;

		// Token: 0x04001FAF RID: 8111
		private bool _userInputResize;

		// Token: 0x04001FB0 RID: 8112
		private bool _needsRePresentOnWake;

		// Token: 0x04001FB1 RID: 8113
		private bool _hasRePresentedSinceWake;

		// Token: 0x04001FB2 RID: 8114
		private bool _displayDevicesAvailable = MediaContext.ShouldRenderEvenWhenNoDisplayDevicesAreAvailable;

		// Token: 0x04001FB3 RID: 8115
		private bool _wasWmPaintProcessingDeferred;

		// Token: 0x04001FB4 RID: 8116
		private int? _sessionId;

		// Token: 0x04001FB5 RID: 8117
		private DateTime _lastWakeOrUnlockEvent;

		// Token: 0x04001FB6 RID: 8118
		private const double _allowedPresentFailureDelay = 10.0;

		// Token: 0x04001FB7 RID: 8119
		private DispatcherTimer _restoreDT;

		// Token: 0x04001FB8 RID: 8120
		private bool _windowPosChanging;

		// Token: 0x04001FBC RID: 8124
		[ThreadStatic]
		private static HwndTarget.NotificationWindowHelper _notificationWindowHelper;

		// Token: 0x020005A2 RID: 1442
		private class MonitorPowerEventArgs : EventArgs
		{
			// Token: 0x06003A02 RID: 14850 RVA: 0x0014EBEB File Offset: 0x0014D1EB
			public MonitorPowerEventArgs(bool powerOn)
			{
				this.PowerOn = powerOn;
			}

			// Token: 0x17000C5C RID: 3164
			// (get) Token: 0x06003A03 RID: 14851 RVA: 0x0014EBFA File Offset: 0x0014D1FA
			// (set) Token: 0x06003A04 RID: 14852 RVA: 0x0014EC02 File Offset: 0x0014D202
			public bool PowerOn { get; private set; }
		}

		// Token: 0x020005A3 RID: 1443
		private class NotificationWindowHelper : IDisposable
		{
			// Token: 0x1400019A RID: 410
			// (add) Token: 0x06003A05 RID: 14853 RVA: 0x0014EC0C File Offset: 0x0014D20C
			// (remove) Token: 0x06003A06 RID: 14854 RVA: 0x0014EC44 File Offset: 0x0014D244
			public event EventHandler<HwndTarget.MonitorPowerEventArgs> MonitorPowerEvent;

			// Token: 0x06003A07 RID: 14855 RVA: 0x0014EC7C File Offset: 0x0014D27C
			public unsafe NotificationWindowHelper()
			{
				if (Utilities.IsOSVistaOrNewer)
				{
					this._notificationHook = new HwndWrapperHook(this.NotificationFilterMessage);
					HwndWrapperHook[] hooks = new HwndWrapperHook[]
					{
						this._notificationHook
					};
					this._notificationHwnd = new HwndWrapper(0, 0, 0, 0, 0, 0, 0, "", IntPtr.Zero, hooks);
					Guid guid = new Guid(NativeMethods.GUID_MONITOR_POWER_ON.ToByteArray());
					this._hPowerNotify = UnsafeNativeMethods.RegisterPowerSettingNotification(this._notificationHwnd.Handle, &guid, 0);
				}
			}

			// Token: 0x06003A08 RID: 14856 RVA: 0x0014ED0C File Offset: 0x0014D30C
			public void Dispose()
			{
				if (this._hPowerNotify != IntPtr.Zero)
				{
					UnsafeNativeMethods.UnregisterPowerSettingNotification(this._hPowerNotify);
					this._hPowerNotify = IntPtr.Zero;
				}
				this.MonitorPowerEvent = null;
				this._hwndTargetCount = 0;
				if (this._notificationHwnd != null)
				{
					this._notificationHwnd.Dispose();
					this._notificationHwnd = null;
				}
			}

			// Token: 0x06003A09 RID: 14857 RVA: 0x0014ED6A File Offset: 0x0014D36A
			public void AttachHwndTarget(HwndTarget hwndTarget)
			{
				this.MonitorPowerEvent += hwndTarget.OnMonitorPowerEvent;
				if (this._hwndTargetCount > 0)
				{
					hwndTarget.OnMonitorPowerEvent(null, this._monitorOn, false);
				}
				this._hwndTargetCount++;
			}

			// Token: 0x06003A0A RID: 14858 RVA: 0x0014EDA3 File Offset: 0x0014D3A3
			public bool DetachHwndTarget(HwndTarget hwndTarget)
			{
				this.MonitorPowerEvent -= hwndTarget.OnMonitorPowerEvent;
				this._hwndTargetCount--;
				return this._hwndTargetCount == 0;
			}

			// Token: 0x06003A0B RID: 14859 RVA: 0x0014EDD0 File Offset: 0x0014D3D0
			private unsafe IntPtr NotificationFilterMessage(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
			{
				IntPtr zero = IntPtr.Zero;
				if (msg == 536)
				{
					if (NativeMethods.IntPtrToInt32(wParam) == 32787)
					{
						NativeMethods.POWERBROADCAST_SETTING* ptr = (NativeMethods.POWERBROADCAST_SETTING*)((void*)lParam);
						if (ptr->PowerSetting == NativeMethods.GUID_MONITOR_POWER_ON)
						{
							if (ptr->Data == 0)
							{
								this._monitorOn = false;
							}
							else
							{
								this._monitorOn = true;
							}
							if (this.MonitorPowerEvent != null)
							{
								this.MonitorPowerEvent(null, new HwndTarget.MonitorPowerEventArgs(this._monitorOn));
								return zero;
							}
						}
					}
				}
				else
				{
					handled = false;
				}
				return zero;
			}

			// Token: 0x04002621 RID: 9761
			private HwndWrapper _notificationHwnd;

			// Token: 0x04002622 RID: 9762
			private HwndWrapperHook _notificationHook;

			// Token: 0x04002623 RID: 9763
			private int _hwndTargetCount;

			// Token: 0x04002625 RID: 9765
			private bool _monitorOn = true;

			// Token: 0x04002626 RID: 9766
			private IntPtr _hPowerNotify;
		}
	}
}
