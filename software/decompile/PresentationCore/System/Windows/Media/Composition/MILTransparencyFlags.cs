using System;

namespace System.Windows.Media.Composition
{
	// Token: 0x020005A9 RID: 1449
	[Flags]
	internal enum MILTransparencyFlags
	{
		// Token: 0x04002635 RID: 9781
		Opaque = 0,
		// Token: 0x04002636 RID: 9782
		ConstantAlpha = 1,
		// Token: 0x04002637 RID: 9783
		PerPixelAlpha = 2,
		// Token: 0x04002638 RID: 9784
		ColorKey = 4,
		// Token: 0x04002639 RID: 9785
		FORCE_DWORD = -1
	}
}
