using System;
using System.Collections.Generic;
using MS.Win32;
using MS.Win32.Pointer;

namespace System.Windows.Input.StylusPointer
{
	// Token: 0x0200053C RID: 1340
	internal class PointerTabletDevice : TabletDeviceBase
	{
		// Token: 0x17000B41 RID: 2881
		// (get) Token: 0x0600368E RID: 13966 RVA: 0x00144311 File Offset: 0x00142911
		internal PointerTabletDeviceInfo DeviceInfo
		{
			get
			{
				return this._deviceInfo;
			}
		}

		// Token: 0x17000B42 RID: 2882
		// (get) Token: 0x0600368F RID: 13967 RVA: 0x00144319 File Offset: 0x00142919
		internal IntPtr Device
		{
			get
			{
				return this._deviceInfo.Device;
			}
		}

		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x06003690 RID: 13968 RVA: 0x00144326 File Offset: 0x00142926
		internal int DoubleTapDelta
		{
			get
			{
				if (this._tabletInfo.DeviceType != TabletDeviceType.Touch)
				{
					return StylusLogic.CurrentStylusLogic.StylusDoubleTapDelta;
				}
				return StylusLogic.CurrentStylusLogic.TouchDoubleTapDelta;
			}
		}

		// Token: 0x17000B44 RID: 2884
		// (get) Token: 0x06003691 RID: 13969 RVA: 0x0014434B File Offset: 0x0014294B
		internal int DoubleTapDeltaTime
		{
			get
			{
				if (this._tabletInfo.DeviceType != TabletDeviceType.Touch)
				{
					return StylusLogic.CurrentStylusLogic.StylusDoubleTapDeltaTime;
				}
				return StylusLogic.CurrentStylusLogic.TouchDoubleTapDeltaTime;
			}
		}

		// Token: 0x06003692 RID: 13970 RVA: 0x00144370 File Offset: 0x00142970
		internal PointerTabletDevice(PointerTabletDeviceInfo deviceInfo) : base(deviceInfo)
		{
			this._deviceInfo = deviceInfo;
			this._tabletInfo = deviceInfo;
			this.UpdateSizeDeltas();
			this.BuildStylusDevices();
		}

		// Token: 0x06003693 RID: 13971 RVA: 0x001443A0 File Offset: 0x001429A0
		private void BuildStylusDevices()
		{
			uint num = 0U;
			List<PointerStylusDevice> list = new List<PointerStylusDevice>();
			if (UnsafeNativeMethods.GetPointerDeviceCursors(this._deviceInfo.Device, ref num, null))
			{
				UnsafeNativeMethods.POINTER_DEVICE_CURSOR_INFO[] array = new UnsafeNativeMethods.POINTER_DEVICE_CURSOR_INFO[num];
				if (UnsafeNativeMethods.GetPointerDeviceCursors(this._deviceInfo.Device, ref num, array))
				{
					foreach (UnsafeNativeMethods.POINTER_DEVICE_CURSOR_INFO cursorInfo in array)
					{
						PointerStylusDevice pointerStylusDevice = new PointerStylusDevice(this, cursorInfo);
						this._stylusDeviceMap.Add(pointerStylusDevice.CursorId, pointerStylusDevice);
						list.Add(pointerStylusDevice);
					}
				}
			}
			this._stylusDevices = new StylusDeviceCollection(list.ToArray());
		}

		// Token: 0x06003694 RID: 13972 RVA: 0x0014443C File Offset: 0x00142A3C
		internal void UpdateSizeDeltas()
		{
			new Size((double)Math.Max(1, SafeSystemMetrics.DragDeltaX / 2), (double)Math.Max(1, SafeSystemMetrics.DragDeltaY / 2));
			Size doubleTapSize = new Size((double)Math.Max(1, SafeSystemMetrics.DoubleClickDeltaX / 2), (double)Math.Max(1, SafeSystemMetrics.DoubleClickDeltaY / 2));
			StylusPointPropertyInfo propertyInfo = base.StylusPointDescription.GetPropertyInfo(StylusPointProperties.X);
			StylusPointPropertyInfo propertyInfo2 = base.StylusPointDescription.GetPropertyInfo(StylusPointProperties.Y);
			uint propertyValue = TabletDeviceBase.GetPropertyValue(propertyInfo);
			uint propertyValue2 = TabletDeviceBase.GetPropertyValue(propertyInfo2);
			if (propertyValue != 0U && propertyValue2 != 0U)
			{
				this._doubleTapSize = new Size((double)((int)Math.Round(base.ScreenSize.Width * (double)this.DoubleTapDelta / propertyValue)), (double)((int)Math.Round(base.ScreenSize.Height * (double)this.DoubleTapDelta / propertyValue2)));
				this._doubleTapSize.Width = Math.Max(doubleTapSize.Width, this._doubleTapSize.Width);
				this._doubleTapSize.Height = Math.Max(doubleTapSize.Height, this._doubleTapSize.Height);
			}
			else
			{
				this._doubleTapSize = doubleTapSize;
			}
			this._forceUpdateSizeDeltas = false;
		}

		// Token: 0x17000B45 RID: 2885
		// (get) Token: 0x06003695 RID: 13973 RVA: 0x001402DF File Offset: 0x0013E8DF
		internal override Size DoubleTapSize
		{
			get
			{
				return this._doubleTapSize;
			}
		}

		// Token: 0x17000B46 RID: 2886
		// (get) Token: 0x06003696 RID: 13974 RVA: 0x0014456B File Offset: 0x00142B6B
		internal override StylusDeviceCollection StylusDevices
		{
			get
			{
				return this._stylusDevices;
			}
		}

		// Token: 0x17000B47 RID: 2887
		// (get) Token: 0x06003697 RID: 13975 RVA: 0x00144573 File Offset: 0x00142B73
		internal override IInputElement Target
		{
			get
			{
				StylusDevice currentStylusDevice = Stylus.CurrentStylusDevice;
				if (currentStylusDevice == null)
				{
					return null;
				}
				return currentStylusDevice.Target;
			}
		}

		// Token: 0x17000B48 RID: 2888
		// (get) Token: 0x06003698 RID: 13976 RVA: 0x00144585 File Offset: 0x00142B85
		internal override PresentationSource ActiveSource
		{
			get
			{
				StylusDevice currentStylusDevice = Stylus.CurrentStylusDevice;
				if (currentStylusDevice == null)
				{
					return null;
				}
				return currentStylusDevice.ActiveSource;
			}
		}

		// Token: 0x06003699 RID: 13977 RVA: 0x00144598 File Offset: 0x00142B98
		internal PointerStylusDevice GetStylusByCursorId(uint cursorId)
		{
			PointerStylusDevice result = null;
			this._stylusDeviceMap.TryGetValue(cursorId, out result);
			return result;
		}

		// Token: 0x040023AE RID: 9134
		private PointerTabletDeviceInfo _deviceInfo;

		// Token: 0x040023AF RID: 9135
		private StylusDeviceCollection _stylusDevices;

		// Token: 0x040023B0 RID: 9136
		private Dictionary<uint, PointerStylusDevice> _stylusDeviceMap = new Dictionary<uint, PointerStylusDevice>();
	}
}
