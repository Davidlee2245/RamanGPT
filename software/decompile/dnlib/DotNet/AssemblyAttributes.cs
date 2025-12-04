using System;

namespace dnlib.DotNet
{
	// Token: 0x0200004A RID: 74
	[Flags]
	public enum AssemblyAttributes : uint
	{
		// Token: 0x04000139 RID: 313
		None = 0U,
		// Token: 0x0400013A RID: 314
		PublicKey = 1U,
		// Token: 0x0400013B RID: 315
		PA_None = 0U,
		// Token: 0x0400013C RID: 316
		PA_MSIL = 16U,
		// Token: 0x0400013D RID: 317
		PA_x86 = 32U,
		// Token: 0x0400013E RID: 318
		PA_IA64 = 48U,
		// Token: 0x0400013F RID: 319
		PA_AMD64 = 64U,
		// Token: 0x04000140 RID: 320
		PA_ARM = 80U,
		// Token: 0x04000141 RID: 321
		PA_NoPlatform = 112U,
		// Token: 0x04000142 RID: 322
		PA_Specified = 128U,
		// Token: 0x04000143 RID: 323
		PA_Mask = 112U,
		// Token: 0x04000144 RID: 324
		PA_FullMask = 240U,
		// Token: 0x04000145 RID: 325
		PA_Shift = 4U,
		// Token: 0x04000146 RID: 326
		EnableJITcompileTracking = 32768U,
		// Token: 0x04000147 RID: 327
		DisableJITcompileOptimizer = 16384U,
		// Token: 0x04000148 RID: 328
		Retargetable = 256U,
		// Token: 0x04000149 RID: 329
		ContentType_Default = 0U,
		// Token: 0x0400014A RID: 330
		ContentType_WindowsRuntime = 512U,
		// Token: 0x0400014B RID: 331
		ContentType_Mask = 3584U
	}
}
