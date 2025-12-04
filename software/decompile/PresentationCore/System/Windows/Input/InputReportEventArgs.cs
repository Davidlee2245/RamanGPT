using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x0200049C RID: 1180
	[FriendAccessAllowed]
	internal class InputReportEventArgs : InputEventArgs
	{
		// Token: 0x06003158 RID: 12632 RVA: 0x00130A51 File Offset: 0x0012F051
		public InputReportEventArgs(InputDevice inputDevice, InputReport report) : base(inputDevice, (report != null) ? report.Timestamp : -1)
		{
			if (report == null)
			{
				throw new ArgumentNullException("report");
			}
			this._report = report;
		}

		// Token: 0x1700097B RID: 2427
		// (get) Token: 0x06003159 RID: 12633 RVA: 0x00130A7B File Offset: 0x0012F07B
		public InputReport Report
		{
			get
			{
				return this._report;
			}
		}

		// Token: 0x0600315A RID: 12634 RVA: 0x00130A83 File Offset: 0x0012F083
		protected override void InvokeEventHandler(Delegate genericHandler, object genericTarget)
		{
			((InputReportEventHandler)genericHandler)(genericTarget, this);
		}

		// Token: 0x04001FD4 RID: 8148
		private InputReport _report;
	}
}
