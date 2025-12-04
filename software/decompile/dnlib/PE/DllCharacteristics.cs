using System;

namespace dnlib.PE
{
	// Token: 0x0200001E RID: 30
	[Flags]
	public enum DllCharacteristics : ushort
	{
		// Token: 0x04000046 RID: 70
		Reserved1 = 1,
		// Token: 0x04000047 RID: 71
		Reserved2 = 2,
		// Token: 0x04000048 RID: 72
		Reserved3 = 4,
		// Token: 0x04000049 RID: 73
		Reserved4 = 8,
		// Token: 0x0400004A RID: 74
		Reserved5 = 16,
		// Token: 0x0400004B RID: 75
		HighEntropyVA = 32,
		// Token: 0x0400004C RID: 76
		DynamicBase = 64,
		// Token: 0x0400004D RID: 77
		ForceIntegrity = 128,
		// Token: 0x0400004E RID: 78
		NxCompat = 256,
		// Token: 0x0400004F RID: 79
		NoIsolation = 512,
		// Token: 0x04000050 RID: 80
		NoSeh = 1024,
		// Token: 0x04000051 RID: 81
		NoBind = 2048,
		// Token: 0x04000052 RID: 82
		AppContainer = 4096,
		// Token: 0x04000053 RID: 83
		WdmDriver = 8192,
		// Token: 0x04000054 RID: 84
		GuardCf = 16384,
		// Token: 0x04000055 RID: 85
		TerminalServerAware = 32768
	}
}
