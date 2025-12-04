using System;

namespace dnlib.DotNet
{
	// Token: 0x020000E9 RID: 233
	[Flags]
	public enum MethodImplAttributes : ushort
	{
		// Token: 0x04000349 RID: 841
		CodeTypeMask = 3,
		// Token: 0x0400034A RID: 842
		IL = 0,
		// Token: 0x0400034B RID: 843
		Native = 1,
		// Token: 0x0400034C RID: 844
		OPTIL = 2,
		// Token: 0x0400034D RID: 845
		Runtime = 3,
		// Token: 0x0400034E RID: 846
		ManagedMask = 4,
		// Token: 0x0400034F RID: 847
		Unmanaged = 4,
		// Token: 0x04000350 RID: 848
		Managed = 0,
		// Token: 0x04000351 RID: 849
		ForwardRef = 16,
		// Token: 0x04000352 RID: 850
		PreserveSig = 128,
		// Token: 0x04000353 RID: 851
		InternalCall = 4096,
		// Token: 0x04000354 RID: 852
		Synchronized = 32,
		// Token: 0x04000355 RID: 853
		NoInlining = 8,
		// Token: 0x04000356 RID: 854
		AggressiveInlining = 256,
		// Token: 0x04000357 RID: 855
		NoOptimization = 64,
		// Token: 0x04000358 RID: 856
		AggressiveOptimization = 512,
		// Token: 0x04000359 RID: 857
		SecurityMitigations = 1024
	}
}
