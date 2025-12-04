using System;

namespace dnlib.PE
{
	// Token: 0x02000035 RID: 53
	public enum Subsystem : ushort
	{
		// Token: 0x04000108 RID: 264
		Unknown,
		// Token: 0x04000109 RID: 265
		Native,
		// Token: 0x0400010A RID: 266
		WindowsGui,
		// Token: 0x0400010B RID: 267
		WindowsCui,
		// Token: 0x0400010C RID: 268
		Os2Cui = 5,
		// Token: 0x0400010D RID: 269
		PosixCui = 7,
		// Token: 0x0400010E RID: 270
		NativeWindows,
		// Token: 0x0400010F RID: 271
		WindowsCeGui,
		// Token: 0x04000110 RID: 272
		EfiApplication,
		// Token: 0x04000111 RID: 273
		EfiBootServiceDriver,
		// Token: 0x04000112 RID: 274
		EfiRuntimeDriver,
		// Token: 0x04000113 RID: 275
		EfiRom,
		// Token: 0x04000114 RID: 276
		Xbox,
		// Token: 0x04000115 RID: 277
		WindowsBootApplication = 16
	}
}
