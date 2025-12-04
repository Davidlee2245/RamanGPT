using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows.Input.StylusWisp;
using System.Windows.Input.Tracing;
using MS.Internal;
using MS.Win32;
using MS.Win32.Penimc;

namespace System.Windows.Input
{
	// Token: 0x02000521 RID: 1313
	internal class WispTabletDevice : TabletDeviceBase
	{
		// Token: 0x0600357B RID: 13691 RVA: 0x00140014 File Offset: 0x0013E614
		internal WispTabletDevice(TabletDeviceInfo tabletInfo, PenThread penThread) : base(tabletInfo)
		{
			this._penThread = penThread;
			this._penThread.WorkerAcquireTabletLocks(tabletInfo.PimcTablet.Value, tabletInfo.WispTabletKey);
			int num = tabletInfo.StylusDevicesInfo.Length;
			WispStylusDevice[] array = new WispStylusDevice[num];
			for (int i = 0; i < num; i++)
			{
				StylusDeviceInfo stylusDeviceInfo = tabletInfo.StylusDevicesInfo[i];
				array[i] = new WispStylusDevice(this, stylusDeviceInfo.CursorName, stylusDeviceInfo.CursorId, stylusDeviceInfo.CursorInverted, stylusDeviceInfo.ButtonCollection);
			}
			this._stylusDeviceCollection = new StylusDeviceCollection(array);
			StylusTraceLogger.LogDeviceConnect(new StylusTraceLogger.StylusDeviceInfo(base.Id, base.Name, base.ProductId, base.TabletHardwareCapabilities, base.TabletSize, base.ScreenSize, this._tabletInfo.DeviceType, this.StylusDevices.Count));
		}

		// Token: 0x0600357C RID: 13692 RVA: 0x001400F1 File Offset: 0x0013E6F1
		protected override void Dispose(bool disposing)
		{
			if (!this._disposed)
			{
				if (disposing)
				{
					this.DisposeOrDeferDisposal();
					return;
				}
				this._disposed = true;
			}
		}

		// Token: 0x0600357D RID: 13693 RVA: 0x0014010C File Offset: 0x0013E70C
		internal WispStylusDevice UpdateStylusDevices(int stylusId)
		{
			StylusDeviceInfo[] array = this._penThread.WorkerRefreshCursorInfo(this._tabletInfo.PimcTablet.Value);
			int num = array.Length;
			if (num > this.StylusDevices.Count)
			{
				for (int i = 0; i < num; i++)
				{
					StylusDeviceInfo stylusDeviceInfo = array[i];
					if (stylusDeviceInfo.CursorId == stylusId)
					{
						WispStylusDevice wispStylusDevice = new WispStylusDevice(this, stylusDeviceInfo.CursorName, stylusDeviceInfo.CursorId, stylusDeviceInfo.CursorInverted, stylusDeviceInfo.ButtonCollection);
						this.StylusDevices.AddStylusDevice(i, wispStylusDevice);
						return wispStylusDevice;
					}
				}
			}
			return null;
		}

		// Token: 0x17000AE0 RID: 2784
		// (get) Token: 0x0600357E RID: 13694 RVA: 0x00140198 File Offset: 0x0013E798
		internal override IInputElement Target
		{
			get
			{
				base.VerifyAccess();
				StylusDevice currentStylusDevice = Stylus.CurrentStylusDevice;
				if (currentStylusDevice == null)
				{
					return null;
				}
				return currentStylusDevice.Target;
			}
		}

		// Token: 0x17000AE1 RID: 2785
		// (get) Token: 0x0600357F RID: 13695 RVA: 0x001401BC File Offset: 0x0013E7BC
		internal override PresentationSource ActiveSource
		{
			get
			{
				base.VerifyAccess();
				StylusDevice currentStylusDevice = Stylus.CurrentStylusDevice;
				if (currentStylusDevice == null)
				{
					return null;
				}
				return currentStylusDevice.ActiveSource;
			}
		}

		// Token: 0x06003580 RID: 13696 RVA: 0x001401E0 File Offset: 0x0013E7E0
		public override string ToString()
		{
			return string.Format(CultureInfo.CurrentCulture, "{0}({1})", base.ToString(), base.Name);
		}

