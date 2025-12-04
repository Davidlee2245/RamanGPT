using System;

namespace System.Windows.Input
{
	// Token: 0x020003E5 RID: 997
	internal class CommandDeviceEventArgs : InputEventArgs
	{
		// Token: 0x0600299C RID: 10652 RVA: 0x00116A67 File Offset: 0x00115067
		internal CommandDeviceEventArgs(CommandDevice commandDevice, int timestamp, ICommand command) : base(commandDevice, timestamp)
		{
			if (command == null)
			{
				throw new ArgumentNullException("command");
			}
			this._command = command;
		}

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x0600299D RID: 10653 RVA: 0x00116A86 File Offset: 0x00115086
		internal ICommand Command
		{
			get
			{
				return this._command;
			}
		}

		// Token: 0x0600299E RID: 10654 RVA: 0x00116A8E File Offset: 0x0011508E
		protected override void InvokeEventHandler(Delegate execHandler, object target)
		{
			((CommandDeviceEventHandler)execHandler)(target, this);
		}

		// Token: 0x04001D2E RID: 7470
		private ICommand _command;
	}
}
