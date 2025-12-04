using System;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using System.Xml.Serialization.Configuration;

namespace System.Xml.Serialization
{
	// Token: 0x02000616 RID: 1558
	internal class XmlCustomFormatter
	{
		// Token: 0x17000FC0 RID: 4032
		// (get) Token: 0x06003F28 RID: 16168 RVA: 0x001A6765 File Offset: 0x001A5365
		private static DateTimeSerializationSection.DateTimeSerializationMode Mode
		{
			get
			{
				if (XmlCustomFormatter.s_mode == DateTimeSerializationSection.DateTimeSerializationMode.Default)
				{
					XmlCustomFormatter.s_mode = DateTimeSerializationSection.DateTimeSerializationMode.Roundtrip;
				}
				return XmlCustomFormatter.s_mode;
			}
		}

		// Token: 0x06003F29 RID: 16169 RVA: 0x001A677C File Offset: 0x001A537C
		[return: NotNullIfNotNull("value")]
		internal static string FromDefaultValue(object value, string formatter)
		{
			if (value == null)
			{
				return null;
			}
			Type type = value.GetType();
			if (type == typeof(DateTime))
			{
				if (formatter == "DateTime")
				{
					return XmlCustomFormatter.FromDateTime((DateTime)value);
				}
				if (formatter == "Date")
				{
					return XmlCustomFormatter.FromDate((DateTime)value);
				}
				if (formatter == "Time")
				{
					return XmlCustomFormatter.FromTime((DateTime)value);
				}
			}
			else if (type == typeof(string))
			{
				if (formatter == "XmlName")
				{
					return XmlCustomFormatter.FromXmlName((string)value);
				}
				if (formatter == "XmlNCName")
				{
					return XmlCustomFormatter.FromXmlNCName((string)value);
				}
				if (formatter == "XmlNmToken")
				{
					return XmlCustomFormatter.FromXmlNmToken((string)value);
				}
				if (formatter == "XmlNmTokens")
				{
					return XmlCustomFormatter.FromXmlNmTokens((string)value);
				}
			}
			throw new XmlException(SR.Format(SR.XmlUnsupportedDefaultType, type.FullName));
		}

		// Token: 0x06003F2A RID: 16170 RVA: 0x001A6880 File Offset: 0x001A5480
		internal static string FromDate(DateTime value)
		{
			return XmlConvert.ToString(value, "yyyy-MM-dd");
		}

		// Token: 0x06003F2B RID: 16171 RVA: 0x001A6890 File Offset: 0x001A5490
		internal static string FromTime(DateTime value)
		{
			if (!LocalAppContextSwitches.IgnoreKindInUtcTimeSerialization && value.Kind == DateTimeKind.Utc)
			{
				return XmlConvert.ToString(DateTime.MinValue + value.TimeOfDay, "HH:mm:ss.fffffffZ");
			}
			return XmlConvert.ToString(DateTime.MinValue + value.TimeOfDay, "HH:mm:ss.fffffffzzzzzz");
		}

		// Token: 0x06003F2C RID: 16172 RVA: 0x001A68E5 File Offset: 0x001A54E5
		internal static string FromDateTime(DateTime value)
		{
			if (XmlCustomFormatter.Mode == DateTimeSerializationSection.DateTimeSerializationMode.Local)
			{
				return XmlConvert.ToString(value, "yyyy-MM-ddTHH:mm:ss.fffffffzzzzzz");
			}
			return XmlConvert.ToString(value, XmlDateTimeSerializationMode.RoundtripKind);
		}

		// Token: 0x06003F2D RID: 16173 RVA: 0x001A6902 File Offset: 0x001A5502
		internal static string FromChar(char value)
		{
			return XmlConvert.ToString((ushort)value);
		}

		// Token: 0x06003F2E RID: 16174 RVA: 0x001A690A File Offset: 0x001A550A
		[return: NotNullIfNotNull("name")]
		internal static string FromXmlName(string name)
		{
			return XmlConvert.EncodeName(name);
		}

		// Token: 0x06003F2F RID: 16175 RVA: 0x001A6912 File Offset: 0x001A5512
		[return: NotNullIfNotNull("ncName")]
		internal static string FromXmlNCName(string ncName)
		{
			return XmlConvert.EncodeLocalName(ncName);
		}

		// Token: 0x06003F30 RID: 16176 RVA: 0x001A691A File Offset: 0x001A551A
		[return: NotNullIfNotNull("nmToken")]
		internal static string FromXmlNmToken(string nmToken)
		{
			return XmlConvert.EncodeNmToken(nmToken);
		}

