using System;

namespace System.Windows.Input
{
	// Token: 0x02000518 RID: 1304
	[Flags]
	[Serializable]
	public enum TabletHardwareCapabilities
	{
		// Token: 0x040022D4 RID: 8916
		None = 0,
		// Token: 0x040022D5 RID: 8917
		Integrated = 1,
		// Token: 0x040022D6 RID: 8918
		StylusMustTouch = 2,
		// Token: 0x040022D7 RID: 8919
		HardProximity = 4,
		// Token: 0x040022D8 RID: 8920
		StylusHasPhysicalIds = 8,
		// Token: 0x040022D9 RID: 8921
		SupportsPressure = 1073741824
	}
}
