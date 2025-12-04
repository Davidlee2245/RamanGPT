using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x0200025C RID: 604
	[Flags]
	public enum ComImageFlags : uint
	{
		// Token: 0x04000B78 RID: 2936
		ILOnly = 1U,
		// Token: 0x04000B79 RID: 2937
		Bit32Required = 2U,
		// Token: 0x04000B7A RID: 2938
		ILLibrary = 4U,
		// Token: 0x04000B7B RID: 2939
		StrongNameSigned = 8U,
		// Token: 0x04000B7C RID: 2940
		NativeEntryPoint = 16U,
		// Token: 0x04000B7D RID: 2941
		TrackDebugData = 65536U,
		// Token: 0x04000B7E RID: 2942
		Bit32Preferred = 131072U
	}
}
