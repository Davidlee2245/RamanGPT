using System;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001F6 RID: 502
	[Flags]
	public enum PdbReaderOptions
	{
		// Token: 0x04000930 RID: 2352
		None = 0,
		// Token: 0x04000931 RID: 2353
		MicrosoftComReader = 1,
		// Token: 0x04000932 RID: 2354
		NoDiaSymReader = 2,
		// Token: 0x04000933 RID: 2355
		NoOldDiaSymReader = 4
	}
}
