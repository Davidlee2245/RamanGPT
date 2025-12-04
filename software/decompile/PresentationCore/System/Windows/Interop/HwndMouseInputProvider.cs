using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using MS.Internal;
using MS.Internal.Interop;
using MS.Utility;
using MS.Win32;

namespace System.Windows.Interop
{
	// Token: 0x02000591 RID: 1425
	internal sealed class HwndMouseInputProvider : DispatcherObject, IMouseInputProvider, IInputProvider, IDisposable
	{
		// Token: 0x0600390C RID: 14604 RVA: 0x0014C780 File Offset: 0x0014AD80
		internal HwndMouseInputProvider(HwndSource source)
		{
			this._site = new SecurityCriticalDataClass<InputProviderSite>(InputManager.Current.RegisterInputProvider(this));
			this._source = new SecurityCriticalDataClass<HwndSource>(source);
			this._setCursorState = HwndMouseInputProvider.SetCursorState.SetCursorNotReceived;
			this._haveCapture = false;
			this._queryCursorOperation = null;
		}

		// Token: 0x0600390D RID: 14605 RVA: 0x0014C7D8 File Offset: 0x0014ADD8
		public void Dispose()
		{
			if (this._site != null)
			{
				this.StopTracking(this._source.Value.CriticalHandle);
				try
				{
					if (this._source.Value.HasCapture)
					{
						SafeNativeMethods.ReleaseCapture();
					}
				}
				catch (Win32Exception)
				{
				}
				try
				{
					IntPtr capture = SafeNativeMethods.GetCapture();
					this.PossiblyDeactivate(capture, false);
				}
				catch (Win32Exception)
				{
				}
				this._site.Value.Dispose();
				this._site = null;
			}
			this._source = null;
		}

		// Token: 0x0600390E RID: 14606 RVA: 0x0014C870 File Offset: 0x0014AE70
		bool IInputProvider.ProvidesInputForRootVisual(Visual v)
		{
			return this._source.Value.RootVisual == v;
		}

		// Token: 0x0600390F RID: 14607 RVA: 0x0014C885 File Offset: 0x0014AE85
		void IInputProvider.NotifyDeactivate()
		{
			if (this._active)
			{
				this.StopTracking(this._source.Value.CriticalHandle);
				this._active = false;
			}
		}

		// Token: 0x06003910 RID: 14608 RVA: 0x0014C8AC File Offset: 0x0014AEAC
		bool IMouseInputProvider.SetCursor(Cursor cursor)
		{
			bool result = false;
			if (this._setCursorState != HwndMouseInputProvider.SetCursorState.SetCursorDisabled)
			{
				try
				{
					SafeNativeMethods.SetCursor(cursor.Handle);
					result = true;
				}
				catch (Win32Exception)
				{
				}
			}
			return result;
		}

		// Token: 0x06003911 RID: 14609 RVA: 0x0014C8E8 File Offset: 0x0014AEE8
		bool IMouseInputProvider.CaptureMouse()
		{
			if (this._isDwmProcess)
			{
				return true;
			}
			bool flag = true;
			try
			{
				SafeNativeMethods.SetCapture(new HandleRef(this, this._source.Value.CriticalHandle));
				if (SafeNativeMethods.GetCapture() != this._source.Value.CriticalHandle)
				{
					flag = false;
				}
			}
			catch (Win32Exception)
			{
				flag = false;
			}
			if (flag)
			{
				this._haveCapture = true;
			}
			if (flag && !this._active)
			{
				NativeMethods.POINT point = new NativeMethods.POINT();
				flag = UnsafeNativeMethods.TryGetCursorPos(point);
				if (flag)
				{
					try
					{
						SafeNativeMethods.ScreenToClient(new HandleRef(this, this._source.Value.CriticalHandle), point);
					}
					catch (Win32Exception)
					{
						flag = false;
					}
					if (flag)
					{
						this.ReportInput(this._source.Value.CriticalHandle, InputMode.Foreground, this._msgTime, RawMouseActions.AbsoluteMove, point.x, point.y, 0);
					}
				}
			}
			return flag;
		}

