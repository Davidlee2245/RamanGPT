using System;

namespace System.Windows.Media
{
	// Token: 0x02000688 RID: 1672
	[Flags]
	internal enum PathGeometryInternalFlags
	{
		// Token: 0x04002A16 RID: 10774
		None = 0,
		// Token: 0x04002A17 RID: 10775
		Invalid = 1,
		// Token: 0x04002A18 RID: 10776
		Dirty = 2,
		// Token: 0x04002A19 RID: 10777
		BoundsValid = 4
	}
}
