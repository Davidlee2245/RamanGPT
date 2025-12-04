using System;
using MS.Win32;

namespace System.Windows.Input
{
	// Token: 0x02000499 RID: 1177
	internal sealed class Win32KeyboardDevice : KeyboardDevice
	{
		// Token: 0x0600314E RID: 12622 RVA: 0x001308BD File Offset: 0x0012EEBD
		internal Win32KeyboardDevice(InputManager inputManager) : base(inputManager)
		{
		}

		// Token: 0x0600314F RID: 12623 RVA: 0x001308C8 File Offset: 0x0012EEC8
		protected override KeyStates GetKeyStatesFromSystem(Key key)
		{
			KeyStates keyStates = KeyStates.None;
			short keyState = UnsafeNativeMethods.GetKeyState(KeyInterop.VirtualKeyFromKey(key));
			if (((int)keyState & 32768) == 32768)
			{
				keyStates |= KeyStates.Down;
			}
			if ((keyState & 1) == 1)
			{
				keyStates |= KeyStates.Toggled;
			}
			return keyStates;
		}
	}
}
