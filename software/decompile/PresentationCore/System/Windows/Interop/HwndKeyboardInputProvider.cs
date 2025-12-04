using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using MS.Internal;
using MS.Internal.Interop;
using MS.Internal.PresentationCore;
using MS.Utility;
using MS.Win32;

namespace System.Windows.Interop
{
	// Token: 0x02000590 RID: 1424
	internal sealed class HwndKeyboardInputProvider : DispatcherObject, IKeyboardInputProvider, IInputProvider, IDisposable
	{
		// Token: 0x060038F9 RID: 14585 RVA: 0x0014BD24 File Offset: 0x0014A324
		internal HwndKeyboardInputProvider(HwndSource source)
		{
			this._site = new SecurityCriticalDataClass<InputProviderSite>(InputManager.Current.RegisterInputProvider(this));
			this._source = new SecurityCriticalDataClass<HwndSource>(source);
		}

		// Token: 0x060038FA RID: 14586 RVA: 0x0014BD4E File Offset: 0x0014A34E
		public void Dispose()
		{
			if (this._site != null)
			{
				this._site.Value.Dispose();
				this._site = null;
			}
			this._source = null;
		}

		// Token: 0x060038FB RID: 14587 RVA: 0x0014BD76 File Offset: 0x0014A376
		public void OnRootChanged(Visual oldRoot, Visual newRoot)
		{
			if (this._active && newRoot != null)
			{
				Keyboard.Focus(null);
			}
		}

		// Token: 0x060038FC RID: 14588 RVA: 0x0014BD8A File Offset: 0x0014A38A
		bool IInputProvider.ProvidesInputForRootVisual(Visual v)
		{
			return this._source.Value.RootVisual == v;
		}

		// Token: 0x060038FD RID: 14589 RVA: 0x0014BD9F File Offset: 0x0014A39F
		void IInputProvider.NotifyDeactivate()
		{
			this._active = false;
			this._partialActive = false;
		}

		// Token: 0x060038FE RID: 14590 RVA: 0x0014BDB0 File Offset: 0x0014A3B0
		bool IKeyboardInputProvider.AcquireFocus(bool checkOnly)
		{
			bool result = false;
			try
			{
				if (!checkOnly)
				{
					this._acquiringFocusOurselves = true;
					this._restoreFocusWindow = IntPtr.Zero;
					this._restoreFocus = null;
				}
				HandleRef hWnd = new HandleRef(this, this._source.Value.CriticalHandle);
				IntPtr focus = UnsafeNativeMethods.GetFocus();
				if ((UnsafeNativeMethods.GetWindowLong(hWnd, -20) & 134217728) == 134217728 || this._source.Value.IsInExclusiveMenuMode)
				{
					if (SafeNativeMethods.IsWindowEnabled(hWnd))
					{
						result = (focus != IntPtr.Zero);
					}
				}
				else
				{
					if (!checkOnly)
					{
						if (!this._active && focus == this._source.Value.CriticalHandle)
						{
							this.OnSetFocus(focus);
						}
						else
						{
							UnsafeNativeMethods.TrySetFocus(hWnd);
							focus = UnsafeNativeMethods.GetFocus();
						}
					}
					result = (focus == this._source.Value.CriticalHandle);
				}
			}
			catch (Win32Exception)
			{
			}
			finally
			{
				this._acquiringFocusOurselves = false;
			}
			return result;
		}

