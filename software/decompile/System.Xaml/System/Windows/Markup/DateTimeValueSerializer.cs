using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xaml;

namespace System.Windows.Markup
{
	// Token: 0x0200008B RID: 139
	[TypeForwardedFrom("WindowsBase, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	public class DateTimeValueSerializer : ValueSerializer
	{
		// Token: 0x060006D5 RID: 1749 RVA: 0x0001AAB5 File Offset: 0x000198B5
		public override bool CanConvertFromString(string value, IValueSerializerContext context)
		{
			return true;
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x000322E3 File Offset: 0x000310E3
		public override bool CanConvertToString(object value, IValueSerializerContext context)
		{
			return value is DateTime;
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x000322F0 File Offset: 0x000310F0
		public override object ConvertFromString(string value, IValueSerializerContext context)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			if (value.Length == 0)
			{
				return DateTime.MinValue;
			}
			DateTimeFormatInfo dateTimeFormatInfo = (DateTimeFormatInfo)TypeConverterHelper.InvariantEnglishUS.GetFormat(typeof(DateTimeFormatInfo));
			DateTimeStyles styles = DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite | DateTimeStyles.NoCurrentDateDefault | DateTimeStyles.RoundtripKind;
			if (dateTimeFormatInfo != null)
			{
				return DateTime.Parse(value, dateTimeFormatInfo, styles);
			}
			return DateTime.Parse(value, TypeConverterHelper.InvariantEnglishUS, styles);
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x00032360 File Offset: 0x00031160
		public override string ConvertToString(object value, IValueSerializerContext context)
		{
			if (value == null || !(value is DateTime))
			{
				throw base.GetConvertToException(value, typeof(string));
			}
			DateTime dateTime = (DateTime)value;
			StringBuilder stringBuilder = new StringBuilder("yyyy-MM-dd");
			if (dateTime.TimeOfDay == TimeSpan.Zero)
			{
				if (dateTime.Kind != DateTimeKind.Unspecified)
				{
					stringBuilder.Append("'T'HH':'mm");
				}
			}
			else
			{
				long num = dateTime.Ticks % 10000000L;
				bool second = dateTime.Second != 0;
				stringBuilder.Append("'T'HH':'mm");
				if (second || num != 0L)
				{
					stringBuilder.Append("':'ss");
					if (num != 0L)
					{
						stringBuilder.Append("'.'FFFFFFF");
					}
				}
			}
			stringBuilder.Append("K");
			return dateTime.ToString(stringBuilder.ToString(), TypeConverterHelper.InvariantEnglishUS);
		}
	}
}
