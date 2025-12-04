using System;
using System.ComponentModel;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x020004C6 RID: 1222
	internal sealed class MouseButtonUtilities
	{
		// Token: 0x0600322B RID: 12843 RVA: 0x00084533 File Offset: 0x00082B33
		private MouseButtonUtilities()
		{
		}

		// Token: 0x0600322C RID: 12844 RVA: 0x00132C57 File Offset: 0x00131257
		[FriendAccessAllowed]
		internal static void Validate(MouseButton button)
		{
			if (button > MouseButton.XButton2)
			{
				throw new InvalidEnumArgumentException("button", (int)button, typeof(MouseButton));
			}
		}
	}
}
