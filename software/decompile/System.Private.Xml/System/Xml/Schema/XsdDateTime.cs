using System;
using System.Text;

namespace System.Xml.Schema
{
	// Token: 0x020003CF RID: 975
	internal struct XsdDateTime
	{
		// Token: 0x0600281C RID: 10268 RVA: 0x00137D30 File Offset: 0x00136930
		public XsdDateTime(string text, XsdDateTimeFlags kinds)
		{
			this = default(XsdDateTime);
			XsdDateTime.Parser parser = default(XsdDateTime.Parser);
			if (!parser.Parse(text, kinds))
			{
				throw new FormatException(SR.Format(SR.XmlConvert_BadFormat, text, kinds));
			}
			this.InitiateXsdDateTime(parser);
		}

		// Token: 0x0600281D RID: 10269 RVA: 0x00137D75 File Offset: 0x00136975
		private XsdDateTime(XsdDateTime.Parser parser)
		{
			this = default(XsdDateTime);
			this.InitiateXsdDateTime(parser);
		}

		// Token: 0x0600281E RID: 10270 RVA: 0x00137D88 File Offset: 0x00136988
		private void InitiateXsdDateTime(XsdDateTime.Parser parser)
		{
			this._dt = new DateTime(parser.year, parser.month, parser.day, parser.hour, parser.minute, parser.second);
			if (parser.fraction != 0)
			{
				this._dt = this._dt.AddTicks((long)parser.fraction);
			}
			this._extra = (uint)((int)parser.typeCode << 24 | (XsdDateTime.DateTimeTypeCode)((int)parser.kind << 16) | (XsdDateTime.DateTimeTypeCode)(parser.zoneHour << 8) | (XsdDateTime.DateTimeTypeCode)parser.zoneMinute);
		}

		// Token: 0x0600281F RID: 10271 RVA: 0x00137E10 File Offset: 0x00136A10
		internal static bool TryParse(string text, XsdDateTimeFlags kinds, out XsdDateTime result)
		{
			XsdDateTime.Parser parser = default(XsdDateTime.Parser);
			if (!parser.Parse(text, kinds))
			{
				result = default(XsdDateTime);
				return false;
			}
			result = new XsdDateTime(parser);
			return true;
		}

		// Token: 0x06002820 RID: 10272 RVA: 0x00137E48 File Offset: 0x00136A48
		public XsdDateTime(DateTime dateTime, XsdDateTimeFlags kinds)
		{
			this._dt = dateTime;
			XsdDateTime.DateTimeTypeCode dateTimeTypeCode = (XsdDateTime.DateTimeTypeCode)(Bits.LeastPosition((uint)kinds) - 1);
			int num = 0;
			int num2 = 0;
			DateTimeKind kind = dateTime.Kind;
			XsdDateTime.XsdDateTimeKind xsdDateTimeKind;
			if (kind != DateTimeKind.Unspecified)
			{
				if (kind != DateTimeKind.Utc)
				{
					TimeSpan utcOffset = TimeZoneInfo.Local.GetUtcOffset(dateTime);
					if (utcOffset.Ticks < 0L)
					{
						xsdDateTimeKind = XsdDateTime.XsdDateTimeKind.LocalWestOfZulu;
						num = -utcOffset.Hours;
						num2 = -utcOffset.Minutes;
					}
					else
					{
						xsdDateTimeKind = XsdDateTime.XsdDateTimeKind.LocalEastOfZulu;
						num = utcOffset.Hours;
						num2 = utcOffset.Minutes;
					}
				}
				else
				{
					xsdDateTimeKind = XsdDateTime.XsdDateTimeKind.Zulu;
				}
			}
			else
			{
				xsdDateTimeKind = XsdDateTime.XsdDateTimeKind.Unspecified;
			}
			this._extra = (uint)((int)dateTimeTypeCode << 24 | (XsdDateTime.DateTimeTypeCode)((int)xsdDateTimeKind << 16) | (XsdDateTime.DateTimeTypeCode)(num << 8) | (XsdDateTime.DateTimeTypeCode)num2);
		}

		// Token: 0x06002821 RID: 10273 RVA: 0x00137EDA File Offset: 0x00136ADA
		public XsdDateTime(DateTimeOffset dateTimeOffset)
		{
			this = new XsdDateTime(dateTimeOffset, XsdDateTimeFlags.DateTime);
		}

		// Token: 0x06002822 RID: 10274 RVA: 0x00137EE4 File Offset: 0x00136AE4
		public XsdDateTime(DateTimeOffset dateTimeOffset, XsdDateTimeFlags kinds)
		{
			this._dt = dateTimeOffset.DateTime;
			TimeSpan timeSpan = dateTimeOffset.Offset;
			XsdDateTime.DateTimeTypeCode dateTimeTypeCode = (XsdDateTime.DateTimeTypeCode)(Bits.LeastPosition((uint)kinds) - 1);
			XsdDateTime.XsdDateTimeKind xsdDateTimeKind;
			if (timeSpan.TotalMinutes < 0.0)
			{
				timeSpan = timeSpan.Negate();
				xsdDateTimeKind = XsdDateTime.XsdDateTimeKind.LocalWestOfZulu;
			}
			else if (timeSpan.TotalMinutes > 0.0)
			{
				xsdDateTimeKind = XsdDateTime.XsdDateTimeKind.LocalEastOfZulu;
			}
			else
			{
				xsdDateTimeKind = XsdDateTime.XsdDateTimeKind.Zulu;
			}
			this._extra = (uint)((int)dateTimeTypeCode << 24 | (XsdDateTime.DateTimeTypeCode)((int)xsdDateTimeKind << 16) | (XsdDateTime.DateTimeTypeCode)(timeSpan.Hours << 8) | (XsdDateTime.DateTimeTypeCode)timeSpan.Minutes);
		}

