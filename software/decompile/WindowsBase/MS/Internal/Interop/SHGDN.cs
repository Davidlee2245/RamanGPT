using System;

namespace MS.Internal.Interop
{
	// Token: 0x02000098 RID: 152
	[Flags]
	internal enum SHGDN
	{
		// Token: 0x04000A56 RID: 2646
		SHGDN_NORMAL = 0,
		// Token: 0x04000A57 RID: 2647
		SHGDN_INFOLDER = 1,
		// Token: 0x04000A58 RID: 2648
		SHGDN_FOREDITING = 4096,
		// Token: 0x04000A59 RID: 2649
		SHGDN_FORADDRESSBAR = 16384,
		// Token: 0x04000A5A RID: 2650
		SHGDN_FORPARSING = 32768
	}
}
