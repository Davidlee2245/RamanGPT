using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x020003BD RID: 957
	public class KeyboardFocusChangedEventArgs : KeyboardEventArgs
	{
		// Token: 0x06002775 RID: 10101 RVA: 0x0010D460 File Offset: 0x0010BA60
		public KeyboardFocusChangedEventArgs(KeyboardDevice keyboard, int timestamp, IInputElement oldFocus, IInputElement newFocus) : base(keyboard, timestamp)
		{
			if (oldFocus != null && !InputElement.IsValid(oldFocus))
			{
				throw new InvalidOperationException(SR.Get("Invalid_IInputElement", new object[]
				{
					oldFocus.GetType()
				}));
			}
			if (newFocus != null && !InputElement.IsValid(newFocus))
			{
				throw new InvalidOperationException(SR.Get("Invalid_IInputElement", new object[]
				{
					newFocus.GetType()
				}));
			}
			this._oldFocus = oldFocus;
			this._newFocus = newFocus;
		}

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x06002776 RID: 10102 RVA: 0x0010D4DB File Offset: 0x0010BADB
		public IInputElement OldFocus
		{
			get
			{
				return this._oldFocus;
			}
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x06002777 RID: 10103 RVA: 0x0010D4E3 File Offset: 0x0010BAE3
		public IInputElement NewFocus
		{
			get
			{
				return this._newFocus;
			}
		}

		// Token: 0x06002778 RID: 10104 RVA: 0x0010D4EB File Offset: 0x0010BAEB
		protected override void InvokeEventHandler(Delegate genericHandler, object genericTarget)
		{
			((KeyboardFocusChangedEventHandler)genericHandler)(genericTarget, this);
		}

		// Token: 0x04001C4D RID: 7245
		private IInputElement _oldFocus;

		// Token: 0x04001C4E RID: 7246
		private IInputElement _newFocus;
	}
}