		// Token: 0x17000BC1 RID: 3009
		// (get) Token: 0x06002823 RID: 10275 RVA: 0x00137F66 File Offset: 0x00136B66
		private XsdDateTime.DateTimeTypeCode InternalTypeCode
		{
			get
			{
				return (XsdDateTime.DateTimeTypeCode)((this._extra & 4278190080U) >> 24);
			}
		}

		// Token: 0x17000BC2 RID: 3010
		// (get) Token: 0x06002824 RID: 10276 RVA: 0x00137F77 File Offset: 0x00136B77
		private XsdDateTime.XsdDateTimeKind InternalKind
		{
			get
			{
				return (XsdDateTime.XsdDateTimeKind)((this._extra & 16711680U) >> 16);
			}
		}

		// Token: 0x17000BC3 RID: 3011
		// (get) Token: 0x06002825 RID: 10277 RVA: 0x00137F88 File Offset: 0x00136B88
		public XmlTypeCode TypeCode
		{
			get
			{
				return XsdDateTime.s_typeCodes[(int)this.InternalTypeCode];
			}
		}

		// Token: 0x17000BC4 RID: 3012
		// (get) Token: 0x06002826 RID: 10278 RVA: 0x00137F96 File Offset: 0x00136B96
		public int Year
		{
			get
			{
				return this._dt.Year;
			}
		}

		// Token: 0x17000BC5 RID: 3013
		// (get) Token: 0x06002827 RID: 10279 RVA: 0x00137FA3 File Offset: 0x00136BA3
		public int Month
		{
			get
			{
				return this._dt.Month;
			}
		}

		// Token: 0x17000BC6 RID: 3014
		// (get) Token: 0x06002828 RID: 10280 RVA: 0x00137FB0 File Offset: 0x00136BB0
		public int Day
		{
			get
			{
				return this._dt.Day;
			}
		}

		// Token: 0x17000BC7 RID: 3015
		// (get) Token: 0x06002829 RID: 10281 RVA: 0x00137FBD File Offset: 0x00136BBD
		public int Hour
		{
			get
			{
				return this._dt.Hour;
			}
		}

		// Token: 0x17000BC8 RID: 3016
		// (get) Token: 0x0600282A RID: 10282 RVA: 0x00137FCA File Offset: 0x00136BCA
		public int Minute
		{
			get
			{
				return this._dt.Minute;
			}
		}

		// Token: 0x17000BC9 RID: 3017
		// (get) Token: 0x0600282B RID: 10283 RVA: 0x00137FD7 File Offset: 0x00136BD7
		public int Second
		{
			get
			{
				return this._dt.Second;
			}
		}

		// Token: 0x17000BCA RID: 3018
		// (get) Token: 0x0600282C RID: 10284 RVA: 0x00137FE4 File Offset: 0x00136BE4
		public int Fraction
		{
			get
			{
				return (int)(this._dt.Ticks % 10000000L);
			}
		}

		// Token: 0x17000BCB RID: 3019
		// (get) Token: 0x0600282D RID: 10285 RVA: 0x00137FFC File Offset: 0x00136BFC
		public int ZoneHour
		{
			get
			{
				return (int)((this._extra & 65280U) >> 8);
			}
		}

		// Token: 0x17000BCC RID: 3020
		// (get) Token: 0x0600282E RID: 10286 RVA: 0x0013801C File Offset: 0x00136C1C
		public int ZoneMinute
		{
			get
			{
				return (int)(this._extra & 255U);
			}
		}

		// Token: 0x0600282F RID: 10287 RVA: 0x00138038 File Offset: 0x00136C38
		public DateTime ToZulu()
		{
			DateTime result;
			switch (this.InternalKind)
			{
			case XsdDateTime.XsdDateTimeKind.Zulu:
				result = new DateTime(this._dt.Ticks, DateTimeKind.Utc);
				break;
			case XsdDateTime.XsdDateTimeKind.LocalWestOfZulu:
				result = new DateTime(this._dt.Add(new TimeSpan(this.ZoneHour, this.ZoneMinute, 0)).Ticks, DateTimeKind.Utc);
				break;
			case XsdDateTime.XsdDateTimeKind.LocalEastOfZulu:
				result = new DateTime(this._dt.Subtract(new TimeSpan(this.ZoneHour, this.ZoneMinute, 0)).Ticks, DateTimeKind.Utc);
				break;
			default:
				result = this._dt;
				break;
			}
			return result;
		}

