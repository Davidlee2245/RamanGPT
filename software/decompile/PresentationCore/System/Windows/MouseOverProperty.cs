using System;
using System.Windows.Input;

namespace System.Windows
{
	// Token: 0x020003D8 RID: 984
	internal class MouseOverProperty : ReverseInheritProperty
	{
		// Token: 0x0600294C RID: 10572 RVA: 0x00115556 File Offset: 0x00113B56
		internal MouseOverProperty() : base(UIElement.IsMouseOverPropertyKey, CoreFlags.IsMouseOverCache, CoreFlags.IsMouseOverChanged)
		{
		}

		// Token: 0x0600294D RID: 10573 RVA: 0x00115570 File Offset: 0x00113B70
		internal override void FireNotifications(UIElement uie, ContentElement ce, UIElement3D uie3D, bool oldValue)
		{
			bool flag = false;
			if (uie != null)
			{
				flag = ((!oldValue && uie.IsMouseOver) || (oldValue && !uie.IsMouseOver));
			}
			else if (ce != null)
			{
				flag = ((!oldValue && ce.IsMouseOver) || (oldValue && !ce.IsMouseOver));
			}
			else if (uie3D != null)
			{
				flag = ((!oldValue && uie3D.IsMouseOver) || (oldValue && !uie3D.IsMouseOver));
			}
			if (flag)
			{
				MouseEventArgs mouseEventArgs = new MouseEventArgs(Mouse.PrimaryDevice, Environment.TickCount, Mouse.PrimaryDevice.StylusDevice);
				mouseEventArgs.RoutedEvent = (oldValue ? Mouse.MouseLeaveEvent : Mouse.MouseEnterEvent);
				if (uie != null)
				{
					uie.RaiseEvent(mouseEventArgs);
					return;
				}
				if (ce != null)
				{
					ce.RaiseEvent(mouseEventArgs);
					return;
				}
				if (uie3D != null)
				{
					uie3D.RaiseEvent(mouseEventArgs);
				}
			}
		}
	}
}