		// Token: 0x06003F31 RID: 16177 RVA: 0x001A6924 File Offset: 0x001A5524
		[return: NotNullIfNotNull("nmTokens")]
		internal static string FromXmlNmTokens(string nmTokens)
		{
			if (nmTokens == null)
			{
				return null;
			}
			if (!nmTokens.Contains(' '))
			{
				return XmlCustomFormatter.FromXmlNmToken(nmTokens);
			}
			string[] array = nmTokens.Split(' ', StringSplitOptions.None);
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < array.Length; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append(' ');
				}
				stringBuilder.Append(XmlCustomFormatter.FromXmlNmToken(array[i]));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06003F32 RID: 16178 RVA: 0x001A6987 File Offset: 0x001A5587
		internal static void WriteArrayBase64(XmlWriter writer, byte[] inData, int start, int count)
		{
			if (inData == null || count == 0)
			{
				return;
			}
			writer.WriteBase64(inData, start, count);
		}

		// Token: 0x06003F33 RID: 16179 RVA: 0x001A6999 File Offset: 0x001A5599
		[return: NotNullIfNotNull("value")]
		internal static string FromByteArrayHex(byte[] value)
		{
			if (value == null)
			{
				return null;
			}
			if (value.Length == 0)
			{
				return "";
			}
			return XmlConvert.ToBinHexString(value);
		}

