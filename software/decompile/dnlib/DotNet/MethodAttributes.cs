using System;

namespace dnlib.DotNet
{
	// Token: 0x020000E2 RID: 226
	[Flags]
	public enum MethodAttributes : ushort
	{
		// Token: 0x0400030A RID: 778
		MemberAccessMask = 7,
		// Token: 0x0400030B RID: 779
		PrivateScope = 0,
		// Token: 0x0400030C RID: 780
		CompilerControlled = 0,
		// Token: 0x0400030D RID: 781
		Private = 1,
		// Token: 0x0400030E RID: 782
		FamANDAssem = 2,
		// Token: 0x0400030F RID: 783
		Assembly = 3,
		// Token: 0x04000310 RID: 784
		Family = 4,
		// Token: 0x04000311 RID: 785
		FamORAssem = 5,
		// Token: 0x04000312 RID: 786
		Public = 6,
		// Token: 0x04000313 RID: 787
		Static = 16,
		// Token: 0x04000314 RID: 788
		Final = 32,
		// Token: 0x04000315 RID: 789
		Virtual = 64,
		// Token: 0x04000316 RID: 790
		HideBySig = 128,
		// Token: 0x04000317 RID: 791
		VtableLayoutMask = 256,
		// Token: 0x04000318 RID: 792
		ReuseSlot = 0,
		// Token: 0x04000319 RID: 793
		NewSlot = 256,
		// Token: 0x0400031A RID: 794
		CheckAccessOnOverride = 512,
		// Token: 0x0400031B RID: 795
		Abstract = 1024,
		// Token: 0x0400031C RID: 796
		SpecialName = 2048,
		// Token: 0x0400031D RID: 797
		PinvokeImpl = 8192,
		// Token: 0x0400031E RID: 798
		UnmanagedExport = 8,
		// Token: 0x0400031F RID: 799
		RTSpecialName = 4096,
		// Token: 0x04000320 RID: 800
		HasSecurity = 16384,
		// Token: 0x04000321 RID: 801
		RequireSecObject = 32768
	}
}
