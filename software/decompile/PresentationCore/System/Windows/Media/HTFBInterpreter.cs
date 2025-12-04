using System;

namespace System.Windows.Media
{
	// Token: 0x02000664 RID: 1636
	internal static class HTFBInterpreter
	{
		// Token: 0x060040EE RID: 16622 RVA: 0x0016375E File Offset: 0x00161D5E
		internal static bool DoHitTest(HitTestFilterBehavior behavior)
		{
			return (behavior & HitTestFilterBehavior.ContinueSkipChildren) == HitTestFilterBehavior.ContinueSkipChildren;
		}

		// Token: 0x060040EF RID: 16623 RVA: 0x00163766 File Offset: 0x00161D66
		internal static bool IncludeChildren(HitTestFilterBehavior behavior)
		{
			return (behavior & HitTestFilterBehavior.ContinueSkipSelf) == HitTestFilterBehavior.ContinueSkipSelf;
		}

		// Token: 0x060040F0 RID: 16624 RVA: 0x0016376E File Offset: 0x00161D6E
		internal static bool Stop(HitTestFilterBehavior behavior)
		{
			return (behavior & HitTestFilterBehavior.Stop) == HitTestFilterBehavior.Stop;
		}

		// Token: 0x060040F1 RID: 16625 RVA: 0x00163776 File Offset: 0x00161D76
		internal static bool SkipSubgraph(HitTestFilterBehavior behavior)
		{
			return behavior == HitTestFilterBehavior.ContinueSkipSelfAndChildren;
		}

		// Token: 0x04002945 RID: 10565
		internal const int c_DoHitTest = 2;

		// Token: 0x04002946 RID: 10566
		internal const int c_IncludeChidren = 4;

		// Token: 0x04002947 RID: 10567
		internal const int c_Stop = 8;
	}
}
