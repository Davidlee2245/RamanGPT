using System;
using System.Collections.ObjectModel;
using MS.Internal;
using MS.Win32.Penimc;

namespace System.Windows.Input
{
	// Token: 0x0200051A RID: 1306
	internal class TabletDeviceInfo
	{
		// Token: 0x17000ADB RID: 2779
		// (get) Token: 0x0600353B RID: 13627 RVA: 0x0013EB7C File Offset: 0x0013D17C
		// (set) Token: 0x0600353C RID: 13628 RVA: 0x0013EB84 File Offset: 0x0013D184
		public uint WispTabletKey { get; set; }

		// Token: 0x040022DD RID: 8925
		public SecurityCriticalDataClass<IPimcTablet3> PimcTablet;

		// Token: 0x040022DE RID: 8926
		public int Id;

		// Token: 0x040022DF RID: 8927
		public string Name;

		// Token: 0x040022E0 RID: 8928
		public string PlugAndPlayId;

		// Token: 0x040022E1 RID: 8929
		public TabletDeviceSizeInfo SizeInfo;

		// Token: 0x040022E2 RID: 8930
		public TabletHardwareCapabilities HardwareCapabilities;

		// Token: 0x040022E3 RID: 8931
		public TabletDeviceType DeviceType;

		// Token: 0x040022E4 RID: 8932
		public ReadOnlyCollection<StylusPointProperty> StylusPointProperties;

		// Token: 0x040022E5 RID: 8933
		public int PressureIndex;

		// Token: 0x040022E6 RID: 8934
		public StylusDeviceInfo[] StylusDevicesInfo;
	}
}
