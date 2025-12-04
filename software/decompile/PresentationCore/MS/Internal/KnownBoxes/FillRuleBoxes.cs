using System;
using System.Windows.Media;
using MS.Internal.PresentationCore;

namespace MS.Internal.KnownBoxes
{
	// Token: 0x02000312 RID: 786
	[FriendAccessAllowed]
	internal static class FillRuleBoxes
	{
		// Token: 0x060020F3 RID: 8435 RVA: 0x000EA924 File Offset: 0x000E8F24
		internal static object Box(FillRule value)
		{
			if (value == FillRule.Nonzero)
			{
				return FillRuleBoxes.NonzeroBox;
			}
			return FillRuleBoxes.EvenOddBox;
		}

		// Token: 0x0400157B RID: 5499
		internal static object EvenOddBox = FillRule.EvenOdd;

		// Token: 0x0400157C RID: 5500
		internal static object NonzeroBox = FillRule.Nonzero;
	}
}
