using System;

namespace System.Windows.Input
{
	// Token: 0x020003AE RID: 942
	public class MouseWheelEventArgs : MouseEventArgs
	{
		// Token: 0x060026E7 RID: 9959 RVA: 0x0010C8D2 File Offset: 0x0010AED2
		public MouseWheelEventArgs(MouseDevice mouse, int timestamp, int delta) : base(mouse, timestamp)
		{
			MouseWheelEventArgs._delta = delta;
		}

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x060026E8 RID: 9960 RVA: 0x0010C8E2 File Offset: 0x0010AEE2
		public int Delta
		{
			get
			{
				return MouseWheelEventArgs._delta;
			}
		}

		// Token: 0x060026E9 RID: 9961 RVA: 0x0010C8E9 File Offset: 0x0010AEE9
		protected override void InvokeEventHandler(Delegate genericHandler, object genericTarget)
		{
			((MouseWheelEventHandler)genericHandler)(genericTarget, this);
		}

		// Token: 0x04001C25 RID: 7205
		private static int _delta;
	}
}
