using System;

namespace System.Windows.Input
{
	// Token: 0x020004CA RID: 1226
	public static class Tablet
	{
		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x06003240 RID: 12864 RVA: 0x00132E70 File Offset: 0x00131470
		public static TabletDevice CurrentTabletDevice
		{
			get
			{
				StylusDevice currentStylusDevice = Stylus.CurrentStylusDevice;
				if (currentStylusDevice == null)
				{
					return null;
				}
				return currentStylusDevice.TabletDevice;
			}
		}

		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x06003241 RID: 12865 RVA: 0x00132E8E File Offset: 0x0013148E
		public static TabletDeviceCollection TabletDevices
		{
			get
			{
				StylusLogic currentStylusLogic = StylusLogic.CurrentStylusLogic;
				return ((currentStylusLogic != null) ? currentStylusLogic.TabletDevices : null) ?? TabletDeviceCollection.EmptyTabletDeviceCollection;
			}
		}
	}
}
