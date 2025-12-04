using System;
using System.Windows;
using System.Windows.Media.TextFormatting;

namespace MS.Internal.TextFormatting
{
	// Token: 0x02000234 RID: 564
	internal sealed class Convert
	{
		// Token: 0x06001B0B RID: 6923 RVA: 0x00084533 File Offset: 0x00082B33
		private Convert()
		{
		}

		// Token: 0x06001B0C RID: 6924 RVA: 0x000D8587 File Offset: 0x000D6B87
		public static FlowDirection LsTFlowToFlowDirection(LsTFlow lstflow)
		{
			switch (lstflow)
			{
			case LsTFlow.lstflowDefault:
			case LsTFlow.lstflowEN:
				return FlowDirection.LeftToRight;
			case LsTFlow.lstflowWS:
			case LsTFlow.lstflowWN:
				return FlowDirection.RightToLeft;
			}
			return FlowDirection.LeftToRight;
		}

		// Token: 0x06001B0D RID: 6925 RVA: 0x000D85B6 File Offset: 0x000D6BB6
		public static LsKTab LsKTabFromTabAlignment(TextTabAlignment tabAlignment)
		{
			switch (tabAlignment)
			{
			case TextTabAlignment.Center:
				return LsKTab.lsktCenter;
			case TextTabAlignment.Right:
				return LsKTab.lsktRight;
			case TextTabAlignment.Character:
				return LsKTab.lsktChar;
			default:
				return LsKTab.lsktLeft;
			}
		}
	}
}
