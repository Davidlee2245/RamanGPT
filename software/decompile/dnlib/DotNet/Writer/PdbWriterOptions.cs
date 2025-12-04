using System;

namespace dnlib.DotNet.Writer
{
	// Token: 0x0200019A RID: 410
	[Flags]
	public enum PdbWriterOptions
	{
		// Token: 0x0400072A RID: 1834
		None = 0,
		// Token: 0x0400072B RID: 1835
		NoDiaSymReader = 1,
		// Token: 0x0400072C RID: 1836
		NoOldDiaSymReader = 2,
		// Token: 0x0400072D RID: 1837
		Deterministic = 4,
		// Token: 0x0400072E RID: 1838
		PdbChecksum = 8
	}
}
