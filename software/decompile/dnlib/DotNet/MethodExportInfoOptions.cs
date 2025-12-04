using System;

namespace dnlib.DotNet
{
	// Token: 0x020000E7 RID: 231
	[Flags]
	public enum MethodExportInfoOptions
	{
		// Token: 0x04000343 RID: 835
		None = 0,
		// Token: 0x04000344 RID: 836
		FromUnmanaged = 1,
		// Token: 0x04000345 RID: 837
		FromUnmanagedRetainAppDomain = 2,
		// Token: 0x04000346 RID: 838
		CallMostDerived = 4
	}
}
