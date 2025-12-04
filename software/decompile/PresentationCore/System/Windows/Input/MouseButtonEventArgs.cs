using System;

namespace System.Windows.Input
{
	// Token: 0x020000FD RID: 253
	public class MouseButtonEventArgs : MouseEventArgs
	{
		// Token: 0x06000C4F RID: 3151 RVA: 0x000A1C27 File Offset: 0x000A0227
		public MouseButtonEventArgs(MouseDevice mouse, int timestamp, MouseButton button) : base(mouse, timestamp)
		{
			MouseButtonUtilities.Validate(button);
			this._button = button;
			this._count = 1;
		}

		// Token: 0x06000C50 RID: 3152 RVA: 0x000A1C45 File Offset: 0x000A0245
		public MouseButtonEventArgs(MouseDevice mouse, int timestamp, MouseButton button, StylusDevice stylusDevice) : base(mouse, timestamp, stylusDevice)
		{
			MouseButtonUtilities.Validate(button);
			this._button = button;
			this._count = 1;
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000C51 RID: 3153 RVA: 0x000A1C65 File Offset: 0x000A0265
		public MouseButton ChangedButton
		{
			get
			{
				return this._button;
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000C52 RID: 3154 RVA: 0x000A1C70 File Offset: 0x000A0270
		public MouseButtonState ButtonState
		{
			get
			{
				MouseButtonState result = MouseButtonState.Released;
				switch (this._button)
				{
				case MouseButton.Left:
					result = base.MouseDevice.LeftButton;
					break;
				case MouseButton.Middle:
					result = base.MouseDevice.MiddleButton;
					break;
				case MouseButton.Right:
					result = base.MouseDevice.RightButton;
					break;
				case MouseButton.XButton1:
					result = base.MouseDevice.XButton1;
					break;
				case MouseButton.XButton2:
					result = base.MouseDevice.XButton2;
					break;
				}
				return result;
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000C53 RID: 3155 RVA: 0x000A1CE7 File Offset: 0x000A02E7
		// (set) Token: 0x06000C54 RID: 3156 RVA: 0x000A1CEF File Offset: 0x000A02EF
		public int ClickCount
		{
			get
			{
				return this._count;
			}
			internal set
			{
				this._count = value;
			}
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x000A1CF8 File Offset: 0x000A02F8
		protected override void InvokeEventHandler(Delegate genericHandler, object genericTarget)
		{
			((MouseButtonEventHandler)genericHandler)(genericTarget, this);
		}

		// Token: 0x04000771 RID: 1905
		private MouseButton _button;

		// Token: 0x04000772 RID: 1906
		private int _count;
	}
}