		// Token: 0x06003912 RID: 14610 RVA: 0x0014C9D8 File Offset: 0x0014AFD8
		void IMouseInputProvider.ReleaseMouseCapture()
		{
			this._haveCapture = false;
			if (this._isDwmProcess)
			{
				return;
			}
			try
			{
				SafeNativeMethods.ReleaseCapture();
			}
			catch (Win32Exception)
			{
			}
		}

		// Token: 0x06003913 RID: 14611 RVA: 0x0014CA14 File Offset: 0x0014B014
		int IMouseInputProvider.GetIntermediatePoints(IInputElement relativeTo, Point[] points)
		{
			int num = -1;
			try
			{
				if (points != null && relativeTo != null)
				{
					DependencyObject containingVisual = InputElement.GetContainingVisual(relativeTo as DependencyObject);
					HwndSource hwndSource = PresentationSource.FromDependencyObject(containingVisual) as HwndSource;
					if (hwndSource != null)
					{
						int systemMetrics = UnsafeNativeMethods.GetSystemMetrics(SM.CXVIRTUALSCREEN);
						int systemMetrics2 = UnsafeNativeMethods.GetSystemMetrics(SM.CYVIRTUALSCREEN);
						int systemMetrics3 = UnsafeNativeMethods.GetSystemMetrics(SM.XVIRTUALSCREEN);
						int systemMetrics4 = UnsafeNativeMethods.GetSystemMetrics(SM.YVIRTUALSCREEN);
						uint num2 = 1U;
						NativeMethods.MOUSEMOVEPOINT structure = default(NativeMethods.MOUSEMOVEPOINT);
						NativeMethods.MOUSEMOVEPOINT[] array = new NativeMethods.MOUSEMOVEPOINT[64];
						structure.x = this._latestMovePoint.x;
						structure.y = this._latestMovePoint.y;
						structure.time = 0;
						int mouseMovePointsEx = UnsafeNativeMethods.GetMouseMovePointsEx((uint)Marshal.SizeOf<NativeMethods.MOUSEMOVEPOINT>(structure), ref structure, array, 64, num2);
						if (mouseMovePointsEx == -1)
						{
							throw new Win32Exception();
						}
						num = 0;
						bool flag = true;
						int num3 = 0;
						while (num3 < mouseMovePointsEx && num < points.Length)
						{
							if (!flag)
							{
								goto IL_139;
							}
							if (array[num3].time < this._latestMovePoint.time || (array[num3].time == this._latestMovePoint.time && array[num3].x == this._latestMovePoint.x && array[num3].y == this._latestMovePoint.y))
							{
								flag = false;
								goto IL_139;
							}
							IL_2B9:
							num3++;
							continue;
							IL_139:
							if (array[num3].time >= this._previousMovePoint.time && (array[num3].time != this._previousMovePoint.time || array[num3].x != this._previousMovePoint.x || array[num3].y != this._previousMovePoint.y))
							{
								Point point = new Point((double)array[num3].x, (double)array[num3].y);
								if (num2 != 1U)
								{
									if (num2 == 2U)
									{
										point.X = (point.X * (double)(systemMetrics - 1) - (double)(systemMetrics3 * 65536)) / (double)systemMetrics;
										point.Y = (point.Y * (double)(systemMetrics2 - 1) - (double)(systemMetrics4 * 65536)) / (double)systemMetrics2;
									}
								}
								else
								{
									if (point.X > 32767.0)
									{
										point.X -= 65536.0;
									}
									if (point.Y > 32767.0)
									{
										point.Y -= 65536.0;
									}
								}
								point = PointUtil.ScreenToClient(point, hwndSource);
								point = PointUtil.ClientToRoot(point, hwndSource);
								GeneralTransform generalTransform = hwndSource.RootVisual.TransformToDescendant(VisualTreeHelper.GetContainingVisual2D(containingVisual));
								if (generalTransform != null)
								{
									generalTransform.TryTransform(point, out point);
								}
								points[num++] = point;
								goto IL_2B9;
							}
							break;
						}
					}
				}
			}
			catch (Win32Exception)
			{
				num = -1;
			}
			return num;
		}

