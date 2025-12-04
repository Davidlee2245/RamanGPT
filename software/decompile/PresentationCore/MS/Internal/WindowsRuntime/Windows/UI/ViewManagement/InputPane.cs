using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace MS.Internal.WindowsRuntime.Windows.UI.ViewManagement
{
	// Token: 0x0200012E RID: 302
	internal class InputPane : IDisposable
	{
		// Token: 0x06000F9F RID: 3999 RVA: 0x000AE254 File Offset: 0x000AC854
		static InputPane()
		{
			try
			{
				if (InputPane.GetWinRtActivationFactory(true) == null)
				{
					InputPane._isSupported = false;
				}
				InputPane._isSupported = true;
			}
			catch
			{
				InputPane._isSupported = false;
			}
		}

		// Token: 0x06000FA0 RID: 4000 RVA: 0x000AE290 File Offset: 0x000AC890
		private InputPane(IntPtr? hwnd)
		{
			if (!InputPane._isSupported)
			{
				throw new PlatformNotSupportedException();
			}
			try
			{
				if (hwnd != null)
				{
					InputPaneRcw.IInputPaneInterop inputPaneInterop;
					try
					{
						inputPaneInterop = (InputPane.GetWinRtActivationFactory(false) as InputPaneRcw.IInputPaneInterop);
					}
					catch (COMException)
					{
						inputPaneInterop = (InputPane.GetWinRtActivationFactory(true) as InputPaneRcw.IInputPaneInterop);
					}
					InputPaneRcw.IInputPane2 inputPane;
					if (inputPaneInterop == null)
					{
						inputPane = null;
					}
					else
					{
						InputPaneRcw.IInputPaneInterop inputPaneInterop2 = inputPaneInterop;
						IntPtr value = hwnd.Value;
						Guid guid = typeof(InputPaneRcw.IInputPane2).GUID;
						inputPane = inputPaneInterop2.GetForWindow(value, ref guid);
					}
					this._inputPane = inputPane;
				}
			}
			catch (COMException)
			{
			}
			if (this._inputPane == null)
			{
				throw new PlatformNotSupportedException();
			}
		}

		// Token: 0x06000FA1 RID: 4001 RVA: 0x000AE334 File Offset: 0x000AC934
		internal static InputPane GetForWindow(HwndSource source)
		{
			return new InputPane((source != null) ? new IntPtr?(source.CriticalHandle) : null);
		}

		// Token: 0x06000FA2 RID: 4002 RVA: 0x000AE360 File Offset: 0x000AC960
		internal bool TryShow()
		{
			bool result = false;
			try
			{
				InputPaneRcw.IInputPane2 inputPane = this._inputPane;
				result = (inputPane != null && inputPane.TryShow());
			}
			catch (COMException)
			{
			}
			return result;
		}

		// Token: 0x06000FA3 RID: 4003 RVA: 0x000AE398 File Offset: 0x000AC998
		internal bool TryHide()
		{
			bool result = false;
			try
			{
				InputPaneRcw.IInputPane2 inputPane = this._inputPane;
				result = (inputPane != null && inputPane.TryHide());
			}
			catch (COMException)
			{
			}
			return result;
		}

		// Token: 0x06000FA4 RID: 4004 RVA: 0x000AE3D0 File Offset: 0x000AC9D0
		private static object GetWinRtActivationFactory(bool forceInitialization = false)
		{
			if (forceInitialization || InputPane._winRtActivationFactory == null)
			{
				try
				{
					InputPane._winRtActivationFactory = InputPaneRcw.GetInputPaneActivationFactory();
				}
				catch (Exception ex) when (ex is TypeLoadException || ex is FileNotFoundException || ex is EntryPointNotFoundException || ex is DllNotFoundException || ex.HResult == -2147467262 || ex.HResult == -2147221164)
				{
					InputPane._winRtActivationFactory = null;
				}
			}
			return InputPane._winRtActivationFactory;
		}

		// Token: 0x06000FA5 RID: 4005 RVA: 0x000AE464 File Offset: 0x000ACA64
		~InputPane()
		{
			this.Dispose(false);
		}

		// Token: 0x06000FA6 RID: 4006 RVA: 0x000AE494 File Offset: 0x000ACA94
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000FA7 RID: 4007 RVA: 0x000AE4A4 File Offset: 0x000ACAA4
		private void Dispose(bool disposing)
		{
			if (!this._disposed)
			{
				if (this._inputPane != null)
				{
					try
					{
						Marshal.ReleaseComObject(this._inputPane);
					}
					catch
					{
					}
					this._inputPane = null;
				}
				this._disposed = true;
			}
		}

		// Token: 0x04000B55 RID: 2901
		private static readonly bool _isSupported;

		// Token: 0x04000B56 RID: 2902
		private static object _winRtActivationFactory;

		// Token: 0x04000B57 RID: 2903
		private InputPaneRcw.IInputPane2 _inputPane;

		// Token: 0x04000B58 RID: 2904
		private bool _disposed;
	}
}
