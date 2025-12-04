using System;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using MS.Internal;
using MS.Internal.Interop;
using MS.Win32;

namespace System.Windows.Interop
{
	// Token: 0x0200058F RID: 1423
	internal sealed class HwndAppCommandInputProvider : DispatcherObject, IInputProvider, IDisposable
	{
		// Token: 0x060038F2 RID: 14578 RVA: 0x0014BBEC File Offset: 0x0014A1EC
		internal HwndAppCommandInputProvider(HwndSource source)
		{
			this._site = new SecurityCriticalDataClass<InputProviderSite>(InputManager.Current.RegisterInputProvider(this));
			this._source = new SecurityCriticalDataClass<HwndSource>(source);
		}

		// Token: 0x060038F3 RID: 14579 RVA: 0x0014BC16 File Offset: 0x0014A216
		public void Dispose()
		{
			if (this._site != null)
			{
				this._site.Value.Dispose();
				this._site = null;
			}
			this._source = null;
		}

		// Token: 0x060038F4 RID: 14580 RVA: 0x0014BC3E File Offset: 0x0014A23E
		bool IInputProvider.ProvidesInputForRootVisual(Visual v)
		{
			return this._source.Value.RootVisual == v;
		}

		// Token: 0x060038F5 RID: 14581 RVA: 0x00087B63 File Offset: 0x00086163
		void IInputProvider.NotifyDeactivate()
		{
		}

		// Token: 0x060038F6 RID: 14582 RVA: 0x0014BC54 File Offset: 0x0014A254
		internal IntPtr FilterMessage(IntPtr hwnd, WindowMessage msg, IntPtr wParam, IntPtr lParam, ref bool handled)
		{
			if (this._source == null || this._source.Value == null)
			{
				return IntPtr.Zero;
			}
			if (msg == WindowMessage.WM_APPCOMMAND)
			{
				RawAppCommandInputReport inputReport = new RawAppCommandInputReport(this._source.Value, InputMode.Foreground, SafeNativeMethods.GetMessageTime(), HwndAppCommandInputProvider.GetAppCommand(lParam), HwndAppCommandInputProvider.GetDevice(lParam), InputType.Command);
				handled = this._site.Value.ReportInput(inputReport);
			}
			if (!handled)
			{
				return IntPtr.Zero;
			}
			return new IntPtr(1);
		}

		// Token: 0x060038F7 RID: 14583 RVA: 0x0014BCCF File Offset: 0x0014A2CF
		private static int GetAppCommand(IntPtr lParam)
		{
			return (int)((short)(NativeMethods.SignedHIWORD(NativeMethods.IntPtrToInt32(lParam)) & -61441));
		}

		// Token: 0x060038F8 RID: 14584 RVA: 0x0014BCE4 File Offset: 0x0014A2E4
		private static InputType GetDevice(IntPtr lParam)
		{
			ushort num = (ushort)(NativeMethods.SignedHIWORD(NativeMethods.IntPtrToInt32(lParam)) & 61440);
			InputType result;
			if (num != 0)
			{
				if (num != 4096 && num == 32768)
				{
					result = InputType.Mouse;
				}
				else
				{
					result = InputType.Hid;
				}
			}
			else
			{
				result = InputType.Keyboard;
			}
			return result;
		}

		// Token: 0x040025CA RID: 9674
		private SecurityCriticalDataClass<HwndSource> _source;

		// Token: 0x040025CB RID: 9675
		private SecurityCriticalDataClass<InputProviderSite> _site;
	}
}
