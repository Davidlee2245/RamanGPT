using System;

namespace System.Windows.Input
{
	// Token: 0x020000FF RID: 255
	public class KeyboardEventArgs : InputEventArgs
	{
		// Token: 0x06000C56 RID: 3158 RVA: 0x000A1D07 File Offset: 0x000A0307
		public KeyboardEventArgs(KeyboardDevice keyboard, int timestamp) : base(keyboard, timestamp)
		{
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000C57 RID: 3159 RVA: 0x000A1D11 File Offset: 0x000A0311
		public KeyboardDevice KeyboardDevice
		{
			get
			{
				return (KeyboardDevice)base.Device;
			}
		}

		// Token: 0x06000C58 RID: 3160 RVA: 0x000A1D1E File Offset: 0x000A031E
		protected override void InvokeEventHandler(Delegate genericHandler, object genericTarget)
		{
			((KeyboardEventHandler)genericHandler)(genericTarget, this);
		}
	}
}