		// Token: 0x060038FF RID: 14591 RVA: 0x0014BEB0 File Offset: 0x0014A4B0
		internal IntPtr FilterMessage(IntPtr hwnd, WindowMessage message, IntPtr wParam, IntPtr lParam, ref bool handled)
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
			if (message <= WindowMessage.WM_SYSDEADCHAR)
			{
				if (message != WindowMessage.WM_SETFOCUS)
				{
					if (message != WindowMessage.WM_KILLFOCUS)
					{
						switch (message)
						{
						case WindowMessage.WM_KEYFIRST:
						case WindowMessage.WM_SYSKEYDOWN:
							if (!this._source.Value.IsRepeatedKeyboardMessage(hwnd, (int)message, wParam, lParam))
							{
								try
								{
									SafeNativeMethods.GetTickCount();
								}
								catch (Win32Exception)
								{
								}
								HwndSource._eatCharMessages = true;
								DispatcherOperation dispatcherOperation = base.Dispatcher.BeginInvoke(DispatcherPriority.Normal, new DispatcherOperationCallback(HwndSource.RestoreCharMessages), null);
								base.Dispatcher.CriticalRequestProcessing(true);
								MSG msg = new MSG(hwnd, (int)message, wParam, lParam, this._msgTime, 0, 0);
								this.ProcessKeyAction(ref msg, ref handled);
								if (!handled)
								{
									HwndSource._eatCharMessages = false;
									dispatcherOperation.Abort();
								}
							}
							break;
						case WindowMessage.WM_KEYUP:
						case WindowMessage.WM_SYSKEYUP:
							if (!this._source.Value.IsRepeatedKeyboardMessage(hwnd, (int)message, wParam, lParam))
							{
								MSG msg2 = new MSG(hwnd, (int)message, wParam, lParam, this._msgTime, 0, 0);
								this.ProcessKeyAction(ref msg2, ref handled);
							}
							break;
						case WindowMessage.WM_CHAR:
						case WindowMessage.WM_DEADCHAR:
						case WindowMessage.WM_SYSCHAR:
						case WindowMessage.WM_SYSDEADCHAR:
							if (!this._source.Value.IsRepeatedKeyboardMessage(hwnd, (int)message, wParam, lParam) && !HwndSource._eatCharMessages)
							{
								this.ProcessTextInputAction(hwnd, message, wParam, lParam, ref handled);
							}
							break;
						}
					}
					else
					{
						if (this._active && wParam != this._source.Value.CriticalHandle)
						{
							if (this._source.Value.RestoreFocusMode == RestoreFocusMode.Auto)
							{
								this._restoreFocusWindow = this.GetImmediateChildFor(wParam, this._source.Value.CriticalHandle);
								this._restoreFocus = null;
								if (this._restoreFocusWindow == IntPtr.Zero)
								{
									DependencyObject dependencyObject = Keyboard.FocusedElement as DependencyObject;
									if (dependencyObject != null && PresentationSource.CriticalFromVisual(dependencyObject) as HwndSource == this._source.Value)
									{
										this._restoreFocus = (dependencyObject as IInputElement);
									}
								}
							}
							this.PossiblyDeactivate(wParam);
						}
						handled = true;
					}
				}
				else
				{
					this.OnSetFocus(hwnd);
					handled = true;
				}
			}
			else if (message != WindowMessage.WM_UPDATEUISTATE)
			{
				if (message == WindowMessage.WM_EXITMENULOOP || message == WindowMessage.WM_EXITSIZEMOVE)
				{
					if (this._active)
					{
						this._partialActive = true;
						this.ReportInput(hwnd, InputMode.Foreground, this._msgTime, RawKeyboardActions.Activate, 0, false, false, 0);
					}
				}
			}
			else
			{
				RawUIStateInputReport inputReport = new RawUIStateInputReport(this._source.Value, InputMode.Foreground, this._msgTime, (RawUIStateActions)NativeMethods.SignedLOWORD((int)wParam), (RawUIStateTargets)NativeMethods.SignedHIWORD((int)wParam));
				this._site.Value.ReportInput(inputReport);
				handled = true;
			}
			if (handled && EventTrace.IsEnabled(EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordInput, EventTrace.Level.Info))
			{
				EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientInputMessage, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordInput, EventTrace.Level.Info, new object[]
				{
					base.Dispatcher.GetHashCode(),
					hwnd.ToInt64(),
					message,
					(int)wParam,
					(int)lParam
				});
			}
			return zero;
		}

		// Token: 0x06003900 RID: 14592 RVA: 0x0014C21C File Offset: 0x0014A81C
		private void OnSetFocus(IntPtr hwnd)
		{
			this._active = false;
			if (!this._active)
			{
				HwndSource value = this._source.Value;
				this.ReportInput(hwnd, InputMode.Foreground, this._msgTime, RawKeyboardActions.Activate, 0, false, false, 0);
				this._partialActive = true;
				if (!this._acquiringFocusOurselves && value.RestoreFocusMode == RestoreFocusMode.Auto)
				{
					if (this._restoreFocusWindow != IntPtr.Zero)
					{
						IntPtr restoreFocusWindow = this._restoreFocusWindow;
						this._restoreFocusWindow = IntPtr.Zero;
						UnsafeNativeMethods.TrySetFocus(new HandleRef(this, restoreFocusWindow), ref restoreFocusWindow);
						return;
					}
					DependencyObject dependencyObject = this._restoreFocus as DependencyObject;
					this._restoreFocus = null;
					if (dependencyObject != null && PresentationSource.CriticalFromVisual(dependencyObject) as HwndSource != value)
					{
						dependencyObject = null;
					}
					Keyboard.Focus(dependencyObject as IInputElement);
					if (UnsafeNativeMethods.GetFocus() == value.CriticalHandle)
					{
						dependencyObject = (DependencyObject)Keyboard.FocusedElement;
						if (dependencyObject != null && PresentationSource.CriticalFromVisual(dependencyObject) as HwndSource != value)
						{
							Keyboard.ClearFocus();
						}
					}
				}
			}
		}

		// Token: 0x06003901 RID: 14593 RVA: 0x0014C314 File Offset: 0x0014A914
		internal void ProcessKeyAction(ref MSG msg, ref bool handled)
		{
			MSG unsecureCurrentKeyboardMessage = ComponentDispatcher.UnsecureCurrentKeyboardMessage;
			ComponentDispatcher.UnsecureCurrentKeyboardMessage = msg;
			try
			{
				int virtualKey = HwndKeyboardInputProvider.GetVirtualKey(msg.wParam, msg.lParam);
				int scanCode = HwndKeyboardInputProvider.GetScanCode(msg.wParam, msg.lParam);
				bool isExtendedKey = HwndKeyboardInputProvider.IsExtendedKey(msg.lParam);
				bool isSystemKey = msg.message == 260 || msg.message == 261;
				RawKeyboardActions keyUpKeyDown = this.GetKeyUpKeyDown((WindowMessage)msg.message);
				handled = this.ReportInput(msg.hwnd, InputMode.Foreground, this._msgTime, keyUpKeyDown, scanCode, isExtendedKey, isSystemKey, virtualKey);
			}
			finally
			{
				ComponentDispatcher.UnsecureCurrentKeyboardMessage = unsecureCurrentKeyboardMessage;
			}
		}

		// Token: 0x06003902 RID: 14594 RVA: 0x0014C3C4 File Offset: 0x0014A9C4
		internal void ProcessTextInputAction(IntPtr hwnd, WindowMessage msg, IntPtr wParam, IntPtr lParam, ref bool handled)
		{
			char c = (char)((int)wParam);
			bool isDeadCharacter = msg == WindowMessage.WM_DEADCHAR || msg == WindowMessage.WM_SYSDEADCHAR;
			bool isSystemCharacter = msg == WindowMessage.WM_SYSCHAR || msg == WindowMessage.WM_SYSDEADCHAR;
			bool isControlCharacter = false;
			try
			{
				if (((int)UnsafeNativeMethods.GetKeyState(17) & 32768) != 0 && ((int)UnsafeNativeMethods.GetKeyState(18) & 32768) == 0 && char.IsControl(c))
				{
					isControlCharacter = true;
				}
			}
			catch (Win32Exception)
			{
			}
			RawTextInputReport inputReport = new RawTextInputReport(this._source.Value, InputMode.Foreground, this._msgTime, isDeadCharacter, isSystemCharacter, isControlCharacter, c);
			handled = this._site.Value.ReportInput(inputReport);
		}

		// Token: 0x06003903 RID: 14595 RVA: 0x0014C474 File Offset: 0x0014AA74
		internal static int GetVirtualKey(IntPtr wParam, IntPtr lParam)
		{
			int num = NativeMethods.IntPtrToInt32(wParam);
			int num2 = NativeMethods.IntPtrToInt32(lParam);
			if (num == 16)
			{
				int nVirtKey = (num2 & 16711680) >> 16;
				try
				{
					num = SafeNativeMethods.MapVirtualKey(nVirtKey, 3);
					if (num == 0)
					{
						num = 160;
					}
				}
				catch (Win32Exception)
				{
					num = 160;
				}
			}
			if (num == 18)
			{
				if ((num2 & 16777216) >> 24 != 0)
				{
					num = 165;
				}
				else
				{
					num = 164;
				}
			}
			if (num == 17)
			{
				if ((num2 & 16777216) >> 24 != 0)
				{
					num = 163;
				}
				else
				{
					num = 162;
				}
			}
			return num;
		}

		// Token: 0x06003904 RID: 14596 RVA: 0x0014C514 File Offset: 0x0014AB14
		internal static int GetScanCode(IntPtr wParam, IntPtr lParam)
		{
			int num = (NativeMethods.IntPtrToInt32(lParam) & 16711680) >> 16;
			if (num == 0)
			{
				try
				{
					num = SafeNativeMethods.MapVirtualKey(HwndKeyboardInputProvider.GetVirtualKey(wParam, lParam), 0);
				}
				catch (Win32Exception)
				{
				}
			}
			return num;
		}

		// Token: 0x06003905 RID: 14597 RVA: 0x0014C558 File Offset: 0x0014AB58
		internal static bool IsExtendedKey(IntPtr lParam)
		{
			return (NativeMethods.IntPtrToInt32(lParam) & 16777216) != 0;
		}

		// Token: 0x06003906 RID: 14598 RVA: 0x0014C56C File Offset: 0x0014AB6C
		[FriendAccessAllowed]
		internal static ModifierKeys GetSystemModifierKeys()
		{
			ModifierKeys modifierKeys = ModifierKeys.None;
			if (((int)UnsafeNativeMethods.GetKeyState(16) & 32768) == 32768)
			{
				modifierKeys |= ModifierKeys.Shift;
			}
			if (((int)UnsafeNativeMethods.GetKeyState(17) & 32768) == 32768)
			{
				modifierKeys |= ModifierKeys.Control;
			}
			if (((int)UnsafeNativeMethods.GetKeyState(18) & 32768) == 32768)
			{
				modifierKeys |= ModifierKeys.Alt;
			}
			return modifierKeys;
		}

		// Token: 0x06003907 RID: 14599 RVA: 0x0014C5C4 File Offset: 0x0014ABC4
		private RawKeyboardActions GetKeyUpKeyDown(WindowMessage msg)
		{
			if (msg == WindowMessage.WM_KEYFIRST || msg == WindowMessage.WM_SYSKEYDOWN)
			{
				return RawKeyboardActions.KeyDown;
			}
			if (msg == WindowMessage.WM_KEYUP || msg == WindowMessage.WM_SYSKEYUP)
			{
				return RawKeyboardActions.KeyUp;
			}
			throw new ArgumentException(SR.Get("OnlyAcceptsKeyMessages"));
		}

		// Token: 0x06003908 RID: 14600 RVA: 0x0014C5FC File Offset: 0x0014ABFC
		private void PossiblyDeactivate(IntPtr hwndFocus)
		{
			bool flag = !this.IsOurWindow(hwndFocus);
			this._active = false;
			if (flag)
			{
				this.ReportInput(this._source.Value.CriticalHandle, InputMode.Foreground, this._msgTime, RawKeyboardActions.Deactivate, 0, false, false, 0);
			}
		}

		// Token: 0x06003909 RID: 14601 RVA: 0x0014C640 File Offset: 0x0014AC40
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

		// Token: 0x0600390A RID: 14602 RVA: 0x0014C690 File Offset: 0x0014AC90
		private IntPtr GetImmediateChildFor(IntPtr hwnd, IntPtr hwndRoot)
		{
			while (hwnd != IntPtr.Zero && (UnsafeNativeMethods.GetWindowLong(new HandleRef(this, hwnd), -16) & 1073741824) != 0)
			{
				IntPtr parent = UnsafeNativeMethods.GetParent(new HandleRef(this, hwnd));
				if (parent == hwndRoot)
				{
					return hwnd;
				}
				hwnd = parent;
			}
			return IntPtr.Zero;
		}

		// Token: 0x0600390B RID: 14603 RVA: 0x0014C6E4 File Offset: 0x0014ACE4
		private bool ReportInput(IntPtr hwnd, InputMode mode, int timestamp, RawKeyboardActions actions, int scanCode, bool isExtendedKey, bool isSystemKey, int virtualKey)
		{
			if ((actions & RawKeyboardActions.Deactivate) == RawKeyboardActions.None && (!this._active || this._partialActive))
			{
				try
				{
					actions |= RawKeyboardActions.Activate;
					this._active = true;
					this._partialActive = false;
				}
				catch (Win32Exception)
				{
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
			RawKeyboardInputReport inputReport = new RawKeyboardInputReport(this._source.Value, mode, timestamp, actions, scanCode, isExtendedKey, isSystemKey, virtualKey, extraInformation);
			return this._site.Value.ReportInput(inputReport);
		}

		// Token: 0x040025CC RID: 9676
		private int _msgTime;

		// Token: 0x040025CD RID: 9677
		private SecurityCriticalDataClass<HwndSource> _source;

		// Token: 0x040025CE RID: 9678
		private SecurityCriticalDataClass<InputProviderSite> _site;

		// Token: 0x040025CF RID: 9679
		private IInputElement _restoreFocus;

		// Token: 0x040025D0 RID: 9680
		private IntPtr _restoreFocusWindow;

		// Token: 0x040025D1 RID: 9681
		private bool _active;

		// Token: 0x040025D2 RID: 9682
		private bool _partialActive;

		// Token: 0x040025D3 RID: 9683
		private bool _acquiringFocusOurselves;
	}
}