		// Token: 0x06002830 RID: 10288 RVA: 0x001380DC File Offset: 0x00136CDC
		public static implicit operator DateTime(XsdDateTime xdt)
		{
			XsdDateTime.DateTimeTypeCode internalTypeCode = xdt.InternalTypeCode;
			DateTime dateTime;
			if (internalTypeCode != XsdDateTime.DateTimeTypeCode.Time)
			{
				if (internalTypeCode - XsdDateTime.DateTimeTypeCode.GDay <= 1)
				{
					dateTime = new DateTime(DateTime.Now.Year, xdt.Month, xdt.Day);
				}
				else
				{
					dateTime = xdt._dt;
				}
			}
			else
			{
				DateTime now = DateTime.Now;
				TimeSpan value = new DateTime(now.Year, now.Month, now.Day) - new DateTime(xdt.Year, xdt.Month, xdt.Day);
				dateTime = xdt._dt.Add(value);
			}
			switch (xdt.InternalKind)
			{
			case XsdDateTime.XsdDateTimeKind.Zulu:
				dateTime = new DateTime(dateTime.Ticks, DateTimeKind.Utc);
				break;
			case XsdDateTime.XsdDateTimeKind.LocalWestOfZulu:
			{
				long num = dateTime.Ticks + new TimeSpan(xdt.ZoneHour, xdt.ZoneMinute, 0).Ticks;
				if (num > DateTime.MaxValue.Ticks)
				{
					num += TimeZoneInfo.Local.GetUtcOffset(dateTime).Ticks;
					if (num > DateTime.MaxValue.Ticks)
					{
						num = DateTime.MaxValue.Ticks;
					}
					return new DateTime(num, DateTimeKind.Local);
				}
				dateTime = new DateTime(num, DateTimeKind.Utc).ToLocalTime();
				break;
			}
			case XsdDateTime.XsdDateTimeKind.LocalEastOfZulu:
			{
				long num = dateTime.Ticks - new TimeSpan(xdt.ZoneHour, xdt.ZoneMinute, 0).Ticks;
				if (num < DateTime.MinValue.Ticks)
				{
					num += TimeZoneInfo.Local.GetUtcOffset(dateTime).Ticks;
					if (num < DateTime.MinValue.Ticks)
					{
						num = DateTime.MinValue.Ticks;
					}
					return new DateTime(num, DateTimeKind.Local);
				}
				dateTime = new DateTime(num, DateTimeKind.Utc).ToLocalTime();
				break;
			}
			}
			return dateTime;
		}

		// Token: 0x06002831 RID: 10289 RVA: 0x001382AC File Offset: 0x00136EAC
		public static implicit operator DateTimeOffset(XsdDateTime xdt)
		{
			XsdDateTime.DateTimeTypeCode internalTypeCode = xdt.InternalTypeCode;
			DateTime dateTime;
			if (internalTypeCode != XsdDateTime.DateTimeTypeCode.Time)
			{
				if (internalTypeCode - XsdDateTime.DateTimeTypeCode.GDay <= 1)
				{
					dateTime = new DateTime(DateTime.Now.Year, xdt.Month, xdt.Day);
				}
				else
				{
					dateTime = xdt._dt;
				}
			}
			else
			{
				DateTime now = DateTime.Now;
				TimeSpan value = new DateTime(now.Year, now.Month, now.Day) - new DateTime(xdt.Year, xdt.Month, xdt.Day);
				dateTime = xdt._dt.Add(value);
			}
			DateTimeOffset result;
			switch (xdt.InternalKind)
			{
			case XsdDateTime.XsdDateTimeKind.Zulu:
				result = new DateTimeOffset(dateTime, new TimeSpan(0L));
				return result;
			case XsdDateTime.XsdDateTimeKind.LocalWestOfZulu:
				result = new DateTimeOffset(dateTime, new TimeSpan(-xdt.ZoneHour, -xdt.ZoneMinute, 0));
				return result;
			case XsdDateTime.XsdDateTimeKind.LocalEastOfZulu:
				result = new DateTimeOffset(dateTime, new TimeSpan(xdt.ZoneHour, xdt.ZoneMinute, 0));
				return result;
			}
			result = new DateTimeOffset(dateTime, TimeZoneInfo.Local.GetUtcOffset(dateTime));
			return result;
		}

