using System;

namespace System.Windows.Ink
{
	// Token: 0x02000361 RID: 865
	internal static class StylusTipHelper
	{
		// Token: 0x0600245B RID: 9307 RVA: 0x0010208A File Offset: 0x0010068A
		internal static bool IsDefined(StylusTip stylusTip)
		{
			return stylusTip >= StylusTip.Rectangle && stylusTip <= StylusTip.Ellipse;
		}
	}
}
