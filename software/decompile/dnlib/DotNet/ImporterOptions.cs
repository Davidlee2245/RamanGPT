using System;

namespace dnlib.DotNet
{
	// Token: 0x020000C0 RID: 192
	[Flags]
	public enum ImporterOptions
	{
		// Token: 0x040002B9 RID: 697
		TryToUseTypeDefs = 1,
		// Token: 0x040002BA RID: 698
		TryToUseMethodDefs = 2,
		// Token: 0x040002BB RID: 699
		TryToUseFieldDefs = 4,
		// Token: 0x040002BC RID: 700
		TryToUseDefs = 7,
		// Token: 0x040002BD RID: 701
		FixSignature = -2147483648
	}
}
