using System;
using MS.Internal.WindowsBase;

namespace System.Windows
{
	// Token: 0x02000152 RID: 338
	[FriendAccessAllowed]
	internal enum FullValueSource : short
	{
		// Token: 0x040011C1 RID: 4545
		ValueSourceMask = 15,
		// Token: 0x040011C2 RID: 4546
		ModifiersMask = 112,
		// Token: 0x040011C3 RID: 4547
		IsExpression = 16,
		// Token: 0x040011C4 RID: 4548
		IsAnimated = 32,
		// Token: 0x040011C5 RID: 4549
		IsCoerced = 64,
		// Token: 0x040011C6 RID: 4550
		IsPotentiallyADeferredReference = 128,
		// Token: 0x040011C7 RID: 4551
		HasExpressionMarker = 256,
		// Token: 0x040011C8 RID: 4552
		IsCoercedWithCurrentValue = 512
	}
}
