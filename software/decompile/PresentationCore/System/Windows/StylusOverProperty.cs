using System;
using System.Windows.Input;

namespace System.Windows
{
	// Token: 0x020003DA RID: 986
	internal class StylusOverProperty : ReverseInheritProperty
	{
		// Token: 0x06002950 RID: 10576 RVA: 0x001156A2 File Offset: 0x00113CA2
		internal StylusOverProperty() : base(UIElement.IsStylusOverPropertyKey, CoreFlags.IsStylusOverCache, CoreFlags.IsStylusOverChanged)
		{
		}

		// Token: 0x06002951 RID: 10577 RVA: 0x001156BC File Offset: 0x00113CBC
		internal override void FireNotifications(UIElement uie, ContentElement ce, UIElement3D uie3D, bool oldValue)
		{
			if (Stylus.CurrentStylusDevice == null)
			{
				return;
			}
			StylusEventArgs stylusEventArgs = new StylusEventArgs(Stylus.CurrentStylusDevice, Environment.TickCount);
			stylusEventArgs.RoutedEvent = (oldValue ? Stylus.StylusLeaveEvent : Stylus.StylusEnterEvent);
			if (uie != null)
			{
				uie.RaiseEvent(stylusEventArgs);
				return;
			}
			if (ce != null)
			{
				ce.RaiseEvent(stylusEventArgs);
				return;
			}
			if (uie3D != null)
			{
				uie3D.RaiseEvent(stylusEventArgs);
			}
		}
	}
}