		// Token: 0x06003914 RID: 14612 RVA: 0x0014CD14 File Offset: 0x0014B314
		internal unsafe IntPtr FilterMessage(IntPtr hwnd, WindowMessage msg, IntPtr wParam, IntPtr lParam, ref bool handled)
		{
			IntPtr zero = IntPtr.Zero;
			if (this._source == null || this._source.Value == null)
			{
				return zero;
			}
			this._msgTime = 0;
			try
			{
				this._msgTime = SafeNativeMethods.GetMessageTime();
			}
			catch (Win32Exception)
			{
			}
			if (msg == WindowMessage.WM_MOUSEQUERY)
			{
				if (!this._isDwmProcess)
				{
					this._isDwmProcess = true;
				}
				UnsafeNativeMethods.MOUSEQUERY* ptr = (UnsafeNativeMethods.MOUSEQUERY*)((void*)lParam);
				if (ptr->uMsg == 512U)
				{
					msg = (WindowMessage)ptr->uMsg;
					wParam = ptr->wParam;
					lParam = this.MakeLPARAM(ptr->ptX, ptr->ptY);
				}
			}
			if (msg <= WindowMessage.WM_SETCURSOR)
			{
				if (msg != WindowMessage.WM_CANCELMODE)
				{
					if (msg != WindowMessage.WM_SETCURSOR)
					{
						goto IL_4F5;
					}
				}
				else
				{
					try
					{
						if (this._source.Value.HasCapture)
						{
							SafeNativeMethods.ReleaseCapture();
						}
						goto IL_4F5;
					}
					catch (Win32Exception)
					{
						goto IL_4F5;
					}
				}
				if (this._queryCursorOperation == null)
				{
					this._queryCursorOperation = base.Dispatcher.BeginInvoke(DispatcherPriority.Input, new DispatcherOperationCallback(delegate(object sender)
					{
						if (this._active)
						{
							Mouse.UpdateCursor();
						}
						this._queryCursorOperation = null;
						return null;
					}), null);
				}
				this._setCursorState = HwndMouseInputProvider.SetCursorState.SetCursorReceived;
				if (NativeMethods.SignedLOWORD((int)lParam) == 1)
				{
					handled = true;
				}
			}
			else if (msg != WindowMessage.WM_NCDESTROY)
			{
				switch (msg)
				{
				case WindowMessage.WM_MOUSEMOVE:
				{
					int x = NativeMethods.SignedLOWORD(lParam);
					int y = NativeMethods.SignedHIWORD(lParam);
					if (this._queryCursorOperation != null)
					{
						this._queryCursorOperation.Abort();
						this._queryCursorOperation = null;
					}
					if (this._haveCapture)
					{
						this._setCursorState = HwndMouseInputProvider.SetCursorState.SetCursorReceived;
					}
					else if (this._setCursorState == HwndMouseInputProvider.SetCursorState.SetCursorNotReceived)
					{
						this._setCursorState = HwndMouseInputProvider.SetCursorState.SetCursorDisabled;
					}
					else if (this._setCursorState == HwndMouseInputProvider.SetCursorState.SetCursorReceived)
					{
						this._setCursorState = HwndMouseInputProvider.SetCursorState.SetCursorNotReceived;
					}
					handled = this.ReportInput(hwnd, InputMode.Foreground, this._msgTime, RawMouseActions.AbsoluteMove, x, y, 0);
					goto IL_4F5;
				}
				case WindowMessage.WM_LBUTTONDOWN:
				case WindowMessage.WM_LBUTTONDBLCLK:
					break;
				case WindowMessage.WM_LBUTTONUP:
				{
					int x2 = NativeMethods.SignedLOWORD(lParam);
					int y2 = NativeMethods.SignedHIWORD(lParam);
					handled = this.ReportInput(hwnd, InputMode.Foreground, this._msgTime, RawMouseActions.Button1Release, x2, y2, 0);
					goto IL_4F5;
				}
				case WindowMessage.WM_RBUTTONDOWN:
				case WindowMessage.WM_RBUTTONDBLCLK:
				{
					int x3 = NativeMethods.SignedLOWORD(lParam);
					int y3 = NativeMethods.SignedHIWORD(lParam);
					handled = this.ReportInput(hwnd, InputMode.Foreground, this._msgTime, RawMouseActions.Button2Press, x3, y3, 0);
					goto IL_4F5;
				}
				case WindowMessage.WM_RBUTTONUP:
				{
					int x4 = NativeMethods.SignedLOWORD(lParam);
					int y4 = NativeMethods.SignedHIWORD(lParam);
					handled = this.ReportInput(hwnd, InputMode.Foreground, this._msgTime, RawMouseActions.Button2Release, x4, y4, 0);
					goto IL_4F5;
				}
				case WindowMessage.WM_MBUTTONDOWN:
				case WindowMessage.WM_MBUTTONDBLCLK:
				{
					int x5 = NativeMethods.SignedLOWORD(lParam);
					int y5 = NativeMethods.SignedHIWORD(lParam);
					handled = this.ReportInput(hwnd, InputMode.Foreground, this._msgTime, RawMouseActions.Button3Press, x5, y5, 0);
					goto IL_4F5;
				}
				case WindowMessage.WM_MBUTTONUP:
				{
					int x6 = NativeMethods.SignedLOWORD(lParam);
					int y6 = NativeMethods.SignedHIWORD(lParam);
					handled = this.ReportInput(hwnd, InputMode.Foreground, this._msgTime, RawMouseActions.Button3Release, x6, y6, 0);
					goto IL_4F5;
				}
				case WindowMessage.WM_MOUSEWHEEL:
				{
					int wheel = NativeMethods.SignedHIWORD(wParam);
					int x7 = NativeMethods.SignedLOWORD(lParam);
					int y7 = NativeMethods.SignedHIWORD(lParam);
					NativeMethods.POINT point = new NativeMethods.POINT(x7, y7);
					try
					{
						SafeNativeMethods.ScreenToClient(new HandleRef(this, hwnd), point);
						x7 = point.x;
						y7 = point.y;
						handled = this.ReportInput(hwnd, InputMode.Foreground, this._msgTime, RawMouseActions.VerticalWheelRotate, x7, y7, wheel);
						goto IL_4F5;
					}
					catch (Win32Exception)
					{
						goto IL_4F5;
					}
					break;
				}
				case WindowMessage.WM_XBUTTONDOWN:
				case WindowMessage.WM_XBUTTONDBLCLK:
				{
					int num = NativeMethods.SignedHIWORD(wParam);
					int x8 = NativeMethods.SignedLOWORD(lParam);
					int y8 = NativeMethods.SignedHIWORD(lParam);
					RawMouseActions actions = RawMouseActions.None;
					if (num == 1)
					{
						actions = RawMouseActions.Button4Press;
					}
					else if (num == 2)
					{
						actions = RawMouseActions.Button5Press;
					}
					handled = this.ReportInput(hwnd, InputMode.Foreground, this._msgTime, actions, x8, y8, 0);
					goto IL_4F5;
				}
				case WindowMessage.WM_XBUTTONUP:
				{
					int num2 = NativeMethods.SignedHIWORD(wParam);
					int x9 = NativeMethods.SignedLOWORD(lParam);
					int y9 = NativeMethods.SignedHIWORD(lParam);
					RawMouseActions actions2 = RawMouseActions.None;
					if (num2 == 1)
					{
						actions2 = RawMouseActions.Button4Release;
					}
					else if (num2 == 2)
					{
						actions2 = RawMouseActions.Button5Release;
					}
					handled = this.ReportInput(hwnd, InputMode.Foreground, this._msgTime, actions2, x9, y9, 0);
					goto IL_4F5;
				}
				case WindowMessage.WM_MOUSEHWHEEL:
				case (WindowMessage)527:
				case WindowMessage.WM_PARENTNOTIFY:
				case WindowMessage.WM_ENTERMENULOOP:
				case WindowMessage.WM_EXITMENULOOP:
				case WindowMessage.WM_NEXTMENU:
				case WindowMessage.WM_SIZING:
					goto IL_4F5;
				case WindowMessage.WM_CAPTURECHANGED:
					goto IL_419;
				default:
					if (msg != WindowMessage.WM_MOUSELEAVE)
					{
						goto IL_4F5;
					}
					this.StopTracking(hwnd);
					try
					{
						IntPtr capture = SafeNativeMethods.GetCapture();
						IntPtr criticalHandle = this._source.Value.CriticalHandle;
						if (capture != criticalHandle)
						{
							this.PossiblyDeactivate(capture, false);
						}
						goto IL_4F5;
					}
					catch (Win32Exception)
					{
						goto IL_4F5;
					}
					goto IL_419;
				}
				int x10 = NativeMethods.SignedLOWORD(lParam);
				int y10 = NativeMethods.SignedHIWORD(lParam);
				handled = this.ReportInput(hwnd, InputMode.Foreground, this._msgTime, RawMouseActions.Button1Press, x10, y10, 0);
				goto IL_4F5;
				IL_419:
				if (lParam != this._source.Value.CriticalHandle)
				{
					this._haveCapture = false;
					if (this._setCursorState == HwndMouseInputProvider.SetCursorState.SetCursorReceived)
					{
						this._setCursorState = HwndMouseInputProvider.SetCursorState.SetCursorNotReceived;
					}
					if (!this.IsOurWindow(lParam) && this._active)
					{
						this.ReportInput(hwnd, InputMode.Foreground, this._msgTime, RawMouseActions.CancelCapture, 0, 0, 0);
					}
					if (lParam != IntPtr.Zero || !this._tracking)
					{
						this.PossiblyDeactivate(lParam, true);
					}
				}
			}
			else
			{
				this.Dispose();
			}
			IL_4F5:
			if (handled && EventTrace.IsEnabled(EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordInput, EventTrace.Level.Info))
			{
				int num3 = 0;
				if (this._source != null && !this._source.Value.IsDisposed && this._source.Value.CompositionTarget != null)
				{
					num3 = this._source.Value.CompositionTarget.Dispatcher.GetHashCode();
				}
				int num4 = (int)((long)wParam);
				int num5 = (int)((long)lParam);
				EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientInputMessage, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordInput, EventTrace.Level.Info, new object[]
				{
					num3,
					hwnd.ToInt64(),
					msg,
					num4,
					num5
				});
			}
			return zero;
		}

