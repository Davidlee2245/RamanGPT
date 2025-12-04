using System;

namespace System.Windows.Input
{
	// Token: 0x020004D9 RID: 1241
	public sealed class TouchFrameEventArgs : EventArgs
	{
		// Token: 0x060032C3 RID: 12995 RVA: 0x001342A1 File Offset: 0x001328A1
		internal TouchFrameEventArgs(int timestamp)
		{
			this.Timestamp = timestamp;
		}

		// Token: 0x17000A07 RID: 2567
		// (get) Token: 0x060032C4 RID: 12996 RVA: 0x001342B0 File Offset: 0x001328B0
		// (set) Token: 0x060032C5 RID: 12997 RVA: 0x001342B8 File Offset: 0x001328B8
		public int Timestamp { get; private set; }

		// Token: 0x060032C6 RID: 12998 RVA: 0x001342C1 File Offset: 0x001328C1
		public TouchPointCollection GetTouchPoints(IInputElement relativeTo)
		{
			return TouchDevice.GetTouchPoints(relativeTo);
		}

		// Token: 0x060032C7 RID: 12999 RVA: 0x001342C9 File Offset: 0x001328C9
		public TouchPoint GetPrimaryTouchPoint(IInputElement relativeTo)
		{
			return TouchDevice.GetPrimaryTouchPoint(relativeTo);
		}

		// Token: 0x060032C8 RID: 13000 RVA: 0x00087B63 File Offset: 0x00086163
		public void SuspendMousePromotionUntilTouchUp()
		{
		}
	}
}