		// Token: 0x17000AE2 RID: 2786
		// (get) Token: 0x06003581 RID: 13697 RVA: 0x001401FD File Offset: 0x0013E7FD
		internal override StylusDeviceCollection StylusDevices
		{
			get
			{
				base.VerifyAccess();
				return this._stylusDeviceCollection;
			}
		}

		// Token: 0x06003582 RID: 13698 RVA: 0x0014020C File Offset: 0x0013E80C
		internal PenContext CreateContext(IntPtr hwnd, PenContexts contexts)
		{
			bool supportInRange = (base.TabletHardwareCapabilities & TabletHardwareCapabilities.HardProximity) > TabletHardwareCapabilities.None;
			bool isIntegrated = (base.TabletHardwareCapabilities & TabletHardwareCapabilities.Integrated) > TabletHardwareCapabilities.None;
			PenContextInfo penContextInfo = this._penThread.WorkerCreateContext(hwnd, this._tabletInfo.PimcTablet.Value);
			return new PenContext((penContextInfo.PimcContext != null) ? penContextInfo.PimcContext.Value : null, hwnd, contexts, supportInRange, isIntegrated, penContextInfo.ContextId, (penContextInfo.CommHandle != null) ? penContextInfo.CommHandle.Value : IntPtr.Zero, base.Id, penContextInfo.WispContextKey);
		}

		// Token: 0x17000AE3 RID: 2787
		// (get) Token: 0x06003583 RID: 13699 RVA: 0x00140299 File Offset: 0x0013E899
		internal PenThread PenThread
		{
			get
			{
				return this._penThread;
			}
		}

		// Token: 0x06003584 RID: 13700 RVA: 0x001402A1 File Offset: 0x0013E8A1
		internal void UpdateScreenMeasurements()
		{
			this._cancelSize = Size.Empty;
			this._doubleTapSize = Size.Empty;
			this._tabletInfo.SizeInfo = this._penThread.WorkerGetUpdatedSizes(this._tabletInfo.PimcTablet.Value);
		}

		// Token: 0x17000AE4 RID: 2788
		// (get) Token: 0x06003585 RID: 13701 RVA: 0x001402DF File Offset: 0x0013E8DF
		internal override Size DoubleTapSize
		{
			get
			{
				return this._doubleTapSize;
			}
		}

		// Token: 0x17000AE5 RID: 2789
		// (get) Token: 0x06003586 RID: 13702 RVA: 0x001402E7 File Offset: 0x0013E8E7
		internal Size CancelSize
		{
			get
			{
				return this._cancelSize;
			}
		}

		// Token: 0x06003587 RID: 13703 RVA: 0x001402EF File Offset: 0x0013E8EF
		internal void InvalidateSizeDeltas()
		{
			this._forceUpdateSizeDeltas = true;
		}

		// Token: 0x06003588 RID: 13704 RVA: 0x001402F8 File Offset: 0x0013E8F8
		internal bool AreSizeDeltasValid()
		{
			return !this._doubleTapSize.IsEmpty && !this._cancelSize.IsEmpty;
		}

		// Token: 0x06003589 RID: 13705 RVA: 0x00140318 File Offset: 0x0013E918
		internal void UpdateSizeDeltas(StylusPointDescription description, WispLogic stylusLogic)
		{
			Size cancelSize = new Size((double)Math.Max(1, SafeSystemMetrics.DragDeltaX / 2), (double)Math.Max(1, SafeSystemMetrics.DragDeltaY / 2));
			Size doubleTapSize = new Size((double)Math.Max(1, SafeSystemMetrics.DoubleClickDeltaX / 2), (double)Math.Max(1, SafeSystemMetrics.DoubleClickDeltaY / 2));
			StylusPointPropertyInfo propertyInfo = description.GetPropertyInfo(StylusPointProperties.X);
			StylusPointPropertyInfo propertyInfo2 = description.GetPropertyInfo(StylusPointProperties.Y);
			uint propertyValue = TabletDeviceBase.GetPropertyValue(propertyInfo);
			uint propertyValue2 = TabletDeviceBase.GetPropertyValue(propertyInfo2);
			if (propertyValue != 0U && propertyValue2 != 0U)
			{
				this._cancelSize = new Size((double)((int)Math.Round(base.ScreenSize.Width * (double)stylusLogic.CancelDelta / propertyValue)), (double)((int)Math.Round(base.ScreenSize.Height * (double)stylusLogic.CancelDelta / propertyValue2)));
				this._cancelSize.Width = Math.Max(cancelSize.Width, this._cancelSize.Width);
				this._cancelSize.Height = Math.Max(cancelSize.Height, this._cancelSize.Height);
				this._doubleTapSize = new Size((double)((int)Math.Round(base.ScreenSize.Width * (double)stylusLogic.DoubleTapDelta / propertyValue)), (double)((int)Math.Round(base.ScreenSize.Height * (double)stylusLogic.DoubleTapDelta / propertyValue2)));
				this._doubleTapSize.Width = Math.Max(doubleTapSize.Width, this._doubleTapSize.Width);
				this._doubleTapSize.Height = Math.Max(doubleTapSize.Height, this._doubleTapSize.Height);
			}
			else
			{
				this._doubleTapSize = doubleTapSize;
				this._cancelSize = cancelSize;
			}
			this._forceUpdateSizeDeltas = false;
		}

