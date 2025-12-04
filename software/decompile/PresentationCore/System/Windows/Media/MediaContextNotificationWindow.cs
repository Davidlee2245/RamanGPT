using System;
using System.Runtime.InteropServices;
using MS.Internal;
using MS.Internal.Interop;
using MS.Win32;

namespace System.Windows.Media
{
	// Token: 0x020005F4 RID: 1524
	internal class MediaContextNotificationWindow : IDisposable
	{
		// Token: 0x06003D2B RID: 15659 RVA: 0x001583E8 File Offset: 0x001569E8
		internal MediaContextNotificationWindow(MediaContext ownerMediaContext)
		{
			this._ownerMediaContext = ownerMediaContext;
			HwndWrapper value = new HwndWrapper(0, int.MinValue, 0, 0, 0, 0, 0, "MediaContextNotificationWindow", IntPtr.Zero, null);
			this._hwndNotificationHook = new HwndWrapperHook(this.MessageFilter);
			this._hwndNotification = new SecurityCriticalDataClass<HwndWrapper>(value);
			this._hwndNotification.Value.AddHook(this._hwndNotificationHook);
			this._isDisposed = false;
			this.ChangeWindowMessageFilter(MediaContextNotificationWindow.s_dwmRedirectionEnvironmentChanged, 1U);
			HRESULT.Check(MediaContextNotificationWindow.MilContent_AttachToHwnd(this._hwndNotification.Value.Handle));
		}

		// Token: 0x06003D2C RID: 15660 RVA: 0x00158480 File Offset: 0x00156A80
		public void Dispose()
		{
			if (!this._isDisposed)
			{
				HRESULT.Check(MediaContextNotificationWindow.MilContent_DetachFromHwnd(this._hwndNotification.Value.Handle));
				this._hwndNotification.Value.Dispose();
				this._hwndNotificationHook = null;
				this._hwndNotification = null;
				this._ownerMediaContext = null;
				this._isDisposed = true;
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x06003D2D RID: 15661 RVA: 0x001584E1 File Offset: 0x00156AE1
		internal void SetAsChannelNotificationWindow()
		{
			if (this._isDisposed)
			{
				throw new ObjectDisposedException("MediaContextNotificationWindow");
			}
			this._ownerMediaContext.Channel.SetNotificationWindow(this._hwndNotification.Value.Handle, MediaContextNotificationWindow.s_channelNotifyMessage);
		}

		// Token: 0x06003D2E RID: 15662 RVA: 0x0015851C File Offset: 0x00156B1C
		private IntPtr MessageFilter(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
		{
			if (this._isDisposed)
			{
				throw new ObjectDisposedException("MediaContextNotificationWindow");
			}
			if (msg == 798)
			{
				HRESULT.Check(MediaContextNotificationWindow.MilContent_AttachToHwnd(this._hwndNotification.Value.Handle));
			}
			else if (msg == (int)MediaContextNotificationWindow.s_channelNotifyMessage)
			{
				this._ownerMediaContext.NotifyChannelMessage();
			}
			else if (msg == (int)MediaContextNotificationWindow.s_dwmRedirectionEnvironmentChanged)
			{
				MediaSystem.NotifyRedirectionEnvironmentChanged();
			}
			return IntPtr.Zero;
		}

		// Token: 0x06003D2F RID: 15663
		[DllImport("wpfgfx_cor3.dll")]
		private static extern int MilContent_AttachToHwnd(IntPtr hwnd);

		// Token: 0x06003D30 RID: 15664
		[DllImport("wpfgfx_cor3.dll")]
		private static extern int MilContent_DetachFromHwnd(IntPtr hwnd);

		// Token: 0x06003D31 RID: 15665 RVA: 0x0015858C File Offset: 0x00156B8C
		private void ChangeWindowMessageFilter(WindowMessage message, uint flag)
		{
			IntPtr moduleHandle = UnsafeNativeMethods.GetModuleHandle("user32.dll");
			IntPtr procAddressNoThrow = UnsafeNativeMethods.GetProcAddressNoThrow(new HandleRef(null, moduleHandle), "ChangeWindowMessageFilter");
			if (procAddressNoThrow != IntPtr.Zero)
			{
				(Marshal.GetDelegateForFunctionPointer(procAddressNoThrow, typeof(MediaContextNotificationWindow.ChangeWindowMessageFilterNative)) as MediaContextNotificationWindow.ChangeWindowMessageFilterNative)(message, flag);
			}
		}

		// Token: 0x04002787 RID: 10119
		private bool _isDisposed;

		// Token: 0x04002788 RID: 10120
		private MediaContext _ownerMediaContext;

		// Token: 0x04002789 RID: 10121
		private SecurityCriticalDataClass<HwndWrapper> _hwndNotification;

		// Token: 0x0400278A RID: 10122
		private HwndWrapperHook _hwndNotificationHook;

		// Token: 0x0400278B RID: 10123
		private static WindowMessage s_channelNotifyMessage = UnsafeNativeMethods.RegisterWindowMessage("MilChannelNotify");

		// Token: 0x0400278C RID: 10124
		private static WindowMessage s_dwmRedirectionEnvironmentChanged = UnsafeNativeMethods.RegisterWindowMessage("DwmRedirectionEnvironmentChangedHint");

		// Token: 0x0200067A RID: 1658
		// (Invoke) Token: 0x06004239 RID: 16953
		[UnmanagedFunctionPointer(CallingConvention.Winapi)]
		private delegate void ChangeWindowMessageFilterNative(WindowMessage message, uint flag);
	}
}
