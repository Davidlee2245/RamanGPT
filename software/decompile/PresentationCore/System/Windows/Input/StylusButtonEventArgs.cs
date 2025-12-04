using System;

namespace System.Windows.Input
{
	// Token: 0x020003B9 RID: 953
	public class StylusButtonEventArgs : StylusEventArgs
	{
		// Token: 0x06002753 RID: 10067 RVA: 0x0010D2AF File Offset: 0x0010B8AF
		public StylusButtonEventArgs(StylusDevice stylusDevice, int timestamp, StylusButton button) : base(stylusDevice, timestamp)
		{
			this._button = button;
		}

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x06002754 RID: 10068 RVA: 0x0010D2C0 File Offset: 0x0010B8C0
		public StylusButton StylusButton
		{
			get
			{
				return this._button;
			}
		}

		// Token: 0x06002755 RID: 10069 RVA: 0x0010D2C8 File Offset: 0x0010B8C8
		protected override void InvokeEventHandler(Delegate genericHandler, object genericTarget)
		{
			((StylusButtonEventHandler)genericHandler)(genericTarget, this);
		}

		// Token: 0x04001C46 RID: 7238
		private StylusButton _button;
	}
}
