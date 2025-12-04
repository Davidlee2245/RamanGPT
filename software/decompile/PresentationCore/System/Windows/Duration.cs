using System;
using System.ComponentModel;
using MS.Internal.PresentationCore;

namespace System.Windows
{
	// Token: 0x02000447 RID: 1095
	[TypeConverter(typeof(DurationConverter))]
	public struct Duration
	{
		// Token: 0x06002EBA RID: 11962 RVA: 0x001289A4 File Offset: 0x00126FA4
		public Duration(TimeSpan timeSpan)
		{
			if (timeSpan < TimeSpan.Zero)
			{
				throw new ArgumentException(SR.Get("Timing_InvalidArgNonNegative"), "timeSpan");
			}
			this._durationType = Duration.DurationType.TimeSpan;
			this._timeSpan = timeSpan;
		}

		// Token: 0x06002EBB RID: 11963 RVA: 0x001289D6 File Offset: 0x00126FD6
		public static implicit operator Duration(TimeSpan timeSpan)
		{
			if (timeSpan < TimeSpan.Zero)
			{
				throw new ArgumentException(SR.Get("Timing_InvalidArgNonNegative"), "timeSpan");
			}
			return new Duration(timeSpan);
		}

		// Token: 0x06002EBC RID: 11964 RVA: 0x00128A00 File Offset: 0x00127000
		public static Duration operator +(Duration t1, Duration t2)
		{
			if (t1.HasTimeSpan && t2.HasTimeSpan)
			{
				return new Duration(t1._timeSpan + t2._timeSpan);
			}
			if (t1._durationType != Duration.DurationType.Automatic && t2._durationType != Duration.DurationType.Automatic)
			{
				return Duration.Forever;
			}
			return Duration.Automatic;
		}

		// Token: 0x06002EBD RID: 11965 RVA: 0x00128A54 File Offset: 0x00127054
		public static Duration operator -(Duration t1, Duration t2)
		{
			if (t1.HasTimeSpan && t2.HasTimeSpan)
			{
				return new Duration(t1._timeSpan - t2._timeSpan);
			}
			if (t1._durationType == Duration.DurationType.Forever && t2.HasTimeSpan)
			{
				return Duration.Forever;
			}
			return Duration.Automatic;
		}

		// Token: 0x06002EBE RID: 11966 RVA: 0x00128AA7 File Offset: 0x001270A7
		public static bool operator ==(Duration t1, Duration t2)
		{
			return t1.Equals(t2);
		}

		// Token: 0x06002EBF RID: 11967 RVA: 0x00128AB1 File Offset: 0x001270B1
		public static bool operator !=(Duration t1, Duration t2)
		{
			return !t1.Equals(t2);
		}

		// Token: 0x06002EC0 RID: 11968 RVA: 0x00128AC0 File Offset: 0x001270C0
		public static bool operator >(Duration t1, Duration t2)
		{
			if (t1.HasTimeSpan && t2.HasTimeSpan)
			{
				return t1._timeSpan > t2._timeSpan;
			}
			return (!t1.HasTimeSpan || t2._durationType != Duration.DurationType.Forever) && (t1._durationType == Duration.DurationType.Forever && t2.HasTimeSpan);
		}

		// Token: 0x06002EC1 RID: 11969 RVA: 0x00128B1A File Offset: 0x0012711A
		public static bool operator >=(Duration t1, Duration t2)
		{
			return (t1._durationType == Duration.DurationType.Automatic && t2._durationType == Duration.DurationType.Automatic) || (t1._durationType != Duration.DurationType.Automatic && t2._durationType != Duration.DurationType.Automatic && !(t1 < t2));
		}

		// Token: 0x06002EC2 RID: 11970 RVA: 0x00128B4C File Offset: 0x0012714C
		public static bool operator <(Duration t1, Duration t2)
		{
			if (t1.HasTimeSpan && t2.HasTimeSpan)
			{
				return t1._timeSpan < t2._timeSpan;
			}
			if (t1.HasTimeSpan && t2._durationType == Duration.DurationType.Forever)
			{
				return true;
			}
			if (t1._durationType == Duration.DurationType.Forever)
			{
				bool hasTimeSpan = t2.HasTimeSpan;
				return false;
			}
			return false;
		}

		// Token: 0x06002EC3 RID: 11971 RVA: 0x00128BA5 File Offset: 0x001271A5
		public static bool operator <=(Duration t1, Duration t2)
		{
			return (t1._durationType == Duration.DurationType.Automatic && t2._durationType == Duration.DurationType.Automatic) || (t1._durationType != Duration.DurationType.Automatic && t2._durationType != Duration.DurationType.Automatic && !(t1 > t2));
		}

