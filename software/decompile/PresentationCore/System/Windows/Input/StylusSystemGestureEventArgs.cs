using System;
using System.ComponentModel;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x020003B7 RID: 951
	public class StylusSystemGestureEventArgs : StylusEventArgs
	{
		// Token: 0x06002748 RID: 10056 RVA: 0x0010D1EB File Offset: 0x0010B7EB
		public StylusSystemGestureEventArgs(StylusDevice stylusDevice, int timestamp, SystemGesture systemGesture) : base(stylusDevice, timestamp)
		{
			if (!RawStylusSystemGestureInputReport.IsValidSystemGesture(systemGesture, false, false))
			{
				throw new InvalidEnumArgumentException(SR.Get("Enum_Invalid", new object[]
				{
					"systemGesture"
				}));
			}
			this._id = systemGesture;
		}

		// Token: 0x06002749 RID: 10057 RVA: 0x0010D224 File Offset: 0x0010B824
		internal StylusSystemGestureEventArgs(StylusDevice stylusDevice, int timestamp, SystemGesture systemGesture, int gestureX, int gestureY, int buttonState) : base(stylusDevice, timestamp)
		{
			if (!RawStylusSystemGestureInputReport.IsValidSystemGesture(systemGesture, true, false))
			{
				throw new InvalidEnumArgumentException(SR.Get("Enum_Invalid", new object[]
				{
					"systemGesture"
				}));
			}
			this._id = systemGesture;
			this._buttonState = buttonState;
			this._gestureX = gestureX;
			this._gestureY = gestureY;
		}

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x0600274A RID: 10058 RVA: 0x0010D280 File Offset: 0x0010B880
		public SystemGesture SystemGesture
		{
			get
			{
				return this._id;
			}
		}

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x0600274B RID: 10059 RVA: 0x0010D288 File Offset: 0x0010B888
		internal int ButtonState
		{
			get
			{
				return this._buttonState;
			}
		}

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x0600274C RID: 10060 RVA: 0x0010D290 File Offset: 0x0010B890
		internal int GestureX
		{
			get
			{
				return this._gestureX;
			}
		}

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x0600274D RID: 10061 RVA: 0x0010D298 File Offset: 0x0010B898
		internal int GestureY
		{
			get
			{
				return this._gestureY;
			}
		}

		// Token: 0x0600274E RID: 10062 RVA: 0x0010D2A0 File Offset: 0x0010B8A0
		protected override void InvokeEventHandler(Delegate genericHandler, object genericTarget)
		{
			((StylusSystemGestureEventHandler)genericHandler)(genericTarget, this);
		}

		// Token: 0x04001C42 RID: 7234
		private SystemGesture _id;

		// Token: 0x04001C43 RID: 7235
		private int _buttonState;

		// Token: 0x04001C44 RID: 7236
		private int _gestureX;

		// Token: 0x04001C45 RID: 7237
		private int _gestureY;
	}
}
