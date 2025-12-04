using System;

namespace dnlib.DotNet
{
	// Token: 0x02000078 RID: 120
	public enum ElementType : byte
	{
		// Token: 0x040001FA RID: 506
		End,
		// Token: 0x040001FB RID: 507
		Void,
		// Token: 0x040001FC RID: 508
		Boolean,
		// Token: 0x040001FD RID: 509
		Char,
		// Token: 0x040001FE RID: 510
		I1,
		// Token: 0x040001FF RID: 511
		U1,
		// Token: 0x04000200 RID: 512
		I2,
		// Token: 0x04000201 RID: 513
		U2,
		// Token: 0x04000202 RID: 514
		I4,
		// Token: 0x04000203 RID: 515
		U4,
		// Token: 0x04000204 RID: 516
		I8,
		// Token: 0x04000205 RID: 517
		U8,
		// Token: 0x04000206 RID: 518
		R4,
		// Token: 0x04000207 RID: 519
		R8,
		// Token: 0x04000208 RID: 520
		String,
		// Token: 0x04000209 RID: 521
		Ptr,
		// Token: 0x0400020A RID: 522
		ByRef,
		// Token: 0x0400020B RID: 523
		ValueType,
		// Token: 0x0400020C RID: 524
		Class,
		// Token: 0x0400020D RID: 525
		Var,
		// Token: 0x0400020E RID: 526
		Array,
		// Token: 0x0400020F RID: 527
		GenericInst,
		// Token: 0x04000210 RID: 528
		TypedByRef,
		// Token: 0x04000211 RID: 529
		ValueArray,
		// Token: 0x04000212 RID: 530
		I,
		// Token: 0x04000213 RID: 531
		U,
		// Token: 0x04000214 RID: 532
		R,
		// Token: 0x04000215 RID: 533
		FnPtr,
		// Token: 0x04000216 RID: 534
		Object,
		// Token: 0x04000217 RID: 535
		SZArray,
		// Token: 0x04000218 RID: 536
		MVar,
		// Token: 0x04000219 RID: 537
		CModReqd,
		// Token: 0x0400021A RID: 538
		CModOpt,
		// Token: 0x0400021B RID: 539
		Internal,
		// Token: 0x0400021C RID: 540
		Module = 63,
		// Token: 0x0400021D RID: 541
		Sentinel = 65,
		// Token: 0x0400021E RID: 542
		Pinned = 69
	}
}
