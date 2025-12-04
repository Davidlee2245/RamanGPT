using System;
using System.Text;

namespace System.Xml.Schema
{
	// Token: 0x020003D3 RID: 979
	internal struct XsdDuration
	{
		// Token: 0x06002845 RID: 10309 RVA: 0x001392D4 File Offset: 0x00137ED4
		public XsdDuration(bool isNegative, int years, int months, int days, int hours, int minutes, int seconds, int nanoseconds)
		{
			if (years < 0)
			{
				throw new ArgumentOutOfRangeException("years");
			}
			if (months < 0)
			{
				throw new ArgumentOutOfRangeException("months");
			}
			if (days < 0)
			{
				throw new ArgumentOutOfRangeException("days");
			}
			if (hours < 0)
			{
				throw new ArgumentOutOfRangeException("hours");
			}
			if (minutes < 0)
			{
				throw new ArgumentOutOfRangeException("minutes");
			}
			if (seconds < 0)
			{
				throw new ArgumentOutOfRangeException("seconds");
			}
			if (nanoseconds < 0 || nanoseconds > 999999999)
			{
				throw new ArgumentOutOfRangeException("nanoseconds");
			}
			this._years = years;
			this._months = months;
			this._days = days;
			this._hours = hours;
			this._minutes = minutes;
			this._seconds = seconds;
			this._nanoseconds = (uint)nanoseconds;
			if (isNegative)
			{
				this._nanoseconds |= 2147483648U;
			}
		}

		// Token: 0x06002846 RID: 10310 RVA: 0x001393A3 File Offset: 0x00137FA3
		public XsdDuration(TimeSpan timeSpan)
		{
			this = new XsdDuration(timeSpan, XsdDuration.DurationType.Duration);
		}

		// Token: 0x06002847 RID: 10311 RVA: 0x001393B0 File Offset: 0x00137FB0
		public XsdDuration(TimeSpan timeSpan, XsdDuration.DurationType durationType)
		{
			long ticks = timeSpan.Ticks;
			bool flag;
			ulong num;
			if (ticks < 0L)
			{
				flag = true;
				num = (ulong)(-(ulong)ticks);
			}
			else
			{
				flag = false;
				num = (ulong)ticks;
			}
			if (durationType == XsdDuration.DurationType.YearMonthDuration)
			{
				int num2 = (int)(num / 315360000000000UL);
				int num3 = (int)(num % 315360000000000UL / 25920000000000UL);
				if (num3 == 12)
				{
					num2++;
					num3 = 0;
				}
				this = new XsdDuration(flag, num2, num3, 0, 0, 0, 0, 0);
				return;
			}
			this._nanoseconds = (uint)(num % 10000000UL) * 100U;
			if (flag)
			{
				this._nanoseconds |= 2147483648U;
			}
			this._years = 0;
			this._months = 0;
			this._days = (int)(num / 864000000000UL);
			this._hours = (int)(num / 36000000000UL % 24UL);
			this._minutes = (int)(num / 600000000UL % 60UL);
			this._seconds = (int)(num / 10000000UL % 60UL);
		}

		// Token: 0x06002848 RID: 10312 RVA: 0x001394A3 File Offset: 0x001380A3
		public XsdDuration(string s)
		{
			this = new XsdDuration(s, XsdDuration.DurationType.Duration);
		}

		// Token: 0x06002849 RID: 10313 RVA: 0x001394B0 File Offset: 0x001380B0
		public XsdDuration(string s, XsdDuration.DurationType durationType)
		{
			XsdDuration xsdDuration;
			Exception ex = XsdDuration.TryParse(s, durationType, out xsdDuration);
			if (ex != null)
			{
				throw ex;
			}
			this._years = xsdDuration.Years;
			this._months = xsdDuration.Months;
			this._days = xsdDuration.Days;
			this._hours = xsdDuration.Hours;
			this._minutes = xsdDuration.Minutes;
			this._seconds = xsdDuration.Seconds;
			this._nanoseconds = (uint)xsdDuration.Nanoseconds;
			if (xsdDuration.IsNegative)
			{
				this._nanoseconds |= 2147483648U;
			}
		}

		// Token: 0x17000BCD RID: 3021
		// (get) Token: 0x0600284A RID: 10314 RVA: 0x00139542 File Offset: 0x00138142
		public bool IsNegative
		{
			get
			{
				return (this._nanoseconds & 2147483648U) > 0U;
			}
		}

		// Token: 0x17000BCE RID: 3022
		// (get) Token: 0x0600284B RID: 10315 RVA: 0x00139553 File Offset: 0x00138153
		public int Years
		{
			get
			{
				return this._years;
			}
		}

