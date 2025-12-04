using System;

namespace System.Windows.Input
{
	// Token: 0x020004BA RID: 1210
	public class KeyboardInputProviderAcquireFocusEventArgs : KeyboardEventArgs
	{
		// Token: 0x060031B6 RID: 12726 RVA: 0x001316FA File Offset: 0x0012FCFA
		public KeyboardInputProviderAcquireFocusEventArgs(KeyboardDevice keyboard, int timestamp, bool focusAcquired) : base(keyboard, timestamp)
		{
			this._focusAcquired = focusAcquired;
		}

		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x060031B7 RID: 12727 RVA: 0x0013170B File Offset: 0x0012FD0B
		public bool FocusAcquired
		{
			get
			{
				return this._focusAcquired;
			}
		}

		// Token: 0x060031B8 RID: 12728 RVA: 0x00131713 File Offset: 0x0012FD13
		protected override void InvokeEventHandler(Delegate genericHandler, object genericTarget)
		{
			((KeyboardInputProviderAcquireFocusEventHandler)genericHandler)(genericTarget, this);
		}

		// Token: 0x04002062 RID: 8290
		private bool _focusAcquired;
	}
}
