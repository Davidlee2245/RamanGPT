using System;
using System.Runtime.InteropServices;
using System.Windows.Threading;
using MS.Win32;

namespace System.Windows.Interop
{
	// Token: 0x02000593 RID: 1427
	internal class HwndPanningFeedback
	{
		// Token: 0x0600391D RID: 14621 RVA: 0x0014D89B File Offset: 0x0014BE9B
		public HwndPanningFeedback(HwndSource hwndSource)
		{
			if (hwndSource == null)
			{
				throw new ArgumentNullException("hwndSource");
			}
			this._hwndSource = hwndSource;
		}

		// Token: 0x17000BB6 RID: 2998
		// (get) Token: 0x0600391E RID: 14622 RVA: 0x0014D8B8 File Offset: 0x0014BEB8
		private static bool IsSupported
		{
			get
			{
				return OperatingSystemVersionCheck.IsVersionOrLater(OperatingSystemVersion.Windows7);
			}
		}

		// Token: 0x17000BB7 RID: 2999
		// (get) Token: 0x0600391F RID: 14623 RVA: 0x0014D8C0 File Offset: 0x0014BEC0
		private HandleRef Handle
		{
			get
			{
				if (this._hwndSource != null)
				{
					IntPtr criticalHandle = this._hwndSource.CriticalHandle;
					if (criticalHandle != IntPtr.Zero)
					{
						return new HandleRef(this._hwndSource, criticalHandle);
					}
				}
				return default(HandleRef);
			}
		}

		// Token: 0x06003920 RID: 14624 RVA: 0x0014D904 File Offset: 0x0014BF04
		public void UpdatePanningFeedback(Vector totalOverpanOffset, bool inInertia)
		{
			if (this._hwndSource != null && HwndPanningFeedback.IsSupported)
			{
				if (!this._isProvidingPanningFeedback)
				{
					this._isProvidingPanningFeedback = UnsafeNativeMethods.BeginPanningFeedback(this.Handle);
				}
				if (this._isProvidingPanningFeedback)
				{
					Point point = this._hwndSource.TransformToDevice((Point)totalOverpanOffset);
					this._deviceOffsetX = (int)point.X;
					this._deviceOffsetY = (int)point.Y;
					this._inInertia = inInertia;
					if (this._updatePanningOperation == null)
					{
						this._updatePanningOperation = this._hwndSource.Dispatcher.BeginInvoke(DispatcherPriority.Background, new DispatcherOperationCallback(this.OnUpdatePanningFeedback), this);
					}
				}
			}
		}

		// Token: 0x06003921 RID: 14625 RVA: 0x0014D9A8 File Offset: 0x0014BFA8
		private object OnUpdatePanningFeedback(object args)
		{
			HwndPanningFeedback hwndPanningFeedback = (HwndPanningFeedback)args;
			this._updatePanningOperation = null;
			UnsafeNativeMethods.UpdatePanningFeedback(hwndPanningFeedback.Handle, hwndPanningFeedback._deviceOffsetX, hwndPanningFeedback._deviceOffsetY, hwndPanningFeedback._inInertia);
			return null;
		}

		// Token: 0x06003922 RID: 14626 RVA: 0x0014D9E4 File Offset: 0x0014BFE4
		public void EndPanningFeedback(bool animateBack)
		{
			if (this._hwndSource != null && this._isProvidingPanningFeedback)
			{
				this._isProvidingPanningFeedback = false;
				if (this._updatePanningOperation != null)
				{
					this._updatePanningOperation.Abort();
					this._updatePanningOperation = null;
				}
				UnsafeNativeMethods.EndPanningFeedback(this.Handle, animateBack);
			}
		}

		// Token: 0x040025E6 RID: 9702
		private int _deviceOffsetX;

		// Token: 0x040025E7 RID: 9703
		private int _deviceOffsetY;

		// Token: 0x040025E8 RID: 9704
		private bool _inInertia;

		// Token: 0x040025E9 RID: 9705
		private DispatcherOperation _updatePanningOperation;

		// Token: 0x040025EA RID: 9706
		private bool _isProvidingPanningFeedback;

		// Token: 0x040025EB RID: 9707
		private HwndSource _hwndSource;
	}
}