		// Token: 0x06002832 RID: 10290 RVA: 0x001383D0 File Offset: 0x00136FD0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			switch (this.InternalTypeCode)
			{
			case XsdDateTime.DateTimeTypeCode.DateTime:
				this.PrintDate(stringBuilder);
				stringBuilder.Append('T');
				this.PrintTime(stringBuilder);
				break;
			case XsdDateTime.DateTimeTypeCode.Time:
				this.PrintTime(stringBuilder);
				break;
			case XsdDateTime.DateTimeTypeCode.Date:
				this.PrintDate(stringBuilder);
				break;
			case XsdDateTime.DateTimeTypeCode.GYearMonth:
			{
				char[] array = new char[XsdDateTime.s_lzyyyy_MM];
				this.IntToCharArray(array, 0, this.Year, 4);
				array[XsdDateTime.s_lzyyyy] = '-';
				this.ShortToCharArray(array, XsdDateTime.s_lzyyyy_, this.Month);
				stringBuilder.Append(array);
				break;
			}
			case XsdDateTime.DateTimeTypeCode.GYear:
			{
				char[] array = new char[XsdDateTime.s_lzyyyy];
				this.IntToCharArray(array, 0, this.Year, 4);
				stringBuilder.Append(array);
				break;
			}
			case XsdDateTime.DateTimeTypeCode.GMonthDay:
			{
				char[] array = new char[XsdDateTime.s_lz__mm_dd];
				array[0] = '-';
				array[XsdDateTime.s_Lz_] = '-';
				this.ShortToCharArray(array, XsdDateTime.s_Lz__, this.Month);
				array[XsdDateTime.s_lz__mm] = '-';
				this.ShortToCharArray(array, XsdDateTime.s_lz__mm_, this.Day);
				stringBuilder.Append(array);
				break;
			}
			case XsdDateTime.DateTimeTypeCode.GDay:
			{
				char[] array = new char[XsdDateTime.s_lz___dd];
				array[0] = '-';
				array[XsdDateTime.s_Lz_] = '-';
				array[XsdDateTime.s_Lz__] = '-';
				this.ShortToCharArray(array, XsdDateTime.s_Lz___, this.Day);
				stringBuilder.Append(array);
				break;
			}
			case XsdDateTime.DateTimeTypeCode.GMonth:
			{
				char[] array = new char[XsdDateTime.s_lz__mm__];
				array[0] = '-';
				array[XsdDateTime.s_Lz_] = '-';
				this.ShortToCharArray(array, XsdDateTime.s_Lz__, this.Month);
				array[XsdDateTime.s_lz__mm] = '-';
				array[XsdDateTime.s_lz__mm_] = '-';
				stringBuilder.Append(array);
				break;
			}
			}
			this.PrintZone(stringBuilder);
			return stringBuilder.ToString();
		}

		// Token: 0x06002833 RID: 10291 RVA: 0x00138598 File Offset: 0x00137198
		private void PrintDate(StringBuilder sb)
		{
			char[] array = new char[XsdDateTime.s_lzyyyy_MM_dd];
			int value;
			int value2;
			int value3;
			this.GetYearMonthDay(out value, out value2, out value3);
			this.IntToCharArray(array, 0, value, 4);
			array[XsdDateTime.s_lzyyyy] = '-';
			this.ShortToCharArray(array, XsdDateTime.s_lzyyyy_, value2);
			array[XsdDateTime.s_lzyyyy_MM] = '-';
			this.ShortToCharArray(array, XsdDateTime.s_lzyyyy_MM_, value3);
			sb.Append(array);
		}

		// Token: 0x06002834 RID: 10292 RVA: 0x001385FC File Offset: 0x001371FC
		private void GetYearMonthDay(out int year, out int month, out int day)
		{
			long ticks = this._dt.Ticks;
			int i = (int)(ticks / 864000000000L);
			int num = i / 146097;
			i -= num * 146097;
			int num2 = i / 36524;
			if (num2 == 4)
			{
				num2 = 3;
			}
			i -= num2 * 36524;
			int num3 = i / 1461;
			i -= num3 * 1461;
			int num4 = i / 365;
			if (num4 == 4)
			{
				num4 = 3;
			}
			year = num * 400 + num2 * 100 + num3 * 4 + num4 + 1;
			i -= num4 * 365;
			int[] array = (num4 == 3 && (num3 != 24 || num2 == 3)) ? XsdDateTime.DaysToMonth366 : XsdDateTime.DaysToMonth365;
			month = (i >> 5) + 1;
			while (i >= array[month])
			{
				month++;
			}
			day = i - array[month - 1] + 1;
		}

		// Token: 0x06002835 RID: 10293 RVA: 0x001386E4 File Offset: 0x001372E4
		private void PrintTime(StringBuilder sb)
		{
			char[] array = new char[XsdDateTime.s_lzHH_mm_ss];
			this.ShortToCharArray(array, 0, this.Hour);
			array[XsdDateTime.s_lzHH] = ':';
			this.ShortToCharArray(array, XsdDateTime.s_lzHH_, this.Minute);
			array[XsdDateTime.s_lzHH_mm] = ':';
			this.ShortToCharArray(array, XsdDateTime.s_lzHH_mm_, this.Second);
			sb.Append(array);
			int num = this.Fraction;
			if (num != 0)
			{
				int num2 = 7;
				while (num % 10 == 0)
				{
					num2--;
					num /= 10;
				}
				array = new char[num2 + 1];
				array[0] = '.';
				this.IntToCharArray(array, 1, num, num2);
				sb.Append(array);
			}
		}

