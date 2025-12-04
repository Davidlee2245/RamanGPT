using System;
using MS.Internal.KnownBoxes;

namespace System.Windows
{
	// Token: 0x020003D9 RID: 985
	internal class MouseCaptureWithinProperty : ReverseInheritProperty
	{
		// Token: 0x0600294E RID: 10574 RVA: 0x0011563F File Offset: 0x00113C3F
		internal MouseCaptureWithinProperty() : base(UIElement.IsMouseCaptureWithinPropertyKey, CoreFlags.IsMouseCaptureWithinCache, CoreFlags.IsMouseCaptureWithinChanged)
		{
		}

		// Token: 0x0600294F RID: 10575 RVA: 0x00115658 File Offset: 0x00113C58
		internal override void FireNotifications(UIElement uie, ContentElement ce, UIElement3D uie3D, bool oldValue)
		{
			DependencyPropertyChangedEventArgs args = new DependencyPropertyChangedEventArgs(UIElement.IsMouseCaptureWithinProperty, BooleanBoxes.Box(oldValue), BooleanBoxes.Box(!oldValue));
			if (uie != null)
			{
				uie.RaiseIsMouseCaptureWithinChanged(args);
				return;
			}
			if (ce != null)
			{
				ce.RaiseIsMouseCaptureWithinChanged(args);
				return;
			}
			if (uie3D != null)
			{
				uie3D.RaiseIsMouseCaptureWithinChanged(args);
			}
		}
	}
}
