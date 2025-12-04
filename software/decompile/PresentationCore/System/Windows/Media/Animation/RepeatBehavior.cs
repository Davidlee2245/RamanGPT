using System;
using System.ComponentModel;
using System.Text;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000683 RID: 1667
	[TypeConverter(typeof(RepeatBehaviorConverter))]
	public struct RepeatBehavior : IFormattable
	{
		// Token: 0x060042BE RID: 17086 RVA: 0x00169690 File Offset: 0x00167C90
		public RepeatBehavior(double count)
		{
			if (double.IsInfinity(count) || DoubleUtil.IsNaN(count) || count < 0.0)
			{
				throw new ArgumentOutOfRangeException("count", SR.Get("Timing_RepeatBehaviorInvalidIterationCount", new object[]
				{
					count
				}));
			}
			this._repeatDuration = new TimeSpan(0L);
			this._iterationCount = count;
			this._type = RepeatBehavior.RepeatBehaviorType.IterationCount;
		}

		// Token: 0x060042BF RID: 17087 RVA: 0x001696F8 File Offset: 0x00167CF8
		public RepeatBehavior(TimeSpan duration)
		{
			if (duration < new TimeSpan(0L))
			{
				throw new ArgumentOutOfRangeException("duration", SR.Get("Timing_RepeatBehaviorInvalidRepeatDuration", new object[]
				{
					duration
				}));
			}
			this._iterationCount = 0.0;
			this._repeatDuration = duration;
			this._type = RepeatBehavior.RepeatBehaviorType.RepeatDuration;
		}

		// Token: 0x17000E89 RID: 3721
		// (get) Token: 0x060042C0 RID: 17088 RVA: 0x00169758 File Offset: 0x00167D58
		public static RepeatBehavior Forever
		{
			get
			{
				return new RepeatBehavior
				{
					_type = RepeatBehavior.RepeatBehaviorType.Forever
				};
			}
		}

		// Token: 0x17000E8A RID: 3722
		// (get) Token: 0x060042C1 RID: 17089 RVA: 0x00169776 File Offset: 0x00167D76
		public bool HasCount
		{
			get
			{
				return this._type == RepeatBehavior.RepeatBehaviorType.IterationCount;
			}
		}

		// Token: 0x17000E8B RID: 3723
		// (get) Token: 0x060042C2 RID: 17090 RVA: 0x00169781 File Offset: 0x00167D81
		public bool HasDuration
		{
			get
			{
				return this._type == RepeatBehavior.RepeatBehaviorType.RepeatDuration;
			}
		}

		// Token: 0x17000E8C RID: 3724
		// (get) Token: 0x060042C3 RID: 17091 RVA: 0x0016978C File Offset: 0x00167D8C
		public double Count
		{
			get
			{
				if (this._type != RepeatBehavior.RepeatBehaviorType.IterationCount)
				{
					throw new InvalidOperationException(SR.Get("Timing_RepeatBehaviorNotIterationCount", new object[]
					{
						this
					}));
				}
				return this._iterationCount;
			}
		}

		// Token: 0x17000E8D RID: 3725
		// (get) Token: 0x060042C4 RID: 17092 RVA: 0x001697C0 File Offset: 0x00167DC0
		public TimeSpan Duration
		{
			get
			{
				if (this._type != RepeatBehavior.RepeatBehaviorType.RepeatDuration)
				{
					throw new InvalidOperationException(SR.Get("Timing_RepeatBehaviorNotRepeatDuration", new object[]
					{
						this
					}));
				}
				return this._repeatDuration;
			}
		}

		// Token: 0x060042C5 RID: 17093 RVA: 0x001697F5 File Offset: 0x00167DF5
		public override bool Equals(object value)
		{
			return value is RepeatBehavior && this.Equals((RepeatBehavior)value);
		}

		// Token: 0x060042C6 RID: 17094 RVA: 0x00169810 File Offset: 0x00167E10
		public bool Equals(RepeatBehavior repeatBehavior)
		{
			if (this._type != repeatBehavior._type)
			{
				return false;
			}
			switch (this._type)
			{
			case RepeatBehavior.RepeatBehaviorType.IterationCount:
				return this._iterationCount == repeatBehavior._iterationCount;
			case RepeatBehavior.RepeatBehaviorType.RepeatDuration:
				return this._repeatDuration == repeatBehavior._repeatDuration;
			case RepeatBehavior.RepeatBehaviorType.Forever:
				return true;
			default:
				return false;
			}
		}

		// Token: 0x060042C7 RID: 17095 RVA: 0x0016986C File Offset: 0x00167E6C
		public static bool Equals(RepeatBehavior repeatBehavior1, RepeatBehavior repeatBehavior2)
		{
			return repeatBehavior1.Equals(repeatBehavior2);
		}

		// Token: 0x060042C8 RID: 17096 RVA: 0x00169878 File Offset: 0x00167E78
		public override int GetHashCode()
		{
			switch (this._type)
			{
			case RepeatBehavior.RepeatBehaviorType.IterationCount:
				return this._iterationCount.GetHashCode();
			case RepeatBehavior.RepeatBehaviorType.RepeatDuration:
				return this._repeatDuration.GetHashCode();
			case RepeatBehavior.RepeatBehaviorType.Forever:
				return 2147483605;
			default:
				return base.GetHashCode();
			}
		}

		// Token: 0x060042C9 RID: 17097 RVA: 0x001698D4 File Offset: 0x00167ED4
		public override string ToString()
		{
			return this.InternalToString(null, null);
		}

		// Token: 0x060042CA RID: 17098 RVA: 0x001698DE File Offset: 0x00167EDE
		public string ToString(IFormatProvider formatProvider)
		{
			return this.InternalToString(null, formatProvider);
		}

		// Token: 0x060042CB RID: 17099 RVA: 0x001698E8 File Offset: 0x00167EE8
		string IFormattable.ToString(string format, IFormatProvider formatProvider)
		{
			return this.InternalToString(format, formatProvider);
		}

		// Token: 0x060042CC RID: 17100 RVA: 0x001698F4 File Offset: 0x00167EF4
		internal string InternalToString(string format, IFormatProvider formatProvider)
		{
			switch (this._type)
			{
			case RepeatBehavior.RepeatBehaviorType.IterationCount:
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat(formatProvider, "{0:" + format + "}x", this._iterationCount);
				return stringBuilder.ToString();
			}
			case RepeatBehavior.RepeatBehaviorType.RepeatDuration:
				return this._repeatDuration.ToString();
			case RepeatBehavior.RepeatBehaviorType.Forever:
				return "Forever";
			default:
				return null;
			}
		}

		// Token: 0x060042CD RID: 17101 RVA: 0x0016986C File Offset: 0x00167E6C
		public static bool operator ==(RepeatBehavior repeatBehavior1, RepeatBehavior repeatBehavior2)
		{
			return repeatBehavior1.Equals(repeatBehavior2);
		}

		// Token: 0x060042CE RID: 17102 RVA: 0x00169963 File Offset: 0x00167F63
		public static bool operator !=(RepeatBehavior repeatBehavior1, RepeatBehavior repeatBehavior2)
		{
			return !repeatBehavior1.Equals(repeatBehavior2);
		}

		// Token: 0x04002A03 RID: 10755
		private double _iterationCount;

		// Token: 0x04002A04 RID: 10756
		private TimeSpan _repeatDuration;

		// Token: 0x04002A05 RID: 10757
		private RepeatBehavior.RepeatBehaviorType _type;

		// Token: 0x0200078A RID: 1930
		private enum RepeatBehaviorType
		{
			// Token: 0x04002DB7 RID: 11703
			IterationCount,
			// Token: 0x04002DB8 RID: 11704
			RepeatDuration,
			// Token: 0x04002DB9 RID: 11705
			Forever
		}
	}
}
