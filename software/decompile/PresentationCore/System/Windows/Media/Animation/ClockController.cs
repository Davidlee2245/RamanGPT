using System;
using System.ComponentModel;
using System.Windows.Threading;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x0200076A RID: 1898
	public sealed class ClockController : DispatcherObject
	{
		// Token: 0x060048F0 RID: 18672 RVA: 0x00179E05 File Offset: 0x00178405
		internal ClockController(Clock owner)
		{
			this._owner = owner;
		}

		// Token: 0x060048F1 RID: 18673 RVA: 0x00179E14 File Offset: 0x00178414
		public void Begin()
		{
			this._owner.InternalBegin();
		}

		// Token: 0x060048F2 RID: 18674 RVA: 0x00179E21 File Offset: 0x00178421
		public void SkipToFill()
		{
			this._owner.InternalSkipToFill();
		}

		// Token: 0x060048F3 RID: 18675 RVA: 0x00179E2E File Offset: 0x0017842E
		public void Pause()
		{
			this._owner.InternalPause();
		}

		// Token: 0x060048F4 RID: 18676 RVA: 0x00179E3B File Offset: 0x0017843B
		public void Resume()
		{
			this._owner.InternalResume();
		}

		// Token: 0x060048F5 RID: 18677 RVA: 0x00179E48 File Offset: 0x00178448
		public void Seek(TimeSpan offset, TimeSeekOrigin origin)
		{
			if (!TimeEnumHelper.IsValidTimeSeekOrigin(origin))
			{
				throw new InvalidEnumArgumentException(SR.Get("Enum_Invalid", new object[]
				{
					"TimeSeekOrigin"
				}));
			}
			if (origin == TimeSeekOrigin.Duration)
			{
				Duration resolvedDuration = this._owner.ResolvedDuration;
				if (!resolvedDuration.HasTimeSpan)
				{
					throw new InvalidOperationException(SR.Get("Timing_SeekDestinationIndefinite"));
				}
				offset += resolvedDuration.TimeSpan;
			}
			if (offset < TimeSpan.Zero)
			{
				throw new InvalidOperationException(SR.Get("Timing_SeekDestinationNegative"));
			}
			this._owner.InternalSeek(offset);
		}

		// Token: 0x060048F6 RID: 18678 RVA: 0x00179EDC File Offset: 0x001784DC
		public void SeekAlignedToLastTick(TimeSpan offset, TimeSeekOrigin origin)
		{
			if (!TimeEnumHelper.IsValidTimeSeekOrigin(origin))
			{
				throw new InvalidEnumArgumentException(SR.Get("Enum_Invalid", new object[]
				{
					"TimeSeekOrigin"
				}));
			}
			if (origin == TimeSeekOrigin.Duration)
			{
				Duration resolvedDuration = this._owner.ResolvedDuration;
				if (!resolvedDuration.HasTimeSpan)
				{
					throw new InvalidOperationException(SR.Get("Timing_SeekDestinationIndefinite"));
				}
				offset += resolvedDuration.TimeSpan;
			}
			if (offset < TimeSpan.Zero)
			{
				throw new InvalidOperationException(SR.Get("Timing_SeekDestinationNegative"));
			}
			this._owner.InternalSeekAlignedToLastTick(offset);
		}

		// Token: 0x060048F7 RID: 18679 RVA: 0x00179F70 File Offset: 0x00178570
		public void Stop()
		{
			this._owner.InternalStop();
		}

		// Token: 0x060048F8 RID: 18680 RVA: 0x00179F7D File Offset: 0x0017857D
		public void Remove()
		{
			this._owner.InternalRemove();
		}

		// Token: 0x17000F95 RID: 3989
		// (get) Token: 0x060048F9 RID: 18681 RVA: 0x00179F8A File Offset: 0x0017858A
		public Clock Clock
		{
			get
			{
				return this._owner;
			}
		}

		// Token: 0x17000F96 RID: 3990
		// (get) Token: 0x060048FA RID: 18682 RVA: 0x00179F92 File Offset: 0x00178592
		// (set) Token: 0x060048FB RID: 18683 RVA: 0x00179FA0 File Offset: 0x001785A0
		public double SpeedRatio
		{
			get
			{
				return this._owner.InternalGetSpeedRatio();
			}
			set
			{
				if (value < 0.0 || value > 1.7976931348623157E+308 || double.IsNaN(value))
				{
					throw new ArgumentException(SR.Get("Timing_InvalidArgFinitePositive"), "value");
				}
				this._owner.InternalSetSpeedRatio(value);
			}
		}

		// Token: 0x04002D78 RID: 11640
		private Clock _owner;
	}
}
