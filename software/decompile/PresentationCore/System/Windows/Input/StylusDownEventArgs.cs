using System;

namespace System.Windows.Input
{
	// Token: 0x020003B3 RID: 947
	public class StylusDownEventArgs : StylusEventArgs
	{
		// Token: 0x06002732 RID: 10034 RVA: 0x0010D129 File Offset: 0x0010B729
		public StylusDownEventArgs(StylusDevice stylusDevice, int timestamp) : base(stylusDevice, timestamp)
		{
		}

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x06002733 RID: 10035 RVA: 0x0010D133 File Offset: 0x0010B733
		public int TapCount
		{
			get
			{
				return base.StylusDeviceImpl.TapCount;
			}
		}

		// Token: 0x06002734 RID: 10036 RVA: 0x0010D140 File Offset: 0x0010B740
		protected override void InvokeEventHandler(Delegate genericHandler, object genericTarget)
		{
			((StylusDownEventHandler)genericHandler)(genericTarget, this);
		}
	}
}