		// Token: 0x17000BCF RID: 3023
		// (get) Token: 0x0600284C RID: 10316 RVA: 0x0013955B File Offset: 0x0013815B
		public int Months
		{
			get
			{
				return this._months;
			}
		}

		// Token: 0x17000BD0 RID: 3024
		// (get) Token: 0x0600284D RID: 10317 RVA: 0x00139563 File Offset: 0x00138163
		public int Days
		{
			get
			{
				return this._days;
			}
		}

		// Token: 0x17000BD1 RID: 3025
		// (get) Token: 0x0600284E RID: 10318 RVA: 0x0013956B File Offset: 0x0013816B
		public int Hours
		{
			get
			{
				return this._hours;
			}
		}

		// Token: 0x17000BD2 RID: 3026
		// (get) Token: 0x0600284F RID: 10319 RVA: 0x00139573 File Offset: 0x00138173
		public int Minutes
		{
			get
			{
				return this._minutes;
			}
		}

		// Token: 0x17000BD3 RID: 3027
		// (get) Token: 0x06002850 RID: 10320 RVA: 0x0013957B File Offset: 0x0013817B
		public int Seconds
		{
			get
			{
				return this._seconds;
			}
		}

		// Token: 0x17000BD4 RID: 3028
		// (get) Token: 0x06002851 RID: 10321 RVA: 0x00139583 File Offset: 0x00138183
		public int Nanoseconds
		{
			get
			{
				return (int)(this._nanoseconds & 2147483647U);
			}
		}

		// Token: 0x06002852 RID: 10322 RVA: 0x00139591 File Offset: 0x00138191
		public TimeSpan ToTimeSpan()
		{
			return this.ToTimeSpan(XsdDuration.DurationType.Duration);
		}

		// Token: 0x06002853 RID: 10323 RVA: 0x0013959C File Offset: 0x0013819C
		public TimeSpan ToTimeSpan(XsdDuration.DurationType durationType)
		{
			TimeSpan result;
			Exception ex = this.TryToTimeSpan(durationType, out result);
			if (ex != null)
			{
				throw ex;
			}
			return result;
		}

		// Token: 0x06002854 RID: 10324 RVA: 0x001395B9 File Offset: 0x001381B9
		internal Exception TryToTimeSpan(out TimeSpan result)
		{
			return this.TryToTimeSpan(XsdDuration.DurationType.Duration, out result);
		}

		// Token: 0x06002855 RID: 10325 RVA: 0x001395C4 File Offset: 0x001381C4
		internal Exception TryToTimeSpan(XsdDuration.DurationType durationType, out TimeSpan result)
		{
			Exception result2 = null;
			ulong num = 0UL;
			checked
			{
				try
				{
					if (durationType != XsdDuration.DurationType.DayTimeDuration)
					{
						num += ((ulong)this._years + (ulong)this._months / 12UL) * 365UL;
						num += (ulong)this._months % 12UL * 30UL;
					}
					if (durationType != XsdDuration.DurationType.YearMonthDuration)
					{
						num += (ulong)this._days;
						num *= 24UL;
						num += (ulong)this._hours;
						num *= 60UL;
						num += (ulong)this._minutes;
						num *= 60UL;
						num += (ulong)this._seconds;
						num *= 10000000UL;
						num += (ulong)this.Nanoseconds / 100UL;
					}
					else
					{
						num *= 864000000000UL;
					}
					if (this.IsNegative)
					{
						if (num == 9223372036854775808UL)
						{
							result = new TimeSpan(long.MinValue);
						}
						else
						{
							result = new TimeSpan(0L - (long)num);
						}
					}
					else
					{
						result = new TimeSpan((long)num);
					}
					return null;
				}
				catch (OverflowException)
				{
					result = TimeSpan.MinValue;
					result2 = new OverflowException(SR.Format(SR.XmlConvert_Overflow, durationType, "TimeSpan"));
				}
				return result2;
			}
		}

		// Token: 0x06002856 RID: 10326 RVA: 0x001396F8 File Offset: 0x001382F8
		public override string ToString()
		{
			return this.ToString(XsdDuration.DurationType.Duration);
		}

