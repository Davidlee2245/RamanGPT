using System;
using MS.Win32;

namespace System.Windows.Input
{
	// Token: 0x0200049A RID: 1178
	internal sealed class Win32MouseDevice : MouseDevice
	{
		// Token: 0x06003150 RID: 12624 RVA: 0x001308FE File Offset: 0x0012EEFE
		internal Win32MouseDevice(InputManager inputManager) : base(inputManager)
		{
		}

		// Token: 0x06003151 RID: 12625 RVA: 0x00130908 File Offset: 0x0012EF08
		internal override MouseButtonState GetButtonStateFromSystem(MouseButton mouseButton)
		{
			MouseButtonState result = MouseButtonState.Released;
			if (base.IsActive)
			{
				int keyCode = 0;
				switch (mouseButton)
				{
				case MouseButton.Left:
					keyCode = 1;
					break;
				case MouseButton.Middle:
					keyCode = 4;
					break;
				case MouseButton.Right:
					keyCode = 2;
					break;
				case MouseButton.XButton1:
					keyCode = 5;
					break;
				case MouseButton.XButton2:
					keyCode = 6;
					break;
				}
				result = ((((int)UnsafeNativeMethods.GetKeyState(keyCode) & 32768) != 0) ? MouseButtonState.Pressed : MouseButtonState.Released);
			}
			return result;
		}
	}
}
