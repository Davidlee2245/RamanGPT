using System;

namespace dnlib.DotNet
{
	// Token: 0x02000090 RID: 144
	[Flags]
	public enum GenericParamAttributes : ushort
	{
		// Token: 0x04000292 RID: 658
		VarianceMask = 3,
		// Token: 0x04000293 RID: 659
		NonVariant = 0,
		// Token: 0x04000294 RID: 660
		Covariant = 1,
		// Token: 0x04000295 RID: 661
		Contravariant = 2,
		// Token: 0x04000296 RID: 662
		SpecialConstraintMask = 28,
		// Token: 0x04000297 RID: 663
		NoSpecialConstraint = 0,
		// Token: 0x04000298 RID: 664
		ReferenceTypeConstraint = 4,
		// Token: 0x04000299 RID: 665
		NotNullableValueTypeConstraint = 8,
		// Token: 0x0400029A RID: 666
		DefaultConstructorConstraint = 16
	}
}