		// Token: 0x06003915 RID: 14613 RVA: 0x0014D310 File Offset: 0x0014B910
		private void PossiblyDeactivate(IntPtr hwndCapture, bool stillActiveIfOverSelf)
		{
			if (this._source == null || this._source.Value == null)
			{
				return;
			}
			if (this._isDwmProcess)
			{
				return;
			}
			IntPtr intPtr = hwndCapture;
			if (intPtr == IntPtr.Zero)
			{
				NativeMethods.POINT point = new NativeMethods.POINT();
				int n = 0;
				try
				{
					n = SafeNativeMethods.GetMessagePos();
				}
				catch (Win32Exception)
				{
				}
				point.x = NativeMethods.SignedLOWORD(n);
				point.y = NativeMethods.SignedHIWORD(n);
				try
				{
					intPtr = UnsafeNativeMethods.WindowFromPoint(point.x, point.y);
				}
				catch (Win32Exception)
				{
				}
				if (!stillActiveIfOverSelf && intPtr == this._source.Value.CriticalHandle)
				{
					intPtr = IntPtr.Zero;
				}
				if (intPtr != IntPtr.Zero)
				{
					try
					{
						NativeMethods.RECT rect = default(NativeMethods.RECT);
						SafeNativeMethods.GetClientRect(new HandleRef(this, intPtr), ref rect);
						SafeNativeMethods.ScreenToClient(new HandleRef(this, intPtr), point);
						if (point.x < rect.left || point.x >= rect.right || point.y < rect.top || point.y >= rect.bottom)
						{
							intPtr = IntPtr.Zero;
						}
					}
					catch (Win32Exception)
					{
					}
				}
			}
			if (!this.IsOurWindow(intPtr))
			{
				this.ReportInput(this._source.Value.CriticalHandle, InputMode.Foreground, this._msgTime, RawMouseActions.Deactivate, 0, 0, 0);
				return;
			}
			this._active = false;
		}

