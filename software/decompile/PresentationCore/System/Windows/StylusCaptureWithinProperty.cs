using System;
using MS.Internal.KnownBoxes;

namespace System.Windows
{
	// Token: 0x020003DB RID: 987
	internal class StylusCaptureWithinProperty : ReverseInheritProperty
	{
		// Token: 0x06002952 RID: 10578 RVA: 0x00115717 File Offset: 0x00113D17
		internal StylusCaptureWithinProperty() : base(UIElement.IsStylusCaptureWithinPropertyKey, CoreFlags.IsStylusCaptureWithinCache, CoreFlags.IsStylusCaptureWithinChanged)
		{
		}

		// Token: 0x06002953 RID: 10579 RVA: 0x00115730 File Offset: 0x00113D30
		internal override void FireNotifications(UIElement uie, ContentElement ce, UIElement3D uie3D, bool oldValue)
		{
			DependencyPropertyChangedEventArgs args = new DependencyPropertyChangedEventArgs(UIElement.IsStylusCaptureWithinProperty, BooleanBoxes.Box(oldValue), BooleanBoxes.Box(!oldValue));
			if (uie != null)
			{
				uie.RaiseIsStylusCaptureWithinChanged(args);
				return;
			}
			if (ce != null)
			{
				ce.RaiseIsStylusCaptureWithinChanged(args);
				return;
			}
			if (uie3D != null)
			{
				uie3D.RaiseIsStylusCaptureWithinChanged(args);
			}
		}
	}
}
