using System;
using MS.Internal.KnownBoxes;

namespace System.Windows
{
	// Token: 0x020003D7 RID: 983
	internal class FocusWithinProperty : ReverseInheritProperty
	{
		// Token: 0x0600294A RID: 10570 RVA: 0x001154F3 File Offset: 0x00113AF3
		internal FocusWithinProperty() : base(UIElement.IsKeyboardFocusWithinPropertyKey, CoreFlags.IsKeyboardFocusWithinCache, CoreFlags.IsKeyboardFocusWithinChanged)
		{
		}

		// Token: 0x0600294B RID: 10571 RVA: 0x0011550C File Offset: 0x00113B0C
		internal override void FireNotifications(UIElement uie, ContentElement ce, UIElement3D uie3D, bool oldValue)
		{
			DependencyPropertyChangedEventArgs args = new DependencyPropertyChangedEventArgs(UIElement.IsKeyboardFocusWithinProperty, BooleanBoxes.Box(oldValue), BooleanBoxes.Box(!oldValue));
			if (uie != null)
			{
				uie.RaiseIsKeyboardFocusWithinChanged(args);
				return;
			}
			if (ce != null)
			{
				ce.RaiseIsKeyboardFocusWithinChanged(args);
				return;
			}
			if (uie3D != null)
			{
				uie3D.RaiseIsKeyboardFocusWithinChanged(args);
			}
		}
	}
}
