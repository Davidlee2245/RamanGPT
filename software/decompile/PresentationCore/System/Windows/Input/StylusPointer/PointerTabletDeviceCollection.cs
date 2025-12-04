using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Input.Tracing;
using MS.Win32;
using MS.Win32.Pointer;

namespace System.Windows.Input.StylusPointer
{
	// Token: 0x020004CB RID: 1227
	internal class PointerTabletDeviceCollection : TabletDeviceCollection
	{
		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x06003242 RID: 12866 RVA: 0x00132EAA File Offset: 0x001314AA
		// (set) Token: 0x06003243 RID: 12867 RVA: 0x00132EB2 File Offset: 0x001314B2
		internal bool IsValid { get; private set; }

		// Token: 0x06003244 RID: 12868 RVA: 0x00132EBC File Offset: 0x001314BC
		internal PointerTabletDevice GetByDeviceId(IntPtr deviceId)
		{
			PointerTabletDevice result = null;
			this._tabletDeviceMap.TryGetValue(deviceId, out result);
			return result;
		}

		// Token: 0x06003245 RID: 12869 RVA: 0x00132EDC File Offset: 0x001314DC
		internal PointerStylusDevice GetStylusDeviceByCursorId(uint cursorId)
		{
			PointerStylusDevice result = null;
			using (Dictionary<IntPtr, PointerTabletDevice>.ValueCollection.Enumerator enumerator = this._tabletDeviceMap.Values.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if ((result = enumerator.Current.GetStylusByCursorId(cursorId)) != null)
					{
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x06003246 RID: 12870 RVA: 0x00132F3C File Offset: 0x0013153C
		internal void Refresh()
		{
			try
			{
				Dictionary<IntPtr, PointerTabletDevice> tabletDeviceMap = this._tabletDeviceMap;
				this._tabletDeviceMap = new Dictionary<IntPtr, PointerTabletDevice>();
				base.TabletDevices.Clear();
				uint num = 0U;
				this.IsValid = UnsafeNativeMethods.GetPointerDevices(ref num, null);
				if (this.IsValid)
				{
					UnsafeNativeMethods.POINTER_DEVICE_INFO[] array = new UnsafeNativeMethods.POINTER_DEVICE_INFO[num];
					this.IsValid = UnsafeNativeMethods.GetPointerDevices(ref num, array);
					if (this.IsValid)
					{
						foreach (UnsafeNativeMethods.POINTER_DEVICE_INFO pointer_DEVICE_INFO in array)
						{
							PointerTabletDeviceInfo pointerTabletDeviceInfo = new PointerTabletDeviceInfo(NativeMethods.IntPtrToInt32(pointer_DEVICE_INFO.device), pointer_DEVICE_INFO);
							if (pointerTabletDeviceInfo.TryInitialize())
							{
								PointerTabletDevice pointerTabletDevice = new PointerTabletDevice(pointerTabletDeviceInfo);
								if (!tabletDeviceMap.Remove(pointerTabletDevice.Device))
								{
									StylusTraceLogger.LogDeviceConnect(new StylusTraceLogger.StylusDeviceInfo(pointerTabletDevice.Id, pointerTabletDevice.Name, pointerTabletDevice.ProductId, pointerTabletDevice.TabletHardwareCapabilities, pointerTabletDevice.TabletSize, pointerTabletDevice.ScreenSize, pointerTabletDevice.Type, pointerTabletDevice.StylusDevices.Count));
								}
								this._tabletDeviceMap[pointerTabletDevice.Device] = pointerTabletDevice;
								base.TabletDevices.Add(pointerTabletDevice.TabletDevice);
							}
						}
					}
					foreach (PointerTabletDevice pointerTabletDevice2 in tabletDeviceMap.Values)
					{
						StylusTraceLogger.LogDeviceDisconnect(pointerTabletDevice2.Id);
					}
				}
			}
			catch (Win32Exception)
			{
				this.IsValid = false;
			}
		}

		// Token: 0x040020C8 RID: 8392
		private Dictionary<IntPtr, PointerTabletDevice> _tabletDeviceMap = new Dictionary<IntPtr, PointerTabletDevice>();
	}
}