		// Token: 0x06002EC4 RID: 11972 RVA: 0x00128BD5 File Offset: 0x001271D5
		public static int Compare(Duration t1, Duration t2)
		{
			if (t1._durationType == Duration.DurationType.Automatic)
			{
				if (t2._durationType == Duration.DurationType.Automatic)
				{
					return 0;
				}
				return -1;
			}
			else
			{
				if (t2._durationType == Duration.DurationType.Automatic)
				{
					return 1;
				}
				if (t1 < t2)
				{
					return -1;
				}
				if (t1 > t2)
				{
					return 1;
				}
				return 0;
			}
		}

		// Token: 0x06002EC5 RID: 11973 RVA: 0x0008C1AE File Offset: 0x0008A7AE
		public static Duration Plus(Duration duration)
		{
			return duration;
		}

		// Token: 0x06002EC6 RID: 11974 RVA: 0x0008C1AE File Offset: 0x0008A7AE
		public static Duration operator +(Duration duration)
		{
			return duration;
		}

		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x06002EC7 RID: 11975 RVA: 0x00128C0C File Offset: 0x0012720C
		public bool HasTimeSpan
		{
			get
			{
				return this._durationType == Duration.DurationType.TimeSpan;
			}
		}

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x06002EC8 RID: 11976 RVA: 0x00128C18 File Offset: 0x00127218
		public static Duration Automatic
		{
			get
			{
				return new Duration
				{
					_durationType = Duration.DurationType.Automatic
				};
			}
		}

		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x06002EC9 RID: 11977 RVA: 0x00128C38 File Offset: 0x00127238
		public static Duration Forever
		{
			get
			{
				return new Duration
				{
					_durationType = Duration.DurationType.Forever
				};
			}
		}

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x06002ECA RID: 11978 RVA: 0x00128C56 File Offset: 0x00127256
		public TimeSpan TimeSpan
		{
			get
			{
				if (this.HasTimeSpan)
				{
					return this._timeSpan;
				}
				throw new InvalidOperationException(SR.Get("Timing_NotTimeSpan", new object[]
				{
					this
				}));
			}
		}

		// Token: 0x06002ECB RID: 11979 RVA: 0x00128C8A File Offset: 0x0012728A
		public Duration Add(Duration duration)
		{
			return this + duration;
		}

		// Token: 0x06002ECC RID: 11980 RVA: 0x00128C98 File Offset: 0x00127298
		public override bool Equals(object value)
		{
			return value != null && value is Duration && this.Equals((Duration)value);
		}

		// Token: 0x06002ECD RID: 11981 RVA: 0x00128CB5 File Offset: 0x001272B5
		public bool Equals(Duration duration)
		{
			if (this.HasTimeSpan)
			{
				return duration.HasTimeSpan && this._timeSpan == duration._timeSpan;
			}
			return this._durationType == duration._durationType;
		}

		// Token: 0x06002ECE RID: 11982 RVA: 0x00128AA7 File Offset: 0x001270A7
		public static bool Equals(Duration t1, Duration t2)
		{
			return t1.Equals(t2);
		}

		// Token: 0x06002ECF RID: 11983 RVA: 0x00128CEA File Offset: 0x001272EA
		public override int GetHashCode()
		{
			if (this.HasTimeSpan)
			{
				return this._timeSpan.GetHashCode();
			}
			return this._durationType.GetHashCode() + 17;
		}

		// Token: 0x06002ED0 RID: 11984 RVA: 0x00128D1A File Offset: 0x0012731A
		public Duration Subtract(Duration duration)
		{
			return this - duration;
		}

		// Token: 0x06002ED1 RID: 11985 RVA: 0x00128D28 File Offset: 0x00127328
		public override string ToString()
		{
			if (this.HasTimeSpan)
			{
				return TypeDescriptor.GetConverter(this._timeSpan).ConvertToString(this._timeSpan);
			}
			if (this._durationType == Duration.DurationType.Forever)
			{
				return "Forever";
			}
			return "Automatic";
		}

		// Token: 0x04001EDD RID: 7901
		private TimeSpan _timeSpan;

		// Token: 0x04001EDE RID: 7902
		private Duration.DurationType _durationType;

		// Token: 0x02000448 RID: 1096
		private enum DurationType
		{
			// Token: 0x04001EE0 RID: 7904
			Automatic,
			// Token: 0x04001EE1 RID: 7905
			TimeSpan,
			// Token: 0x04001EE2 RID: 7906
			Forever
		}
	}
}
