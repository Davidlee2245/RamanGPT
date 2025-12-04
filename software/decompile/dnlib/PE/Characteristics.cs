using System;

namespace dnlib.PE
{
	// Token: 0x0200001D RID: 29
	[Flags]
	public enum Characteristics : ushort
	{
		// Token: 0x04000035 RID: 53
		RelocsStripped = 1,
		// Token: 0x04000036 RID: 54
		ExecutableImage = 2,
		// Token: 0x04000037 RID: 55
		LineNumsStripped = 4,
		// Token: 0x04000038 RID: 56
		LocalSymsStripped = 8,
		// Token: 0x04000039 RID: 57
		AggressiveWsTrim = 16,
		// Token: 0x0400003A RID: 58
		LargeAddressAware = 32,
		// Token: 0x0400003B RID: 59
		Reserved1 = 64,
		// Token: 0x0400003C RID: 60
		BytesReversedLo = 128,
		// Token: 0x0400003D RID: 61
		Bit32Machine = 256,
		// Token: 0x0400003E RID: 62
		DebugStripped = 512,
		// Token: 0x0400003F RID: 63
		RemovableRunFromSwap = 1024,
		// Token: 0x04000040 RID: 64
		NetRunFromSwap = 2048,
		// Token: 0x04000041 RID: 65
		System = 4096,
		// Token: 0x04000042 RID: 66
		Dll = 8192,
		// Token: 0x04000043 RID: 67
		UpSystemOnly = 16384,
		// Token: 0x04000044 RID: 68
		BytesReversedHi = 32768
	}
}