		// Token: 0x06003916 RID: 14614 RVA: 0x0014D484 File Offset: 0x0014BA84
		private void StartTracking(IntPtr hwnd)
		{
			if (!this._tracking && !this._isDwmProcess)
			{
				this._tme.hwndTrack = hwnd;
				this._tme.dwFlags = 2;
				try
				{
					SafeNativeMethods.TrackMouseEvent(this._tme);
					this._tracking = true;
				}
				catch (Win32Exception)
				{
				}
			}
		}

		// Token: 0x06003917 RID: 14615 RVA: 0x0014D4E4 File Offset: 0x0014BAE4
		private void StopTracking(IntPtr hwnd)
		{
			if (this._tracking && !this._isDwmProcess)
			{
				this._tme.hwndTrack = hwnd;
				this._tme.dwFlags = -2147483646;
				try
				{
					SafeNativeMethods.TrackMouseEvent(this._tme);
					this._tracking = false;
				}
				catch (Win32Exception)
				{
				}
			}
		}

		// Token: 0x06003918 RID: 14616 RVA: 0x0014D548 File Offset: 0x0014BB48
		private IntPtr MakeLPARAM(int high, int low)
		{
			return (IntPtr)(high << 16 | (low & 65535));
		}

		// Token: 0x06003919 RID: 14617 RVA: 0x0014D55C File Offset: 0x0014BB5C
		private bool IsOurWindow(IntPtr hwnd)
		{
			bool result;
			if (hwnd != IntPtr.Zero)
			{
				HwndSource hwndSource = HwndSource.CriticalFromHwnd(hwnd);
				result = (hwndSource != null && hwndSource.Dispatcher == this._source.Value.Dispatcher);
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600391A RID: 14618 RVA: 0x0014D5AC File Offset: 0x0014BBAC
		private bool ReportInput(IntPtr hwnd, InputMode mode, int timestamp, RawMouseActions actions, int x, int y, int wheel)
		{
			if (this._source == null || this._source.Value == null)
			{
				return false;
			}
			PresentationSource presentationSource = this._source.Value;
			CompositionTarget compositionTarget = presentationSource.CompositionTarget;
			if (this._site == null || presentationSource.IsDisposed || compositionTarget == null)
			{
				if (!this._active)
				{
					return false;
				}
				actions = RawMouseActions.Deactivate;
			}
			if ((actions & RawMouseActions.Deactivate) == RawMouseActions.Deactivate)
			{
				this.StopTracking(hwnd);
				this._active = false;
			}
			else if ((actions & RawMouseActions.CancelCapture) != RawMouseActions.CancelCapture)
			{
				if (!this._active && (actions & RawMouseActions.VerticalWheelRotate) == RawMouseActions.VerticalWheelRotate)
				{
					MouseDevice primaryMouseDevice = this._site.Value.CriticalInputManager.PrimaryMouseDevice;
					if (primaryMouseDevice != null && primaryMouseDevice.CriticalActiveSource != null)
					{
						presentationSource = primaryMouseDevice.CriticalActiveSource;
					}
				}
				else
				{
					if (!this._active)
					{
						IntPtr value = SafeNativeMethods.GetCapture();
						if (hwnd != value)
						{
							NativeMethods.POINT point = new NativeMethods.POINT();
							try
							{
								UnsafeNativeMethods.GetCursorPos(point);
							}
							catch (Win32Exception)
							{
							}
							try
							{
								value = UnsafeNativeMethods.WindowFromPoint(point.x, point.y);
							}
							catch (Win32Exception)
							{
							}
							if (hwnd != value)
							{
								return false;
							}
						}
						actions |= RawMouseActions.Activate;
						this._active = true;
						this._lastX = x;
						this._lastY = y;
					}
					this.StartTracking(hwnd);
					if ((actions & RawMouseActions.AbsoluteMove) == RawMouseActions.None)
					{
						if (x != this._lastX || y != this._lastY)
						{
							actions |= RawMouseActions.AbsoluteMove;
						}
					}
					else
					{
						this._lastX = x;
						this._lastY = y;
					}
					if ((actions & RawMouseActions.AbsoluteMove) != RawMouseActions.None)
					{
						this.RecordMouseMove(x, y, this._msgTime);
					}
					if ((actions & (RawMouseActions.Activate | RawMouseActions.AbsoluteMove)) != RawMouseActions.None)
					{
						try
						{
							if ((SafeNativeMethods.GetWindowStyle(new HandleRef(this, this._source.Value.CriticalHandle), true) & 4194304) == 4194304)
							{
								NativeMethods.RECT rect = default(NativeMethods.RECT);
								SafeNativeMethods.GetClientRect(new HandleRef(this, this._source.Value.Handle), ref rect);
								x = rect.right - x;
							}
						}
						catch (Win32Exception)
						{
						}
					}
				}
			}
			IntPtr extraInformation = IntPtr.Zero;
			try
			{
				extraInformation = UnsafeNativeMethods.GetMessageExtraInfo();
			}
			catch (Win32Exception)
			{
			}
			RawMouseInputReport inputReport = new RawMouseInputReport(mode, timestamp, presentationSource, actions, x, y, wheel, extraInformation);
			return this._site.Value.ReportInput(inputReport);
		}

		// Token: 0x0600391B RID: 14619 RVA: 0x0014D810 File Offset: 0x0014BE10
		private void RecordMouseMove(int x, int y, int timestamp)
		{
			Point pointClient = new Point((double)x, (double)y);
			pointClient = PointUtil.ClientToScreen(pointClient, this._source.Value);
			this._previousMovePoint = this._latestMovePoint;
			this._latestMovePoint.x = ((int)pointClient.X & 65535);
			this._latestMovePoint.y = ((int)pointClient.Y & 65535);
			this._latestMovePoint.time = timestamp;
		}

		// Token: 0x040025D4 RID: 9684
		private SecurityCriticalDataClass<HwndSource> _source;

		// Token: 0x040025D5 RID: 9685
		private SecurityCriticalDataClass<InputProviderSite> _site;

		// Token: 0x040025D6 RID: 9686
		private int _msgTime;

		// Token: 0x040025D7 RID: 9687
		private NativeMethods.MOUSEMOVEPOINT _latestMovePoint;

		// Token: 0x040025D8 RID: 9688
		private NativeMethods.MOUSEMOVEPOINT _previousMovePoint;

		// Token: 0x040025D9 RID: 9689
		private int _lastX;

		// Token: 0x040025DA RID: 9690
		private int _lastY;

		// Token: 0x040025DB RID: 9691
		private bool _tracking;

		// Token: 0x040025DC RID: 9692
		private bool _active;

		// Token: 0x040025DD RID: 9693
		private HwndMouseInputProvider.SetCursorState _setCursorState;

		// Token: 0x040025DE RID: 9694
		private bool _haveCapture;

		// Token: 0x040025DF RID: 9695
		private DispatcherOperation _queryCursorOperation;

		// Token: 0x040025E0 RID: 9696
		private bool _isDwmProcess;

		// Token: 0x040025E1 RID: 9697
		private NativeMethods.TRACKMOUSEEVENT _tme = new NativeMethods.TRACKMOUSEEVENT();

		// Token: 0x02000592 RID: 1426
		private enum SetCursorState
		{
			// Token: 0x040025E3 RID: 9699
			SetCursorNotReceived,
			// Token: 0x040025E4 RID: 9700
			SetCursorReceived,
			// Token: 0x040025E5 RID: 9701
			SetCursorDisabled
		}
	}
}
