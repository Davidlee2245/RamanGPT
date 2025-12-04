using System;

namespace System.Windows.Input
{
	// Token: 0x020003B5 RID: 949
	public class StylusEventArgs : InputEventArgs
	{
		// Token: 0x06002739 RID: 10041 RVA: 0x0010D14F File Offset: 0x0010B74F
		public StylusEventArgs(StylusDevice stylus, int timestamp) : base(stylus, timestamp)
		{
			if (stylus == null)
			{
				throw new ArgumentNullException("stylus");
			}
		}

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x0600273A RID: 10042 RVA: 0x0010D167 File Offset: 0x0010B767
		public StylusDevice StylusDevice
		{
			get
			{
				return (StylusDevice)base.Device;
			}
		}

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x0600273B RID: 10043 RVA: 0x0010D174 File Offset: 0x0010B774
		internal StylusDeviceBase StylusDeviceImpl
		{
			get
			{
				return ((StylusDevice)base.Device).StylusDeviceImpl;
			}
		}

		// Token: 0x0600273C RID: 10044 RVA: 0x0010D186 File Offset: 0x0010B786
		public Point GetPosition(IInputElement relativeTo)
		{
			return this.StylusDevice.GetPosition(relativeTo);
		}

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x0600273D RID: 10045 RVA: 0x0010D194 File Offset: 0x0010B794
		public bool InAir
		{
			get
			{
				return this.StylusDevice.InAir;
			}
		}

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x0600273E RID: 10046 RVA: 0x0010D1A1 File Offset: 0x0010B7A1
		public bool Inverted
		{
			get
			{
				return this.StylusDevice.Inverted;
			}
		}

		// Token: 0x0600273F RID: 10047 RVA: 0x0010D1AE File Offset: 0x0010B7AE
		public StylusPointCollection GetStylusPoints(IInputElement relativeTo)
		{
			return this.StylusDevice.GetStylusPoints(relativeTo);
		}

		// Token: 0x06002740 RID: 10048 RVA: 0x0010D1BC File Offset: 0x0010B7BC
		public StylusPointCollection GetStylusPoints(IInputElement relativeTo, StylusPointDescription subsetToReformatTo)
		{
			return this.StylusDevice.GetStylusPoints(relativeTo, subsetToReformatTo);
		}

		// Token: 0x06002741 RID: 10049 RVA: 0x0010D1CB File Offset: 0x0010B7CB
		protected override void InvokeEventHandler(Delegate genericHandler, object genericTarget)
		{
			((StylusEventHandler)genericHandler)(genericTarget, this);
		}

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x06002742 RID: 10050 RVA: 0x0010D1DA File Offset: 0x0010B7DA
		// (set) Token: 0x06002743 RID: 10051 RVA: 0x0010D1E2 File Offset: 0x0010B7E2
		internal RawStylusInputReport InputReport
		{
			get
			{
				return this._inputReport;
			}
			set
			{
				this._inputReport = value;
			}
		}

		// Token: 0x04001C41 RID: 7233
		private RawStylusInputReport _inputReport;
	}
}
