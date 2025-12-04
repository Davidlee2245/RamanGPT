using System;

namespace dnlib.DotNet
{
	// Token: 0x02000080 RID: 128
	[Flags]
	public enum FieldAttributes : ushort
	{
		// Token: 0x04000240 RID: 576
		FieldAccessMask = 7,
		// Token: 0x04000241 RID: 577
		PrivateScope = 0,
		// Token: 0x04000242 RID: 578
		CompilerControlled = 0,
		// Token: 0x04000243 RID: 579
		Private = 1,
		// Token: 0x04000244 RID: 580
		FamANDAssem = 2,
		// Token: 0x04000245 RID: 581
		Assembly = 3,
		// Token: 0x04000246 RID: 582
		Family = 4,
		// Token: 0x04000247 RID: 583
		FamORAssem = 5,
		// Token: 0x04000248 RID: 584
		Public = 6,
		// Token: 0x04000249 RID: 585
		Static = 16,
		// Token: 0x0400024A RID: 586
		InitOnly = 32,
		// Token: 0x0400024B RID: 587
		Literal = 64,
		// Token: 0x0400024C RID: 588
		NotSerialized = 128,
		// Token: 0x0400024D RID: 589
		SpecialName = 512,
		// Token: 0x0400024E RID: 590
		PinvokeImpl = 8192,
		// Token: 0x0400024F RID: 591
		RTSpecialName = 1024,
		// Token: 0x04000250 RID: 592
		HasFieldMarshal = 4096,
		// Token: 0x04000251 RID: 593
		HasDefault = 32768,
		// Token: 0x04000252 RID: 594
		HasFieldRVA = 256
	}
}
