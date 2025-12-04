using System;
using System.ComponentModel;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x02000504 RID: 1284
	internal class RawStylusSystemGestureInputReport : RawStylusInputReport
	{
		// Token: 0x06003447 RID: 13383 RVA: 0x00138B58 File Offset: 0x00137158
		internal static bool IsValidSystemGesture(SystemGesture systemGesture, bool allowFlick, bool allowDoubleTap)
		{
			if (systemGesture != SystemGesture.None)
			{
				switch (systemGesture)
				{
				case SystemGesture.Tap:
				case SystemGesture.RightTap:
				case SystemGesture.Drag:
				case SystemGesture.RightDrag:
				case SystemGesture.HoldEnter:
				case SystemGesture.HoldLeave:
				case SystemGesture.HoverEnter:
				case SystemGesture.HoverLeave:
					return true;
				case (SystemGesture)17:
					return allowDoubleTap;
				case (SystemGesture)25:
				case (SystemGesture)26:
				case (SystemGesture)27:
				case (SystemGesture)28:
				case (SystemGesture)29:
				case (SystemGesture)30:
					break;
				case SystemGesture.Flick:
					return allowFlick;
				default:
					if (systemGesture == SystemGesture.TwoFingerTap)
					{
						return true;
					}
					break;
				}
				return false;
			}
			return true;
		}

		// Token: 0x06003448 RID: 13384 RVA: 0x00138BC0 File Offset: 0x001371C0
		internal RawStylusSystemGestureInputReport(InputMode mode, int timestamp, PresentationSource inputSource, Func<StylusPointDescription> stylusPointDescGenerator, int tabletId, int stylusDeviceId, SystemGesture systemGesture, int gestureX, int gestureY, int buttonState) : base(mode, timestamp, inputSource, RawStylusActions.SystemGesture, stylusPointDescGenerator, tabletId, stylusDeviceId, new int[0])
		{
			this.Initialize(systemGesture, gestureX, gestureY, buttonState);
		}

		// Token: 0x06003449 RID: 13385 RVA: 0x00138BF8 File Offset: 0x001371F8
		internal RawStylusSystemGestureInputReport(InputMode mode, int timestamp, PresentationSource inputSource, PenContext penContext, int tabletId, int stylusDeviceId, SystemGesture systemGesture, int gestureX, int gestureY, int buttonState) : base(mode, timestamp, inputSource, penContext, RawStylusActions.SystemGesture, tabletId, stylusDeviceId, new int[0])
		{
			this.Initialize(systemGesture, gestureX, gestureY, buttonState);
		}

		// Token: 0x0600344A RID: 13386 RVA: 0x00138C30 File Offset: 0x00137230
		private void Initialize(SystemGesture systemGesture, int gestureX, int gestureY, int buttonState)
		{
			if (!RawStylusSystemGestureInputReport.IsValidSystemGesture(systemGesture, true, true))
			{
				throw new InvalidEnumArgumentException(SR.Get("Enum_Invalid", new object[]
				{
					"systemGesture"
				}));
			}
			this._id = systemGesture;
			this._gestureX = gestureX;
			this._gestureY = gestureY;
			this._buttonState = buttonState;
		}

		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x0600344B RID: 13387 RVA: 0x00138C82 File Offset: 0x00137282
		internal SystemGesture SystemGesture
		{
			get
			{
				return this._id;
			}
		}

		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x0600344C RID: 13388 RVA: 0x00138C8A File Offset: 0x0013728A
		internal int GestureX
		{
			get
			{
				return this._gestureX;
			}
		}

		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x0600344D RID: 13389 RVA: 0x00138C92 File Offset: 0x00137292
		internal int GestureY
		{
			get
			{
				return this._gestureY;
			}
		}

		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x0600344E RID: 13390 RVA: 0x00138C9A File Offset: 0x0013729A
		internal int ButtonState
		{
			get
			{
				return this._buttonState;
			}
		}

		// Token: 0x04002222 RID: 8738
		internal const SystemGesture InternalSystemGestureDoubleTap = (SystemGesture)17;

		// Token: 0x04002223 RID: 8739
		private SystemGesture _id;

		// Token: 0x04002224 RID: 8740
		private int _gestureX;

		// Token: 0x04002225 RID: 8741
		private int _gestureY;

		// Token: 0x04002226 RID: 8742
		private int _buttonState;
	}
}
