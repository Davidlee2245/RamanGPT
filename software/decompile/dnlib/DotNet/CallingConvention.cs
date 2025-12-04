using System;

namespace dnlib.DotNet
{
	// Token: 0x02000058 RID: 88
	[Flags]
	public enum CallingConvention : byte
	{
		// Token: 0x0400019D RID: 413
		Default = 0,
		// Token: 0x0400019E RID: 414
		C = 1,
		// Token: 0x0400019F RID: 415
		StdCall = 2,
		// Token: 0x040001A0 RID: 416
		ThisCall = 3,
		// Token: 0x040001A1 RID: 417
		FastCall = 4,
		// Token: 0x040001A2 RID: 418
		VarArg = 5,
		// Token: 0x040001A3 RID: 419
		Field = 6,
		// Token: 0x040001A4 RID: 420
		LocalSig = 7,
		// Token: 0x040001A5 RID: 421
		Property = 8,
		// Token: 0x040001A6 RID: 422
		Unmanaged = 9,
		// Token: 0x040001A7 RID: 423
		GenericInst = 10,
		// Token: 0x040001A8 RID: 424
		NativeVarArg = 11,
		// Token: 0x040001A9 RID: 425
		Mask = 15,
		// Token: 0x040001AA RID: 426
		Generic = 16,
		// Token: 0x040001AB RID: 427
		HasThis = 32,
		// Token: 0x040001AC RID: 428
		ExplicitThis = 64,
		// Token: 0x040001AD RID: 429
		ReservedByCLR = 128
	}
}
