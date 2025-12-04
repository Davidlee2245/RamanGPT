using System;

namespace System.Windows.Input
{
	// Token: 0x020003DC RID: 988
	internal class TouchesOverProperty : ReverseInheritProperty
	{
		// Token: 0x06002954 RID: 10580 RVA: 0x0011577A File Offset: 0x00113D7A
		internal TouchesOverProperty() : base(UIElement.AreAnyTouchesOverPropertyKey, CoreFlags.TouchesOverCache, CoreFlags.TouchesOverChanged, CoreFlags.TouchLeaveCache, ~(CoreFlags.SnapsToDevicePixelsCache | CoreFlags.ClipToBoundsCache | CoreFlags.MeasureDirty | CoreFlags.ArrangeDirty | CoreFlags.MeasureInProgress | CoreFlags.ArrangeInProgress | CoreFlags.NeverMeasured | CoreFlags.NeverArranged | CoreFlags.MeasureDuringArrange | CoreFlags.IsCollapsed | CoreFlags.IsKeyboardFocusWithinCache | CoreFlags.IsKeyboardFocusWithinChanged | CoreFlags.IsMouseOverCache | CoreFlags.IsMouseOverChanged | CoreFlags.IsMouseCaptureWithinCache | CoreFlags.IsMouseCaptureWithinChanged | CoreFlags.IsStylusOverCache | CoreFlags.IsStylusOverChanged | CoreFlags.IsStylusCaptureWithinCache | CoreFlags.IsStylusCaptureWithinChanged | CoreFlags.HasAutomationPeer | CoreFlags.RenderingInvalidated | CoreFlags.IsVisibleCache | CoreFlags.AreTransformsClean | CoreFlags.IsOpacitySuppressed | CoreFlags.ExistsEventHandlersStore | CoreFlags.TouchesOverCache | CoreFlags.TouchesOverChanged | CoreFlags.TouchesCapturedWithinCache | CoreFlags.TouchesCapturedWithinChanged | CoreFlags.TouchLeaveCache))
		{
		}

		// Token: 0x06002955 RID: 10581 RVA: 0x00087B63 File Offset: 0x00086163
		internal override void FireNotifications(UIElement uie, ContentElement ce, UIElement3D uie3D, bool oldValue)
		{
		}
	}
}