		// Token: 0x06002857 RID: 10327 RVA: 0x00139704 File Offset: 0x00138304
		internal string ToString(XsdDuration.DurationType durationType)
		{
			StringBuilder stringBuilder = new StringBuilder(20);
			if (this.IsNegative)
			{
				stringBuilder.Append('-');
			}
			stringBuilder.Append('P');
			if (durationType != XsdDuration.DurationType.DayTimeDuration)
			{
				if (this._years != 0)
				{
					stringBuilder.Append(XmlConvert.ToString(this._years));
					stringBuilder.Append('Y');
				}
				if (this._months != 0)
				{
					stringBuilder.Append(XmlConvert.ToString(this._months));
					stringBuilder.Append('M');
				}
			}
			if (durationType != XsdDuration.DurationType.YearMonthDuration)
			{
				if (this._days != 0)
				{
					stringBuilder.Append(XmlConvert.ToString(this._days));
					stringBuilder.Append('D');
				}
				if (this._hours != 0 || this._minutes != 0 || this._seconds != 0 || this.Nanoseconds != 0)
				{
					stringBuilder.Append('T');
					if (this._hours != 0)
					{
						stringBuilder.Append(XmlConvert.ToString(this._hours));
						stringBuilder.Append('H');
					}
					if (this._minutes != 0)
					{
						stringBuilder.Append(XmlConvert.ToString(this._minutes));
						stringBuilder.Append('M');
					}
					int num = this.Nanoseconds;
					if (this._seconds != 0 || num != 0)
					{
						stringBuilder.Append(XmlConvert.ToString(this._seconds));
						if (num != 0)
						{
							stringBuilder.Append('.');
							int length = stringBuilder.Length;
							stringBuilder.Length += 9;
							int num2 = stringBuilder.Length - 1;
							for (int i = num2; i >= length; i--)
							{
								int num3 = num % 10;
								stringBuilder[i] = (char)(num3 + 48);
								if (num2 == i && num3 == 0)
								{
									num2--;
								}
								num /= 10;
							}
							stringBuilder.Length = num2 + 1;
						}
						stringBuilder.Append('S');
					}
				}
				if (stringBuilder[stringBuilder.Length - 1] == 'P')
				{
					stringBuilder.Append("T0S");
				}
			}
			else if (stringBuilder[stringBuilder.Length - 1] == 'P')
			{
				stringBuilder.Append("0M");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06002858 RID: 10328 RVA: 0x001398F6 File Offset: 0x001384F6
		internal static Exception TryParse(string s, out XsdDuration result)
		{
			return XsdDuration.TryParse(s, XsdDuration.DurationType.Duration, out result);
		}

		// Token: 0x06002859 RID: 10329 RVA: 0x00139900 File Offset: 0x00138500
		internal static Exception TryParse(string s, XsdDuration.DurationType durationType, out XsdDuration result)
		{
			XsdDuration.Parts parts = XsdDuration.Parts.HasNone;
			result = default(XsdDuration);
			s = s.Trim();
			int length = s.Length;
			int num = 0;
			int i = 0;
			if (num < length)
			{
				if (s[num] == '-')
				{
					num++;
					result._nanoseconds = 2147483648U;
				}
				else
				{
					result._nanoseconds = 0U;
				}
				if (num < length && s[num++] == 'P')
				{
					int num2;
					if (XsdDuration.TryParseDigits(s, ref num, false, out num2, out i) == null)
					{
						if (num >= length)
						{
							goto IL_2D5;
						}
						if (s[num] == 'Y')
						{
							if (i == 0)
							{
								goto IL_2D5;
							}
							parts |= XsdDuration.Parts.HasYears;
							result._years = num2;
							if (++num == length)
							{
								goto IL_2B8;
							}
							if (XsdDuration.TryParseDigits(s, ref num, false, out num2, out i) != null)
							{
								goto IL_2EC;
							}
							if (num >= length)
							{
								goto IL_2D5;
							}
						}
						if (s[num] == 'M')
						{
							if (i == 0)
							{
								goto IL_2D5;
							}
							parts |= XsdDuration.Parts.HasMonths;
							result._months = num2;
							if (++num == length)
							{
								goto IL_2B8;
							}
							if (XsdDuration.TryParseDigits(s, ref num, false, out num2, out i) != null)
							{
								goto IL_2EC;
							}
							if (num >= length)
							{
								goto IL_2D5;
							}
						}
						if (s[num] == 'D')
						{
							if (i == 0)
							{
								goto IL_2D5;
							}
							parts |= XsdDuration.Parts.HasDays;
							result._days = num2;
							if (++num == length)
							{
								goto IL_2B8;
							}
							if (XsdDuration.TryParseDigits(s, ref num, false, out num2, out i) != null)
							{
								goto IL_2EC;
							}
							if (num >= length)
							{
								goto IL_2D5;
							}
						}
						if (s[num] == 'T')
						{
							if (i != 0)
							{
								goto IL_2D5;
							}
							num++;
							if (XsdDuration.TryParseDigits(s, ref num, false, out num2, out i) != null)
							{
								goto IL_2EC;
							}
							if (num >= length)
							{
								goto IL_2D5;
							}
							if (s[num] == 'H')
							{
								if (i == 0)
								{
									goto IL_2D5;
								}
								parts |= XsdDuration.Parts.HasHours;
								result._hours = num2;
								if (++num == length)
								{
									goto IL_2B8;
								}
								if (XsdDuration.TryParseDigits(s, ref num, false, out num2, out i) != null)
								{
									goto IL_2EC;
								}
								if (num >= length)
								{
									goto IL_2D5;
								}
							}
							if (s[num] == 'M')
							{
								if (i == 0)
								{
									goto IL_2D5;
								}
								parts |= XsdDuration.Parts.HasMinutes;
								result._minutes = num2;
								if (++num == length)
								{
									goto IL_2B8;
								}
								if (XsdDuration.TryParseDigits(s, ref num, false, out num2, out i) != null)
								{
									goto IL_2EC;
								}
								if (num >= length)
								{
									goto IL_2D5;
								}
							}
							if (s[num] == '.')
							{
								num++;
								parts |= XsdDuration.Parts.HasSeconds;
								result._seconds = num2;
								if (XsdDuration.TryParseDigits(s, ref num, true, out num2, out i) != null)
								{
									goto IL_2EC;
								}
								if (i == 0)
								{
									num2 = 0;
								}
								while (i > 9)
								{
									num2 /= 10;
									i--;
								}
								while (i < 9)
								{
									num2 *= 10;
									i++;
								}
								result._nanoseconds |= (uint)num2;
								if (num >= length || s[num] != 'S')
								{
									goto IL_2D5;
								}
								if (++num == length)
								{
									goto IL_2B8;
								}
							}
							else if (s[num] == 'S')
							{
								if (i == 0)
								{
									goto IL_2D5;
								}
								parts |= XsdDuration.Parts.HasSeconds;
								result._seconds = num2;
								if (++num == length)
								{
									goto IL_2B8;
								}
							}
						}
						if (i != 0 || num != length)
						{
							goto IL_2D5;
						}
						IL_2B8:
						if (parts != XsdDuration.Parts.HasNone)
						{
							if (durationType == XsdDuration.DurationType.DayTimeDuration)
							{
								if ((parts & (XsdDuration.Parts)3) != XsdDuration.Parts.HasNone)
								{
									goto IL_2D5;
								}
							}
							else if (durationType == XsdDuration.DurationType.YearMonthDuration && (parts & (XsdDuration.Parts)(-4)) != XsdDuration.Parts.HasNone)
							{
								goto IL_2D5;
							}
							return null;
						}
						goto IL_2D5;
					}
					IL_2EC:
					return new OverflowException(SR.Format(SR.XmlConvert_Overflow, s, durationType));
				}
			}
			IL_2D5:
			return new FormatException(SR.Format(SR.XmlConvert_BadFormat, s, durationType));
		}

		// Token: 0x0600285A RID: 10330 RVA: 0x00139C10 File Offset: 0x00138810
		private static string TryParseDigits(string s, ref int offset, bool eatDigits, out int result, out int numDigits)
		{
			int num = offset;
			int length = s.Length;
			result = 0;
			numDigits = 0;
			while (offset < length && s[offset] >= '0' && s[offset] <= '9')
			{
				int num2 = (int)(s[offset] - '0');
				if (result > (2147483647 - num2) / 10)
				{
					if (!eatDigits)
					{
						return SR.XmlConvert_Overflow;
					}
					numDigits = offset - num;
					while (offset < length && s[offset] >= '0' && s[offset] <= '9')
					{
						offset++;
					}
					return null;
				}
				else
				{
					result = result * 10 + num2;
					offset++;
				}
			}
			numDigits = offset - num;
			return null;
		}

		// Token: 0x04001632 RID: 5682
		private int _years;

		// Token: 0x04001633 RID: 5683
		private int _months;

		// Token: 0x04001634 RID: 5684
		private int _days;

		// Token: 0x04001635 RID: 5685
		private int _hours;

		// Token: 0x04001636 RID: 5686
		private int _minutes;

		// Token: 0x04001637 RID: 5687
		private int _seconds;

		// Token: 0x04001638 RID: 5688
		private uint _nanoseconds;

		// Token: 0x020003D4 RID: 980
		private enum Parts
		{
			// Token: 0x0400163A RID: 5690
			HasNone,
			// Token: 0x0400163B RID: 5691
			HasYears,
			// Token: 0x0400163C RID: 5692
			HasMonths,
			// Token: 0x0400163D RID: 5693
			HasDays = 4,
			// Token: 0x0400163E RID: 5694
			HasHours = 8,
			// Token: 0x0400163F RID: 5695
			HasMinutes = 16,
			// Token: 0x04001640 RID: 5696
			HasSeconds = 32
		}

		// Token: 0x020003D5 RID: 981
		public enum DurationType
		{
			// Token: 0x04001642 RID: 5698
			Duration,
			// Token: 0x04001643 RID: 5699
			YearMonthDuration,
			// Token: 0x04001644 RID: 5700
			DayTimeDuration
		}
	}
}
