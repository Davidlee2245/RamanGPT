using System;

namespace System.Windows.Input
{
	// Token: 0x020003DD RID: 989
	internal class TouchesCapturedWithinProperty : ReverseInheritProperty
	{
		// Token: 0x06002956 RID: 10582 RVA: 0x0011579B File Offset: 0x00113D9B
		internal TouchesCapturedWithinProperty() : base(UIElement.AreAnyTouchesCapturedWithinPropertyKey, CoreFlags.TouchesCapturedWithinCache, CoreFlags.TouchesCapturedWithinChanged)
		{
		}

		// Token: 0x06002957 RID: 10583 RVA: 0x00087B63 File Offset: 0x00086163
		internal override void FireNotifications(UIElement uie, ContentElement ce, UIElement3D uie3D, bool oldValue)
		{
		}
	}
}
