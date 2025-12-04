using System;

namespace System.Windows.Input
{
	// Token: 0x020004FF RID: 1279
	internal class MultiTouchSystemGestureLogic
	{
		// Token: 0x0600342C RID: 13356 RVA: 0x001386B3 File Offset: 0x00136CB3
		internal MultiTouchSystemGestureLogic()
		{
			this._currentState = MultiTouchSystemGestureLogic.State.Idle;
			this.Reset();
		}

		// Token: 0x0600342D RID: 13357 RVA: 0x001386C8 File Offset: 0x00136CC8
		internal SystemGesture? GenerateStaticGesture(RawStylusInputReport stylusInputReport)
		{
			RawStylusActions actions = stylusInputReport.Actions;
			if (actions == RawStylusActions.Down)
			{
				this.OnTouchDown(stylusInputReport);
				return null;
			}
			if (actions == RawStylusActions.Up)
			{
				return this.OnTouchUp(stylusInputReport);
			}
			if (actions != RawStylusActions.SystemGesture)
			{
				return null;
			}
			this.OnSystemGesture((RawStylusSystemGestureInputReport)stylusInputReport);
			return null;
		}

		// Token: 0x0600342E RID: 13358 RVA: 0x00138728 File Offset: 0x00136D28
		private void OnTouchDown(RawStylusInputReport stylusInputReport)
		{
			MultiTouchSystemGestureLogic.State currentState = this._currentState;
			if (currentState == MultiTouchSystemGestureLogic.State.Idle)
			{
				this.Reset();
				this._firstStylusDeviceId = new int?(stylusInputReport.StylusDeviceId);
				this._currentState = MultiTouchSystemGestureLogic.State.OneFingerDown;
				this._firstDownTime = Environment.TickCount;
				return;
			}
			if (currentState != MultiTouchSystemGestureLogic.State.OneFingerDown)
			{
				return;
			}
			this._secondStylusDeviceId = new int?(stylusInputReport.StylusDeviceId);
			this._currentState = MultiTouchSystemGestureLogic.State.TwoFingersDown;
		}

		// Token: 0x0600342F RID: 13359 RVA: 0x00138788 File Offset: 0x00136D88
		private SystemGesture? OnTouchUp(RawStylusInputReport stylusInputReport)
		{
			switch (this._currentState)
			{
			case MultiTouchSystemGestureLogic.State.OneFingerDown:
				if (this.IsTrackedStylusId(stylusInputReport.StylusDeviceId))
				{
					this._currentState = MultiTouchSystemGestureLogic.State.Idle;
				}
				break;
			case MultiTouchSystemGestureLogic.State.TwoFingersDown:
				if (this.IsTrackedStylusId(stylusInputReport.StylusDeviceId))
				{
					this._firstUpTime = Environment.TickCount;
					this._currentState = MultiTouchSystemGestureLogic.State.OneFingerInStaticGesture;
				}
				break;
			case MultiTouchSystemGestureLogic.State.OneFingerInStaticGesture:
				this._currentState = MultiTouchSystemGestureLogic.State.Idle;
				if (this.IsTwoFingerTap())
				{
					return new SystemGesture?(SystemGesture.TwoFingerTap);
				}
				break;
			case MultiTouchSystemGestureLogic.State.TwoFingersInWisptisGesture:
				if (this.IsTrackedStylusId(stylusInputReport.StylusDeviceId))
				{
					this._currentState = MultiTouchSystemGestureLogic.State.OneFingerInWisptisGesture;
				}
				break;
			case MultiTouchSystemGestureLogic.State.OneFingerInWisptisGesture:
				if (this.IsTrackedStylusId(stylusInputReport.StylusDeviceId))
				{
					this._currentState = MultiTouchSystemGestureLogic.State.Idle;
				}
				break;
			}
			return null;
		}

		// Token: 0x06003430 RID: 13360 RVA: 0x00138844 File Offset: 0x00136E44
		private void OnSystemGesture(RawStylusSystemGestureInputReport stylusInputReport)
		{
			switch (this._currentState)
			{
			case MultiTouchSystemGestureLogic.State.OneFingerDown:
			case MultiTouchSystemGestureLogic.State.OneFingerInStaticGesture:
			{
				SystemGesture systemGesture = stylusInputReport.SystemGesture;
				if (systemGesture - SystemGesture.Drag <= 1 || systemGesture == SystemGesture.Flick)
				{
					this._currentState = MultiTouchSystemGestureLogic.State.OneFingerInWisptisGesture;
				}
				break;
			}
			case MultiTouchSystemGestureLogic.State.TwoFingersDown:
			{
				SystemGesture systemGesture = stylusInputReport.SystemGesture;
				if (systemGesture - SystemGesture.Drag <= 1 || systemGesture == SystemGesture.Flick)
				{
					this._currentState = MultiTouchSystemGestureLogic.State.TwoFingersInWisptisGesture;
					return;
				}
				break;
			}
			default:
				return;
			}
		}

		// Token: 0x06003431 RID: 13361 RVA: 0x001388A2 File Offset: 0x00136EA2
		private void Reset()
		{
			this._firstStylusDeviceId = null;
			this._secondStylusDeviceId = null;
			this._firstDownTime = 0;
			this._firstUpTime = 0;
		}

		// Token: 0x06003432 RID: 13362 RVA: 0x001388CC File Offset: 0x00136ECC
		private bool IsTrackedStylusId(int id)
		{
			int? num = this._firstStylusDeviceId;
			if (!(id == num.GetValueOrDefault() & num != null))
			{
				num = this._secondStylusDeviceId;
				return id == num.GetValueOrDefault() & num != null;
			}
			return true;
		}

		// Token: 0x06003433 RID: 13363 RVA: 0x00138910 File Offset: 0x00136F10
		private bool IsTwoFingerTap()
		{
			int tickCount = Environment.TickCount;
			int num = tickCount - this._firstDownTime;
			return tickCount - this._firstUpTime < 150 && num < 1158;
		}

		// Token: 0x040021F3 RID: 8691
		private MultiTouchSystemGestureLogic.State _currentState;

		// Token: 0x040021F4 RID: 8692
		private int? _firstStylusDeviceId;

		// Token: 0x040021F5 RID: 8693
		private int? _secondStylusDeviceId;

		// Token: 0x040021F6 RID: 8694
		private int _firstDownTime;

		// Token: 0x040021F7 RID: 8695
		private int _firstUpTime;

		// Token: 0x040021F8 RID: 8696
		private const int TwoFingerTapTime = 150;

		// Token: 0x040021F9 RID: 8697
		private const int RolloverTime = 1158;

		// Token: 0x02000500 RID: 1280
		private enum State
		{
			// Token: 0x040021FB RID: 8699
			Idle,
			// Token: 0x040021FC RID: 8700
			OneFingerDown,
			// Token: 0x040021FD RID: 8701
			TwoFingersDown,
			// Token: 0x040021FE RID: 8702
			OneFingerInStaticGesture,
			// Token: 0x040021FF RID: 8703
			TwoFingersInWisptisGesture,
			// Token: 0x04002200 RID: 8704
			OneFingerInWisptisGesture
		}
	}
}
