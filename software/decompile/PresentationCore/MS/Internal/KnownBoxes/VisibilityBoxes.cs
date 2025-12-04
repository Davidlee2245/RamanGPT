using System;
using System.Windows;
using MS.Internal.PresentationCore;

namespace MS.Internal.KnownBoxes
{
	// Token: 0x02000313 RID: 787
	[FriendAccessAllowed]
	internal static class VisibilityBoxes
	{
		// Token: 0x060020F5 RID: 8437 RVA: 0x000EA94D File Offset: 0x000E8F4D
		internal static object Box(Visibility value)
		{
			if (value == Visibility.Visible)
			{
				return VisibilityBoxes.VisibleBox;
			}
			if (value == Visibility.Hidden)
			{
				return VisibilityBoxes.HiddenBox;
			}
			return VisibilityBoxes.CollapsedBox;
		}

		// Token: 0x0400157D RID: 5501
		internal static object VisibleBox = Visibility.Visible;

		// Token: 0x0400157E RID: 5502
		internal static object HiddenBox = Visibility.Hidden;

		// Token: 0x0400157F RID: 5503
		internal static object CollapsedBox = Visibility.Collapsed;
	}
}