		// Token: 0x06003F34 RID: 16180 RVA: 0x001A69B0 File Offset: 0x001A55B0
		internal static string FromEnum(long val, string[] vals, long[] ids, string typeName)
		{
			long num = val;
			StringBuilder stringBuilder = new StringBuilder();
			int num2 = -1;
			for (int i = 0; i < ids.Length; i++)
			{
				if (ids[i] == 0L)
				{
					num2 = i;
				}
				else
				{
					if (val == 0L)
					{
						break;
					}
					if ((ids[i] & num) == ids[i])
					{
						if (stringBuilder.Length != 0)
						{
							stringBuilder.Append(' ');
						}
						stringBuilder.Append(vals[i]);
						val &= ~ids[i];
					}
				}
			}
			if (val != 0L)
			{
				throw new InvalidOperationException(SR.Format(SR.XmlUnknownConstant, num, (typeName == null) ? "enum" : typeName));
			}
			if (stringBuilder.Length == 0 && num2 >= 0)
			{
				stringBuilder.Append(vals[num2]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06003F35 RID: 16181 RVA: 0x001A6A50 File Offset: 0x001A5650
		internal static object ToDefaultValue(string value, string formatter)
		{
			if (formatter == "DateTime")
			{
				return XmlCustomFormatter.ToDateTime(value);
			}
			if (formatter == "Date")
			{
				return XmlCustomFormatter.ToDate(value);
			}
			if (formatter == "Time")
			{
				return XmlCustomFormatter.ToTime(value);
			}
			if (formatter == "XmlName")
			{
				return XmlCustomFormatter.ToXmlName(value);
			}
			if (formatter == "XmlNCName")
			{
				return XmlCustomFormatter.ToXmlNCName(value);
			}
			if (formatter == "XmlNmToken")
			{
				return XmlCustomFormatter.ToXmlNmToken(value);
			}
			if (formatter == "XmlNmTokens")
			{
				return XmlCustomFormatter.ToXmlNmTokens(value);
			}
			throw new XmlException(SR.Format(SR.XmlUnsupportedDefaultValue, formatter));
		}

		// Token: 0x06003F36 RID: 16182 RVA: 0x001A6B08 File Offset: 0x001A5708
		internal static DateTime ToDateTime(string value)
		{
			if (XmlCustomFormatter.Mode == DateTimeSerializationSection.DateTimeSerializationMode.Local)
			{
				return XmlCustomFormatter.ToDateTime(value, XmlCustomFormatter.s_allDateTimeFormats);
			}
			return XmlConvert.ToDateTime(value, XmlDateTimeSerializationMode.RoundtripKind);
		}

		// Token: 0x06003F37 RID: 16183 RVA: 0x001A6B25 File Offset: 0x001A5725
		internal static DateTime ToDateTime(string value, string[] formats)
		{
			return XmlConvert.ToDateTime(value, formats);
		}

		// Token: 0x06003F38 RID: 16184 RVA: 0x001A6B2E File Offset: 0x001A572E
		internal static DateTime ToDate(string value)
		{
			return XmlCustomFormatter.ToDateTime(value, XmlCustomFormatter.s_allDateFormats);
		}

		// Token: 0x06003F39 RID: 16185 RVA: 0x001A6B3B File Offset: 0x001A573B
		internal static DateTime ToTime(string value)
		{
			if (!LocalAppContextSwitches.IgnoreKindInUtcTimeSerialization)
			{
				return DateTime.ParseExact(value, XmlCustomFormatter.s_allTimeFormats, DateTimeFormatInfo.InvariantInfo, DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite | DateTimeStyles.NoCurrentDateDefault | DateTimeStyles.RoundtripKind);
			}
			return DateTime.ParseExact(value, XmlCustomFormatter.s_allTimeFormats, DateTimeFormatInfo.InvariantInfo, DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite | DateTimeStyles.NoCurrentDateDefault);
		}

		// Token: 0x06003F3A RID: 16186 RVA: 0x001A6B6C File Offset: 0x001A576C
		internal static char ToChar(string value)
		{
			return (char)XmlConvert.ToUInt16(value);
		}

		// Token: 0x06003F3B RID: 16187 RVA: 0x001A6B74 File Offset: 0x001A5774
		[return: NotNullIfNotNull("value")]
		internal static string ToXmlName(string value)
		{
			return XmlConvert.DecodeName(XmlCustomFormatter.CollapseWhitespace(value));
		}

		// Token: 0x06003F3C RID: 16188 RVA: 0x001A6B74 File Offset: 0x001A5774
		[return: NotNullIfNotNull("value")]
		internal static string ToXmlNCName(string value)
		{
			return XmlConvert.DecodeName(XmlCustomFormatter.CollapseWhitespace(value));
		}

		// Token: 0x06003F3D RID: 16189 RVA: 0x001A6B74 File Offset: 0x001A5774
		[return: NotNullIfNotNull("value")]
		internal static string ToXmlNmToken(string value)
		{
			return XmlConvert.DecodeName(XmlCustomFormatter.CollapseWhitespace(value));
		}

		// Token: 0x06003F3E RID: 16190 RVA: 0x001A6B74 File Offset: 0x001A5774
		[return: NotNullIfNotNull("value")]
		internal static string ToXmlNmTokens(string value)
		{
			return XmlConvert.DecodeName(XmlCustomFormatter.CollapseWhitespace(value));
		}

		// Token: 0x06003F3F RID: 16191 RVA: 0x001A6B81 File Offset: 0x001A5781
		[return: NotNullIfNotNull("value")]
		internal static byte[] ToByteArrayBase64(string value)
		{
			if (value == null)
			{
				return null;
			}
			value = value.Trim();
			if (value.Length == 0)
			{
				return Array.Empty<byte>();
			}
			return Convert.FromBase64String(value);
		}

		// Token: 0x06003F40 RID: 16192 RVA: 0x001A6BA4 File Offset: 0x001A57A4
		[return: NotNullIfNotNull("value")]
		internal static byte[] ToByteArrayHex(string value)
		{
			if (value == null)
			{
				return null;
			}
			value = value.Trim();
			return XmlConvert.FromBinHexString(value);
		}

		// Token: 0x06003F41 RID: 16193 RVA: 0x001A6BBC File Offset: 0x001A57BC
		internal static long ToEnum(string val, Hashtable vals, string typeName, bool validate)
		{
			long num = 0L;
			string[] array = val.Split(null);
			for (int i = 0; i < array.Length; i++)
			{
				object obj = vals[array[i]];
				if (obj != null)
				{
					num |= (long)obj;
				}
				else if (validate && array[i].Length > 0)
				{
					throw new InvalidOperationException(SR.Format(SR.XmlUnknownConstant, array[i], typeName));
				}
			}
			return num;
		}

		// Token: 0x06003F42 RID: 16194 RVA: 0x001A6C1D File Offset: 0x001A581D
		[return: NotNullIfNotNull("value")]
		private static string CollapseWhitespace(string value)
		{
			if (value == null)
			{
				return null;
			}
			return value.Trim();
		}

		// Token: 0x0400226D RID: 8813
		private static DateTimeSerializationSection.DateTimeSerializationMode s_mode;

		// Token: 0x0400226E RID: 8814
		private static readonly string[] s_allDateTimeFormats = new string[]
		{
			"yyyy-MM-ddTHH:mm:ss.fffffffzzzzzz",
			"yyyy",
			"---dd",
			"---ddZ",
			"---ddzzzzzz",
			"--MM-dd",
			"--MM-ddZ",
			"--MM-ddzzzzzz",
			"--MM--",
			"--MM--Z",
			"--MM--zzzzzz",
			"yyyy-MM",
			"yyyy-MMZ",
			"yyyy-MMzzzzzz",
			"yyyyzzzzzz",
			"yyyy-MM-dd",
			"yyyy-MM-ddZ",
			"yyyy-MM-ddzzzzzz",
			"HH:mm:ss",
			"HH:mm:ss.f",
			"HH:mm:ss.ff",
			"HH:mm:ss.fff",
			"HH:mm:ss.ffff",
			"HH:mm:ss.fffff",
			"HH:mm:ss.ffffff",
			"HH:mm:ss.fffffff",
			"HH:mm:ssZ",
			"HH:mm:ss.fZ",
			"HH:mm:ss.ffZ",
			"HH:mm:ss.fffZ",
			"HH:mm:ss.ffffZ",
			"HH:mm:ss.fffffZ",
			"HH:mm:ss.ffffffZ",
			"HH:mm:ss.fffffffZ",
			"HH:mm:sszzzzzz",
			"HH:mm:ss.fzzzzzz",
			"HH:mm:ss.ffzzzzzz",
			"HH:mm:ss.fffzzzzzz",
			"HH:mm:ss.ffffzzzzzz",
			"HH:mm:ss.fffffzzzzzz",
			"HH:mm:ss.ffffffzzzzzz",
			"HH:mm:ss.fffffffzzzzzz",
			"yyyy-MM-ddTHH:mm:ss",
			"yyyy-MM-ddTHH:mm:ss.f",
			"yyyy-MM-ddTHH:mm:ss.ff",
			"yyyy-MM-ddTHH:mm:ss.fff",
			"yyyy-MM-ddTHH:mm:ss.ffff",
			"yyyy-MM-ddTHH:mm:ss.fffff",
			"yyyy-MM-ddTHH:mm:ss.ffffff",
			"yyyy-MM-ddTHH:mm:ss.fffffff",
			"yyyy-MM-ddTHH:mm:ssZ",
			"yyyy-MM-ddTHH:mm:ss.fZ",
			"yyyy-MM-ddTHH:mm:ss.ffZ",
			"yyyy-MM-ddTHH:mm:ss.fffZ",
			"yyyy-MM-ddTHH:mm:ss.ffffZ",
			"yyyy-MM-ddTHH:mm:ss.fffffZ",
			"yyyy-MM-ddTHH:mm:ss.ffffffZ",
			"yyyy-MM-ddTHH:mm:ss.fffffffZ",
			"yyyy-MM-ddTHH:mm:sszzzzzz",
			"yyyy-MM-ddTHH:mm:ss.fzzzzzz",
			"yyyy-MM-ddTHH:mm:ss.ffzzzzzz",
			"yyyy-MM-ddTHH:mm:ss.fffzzzzzz",
			"yyyy-MM-ddTHH:mm:ss.ffffzzzzzz",
			"yyyy-MM-ddTHH:mm:ss.fffffzzzzzz",
			"yyyy-MM-ddTHH:mm:ss.ffffffzzzzzz"
		};

		// Token: 0x0400226F RID: 8815
		private static readonly string[] s_allDateFormats = new string[]
		{
			"yyyy-MM-ddzzzzzz",
			"yyyy-MM-dd",
			"yyyy-MM-ddZ",
			"yyyy",
			"---dd",
			"---ddZ",
			"---ddzzzzzz",
			"--MM-dd",
			"--MM-ddZ",
			"--MM-ddzzzzzz",
			"--MM--",
			"--MM--Z",
			"--MM--zzzzzz",
			"yyyy-MM",
			"yyyy-MMZ",
			"yyyy-MMzzzzzz",
			"yyyyzzzzzz"
		};

		// Token: 0x04002270 RID: 8816
		private static readonly string[] s_allTimeFormats = new string[]
		{
			"HH:mm:ss.fffffffzzzzzz",
			"HH:mm:ss",
			"HH:mm:ss.f",
			"HH:mm:ss.ff",
			"HH:mm:ss.fff",
			"HH:mm:ss.ffff",
			"HH:mm:ss.fffff",
			"HH:mm:ss.ffffff",
			"HH:mm:ss.fffffff",
			"HH:mm:ssZ",
			"HH:mm:ss.fZ",
			"HH:mm:ss.ffZ",
			"HH:mm:ss.fffZ",
			"HH:mm:ss.ffffZ",
			"HH:mm:ss.fffffZ",
			"HH:mm:ss.ffffffZ",
			"HH:mm:ss.fffffffZ",
			"HH:mm:sszzzzzz",
			"HH:mm:ss.fzzzzzz",
			"HH:mm:ss.ffzzzzzz",
			"HH:mm:ss.fffzzzzzz",
			"HH:mm:ss.ffffzzzzzz",
			"HH:mm:ss.fffffzzzzzz",
			"HH:mm:ss.ffffffzzzzzz"
		};
	}
}
