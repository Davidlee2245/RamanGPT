using System;
using System.Runtime.InteropServices;
using System.Windows.Input;
using System.Windows.Input.StylusWisp;
using System.Windows.Media;
using System.Windows.Threading;
using MS.Internal;
using MS.Internal.Interop;
using MS.Utility;
using MS.Win32;

namespace System.Windows.Interop
{
	// Token: 0x0200059F RID: 1439
	internal sealed class HwndStylusInputProvider : DispatcherObject, IStylusInputProvider, IInputProvider, IDisposable
	{
		// Token: 0x060039FD RID: 14845 RVA: 0x0014E904 File Offset: 0x0014CF04
		internal HwndStylusInputProvider(HwndSource source)
		{
			InputManager inputManager = InputManager.Current;
			this._stylusLogic = new SecurityCriticalDataClass<WispLogic>(StylusLogic.GetCurrentStylusLogicAs<WispLogic>());
			this._site = new SecurityCriticalDataClass<InputProviderSite>(inputManager.RegisterInputProvider(this));
			IntPtr handle = source.Handle;
			this._stylusLogic.Value.RegisterHwndForInput(inputManager, source);
			this._source = new SecurityCriticalDataClass<HwndSource>(source);
			UnsafeNativeMethods.SetProp(new HandleRef(this, handle), "MicrosoftTabletPenServiceProperty", new HandleRef(null, new IntPtr(16777216)));
		}

		// Token: 0x060039FE RID: 14846 RVA: 0x0014E988 File Offset: 0x0014CF88
		public void Dispose()
		{
			if (this._site != null)
			{
				this._site.Value.Dispose();
				this._site = null;
				this._stylusLogic.Value.UnRegisterHwndForInput(this._source.Value);
				this._stylusLogic = null;
				this._source = null;
			}
		}

		// Token: 0x060039FF RID: 14847 RVA: 0x0014E9DD File Offset: 0x0014CFDD
		bool IInputProvider.ProvidesInputForRootVisual(Visual v)
		{
			return this._source.Value.RootVisual == v;
		}

		// Token: 0x06003A00 RID: 14848 RVA: 0x00087B63 File Offset: 0x00086163
		void IInputProvider.NotifyDeactivate()
		{
		}

		// Token: 0x06003A01 RID: 14849 RVA: 0x0014E9F4 File Offset: 0x0014CFF4
		IntPtr IStylusInputProvider.FilterMessage(IntPtr hwnd, WindowMessage msg, IntPtr wParam, IntPtr lParam, ref bool handled)
		{
			IntPtr zero = IntPtr.Zero;
			if (this._source == null || this._source.Value == null)
			{
				return zero;
			}
			if (msg != WindowMessage.WM_ENABLE)
			{
				if (msg != WindowMessage.WM_TABLET_FLICK)
				{
					if (msg == WindowMessage.WM_TABLET_QUERYSYSTEMGESTURESTATUS)
					{
						handled = true;
						NativeMethods.POINT point = new NativeMethods.POINT(NativeMethods.SignedLOWORD(lParam), NativeMethods.SignedHIWORD(lParam));
						SafeNativeMethods.ScreenToClient(new HandleRef(this, hwnd), point);
						Point pt = new Point((double)point.x, (double)point.y);
						IInputElement inputElement = StylusDevice.LocalHitTest(this._source.Value, pt);
						if (inputElement != null)
						{
							DependencyObject element = (DependencyObject)inputElement;
							bool isPressAndHoldEnabled = Stylus.GetIsPressAndHoldEnabled(element);
							bool isFlicksEnabled = Stylus.GetIsFlicksEnabled(element);
							bool isTapFeedbackEnabled = Stylus.GetIsTapFeedbackEnabled(element);
							bool isTouchFeedbackEnabled = Stylus.GetIsTouchFeedbackEnabled(element);
							uint num = 0U;
							if (!isPressAndHoldEnabled)
							{
								num |= 1U;
							}
							if (!isTapFeedbackEnabled)
							{
								num |= 8U;
							}
							if (isTouchFeedbackEnabled)
							{
								num |= 256U;
							}
							else
							{
								num |= 512U;
							}
							if (!isFlicksEnabled)
							{
								num |= 65536U;
							}
							zero = new IntPtr((long)((ulong)num));
						}
					}
				}
				else
				{
					handled = true;
					int flickData = NativeMethods.IntPtrToInt32(wParam);
					if (this._stylusLogic != null && this._stylusLogic.Value.Enabled && StylusLogic.GetFlickAction(flickData) == StylusLogic.FlickAction.Scroll)
					{
						zero = new IntPtr(1);
					}
				}
			}
			else
			{
				this._stylusLogic.Value.OnWindowEnableChanged(hwnd, NativeMethods.IntPtrToInt32(wParam) == 0);
			}
			if (handled && EventTrace.IsEnabled(EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordInput, EventTrace.Level.Info))
			{
				EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientInputMessage, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordInput, EventTrace.Level.Info, new object[]
				{
					(this._source.Value.CompositionTarget != null) ? this._source.Value.CompositionTarget.Dispatcher.GetHashCode() : 0,
					hwnd.ToInt64(),
					msg,
					(int)wParam,
					(int)lParam
				});
			}
			return zero;
		}

		// Token: 0x0400260D RID: 9741
		private const uint TABLET_PRESSANDHOLD_DISABLED = 1U;

		// Token: 0x0400260E RID: 9742
		private const uint TABLET_TAPFEEDBACK_DISABLED = 8U;

		// Token: 0x0400260F RID: 9743
		private const uint TABLET_TOUCHUI_FORCEON = 256U;

		// Token: 0x04002610 RID: 9744
		private const uint TABLET_TOUCHUI_FORCEOFF = 512U;

		// Token: 0x04002611 RID: 9745
		private const uint TABLET_FLICKS_DISABLED = 65536U;

		// Token: 0x04002612 RID: 9746
		private const int MultiTouchEnabledFlag = 16777216;

		// Token: 0x04002613 RID: 9747
		private SecurityCriticalDataClass<WispLogic> _stylusLogic;

		// Token: 0x04002614 RID: 9748
		private SecurityCriticalDataClass<HwndSource> _source;

		// Token: 0x04002615 RID: 9749
		private SecurityCriticalDataClass<InputProviderSite> _site;
	}
}