		// Token: 0x0600358A RID: 13706 RVA: 0x001404DC File Offset: 0x0013EADC
		internal void DisposeOrDeferDisposal()
		{
			if (this.CanDispose)
			{
				if (Tablet.CurrentTabletDevice == base.TabletDevice)
				{
					StylusLogic.GetCurrentStylusLogicAs<WispLogic>().SelectStylusDevice(null, null, true);
				}
				StylusTraceLogger.LogDeviceDisconnect(this._tabletInfo.Id);
				SecurityCriticalDataClass<IPimcTablet3> pimcTablet = this._tabletInfo.PimcTablet;
				IPimcTablet3 pimcTablet2 = (pimcTablet != null) ? pimcTablet.Value : null;
				this._tabletInfo.PimcTablet = null;
				if (pimcTablet2 != null)
				{
					this.PenThread.WorkerReleaseTabletLocks(pimcTablet2, this._tabletInfo.WispTabletKey);
					Marshal.ReleaseComObject(pimcTablet2);
				}
				StylusDeviceCollection stylusDeviceCollection = this._stylusDeviceCollection;
				this._stylusDeviceCollection = null;
				if (stylusDeviceCollection != null)
				{
					stylusDeviceCollection.Dispose();
				}
				this._penThread = null;
				this._isDisposalPending = false;
				this._disposed = true;
				GC.SuppressFinalize(this);
				return;
			}
			this._isDisposalPending = true;
		}

		// Token: 0x17000AE6 RID: 2790
		// (get) Token: 0x0600358B RID: 13707 RVA: 0x0014059E File Offset: 0x0013EB9E
		internal bool IsDisposalPending
		{
			get
			{
				return this._isDisposalPending;
			}
		}

		// Token: 0x17000AE7 RID: 2791
		// (get) Token: 0x0600358C RID: 13708 RVA: 0x001405A6 File Offset: 0x0013EBA6
		internal bool CanDispose
		{
			get
			{
				return this._queuedEventCount == 0;
			}
		}

		// Token: 0x17000AE8 RID: 2792
		// (get) Token: 0x0600358D RID: 13709 RVA: 0x001405B1 File Offset: 0x0013EBB1
		// (set) Token: 0x0600358E RID: 13710 RVA: 0x001405B9 File Offset: 0x0013EBB9
		internal int QueuedEventCount
		{
			get
			{
				return this._queuedEventCount;
			}
			set
			{
				this._queuedEventCount = value;
			}
		}

		// Token: 0x17000AE9 RID: 2793
		// (get) Token: 0x0600358F RID: 13711 RVA: 0x001405C2 File Offset: 0x0013EBC2
		internal uint WispTabletKey
		{
			get
			{
				return this._tabletInfo.WispTabletKey;
			}
		}

		// Token: 0x040022FF RID: 8959
		private PenThread _penThread;

		// Token: 0x04002300 RID: 8960
		protected Size _cancelSize = Size.Empty;

		// Token: 0x04002301 RID: 8961
		private StylusDeviceCollection _stylusDeviceCollection;

		// Token: 0x04002302 RID: 8962
		private bool _isDisposalPending;

		// Token: 0x04002303 RID: 8963
		private int _queuedEventCount;
	}
}
