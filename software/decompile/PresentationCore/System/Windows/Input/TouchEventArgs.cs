using System;

namespace System.Windows.Input
{
	// Token: 0x020003C6 RID: 966
	public class TouchEventArgs : InputEventArgs
	{
		// Token: 0x060027BC RID: 10172 RVA: 0x000A1D07 File Offset: 0x000A0307
		public TouchEventArgs(TouchDevice touchDevice, int timestamp) : base(touchDevice, timestamp)
		{
		}

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x060027BD RID: 10173 RVA: 0x0010DBDF File Offset: 0x0010C1DF
		public TouchDevice TouchDevice
		{
			get
			{
				return (TouchDevice)base.Device;
			}
		}

		// Token: 0x060027BE RID: 10174 RVA: 0x0010DBEC File Offset: 0x0010C1EC
		public TouchPoint GetTouchPoint(IInputElement relativeTo)
		{
			return this.TouchDevice.GetTouchPoint(relativeTo);
		}

		// Token: 0x060027BF RID: 10175 RVA: 0x0010DBFA File Offset: 0x0010C1FA
		public TouchPointCollection GetIntermediateTouchPoints(IInputElement relativeTo)
		{
			return this.TouchDevice.GetIntermediateTouchPoints(relativeTo);
		}

		// Token: 0x060027C0 RID: 10176 RVA: 0x0010DC08 File Offset: 0x0010C208
		protected override void InvokeEventHandler(Delegate genericHandler, object genericTarget)
		{
			((EventHandler<TouchEventArgs>)genericHandler)(genericTarget, this);
		}
	}
}