		// Token: 0x06002836 RID: 10294 RVA: 0x00138788 File Offset: 0x00137388
		private void PrintZone(StringBuilder sb)
		{
			switch (this.InternalKind)
			{
			case XsdDateTime.XsdDateTimeKind.Zulu:
				sb.Append('Z');
				return;
			case XsdDateTime.XsdDateTimeKind.LocalWestOfZulu:
			{
				char[] array = new char[XsdDateTime.s_lz_zz_zz];
				array[0] = '-';
				this.ShortToCharArray(array, XsdDateTime.s_Lz_, this.ZoneHour);
				array[XsdDateTime.s_lz_zz] = ':';
				this.ShortToCharArray(array, XsdDateTime.s_lz_zz_, this.ZoneMinute);
				sb.Append(array);
				return;
			}
			case XsdDateTime.XsdDateTimeKind.LocalEastOfZulu:
			{
				char[] array = new char[XsdDateTime.s_lz_zz_zz];
				array[0] = '+';
				this.ShortToCharArray(array, XsdDateTime.s_Lz_, this.ZoneHour);
				array[XsdDateTime.s_lz_zz] = ':';
				this.ShortToCharArray(array, XsdDateTime.s_lz_zz_, this.ZoneMinute);
				sb.Append(array);
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x06002837 RID: 10295 RVA: 0x00138846 File Offset: 0x00137446
		private void IntToCharArray(char[] text, int start, int value, int digits)
		{
			while (digits-- != 0)
			{
				text[start + digits] = (char)(value % 10 + 48);
				value /= 10;
			}
		}

		// Token: 0x06002838 RID: 10296 RVA: 0x00138867 File Offset: 0x00137467
		private void ShortToCharArray(char[] text, int start, int value)
		{
			text[start] = (char)(value / 10 + 48);
			text[start + 1] = (char)(value % 10 + 48);
		}

		// Token: 0x040015FA RID: 5626
		private DateTime _dt;

		// Token: 0x040015FB RID: 5627
		private uint _extra;

		// Token: 0x040015FC RID: 5628
		private static readonly int s_lzyyyy = "yyyy".Length;

		// Token: 0x040015FD RID: 5629
		private static readonly int s_lzyyyy_ = "yyyy-".Length;

		// Token: 0x040015FE RID: 5630
		private static readonly int s_lzyyyy_MM = "yyyy-MM".Length;

		// Token: 0x040015FF RID: 5631
		private static readonly int s_lzyyyy_MM_ = "yyyy-MM-".Length;

		// Token: 0x04001600 RID: 5632
		private static readonly int s_lzyyyy_MM_dd = "yyyy-MM-dd".Length;

		// Token: 0x04001601 RID: 5633
		private static readonly int s_lzyyyy_MM_ddT = "yyyy-MM-ddT".Length;

		// Token: 0x04001602 RID: 5634
		private static readonly int s_lzHH = "HH".Length;

		// Token: 0x04001603 RID: 5635
		private static readonly int s_lzHH_ = "HH:".Length;

		// Token: 0x04001604 RID: 5636
		private static readonly int s_lzHH_mm = "HH:mm".Length;

		// Token: 0x04001605 RID: 5637
		private static readonly int s_lzHH_mm_ = "HH:mm:".Length;

		// Token: 0x04001606 RID: 5638
		private static readonly int s_lzHH_mm_ss = "HH:mm:ss".Length;

		// Token: 0x04001607 RID: 5639
		private static readonly int s_Lz_ = "-".Length;

		// Token: 0x04001608 RID: 5640
		private static readonly int s_lz_zz = "-zz".Length;

		// Token: 0x04001609 RID: 5641
		private static readonly int s_lz_zz_ = "-zz:".Length;

		// Token: 0x0400160A RID: 5642
		private static readonly int s_lz_zz_zz = "-zz:zz".Length;

		// Token: 0x0400160B RID: 5643
		private static readonly int s_Lz__ = "--".Length;

		// Token: 0x0400160C RID: 5644
		private static readonly int s_lz__mm = "--MM".Length;

		// Token: 0x0400160D RID: 5645
		private static readonly int s_lz__mm_ = "--MM-".Length;

		// Token: 0x0400160E RID: 5646
		private static readonly int s_lz__mm__ = "--MM--".Length;

		// Token: 0x0400160F RID: 5647
		private static readonly int s_lz__mm_dd = "--MM-dd".Length;

		// Token: 0x04001610 RID: 5648
		private static readonly int s_Lz___ = "---".Length;

		// Token: 0x04001611 RID: 5649
		private static readonly int s_lz___dd = "---dd".Length;

		// Token: 0x04001612 RID: 5650
		private static readonly int[] DaysToMonth365 = new int[]
		{
			0,
			31,
			59,
			90,
			120,
			151,
			181,
			212,
			243,
			273,
			304,
			334,
			365
		};

		// Token: 0x04001613 RID: 5651
		private static readonly int[] DaysToMonth366 = new int[]
		{
			0,
			31,
			60,
			91,
			121,
			152,
			182,
			213,
			244,
			274,
			305,
			335,
			366
		};

		// Token: 0x04001614 RID: 5652
		private static readonly XmlTypeCode[] s_typeCodes = new XmlTypeCode[]
		{
			XmlTypeCode.DateTime,
			XmlTypeCode.Time,
			XmlTypeCode.Date,
			XmlTypeCode.GYearMonth,
			XmlTypeCode.GYear,
			XmlTypeCode.GMonthDay,
			XmlTypeCode.GDay,
			XmlTypeCode.GMonth
		};

		// Token: 0x020003D0 RID: 976
		private enum DateTimeTypeCode
		{
			// Token: 0x04001616 RID: 5654
			DateTime,
			// Token: 0x04001617 RID: 5655
			Time,
			// Token: 0x04001618 RID: 5656
			Date,
			// Token: 0x04001619 RID: 5657
			GYearMonth,
			// Token: 0x0400161A RID: 5658
			GYear,
			// Token: 0x0400161B RID: 5659
			GMonthDay,
			// Token: 0x0400161C RID: 5660
			GDay,
			// Token: 0x0400161D RID: 5661
			GMonth,
			// Token: 0x0400161E RID: 5662
			XdrDateTime
		}

		// Token: 0x020003D1 RID: 977
		private enum XsdDateTimeKind
		{
			// Token: 0x04001620 RID: 5664
			Unspecified,
			// Token: 0x04001621 RID: 5665
			Zulu,
			// Token: 0x04001622 RID: 5666
			LocalWestOfZulu,
			// Token: 0x04001623 RID: 5667
			LocalEastOfZulu
		}

		// Token: 0x020003D2 RID: 978
		private struct Parser
		{
			// Token: 0x0600283A RID: 10298 RVA: 0x00138A20 File Offset: 0x00137620
			public bool Parse(string text, XsdDateTimeFlags kinds)
			{
				this._text = text;
				this._length = text.Length;
				int num = 0;
				while (num < this._length && char.IsWhiteSpace(text[num]))
				{
					num++;
				}
				if (XsdDateTime.Parser.Test(kinds, XsdDateTimeFlags.DateTime | XsdDateTimeFlags.Date | XsdDateTimeFlags.XdrDateTimeNoTz | XsdDateTimeFlags.XdrDateTime) && this.ParseDate(num))
				{
					if (XsdDateTime.Parser.Test(kinds, XsdDateTimeFlags.DateTime) && this.ParseChar(num + XsdDateTime.s_lzyyyy_MM_dd, 'T') && this.ParseTimeAndZoneAndWhitespace(num + XsdDateTime.s_lzyyyy_MM_ddT))
					{
						this.typeCode = XsdDateTime.DateTimeTypeCode.DateTime;
						return true;
					}
					if (XsdDateTime.Parser.Test(kinds, XsdDateTimeFlags.Date) && this.ParseZoneAndWhitespace(num + XsdDateTime.s_lzyyyy_MM_dd))
					{
						this.typeCode = XsdDateTime.DateTimeTypeCode.Date;
						return true;
					}
					if (XsdDateTime.Parser.Test(kinds, XsdDateTimeFlags.XdrDateTime) && (this.ParseZoneAndWhitespace(num + XsdDateTime.s_lzyyyy_MM_dd) || (this.ParseChar(num + XsdDateTime.s_lzyyyy_MM_dd, 'T') && this.ParseTimeAndZoneAndWhitespace(num + XsdDateTime.s_lzyyyy_MM_ddT))))
					{
						this.typeCode = XsdDateTime.DateTimeTypeCode.XdrDateTime;
						return true;
					}
					if (XsdDateTime.Parser.Test(kinds, XsdDateTimeFlags.XdrDateTimeNoTz))
					{
						if (!this.ParseChar(num + XsdDateTime.s_lzyyyy_MM_dd, 'T'))
						{
							this.typeCode = XsdDateTime.DateTimeTypeCode.XdrDateTime;
							return true;
						}
						if (this.ParseTimeAndWhitespace(num + XsdDateTime.s_lzyyyy_MM_ddT))
						{
							this.typeCode = XsdDateTime.DateTimeTypeCode.XdrDateTime;
							return true;
						}
					}
				}
				if (XsdDateTime.Parser.Test(kinds, XsdDateTimeFlags.Time) && this.ParseTimeAndZoneAndWhitespace(num))
				{
					this.year = 1904;
					this.month = 1;
					this.day = 1;
					this.typeCode = XsdDateTime.DateTimeTypeCode.Time;
					return true;
				}
				if (XsdDateTime.Parser.Test(kinds, XsdDateTimeFlags.XdrTimeNoTz) && this.ParseTimeAndWhitespace(num))
				{
					this.year = 1904;
					this.month = 1;
					this.day = 1;
					this.typeCode = XsdDateTime.DateTimeTypeCode.Time;
					return true;
				}
				if (XsdDateTime.Parser.Test(kinds, XsdDateTimeFlags.GYearMonth | XsdDateTimeFlags.GYear) && this.Parse4Dig(num, ref this.year) && 1 <= this.year)
				{
					if (XsdDateTime.Parser.Test(kinds, XsdDateTimeFlags.GYearMonth) && this.ParseChar(num + XsdDateTime.s_lzyyyy, '-') && this.Parse2Dig(num + XsdDateTime.s_lzyyyy_, ref this.month) && 1 <= this.month && this.month <= 12 && this.ParseZoneAndWhitespace(num + XsdDateTime.s_lzyyyy_MM))
					{
						this.day = 1;
						this.typeCode = XsdDateTime.DateTimeTypeCode.GYearMonth;
						return true;
					}
					if (XsdDateTime.Parser.Test(kinds, XsdDateTimeFlags.GYear) && this.ParseZoneAndWhitespace(num + XsdDateTime.s_lzyyyy))
					{
						this.month = 1;
						this.day = 1;
						this.typeCode = XsdDateTime.DateTimeTypeCode.GYear;
						return true;
					}
				}
				if (XsdDateTime.Parser.Test(kinds, XsdDateTimeFlags.GMonthDay | XsdDateTimeFlags.GMonth) && this.ParseChar(num, '-') && this.ParseChar(num + XsdDateTime.s_Lz_, '-') && this.Parse2Dig(num + XsdDateTime.s_Lz__, ref this.month) && 1 <= this.month && this.month <= 12)
				{
					if (XsdDateTime.Parser.Test(kinds, XsdDateTimeFlags.GMonthDay) && this.ParseChar(num + XsdDateTime.s_lz__mm, '-') && this.Parse2Dig(num + XsdDateTime.s_lz__mm_, ref this.day) && 1 <= this.day && this.day <= DateTime.DaysInMonth(1904, this.month) && this.ParseZoneAndWhitespace(num + XsdDateTime.s_lz__mm_dd))
					{
						this.year = 1904;
						this.typeCode = XsdDateTime.DateTimeTypeCode.GMonthDay;
						return true;
					}
					if (XsdDateTime.Parser.Test(kinds, XsdDateTimeFlags.GMonth) && (this.ParseZoneAndWhitespace(num + XsdDateTime.s_lz__mm) || (this.ParseChar(num + XsdDateTime.s_lz__mm, '-') && this.ParseChar(num + XsdDateTime.s_lz__mm_, '-') && this.ParseZoneAndWhitespace(num + XsdDateTime.s_lz__mm__))))
					{
						this.year = 1904;
						this.day = 1;
						this.typeCode = XsdDateTime.DateTimeTypeCode.GMonth;
						return true;
					}
				}
				if (XsdDateTime.Parser.Test(kinds, XsdDateTimeFlags.GDay) && this.ParseChar(num, '-') && this.ParseChar(num + XsdDateTime.s_Lz_, '-') && this.ParseChar(num + XsdDateTime.s_Lz__, '-') && this.Parse2Dig(num + XsdDateTime.s_Lz___, ref this.day) && 1 <= this.day && this.day <= DateTime.DaysInMonth(1904, 1) && this.ParseZoneAndWhitespace(num + XsdDateTime.s_lz___dd))
				{
					this.year = 1904;
					this.month = 1;
					this.typeCode = XsdDateTime.DateTimeTypeCode.GDay;
					return true;
				}
				return false;
			}

			// Token: 0x0600283B RID: 10299 RVA: 0x00138E50 File Offset: 0x00137A50
			private bool ParseDate(int start)
			{
				return this.Parse4Dig(start, ref this.year) && 1 <= this.year && this.ParseChar(start + XsdDateTime.s_lzyyyy, '-') && this.Parse2Dig(start + XsdDateTime.s_lzyyyy_, ref this.month) && 1 <= this.month && this.month <= 12 && this.ParseChar(start + XsdDateTime.s_lzyyyy_MM, '-') && this.Parse2Dig(start + XsdDateTime.s_lzyyyy_MM_, ref this.day) && 1 <= this.day && this.day <= DateTime.DaysInMonth(this.year, this.month);
			}

			// Token: 0x0600283C RID: 10300 RVA: 0x00138F01 File Offset: 0x00137B01
			private bool ParseTimeAndZoneAndWhitespace(int start)
			{
				return this.ParseTime(ref start) && this.ParseZoneAndWhitespace(start);
			}

			// Token: 0x0600283D RID: 10301 RVA: 0x00138F19 File Offset: 0x00137B19
			private bool ParseTimeAndWhitespace(int start)
			{
				if (this.ParseTime(ref start))
				{
					while (start < this._length)
					{
						start++;
					}
					return start == this._length;
				}
				return false;
			}

			// Token: 0x0600283E RID: 10302 RVA: 0x00138F40 File Offset: 0x00137B40
			private bool ParseTime(ref int start)
			{
				if (this.Parse2Dig(start, ref this.hour) && this.hour < 24 && this.ParseChar(start + XsdDateTime.s_lzHH, ':') && this.Parse2Dig(start + XsdDateTime.s_lzHH_, ref this.minute) && this.minute < 60 && this.ParseChar(start + XsdDateTime.s_lzHH_mm, ':') && this.Parse2Dig(start + XsdDateTime.s_lzHH_mm_, ref this.second) && this.second < 60)
				{
					start += XsdDateTime.s_lzHH_mm_ss;
					if (this.ParseChar(start, '.'))
					{
						this.fraction = 0;
						int num = 0;
						int num2 = 0;
						for (;;)
						{
							int num3 = start + 1;
							start = num3;
							if (num3 >= this._length)
							{
								break;
							}
							int num4 = (int)(this._text[start] - '0');
							if (9 < num4)
							{
								break;
							}
							if (num < 7)
							{
								this.fraction = this.fraction * 10 + num4;
							}
							else if (num == 7)
							{
								if (5 < num4)
								{
									num2 = 1;
								}
								else if (num4 == 5)
								{
									num2 = -1;
								}
							}
							else if (num2 < 0 && num4 != 0)
							{
								num2 = 1;
							}
							num++;
						}
						if (num < 7)
						{
							if (num == 0)
							{
								return false;
							}
							this.fraction *= XsdDateTime.Parser.s_power10[7 - num];
						}
						else
						{
							if (num2 < 0)
							{
								num2 = (this.fraction & 1);
							}
							this.fraction += num2;
						}
					}
					return true;
				}
				this.hour = 0;
				return false;
			}

			// Token: 0x0600283F RID: 10303 RVA: 0x001390B0 File Offset: 0x00137CB0
			private bool ParseZoneAndWhitespace(int start)
			{
				if (start < this._length)
				{
					char c = this._text[start];
					if (c == 'Z' || c == 'z')
					{
						this.kind = XsdDateTime.XsdDateTimeKind.Zulu;
						start++;
					}
					else if (start + 5 < this._length && this.Parse2Dig(start + XsdDateTime.s_Lz_, ref this.zoneHour) && this.zoneHour <= 99 && this.ParseChar(start + XsdDateTime.s_lz_zz, ':') && this.Parse2Dig(start + XsdDateTime.s_lz_zz_, ref this.zoneMinute) && this.zoneMinute <= 99)
					{
						if (c == '-')
						{
							this.kind = XsdDateTime.XsdDateTimeKind.LocalWestOfZulu;
							start += XsdDateTime.s_lz_zz_zz;
						}
						else if (c == '+')
						{
							this.kind = XsdDateTime.XsdDateTimeKind.LocalEastOfZulu;
							start += XsdDateTime.s_lz_zz_zz;
						}
					}
				}
				while (start < this._length && char.IsWhiteSpace(this._text[start]))
				{
					start++;
				}
				return start == this._length;
			}

			// Token: 0x06002840 RID: 10304 RVA: 0x001391A8 File Offset: 0x00137DA8
			private bool Parse4Dig(int start, ref int num)
			{
				if (start + 3 < this._length)
				{
					int num2 = (int)(this._text[start] - '0');
					int num3 = (int)(this._text[start + 1] - '0');
					int num4 = (int)(this._text[start + 2] - '0');
					int num5 = (int)(this._text[start + 3] - '0');
					if (0 <= num2 && num2 < 10 && 0 <= num3 && num3 < 10 && 0 <= num4 && num4 < 10 && 0 <= num5 && num5 < 10)
					{
						num = ((num2 * 10 + num3) * 10 + num4) * 10 + num5;
						return true;
					}
				}
				return false;
			}

			// Token: 0x06002841 RID: 10305 RVA: 0x00139240 File Offset: 0x00137E40
			private bool Parse2Dig(int start, ref int num)
			{
				if (start + 1 < this._length)
				{
					int num2 = (int)(this._text[start] - '0');
					int num3 = (int)(this._text[start + 1] - '0');
					if (0 <= num2 && num2 < 10 && 0 <= num3 && num3 < 10)
					{
						num = num2 * 10 + num3;
						return true;
					}
				}
				return false;
			}

			// Token: 0x06002842 RID: 10306 RVA: 0x00139297 File Offset: 0x00137E97
			private bool ParseChar(int start, char ch)
			{
				return start < this._length && this._text[start] == ch;
			}

			// Token: 0x06002843 RID: 10307 RVA: 0x001392B3 File Offset: 0x00137EB3
			private static bool Test(XsdDateTimeFlags left, XsdDateTimeFlags right)
			{
				return (left & right) > (XsdDateTimeFlags)0;
			}

			// Token: 0x04001624 RID: 5668
			public XsdDateTime.DateTimeTypeCode typeCode;

			// Token: 0x04001625 RID: 5669
			public int year;

			// Token: 0x04001626 RID: 5670
			public int month;

			// Token: 0x04001627 RID: 5671
			public int day;

			// Token: 0x04001628 RID: 5672
			public int hour;

			// Token: 0x04001629 RID: 5673
			public int minute;

			// Token: 0x0400162A RID: 5674
			public int second;

			// Token: 0x0400162B RID: 5675
			public int fraction;

			// Token: 0x0400162C RID: 5676
			public XsdDateTime.XsdDateTimeKind kind;

			// Token: 0x0400162D RID: 5677
			public int zoneHour;

			// Token: 0x0400162E RID: 5678
			public int zoneMinute;

			// Token: 0x0400162F RID: 5679
			private string _text;

			// Token: 0x04001630 RID: 5680
			private int _length;

			// Token: 0x04001631 RID: 5681
			private static readonly int[] s_power10 = new int[]
			{
				-1,
				10,
				100,
				1000,
				10000,
				100000,
				1000000
			};
		}
	}
}
