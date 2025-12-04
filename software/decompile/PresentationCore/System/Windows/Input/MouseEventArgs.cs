using System;

namespace System.Windows.Input
{
	// Token: 0x020003AC RID: 940
	public class MouseEventArgs : InputEventArgs
	{
		// Token: 0x060026D8 RID: 9944 RVA: 0x0010C821 File Offset: 0x0010AE21
		public MouseEventArgs(MouseDevice mouse, int timestamp) : base(mouse, timestamp)
		{
			if (mouse == null)
			{
				throw new ArgumentNullException("mouse");
			}
			this._stylusDevice = null;
		}

		// Token: 0x060026D9 RID: 9945 RVA: 0x0010C840 File Offset: 0x0010AE40
		public MouseEventArgs(MouseDevice mouse, int timestamp, StylusDevice stylusDevice) : base(mouse, timestamp)
		{
			if (mouse == null)
			{
				throw new ArgumentNullException("mouse");
			}
			this._stylusDevice = stylusDevice;
		}

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x060026DA RID: 9946 RVA: 0x0010C85F File Offset: 0x0010AE5F
		public MouseDevice MouseDevice
		{
			get
			{
				return (MouseDevice)base.Device;
			}
		}

		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x060026DB RID: 9947 RVA: 0x0010C86C File Offset: 0x0010AE6C
		public StylusDevice StylusDevice
		{
			get
			{
				return this._stylusDevice;
			}
		}

		// Token: 0x060026DC RID: 9948 RVA: 0x0010C874 File Offset: 0x0010AE74
		public Point GetPosition(IInputElement relativeTo)
		{
			return this.MouseDevice.GetPosition(relativeTo);
		}

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x060026DD RID: 9949 RVA: 0x0010C882 File Offset: 0x0010AE82
		public MouseButtonState LeftButton
		{
			get
			{
				return this.MouseDevice.LeftButton;
			}
		}

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x060026DE RID: 9950 RVA: 0x0010C88F File Offset: 0x0010AE8F
		public MouseButtonState RightButton
		{
			get
			{
				return this.MouseDevice.RightButton;
			}
		}

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x060026DF RID: 9951 RVA: 0x0010C89C File Offset: 0x0010AE9C
		public MouseButtonState MiddleButton
		{
			get
			{
				return this.MouseDevice.MiddleButton;
			}
		}

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x060026E0 RID: 9952 RVA: 0x0010C8A9 File Offset: 0x0010AEA9
		public MouseButtonState XButton1
		{
			get
			{
				return this.MouseDevice.XButton1;
			}
		}

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x060026E1 RID: 9953 RVA: 0x0010C8B6 File Offset: 0x0010AEB6
		public MouseButtonState XButton2
		{
			get
			{
				return this.MouseDevice.XButton2;
			}
		}

		// Token: 0x060026E2 RID: 9954 RVA: 0x0010C8C3 File Offset: 0x0010AEC3
		protected override void InvokeEventHandler(Delegate genericHandler, object genericTarget)
		{
			((MouseEventHandler)genericHandler)(genericTarget, this);
		}

		// Token: 0x04001C24 RID: 7204
		private StylusDevice _stylusDevice;
	}
}
