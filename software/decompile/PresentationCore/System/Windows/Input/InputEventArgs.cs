using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x020003E7 RID: 999
	[FriendAccessAllowed]
	public class InputEventArgs : RoutedEventArgs
	{
		// Token: 0x060029A3 RID: 10659 RVA: 0x00116A9D File Offset: 0x0011509D
		public InputEventArgs(InputDevice inputDevice, int timestamp)
		{
			this._inputDevice = inputDevice;
			InputEventArgs._timestamp = timestamp;
		}

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x060029A4 RID: 10660 RVA: 0x00116AB2 File Offset: 0x001150B2
		// (set) Token: 0x060029A5 RID: 10661 RVA: 0x00116ABA File Offset: 0x001150BA
		public InputDevice Device
		{
			get
			{
				return this._inputDevice;
			}
			internal set
			{
				this._inputDevice = value;
			}
		}

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x060029A6 RID: 10662 RVA: 0x00116AC3 File Offset: 0x001150C3
		public int Timestamp
		{
			get
			{
				return InputEventArgs._timestamp;
			}
		}

		// Token: 0x060029A7 RID: 10663 RVA: 0x00116ACA File Offset: 0x001150CA
		protected override void InvokeEventHandler(Delegate genericHandler, object genericTarget)
		{
			((InputEventHandler)genericHandler)(genericTarget, this);
		}

		// Token: 0x04001D2F RID: 7471
		private InputDevice _inputDevice;

		// Token: 0x04001D30 RID: 7472
		private static int _timestamp;
	}
}
