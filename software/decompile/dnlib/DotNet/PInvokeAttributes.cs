using System;

namespace dnlib.DotNet
{
	// Token: 0x02000103 RID: 259
	[Flags]
	public enum PInvokeAttributes : ushort
	{
		// Token: 0x0400042F RID: 1071
		NoMangle = 1,
		// Token: 0x04000430 RID: 1072
		CharSetMask = 6,
		// Token: 0x04000431 RID: 1073
		CharSetNotSpec = 0,
		// Token: 0x04000432 RID: 1074
		CharSetAnsi = 2,
		// Token: 0x04000433 RID: 1075
		CharSetUnicode = 4,
		// Token: 0x04000434 RID: 1076
		CharSetAuto = 6,
		// Token: 0x04000435 RID: 1077
		BestFitUseAssem = 0,
		// Token: 0x04000436 RID: 1078
		BestFitEnabled = 16,
		// Token: 0x04000437 RID: 1079
		BestFitDisabled = 32,
		// Token: 0x04000438 RID: 1080
		BestFitMask = 48,
		// Token: 0x04000439 RID: 1081
		ThrowOnUnmappableCharUseAssem = 0,
		// Token: 0x0400043A RID: 1082
		ThrowOnUnmappableCharEnabled = 4096,
		// Token: 0x0400043B RID: 1083
		ThrowOnUnmappableCharDisabled = 8192,
		// Token: 0x0400043C RID: 1084
		ThrowOnUnmappableCharMask = 12288,
		// Token: 0x0400043D RID: 1085
		SupportsLastError = 64,
		// Token: 0x0400043E RID: 1086
		CallConvMask = 1792,
		// Token: 0x0400043F RID: 1087
		CallConvWinapi = 256,
		// Token: 0x04000440 RID: 1088
		CallConvCdecl = 512,
		// Token: 0x04000441 RID: 1089
		CallConvStdcall = 768,
		// Token: 0x04000442 RID: 1090
		CallConvStdCall = 768,
		// Token: 0x04000443 RID: 1091
		CallConvThiscall = 1024,
		// Token: 0x04000444 RID: 1092
		CallConvFastcall = 1280
	}
}
