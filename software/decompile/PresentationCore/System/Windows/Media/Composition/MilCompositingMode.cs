using System;

namespace System.Windows.Media.Composition
{
	// Token: 0x020008E7 RID: 2279
	internal enum MilCompositingMode
	{
		// Token: 0x040031AD RID: 12717
		SourceOver,
		// Token: 0x040031AE RID: 12718
		SourceCopy,
		// Token: 0x040031AF RID: 12719
		SourceAdd,
		// Token: 0x040031B0 RID: 12720
		SourceAlphaMultiply,
		// Token: 0x040031B1 RID: 12721
		SourceInverseAlphaMultiply,
		// Token: 0x040031B2 RID: 12722
		SourceUnder,
		// Token: 0x040031B3 RID: 12723
		SourceOverNonPremultiplied,
		// Token: 0x040031B4 RID: 12724
		SourceInverseAlphaOverNonPremultiplied,
		// Token: 0x040031B5 RID: 12725
		DestInvert,
		// Token: 0x040031B6 RID: 12726
		Last,
		// Token: 0x040031B7 RID: 12727
		FORCE_DWORD = -1
	}
}
