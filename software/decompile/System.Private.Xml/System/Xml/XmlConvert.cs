using System;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x020000F0 RID: 240
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlConvert
	{
		// Token: 0x06000B79 RID: 2937 RVA: 0x0009BC96 File Offset: 0x0009A896
		[NullableContext(2)]
		[return: NotNullIfNotNull("name")]
		public static string EncodeName(string name)
		{
			return XmlConvert.EncodeName(name, true, false);
		}

		// Token: 0x06000B7A RID: 2938 RVA: 0x0009BCA0 File Offset: 0x0009A8A0
		[NullableContext(2)]
		[return: NotNullIfNotNull("name")]
		public static string EncodeNmToken(string name)
		{
			return XmlConvert.EncodeName(name, false, false);
		}

		// Token: 0x06000B7B RID: 2939 RVA: 0x0009BCAA File Offset: 0x0009A8AA
		[NullableContext(2)]
		[return: NotNullIfNotNull("name")]
		public static string EncodeLocalName(string name)
		{
			return XmlConvert.EncodeName(name, true, true);
		}

		// Token: 0x06000B7C RID: 2940 RVA: 0x0009BCB4 File Offset: 0x0009A8B4
		[NullableContext(2)]
		[return: NotNullIfNotNull("name")]
		public static string DecodeName(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return name;
			}
			StringBuilder stringBuilder = null;
			int length = name.Length;
			int num = 0;
			int num2 = name.IndexOf('_');
			if (num2 < 0)
			{
				return name;
			}
			if (XmlConvert.s_decodeCharPattern == null)
			{
				XmlConvert.s_decodeCharPattern = new Regex("_[Xx]([0-9a-fA-F]{4}|[0-9a-fA-F]{8})_");
			}
			MatchCollection matchCollection = XmlConvert.s_decodeCharPattern.Matches(name, num2);
			IEnumerator enumerator = matchCollection.GetEnumerator();
			int num3 = -1;
			if (enumerator != null && enumerator.MoveNext())
			{
				Match match = (Match)enumerator.Current;
				num3 = match.Index;
			}
			for (int i = 0; i < length - 7 + 1; i++)
			{
				if (i == num3)
				{
					if (enumerator.MoveNext())
					{
						Match match2 = (Match)enumerator.Current;
						num3 = match2.Index;
					}
					if (stringBuilder == null)
					{
						stringBuilder = new StringBuilder(length + 20);
					}
					stringBuilder.Append(name, num, i - num);
					if (name[i + 6] != '_')
					{
						int num4 = XmlConvert.FromHex(name[i + 2]) * 268435456 + XmlConvert.FromHex(name[i + 3]) * 16777216 + XmlConvert.FromHex(name[i + 4]) * 1048576 + XmlConvert.FromHex(name[i + 5]) * 65536 + XmlConvert.FromHex(name[i + 6]) * 4096 + XmlConvert.FromHex(name[i + 7]) * 256 + XmlConvert.FromHex(name[i + 8]) * 16 + XmlConvert.FromHex(name[i + 9]);
						if (num4 >= 65536)
						{
							if (num4 <= 1114111)
							{
								num = i + 7 + 4;
								char value;
								char value2;
								XmlCharType.SplitSurrogateChar(num4, out value, out value2);
								stringBuilder.Append(value2);
								stringBuilder.Append(value);
							}
						}
						else
						{
							num = i + 7 + 4;
							stringBuilder.Append((char)num4);
						}
						i += 10;
					}
					else
					{
						num = i + 7;
						stringBuilder.Append((char)(XmlConvert.FromHex(name[i + 2]) * 4096 + XmlConvert.FromHex(name[i + 3]) * 256 + XmlConvert.FromHex(name[i + 4]) * 16 + XmlConvert.FromHex(name[i + 5])));
						i += 6;
					}
				}
			}
			if (num == 0)
			{
				return name;
			}
			if (num < length)
			{
				stringBuilder.Append(name, num, length - num);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x0009BF2C File Offset: 0x0009AB2C
		[return: NotNullIfNotNull("name")]
		private static string EncodeName(string name, bool first, bool local)
		{
			if (string.IsNullOrEmpty(name))
			{
				return name;
			}
			StringBuilder stringBuilder = null;
			int length = name.Length;
			int num = 0;
			int i = 0;
			int num2 = name.IndexOf('_');
			IEnumerator enumerator = null;
			if (num2 >= 0)
			{
				if (XmlConvert.s_encodeCharPattern == null)
				{
					XmlConvert.s_encodeCharPattern = new Regex("(?<=_)[Xx]([0-9a-fA-F]{4}|[0-9a-fA-F]{8})_");
				}
				MatchCollection matchCollection = XmlConvert.s_encodeCharPattern.Matches(name, num2);
				enumerator = matchCollection.GetEnumerator();
			}
			int num3 = -1;
			if (enumerator != null && enumerator.MoveNext())
			{
				Match match = (Match)enumerator.Current;
				num3 = match.Index - 1;
			}
			if (first && ((!XmlConvert.s_xmlCharType.IsStartNCNameCharXml4e(name[0]) && (local || (!local && name[0] != ':'))) || num3 == 0))
			{
				if (stringBuilder == null)
				{
					stringBuilder = new StringBuilder(length + 20);
				}
				stringBuilder.Append("_x");
				if (length > 1 && XmlCharType.IsHighSurrogate((int)name[0]) && XmlCharType.IsLowSurrogate((int)name[1]))
				{
					int highChar = (int)name[0];
					int lowChar = (int)name[1];
					stringBuilder.Append(XmlCharType.CombineSurrogateChar(lowChar, highChar).ToString("X8", CultureInfo.InvariantCulture));
					i++;
					num = 2;
				}
				else
				{
					stringBuilder.Append(((int)name[0]).ToString("X4", CultureInfo.InvariantCulture));
					num = 1;
				}
				stringBuilder.Append('_');
				i++;
				if (num3 == 0 && enumerator.MoveNext())
				{
					Match match2 = (Match)enumerator.Current;
					num3 = match2.Index - 1;
				}
			}
			while (i < length)
			{
				if ((local && !XmlConvert.s_xmlCharType.IsNCNameCharXml4e(name[i])) || (!local && !XmlConvert.s_xmlCharType.IsNameCharXml4e(name[i])) || num3 == i)
				{
					if (stringBuilder == null)
					{
						stringBuilder = new StringBuilder(length + 20);
					}
					if (num3 == i && enumerator.MoveNext())
					{
						Match match3 = (Match)enumerator.Current;
						num3 = match3.Index - 1;
					}
					stringBuilder.Append(name, num, i - num);
					stringBuilder.Append("_x");
					if (length > i + 1 && XmlCharType.IsHighSurrogate((int)name[i]) && XmlCharType.IsLowSurrogate((int)name[i + 1]))
					{
						int highChar2 = (int)name[i];
						int lowChar2 = (int)name[i + 1];
						stringBuilder.Append(XmlCharType.CombineSurrogateChar(lowChar2, highChar2).ToString("X8", CultureInfo.InvariantCulture));
						num = i + 2;
						i++;
					}
					else
					{
						stringBuilder.Append(((int)name[i]).ToString("X4", CultureInfo.InvariantCulture));
						num = i + 1;
					}
					stringBuilder.Append('_');
				}
				i++;
			}
			if (num == 0)
			{
				return name;
			}
			if (num < length)
			{
				stringBuilder.Append(name, num, length - num);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x0009C203 File Offset: 0x0009AE03
		private static int FromHex(char digit)
		{
			return HexConverter.FromChar((int)digit);
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x0009C20B File Offset: 0x0009AE0B
		internal static byte[] FromBinHexString(string s)
		{
			return XmlConvert.FromBinHexString(s, true);
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x0009C214 File Offset: 0x0009AE14
		internal static byte[] FromBinHexString(string s, bool allowOddCount)
		{
			if (s == null)
			{
				throw new ArgumentNullException("s");
			}
			return BinHexDecoder.Decode(s.ToCharArray(), allowOddCount);
		}

		// Token: 0x06000B81 RID: 2945 RVA: 0x0009C230 File Offset: 0x0009AE30
		internal static string ToBinHexString(byte[] inArray)
		{
			if (inArray == null)
			{
				throw new ArgumentNullException("inArray");
			}
			return BinHexEncoder.Encode(inArray, 0, inArray.Length);
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x0009C24C File Offset: 0x0009AE4C
		public static string VerifyName(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Length == 0)
			{
				throw new ArgumentNullException("name", SR.Xml_EmptyName);
			}
			int num = ValidateNames.ParseNameNoNamespaces(name, 0);
			if (num != name.Length)
			{
				throw XmlConvert.CreateInvalidNameCharException(name, num, ExceptionType.XmlException);
			}
			return name;
		}

		// Token: 0x06000B83 RID: 2947 RVA: 0x0009C29C File Offset: 0x0009AE9C
		internal static Exception TryVerifyName(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return new XmlException(SR.Xml_EmptyName, string.Empty);
			}
			int num = ValidateNames.ParseNameNoNamespaces(name, 0);
			if (num != name.Length)
			{
				return new XmlException((num == 0) ? SR.Xml_BadStartNameChar : SR.Xml_BadNameChar, XmlException.BuildCharExceptionArgs(name, num));
			}
			return null;
		}

		// Token: 0x06000B84 RID: 2948 RVA: 0x0009C2F0 File Offset: 0x0009AEF0
		internal static string VerifyQName(string name, ExceptionType exceptionType)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			int num = -1;
			int num2 = ValidateNames.ParseQName(name, 0, out num);
			if (num2 != name.Length)
			{
				throw XmlConvert.CreateException(SR.Xml_BadNameChar, XmlException.BuildCharExceptionArgs(name, num2), exceptionType, 0, num2 + 1);
			}
			return name;
		}

		// Token: 0x06000B85 RID: 2949 RVA: 0x0009C33D File Offset: 0x0009AF3D
		public static string VerifyNCName(string name)
		{
			return XmlConvert.VerifyNCName(name, ExceptionType.XmlException);
		}

		// Token: 0x06000B86 RID: 2950 RVA: 0x0009C348 File Offset: 0x0009AF48
		internal static string VerifyNCName(string name, ExceptionType exceptionType)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Length == 0)
			{
				throw new ArgumentNullException("name", SR.Xml_EmptyLocalName);
			}
			int num = ValidateNames.ParseNCName(name, 0);
			if (num != name.Length)
			{
				throw XmlConvert.CreateInvalidNameCharException(name, num, exceptionType);
			}
			return name;
		}

		// Token: 0x06000B87 RID: 2951 RVA: 0x0009C398 File Offset: 0x0009AF98
		internal static Exception TryVerifyNCName(string name)
		{
			int num = ValidateNames.ParseNCName(name);
			if (num == 0 || num != name.Length)
			{
				return ValidateNames.GetInvalidNameException(name, 0, num);
			}
			return null;
		}

		// Token: 0x06000B88 RID: 2952 RVA: 0x0009C3C4 File Offset: 0x0009AFC4
		[NullableContext(2)]
		[return: NotNullIfNotNull("token")]
		public static string VerifyTOKEN(string token)
		{
			if (string.IsNullOrEmpty(token))
			{
				return token;
			}
			if (token[0] == ' ' || token[token.Length - 1] == ' ' || token.IndexOfAny(XmlConvert.crt) != -1 || token.IndexOf("  ", StringComparison.Ordinal) != -1)
			{
				throw new XmlException(SR.Sch_NotTokenString, token);
			}
			return token;
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x0009C424 File Offset: 0x0009B024
		internal static Exception TryVerifyTOKEN(string token)
		{
			if (token == null || token.Length == 0)
			{
				return null;
			}
			if (token[0] == ' ' || token[token.Length - 1] == ' ' || token.IndexOfAny(XmlConvert.crt) != -1 || token.IndexOf("  ", StringComparison.Ordinal) != -1)
			{
				return new XmlException(SR.Sch_NotTokenString, token);
			}
			return null;
		}

		// Token: 0x06000B8A RID: 2954 RVA: 0x0009C485 File Offset: 0x0009B085
		public static string VerifyNMTOKEN(string name)
		{
			return XmlConvert.VerifyNMTOKEN(name, ExceptionType.XmlException);
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x0009C490 File Offset: 0x0009B090
		internal static string VerifyNMTOKEN(string name, ExceptionType exceptionType)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Length == 0)
			{
				throw XmlConvert.CreateException(SR.Xml_InvalidNmToken, name, exceptionType);
			}
			int num = ValidateNames.ParseNmtokenNoNamespaces(name, 0);
			if (num != name.Length)
			{
				throw XmlConvert.CreateException(SR.Xml_BadNameChar, XmlException.BuildCharExceptionArgs(name, num), exceptionType, 0, num + 1);
			}
			return name;
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x0009C4EC File Offset: 0x0009B0EC
		internal static Exception TryVerifyNMTOKEN(string name)
		{
			if (name == null || name.Length == 0)
			{
				return new XmlException(SR.Xml_EmptyName, string.Empty);
			}
			int num = ValidateNames.ParseNmtokenNoNamespaces(name, 0);
			if (num != name.Length)
			{
				return new XmlException(SR.Xml_BadNameChar, XmlException.BuildCharExceptionArgs(name, num));
			}
			return null;
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x0009C538 File Offset: 0x0009B138
		internal static Exception TryVerifyNormalizedString(string str)
		{
			if (str.IndexOfAny(XmlConvert.crt) != -1)
			{
				return new XmlSchemaException(SR.Sch_NotNormalizedString, str);
			}
			return null;
		}

		// Token: 0x06000B8E RID: 2958 RVA: 0x0009C555 File Offset: 0x0009B155
		public static string VerifyXmlChars(string content)
		{
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			XmlConvert.VerifyCharData(content, ExceptionType.XmlException);
			return content;
		}

		// Token: 0x06000B8F RID: 2959 RVA: 0x0009C570 File Offset: 0x0009B170
		public static string VerifyPublicId(string publicId)
		{
			if (publicId == null)
			{
				throw new ArgumentNullException("publicId");
			}
			int num = XmlConvert.s_xmlCharType.IsPublicId(publicId);
			if (num != -1)
			{
				throw XmlConvert.CreateInvalidCharException(publicId, num, ExceptionType.XmlException);
			}
			return publicId;
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x0009C5A8 File Offset: 0x0009B1A8
		public static string VerifyWhitespace(string content)
		{
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			int num = XmlConvert.s_xmlCharType.IsOnlyWhitespaceWithPos(content);
			if (num != -1)
			{
				throw new XmlException(SR.Xml_InvalidWhitespaceCharacter, XmlException.BuildCharExceptionArgs(content, num), 0, num + 1);
			}
			return content;
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x0009C5EA File Offset: 0x0009B1EA
		public static bool IsStartNCNameChar(char ch)
		{
			return XmlConvert.s_xmlCharType.IsStartNCNameSingleChar(ch);
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x0009C5F7 File Offset: 0x0009B1F7
		public static bool IsNCNameChar(char ch)
		{
			return XmlConvert.s_xmlCharType.IsNCNameSingleChar(ch);
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x0009C604 File Offset: 0x0009B204
		public static bool IsXmlChar(char ch)
		{
			return XmlConvert.s_xmlCharType.IsCharData(ch);
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x0009C611 File Offset: 0x0009B211
		public static bool IsXmlSurrogatePair(char lowChar, char highChar)
		{
			return XmlCharType.IsHighSurrogate((int)highChar) && XmlCharType.IsLowSurrogate((int)lowChar);
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x0009C623 File Offset: 0x0009B223
		public static bool IsPublicIdChar(char ch)
		{
			return XmlConvert.s_xmlCharType.IsPubidChar(ch);
		}

		// Token: 0x06000B96 RID: 2966 RVA: 0x0009C630 File Offset: 0x0009B230
		public static bool IsWhitespaceChar(char ch)
		{
			return XmlConvert.s_xmlCharType.IsWhiteSpace(ch);
		}

		// Token: 0x06000B97 RID: 2967 RVA: 0x00074D03 File Offset: 0x00073903
		public static string ToString(bool value)
		{
			if (!value)
			{
				return "false";
			}
			return "true";
		}

		// Token: 0x06000B98 RID: 2968 RVA: 0x0009C63D File Offset: 0x0009B23D
		public static string ToString(char value)
		{
			return value.ToString();
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x0009C646 File Offset: 0x0009B246
		public static string ToString(decimal value)
		{
			return value.ToString(null, NumberFormatInfo.InvariantInfo);
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x0009C655 File Offset: 0x0009B255
		[CLSCompliant(false)]
		public static string ToString(sbyte value)
		{
			return value.ToString(null, XmlConvert.s_invariantCultureInfo);
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x0009C664 File Offset: 0x0009B264
		public static string ToString(short value)
		{
			return value.ToString(null, XmlConvert.s_invariantCultureInfo);
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x0009C673 File Offset: 0x0009B273
		public static string ToString(int value)
		{
			return value.ToString(null, XmlConvert.s_invariantCultureInfo);
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x0009C682 File Offset: 0x0009B282
		public static string ToString(long value)
		{
			return value.ToString(null, XmlConvert.s_invariantCultureInfo);
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x0009C691 File Offset: 0x0009B291
		public static string ToString(byte value)
		{
			return value.ToString(null, XmlConvert.s_invariantCultureInfo);
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x0009C6A0 File Offset: 0x0009B2A0
		[CLSCompliant(false)]
		public static string ToString(ushort value)
		{
			return value.ToString(null, XmlConvert.s_invariantCultureInfo);
		}

		// Token: 0x06000BA0 RID: 2976 RVA: 0x0009C6AF File Offset: 0x0009B2AF
		[CLSCompliant(false)]
		public static string ToString(uint value)
		{
			return value.ToString(null, XmlConvert.s_invariantCultureInfo);
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x0009C6BE File Offset: 0x0009B2BE
		[CLSCompliant(false)]
		public static string ToString(ulong value)
		{
			return value.ToString(null, XmlConvert.s_invariantCultureInfo);
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x0009C6CD File Offset: 0x0009B2CD
		public static string ToString(float value)
		{
			if (float.IsNegativeInfinity(value))
			{
				return "-INF";
			}
			if (float.IsPositiveInfinity(value))
			{
				return "INF";
			}
			if (XmlConvert.IsNegativeZero((double)value))
			{
				return "-0";
			}
			return value.ToString("R", NumberFormatInfo.InvariantInfo);
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x0009C70B File Offset: 0x0009B30B
		public static string ToString(double value)
		{
			if (double.IsNegativeInfinity(value))
			{
				return "-INF";
			}
			if (double.IsPositiveInfinity(value))
			{
				return "INF";
			}
			if (XmlConvert.IsNegativeZero(value))
			{
				return "-0";
			}
			return value.ToString("R", NumberFormatInfo.InvariantInfo);
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x0009C748 File Offset: 0x0009B348
		public static string ToString(TimeSpan value)
		{
			return new XsdDuration(value).ToString();
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x0009C769 File Offset: 0x0009B369
		[Obsolete("Use XmlConvert.ToString() that takes in XmlDateTimeSerializationMode")]
		public static string ToString(DateTime value)
		{
			return XmlConvert.ToString(value, "yyyy-MM-ddTHH:mm:ss.fffffffzzzzzz");
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x0009C776 File Offset: 0x0009B376
		public static string ToString(DateTime value, string format)
		{
			return value.ToString(format, DateTimeFormatInfo.InvariantInfo);
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x0009C788 File Offset: 0x0009B388
		public static string ToString(DateTime value, XmlDateTimeSerializationMode dateTimeOption)
		{
			switch (dateTimeOption)
			{
			case XmlDateTimeSerializationMode.Local:
				value = XmlConvert.SwitchToLocalTime(value);
				break;
			case XmlDateTimeSerializationMode.Utc:
				value = XmlConvert.SwitchToUtcTime(value);
				break;
			case XmlDateTimeSerializationMode.Unspecified:
				value = new DateTime(value.Ticks, DateTimeKind.Unspecified);
				break;
			case XmlDateTimeSerializationMode.RoundtripKind:
				break;
			default:
				throw new ArgumentException(SR.Format(SR.Sch_InvalidDateTimeOption, dateTimeOption, "dateTimeOption"));
			}
			XsdDateTime xsdDateTime = new XsdDateTime(value, XsdDateTimeFlags.DateTime);
			return xsdDateTime.ToString();
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x0009C804 File Offset: 0x0009B404
		public static string ToString(DateTimeOffset value)
		{
			XsdDateTime xsdDateTime = new XsdDateTime(value);
			return xsdDateTime.ToString();
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x0009C826 File Offset: 0x0009B426
		public static string ToString(DateTimeOffset value, string format)
		{
			return value.ToString(format, DateTimeFormatInfo.InvariantInfo);
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x0009C835 File Offset: 0x0009B435
		public static string ToString(Guid value)
		{
			return value.ToString();
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x0009C844 File Offset: 0x0009B444
		public static bool ToBoolean(string s)
		{
			s = XmlConvert.TrimString(s);
			if (s == "1" || s == "true")
			{
				return true;
			}
			if (s == "0" || s == "false")
			{
				return false;
			}
			throw new FormatException(SR.Format(SR.XmlConvert_BadFormat, s, "Boolean"));
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x0009C8A8 File Offset: 0x0009B4A8
		internal static Exception TryToBoolean(string s, out bool result)
		{
			s = XmlConvert.TrimString(s);
			if (s == "0" || s == "false")
			{
				result = false;
				return null;
			}
			if (s == "1" || s == "true")
			{
				result = true;
				return null;
			}
			result = false;
			return new FormatException(SR.Format(SR.XmlConvert_BadFormat, s, "Boolean"));
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x0009C913 File Offset: 0x0009B513
		public static char ToChar(string s)
		{
			if (s == null)
			{
				throw new ArgumentNullException("s");
			}
			if (s.Length != 1)
			{
				throw new FormatException(SR.XmlConvert_NotOneCharString);
			}
			return s[0];
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x0009C93E File Offset: 0x0009B53E
		internal static Exception TryToChar(string s, out char result)
		{
			if (!char.TryParse(s, out result))
			{
				return new FormatException(SR.Format(SR.XmlConvert_BadFormat, s, "Char"));
			}
			return null;
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x0009C960 File Offset: 0x0009B560
		public static decimal ToDecimal(string s)
		{
			return decimal.Parse(s, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, NumberFormatInfo.InvariantInfo);
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x0009C96F File Offset: 0x0009B56F
		internal static Exception TryToDecimal(string s, out decimal result)
		{
			if (!decimal.TryParse(s, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, NumberFormatInfo.InvariantInfo, out result))
			{
				return new FormatException(SR.Format(SR.XmlConvert_BadFormat, s, "Decimal"));
			}
			return null;
		}

		// Token: 0x06000BB1 RID: 2993 RVA: 0x0009C998 File Offset: 0x0009B598
		internal static decimal ToInteger(string s)
		{
			return decimal.Parse(s, NumberStyles.Integer, NumberFormatInfo.InvariantInfo);
		}

		// Token: 0x06000BB2 RID: 2994 RVA: 0x0009C9A6 File Offset: 0x0009B5A6
		internal static Exception TryToInteger(string s, out decimal result)
		{
			if (!decimal.TryParse(s, NumberStyles.Integer, NumberFormatInfo.InvariantInfo, out result))
			{
				return new FormatException(SR.Format(SR.XmlConvert_BadFormat, s, "Integer"));
			}
			return null;
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x0009C9CE File Offset: 0x0009B5CE
		[CLSCompliant(false)]
		public static sbyte ToSByte(string s)
		{
			return sbyte.Parse(s, NumberStyles.Integer, NumberFormatInfo.InvariantInfo);
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x0009C9DC File Offset: 0x0009B5DC
		internal static Exception TryToSByte(string s, out sbyte result)
		{
			if (!sbyte.TryParse(s, NumberStyles.Integer, NumberFormatInfo.InvariantInfo, out result))
			{
				return new FormatException(SR.Format(SR.XmlConvert_BadFormat, s, "SByte"));
			}
			return null;
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x0009CA04 File Offset: 0x0009B604
		public static short ToInt16(string s)
		{
			return short.Parse(s, NumberStyles.Integer, NumberFormatInfo.InvariantInfo);
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x0009CA12 File Offset: 0x0009B612
		internal static Exception TryToInt16(string s, out short result)
		{
			if (!short.TryParse(s, NumberStyles.Integer, NumberFormatInfo.InvariantInfo, out result))
			{
				return new FormatException(SR.Format(SR.XmlConvert_BadFormat, s, "Int16"));
			}
			return null;
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x0009CA3A File Offset: 0x0009B63A
		public static int ToInt32(string s)
		{
			return int.Parse(s, NumberStyles.Integer, NumberFormatInfo.InvariantInfo);
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x0009CA48 File Offset: 0x0009B648
		internal static Exception TryToInt32(string s, out int result)
		{
			if (!int.TryParse(s, NumberStyles.Integer, NumberFormatInfo.InvariantInfo, out result))
			{
				return new FormatException(SR.Format(SR.XmlConvert_BadFormat, s, "Int32"));
			}
			return null;
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x0009CA70 File Offset: 0x0009B670
		public static long ToInt64(string s)
		{
			return long.Parse(s, NumberStyles.Integer, NumberFormatInfo.InvariantInfo);
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x0009CA7E File Offset: 0x0009B67E
		internal static Exception TryToInt64(string s, out long result)
		{
			if (!long.TryParse(s, NumberStyles.Integer, NumberFormatInfo.InvariantInfo, out result))
			{
				return new FormatException(SR.Format(SR.XmlConvert_BadFormat, s, "Int64"));
			}
			return null;
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x0009CAA6 File Offset: 0x0009B6A6
		public static byte ToByte(string s)
		{
			return byte.Parse(s, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite, NumberFormatInfo.InvariantInfo);
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x0009CAB4 File Offset: 0x0009B6B4
		internal static Exception TryToByte(string s, out byte result)
		{
			if (!byte.TryParse(s, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite, NumberFormatInfo.InvariantInfo, out result))
			{
				return new FormatException(SR.Format(SR.XmlConvert_BadFormat, s, "Byte"));
			}
			return null;
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x0009CADC File Offset: 0x0009B6DC
		[CLSCompliant(false)]
		public static ushort ToUInt16(string s)
		{
			return ushort.Parse(s, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite, NumberFormatInfo.InvariantInfo);
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x0009CAEA File Offset: 0x0009B6EA
		internal static Exception TryToUInt16(string s, out ushort result)
		{
			if (!ushort.TryParse(s, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite, NumberFormatInfo.InvariantInfo, out result))
			{
				return new FormatException(SR.Format(SR.XmlConvert_BadFormat, s, "UInt16"));
			}
			return null;
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x0009CB12 File Offset: 0x0009B712
		[CLSCompliant(false)]
		public static uint ToUInt32(string s)
		{
			return uint.Parse(s, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite, NumberFormatInfo.InvariantInfo);
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x0009CB20 File Offset: 0x0009B720
		internal static Exception TryToUInt32(string s, out uint result)
		{
			if (!uint.TryParse(s, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite, NumberFormatInfo.InvariantInfo, out result))
			{
				return new FormatException(SR.Format(SR.XmlConvert_BadFormat, s, "UInt32"));
			}
			return null;
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x0009CB48 File Offset: 0x0009B748
		[CLSCompliant(false)]
		public static ulong ToUInt64(string s)
		{
			return ulong.Parse(s, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite, NumberFormatInfo.InvariantInfo);
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x0009CB56 File Offset: 0x0009B756
		internal static Exception TryToUInt64(string s, out ulong result)
		{
			if (!ulong.TryParse(s, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite, NumberFormatInfo.InvariantInfo, out result))
			{
				return new FormatException(SR.Format(SR.XmlConvert_BadFormat, s, "UInt64"));
			}
			return null;
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x0009CB80 File Offset: 0x0009B780
		public static float ToSingle(string s)
		{
			s = XmlConvert.TrimString(s);
			if (s == "-INF")
			{
				return float.NegativeInfinity;
			}
			if (s == "INF")
			{
				return float.PositiveInfinity;
			}
			float num = float.Parse(s, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent, NumberFormatInfo.InvariantInfo);
			if (num == 0f && s[0] == '-')
			{
				return --0f;
			}
			return num;
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x0009CBE8 File Offset: 0x0009B7E8
		internal static Exception TryToSingle(string s, out float result)
		{
			s = XmlConvert.TrimString(s);
			if (s == "-INF")
			{
				result = float.NegativeInfinity;
				return null;
			}
			if (s == "INF")
			{
				result = float.PositiveInfinity;
				return null;
			}
			if (!float.TryParse(s, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent, NumberFormatInfo.InvariantInfo, out result))
			{
				return new FormatException(SR.Format(SR.XmlConvert_BadFormat, s, "Single"));
			}
			if (result == 0f && s[0] == '-')
			{
				result = --0f;
			}
			return null;
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x0009CC70 File Offset: 0x0009B870
		public static double ToDouble(string s)
		{
			s = XmlConvert.TrimString(s);
			if (s == "-INF")
			{
				return double.NegativeInfinity;
			}
			if (s == "INF")
			{
				return double.PositiveInfinity;
			}
			double num = double.Parse(s, NumberStyles.Float, NumberFormatInfo.InvariantInfo);
			if (num == 0.0 && s[0] == '-')
			{
				return --0.0;
			}
			return num;
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x0009CCE8 File Offset: 0x0009B8E8
		internal static Exception TryToDouble(string s, out double result)
		{
			s = XmlConvert.TrimString(s);
			if (s == "-INF")
			{
				result = double.NegativeInfinity;
				return null;
			}
			if (s == "INF")
			{
				result = double.PositiveInfinity;
				return null;
			}
			if (!double.TryParse(s, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent, NumberFormatInfo.InvariantInfo, out result))
			{
				return new FormatException(SR.Format(SR.XmlConvert_BadFormat, s, "Double"));
			}
			if (result == 0.0 && s[0] == '-')
			{
				result = --0.0;
			}
			return null;
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x0009CD80 File Offset: 0x0009B980
		internal static double ToXPathDouble(object o)
		{
			string text = o as string;
			if (text != null)
			{
				text = XmlConvert.TrimString(text);
				double result;
				if (text.Length != 0 && text[0] != '+' && double.TryParse(text, NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, NumberFormatInfo.InvariantInfo, out result))
				{
					return result;
				}
				return double.NaN;
			}
			else
			{
				if (o is double)
				{
					return (double)o;
				}
				if (!(o is bool))
				{
					try
					{
						return Convert.ToDouble(o, NumberFormatInfo.InvariantInfo);
					}
					catch (FormatException)
					{
					}
					catch (OverflowException)
					{
					}
					catch (ArgumentNullException)
					{
					}
					return double.NaN;
				}
				if (!(bool)o)
				{
					return 0.0;
				}
				return 1.0;
			}
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x0009CE54 File Offset: 0x0009BA54
		internal static string ToXPathString(object value)
		{
			string text = value as string;
			if (text != null)
			{
				return text;
			}
			if (value is double)
			{
				return ((double)value).ToString("R", NumberFormatInfo.InvariantInfo);
			}
			if (!(value is bool))
			{
				return Convert.ToString(value, NumberFormatInfo.InvariantInfo);
			}
			if (!(bool)value)
			{
				return "false";
			}
			return "true";
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x0009CEB8 File Offset: 0x0009BAB8
		internal static double XPathRound(double value)
		{
			double num = Math.Round(value);
			if (value - num != 0.5)
			{
				return num;
			}
			return num + 1.0;
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x0009CEE8 File Offset: 0x0009BAE8
		public static TimeSpan ToTimeSpan(string s)
		{
			XsdDuration xsdDuration;
			try
			{
				xsdDuration = new XsdDuration(s);
			}
			catch (Exception)
			{
				throw new FormatException(SR.Format(SR.XmlConvert_BadFormat, s, "TimeSpan"));
			}
			return xsdDuration.ToTimeSpan();
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x0009CF30 File Offset: 0x0009BB30
		internal static Exception TryToTimeSpan(string s, out TimeSpan result)
		{
			XsdDuration xsdDuration;
			Exception ex = XsdDuration.TryParse(s, out xsdDuration);
			if (ex != null)
			{
				result = TimeSpan.MinValue;
				return ex;
			}
			return xsdDuration.TryToTimeSpan(out result);
		}

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x06000BCC RID: 3020 RVA: 0x0009CF5E File Offset: 0x0009BB5E
		private static string[] AllDateTimeFormats
		{
			get
			{
				if (XmlConvert.s_allDateTimeFormats == null)
				{
					XmlConvert.CreateAllDateTimeFormats();
				}
				return XmlConvert.s_allDateTimeFormats;
			}
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x0009CF78 File Offset: 0x0009BB78
		private static void CreateAllDateTimeFormats()
		{
			if (XmlConvert.s_allDateTimeFormats == null)
			{
				XmlConvert.s_allDateTimeFormats = new string[]
				{
					"yyyy-MM-ddTHH:mm:ss.FFFFFFFzzzzzz",
					"yyyy-MM-ddTHH:mm:ss.FFFFFFF",
					"yyyy-MM-ddTHH:mm:ss.FFFFFFFZ",
					"HH:mm:ss.FFFFFFF",
					"HH:mm:ss.FFFFFFFZ",
					"HH:mm:ss.FFFFFFFzzzzzz",
					"yyyy-MM-dd",
					"yyyy-MM-ddZ",
					"yyyy-MM-ddzzzzzz",
					"yyyy-MM",
					"yyyy-MMZ",
					"yyyy-MMzzzzzz",
					"yyyy",
					"yyyyZ",
					"yyyyzzzzzz",
					"--MM-dd",
					"--MM-ddZ",
					"--MM-ddzzzzzz",
					"---dd",
					"---ddZ",
					"---ddzzzzzz",
					"--MM--",
					"--MM--Z",
					"--MM--zzzzzz"
				};
			}
		}

		// Token: 0x06000BCE RID: 3022 RVA: 0x0009D06E File Offset: 0x0009BC6E
		[Obsolete("Use XmlConvert.ToDateTime() that takes in XmlDateTimeSerializationMode")]
		public static DateTime ToDateTime(string s)
		{
			return XmlConvert.ToDateTime(s, XmlConvert.AllDateTimeFormats);
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x0009D07B File Offset: 0x0009BC7B
		public static DateTime ToDateTime(string s, string format)
		{
			return DateTime.ParseExact(s, format, DateTimeFormatInfo.InvariantInfo, DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite);
		}

		// Token: 0x06000BD0 RID: 3024 RVA: 0x0009D08A File Offset: 0x0009BC8A
		public static DateTime ToDateTime(string s, string[] formats)
		{
			return DateTime.ParseExact(s, formats, DateTimeFormatInfo.InvariantInfo, DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite);
		}

		// Token: 0x06000BD1 RID: 3025 RVA: 0x0009D09C File Offset: 0x0009BC9C
		public static DateTime ToDateTime(string s, XmlDateTimeSerializationMode dateTimeOption)
		{
			XsdDateTime xdt = new XsdDateTime(s, XsdDateTimeFlags.AllXsd);
			DateTime dateTime = xdt;
			switch (dateTimeOption)
			{
			case XmlDateTimeSerializationMode.Local:
				dateTime = XmlConvert.SwitchToLocalTime(dateTime);
				break;
			case XmlDateTimeSerializationMode.Utc:
				dateTime = XmlConvert.SwitchToUtcTime(dateTime);
				break;
			case XmlDateTimeSerializationMode.Unspecified:
				dateTime = new DateTime(dateTime.Ticks, DateTimeKind.Unspecified);
				break;
			case XmlDateTimeSerializationMode.RoundtripKind:
				break;
			default:
				throw new ArgumentException(SR.Format(SR.Sch_InvalidDateTimeOption, dateTimeOption, "dateTimeOption"));
			}
			return dateTime;
		}

		// Token: 0x06000BD2 RID: 3026 RVA: 0x0009D114 File Offset: 0x0009BD14
		public static DateTimeOffset ToDateTimeOffset(string s)
		{
			if (s == null)
			{
				throw new ArgumentNullException("s");
			}
			XsdDateTime xdt = new XsdDateTime(s, XsdDateTimeFlags.AllXsd);
			return xdt;
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x0009D144 File Offset: 0x0009BD44
		public static DateTimeOffset ToDateTimeOffset(string s, string format)
		{
			if (s == null)
			{
				throw new ArgumentNullException("s");
			}
			return DateTimeOffset.ParseExact(s, format, DateTimeFormatInfo.InvariantInfo, DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite);
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x0009D161 File Offset: 0x0009BD61
		public static DateTimeOffset ToDateTimeOffset(string s, string[] formats)
		{
			if (s == null)
			{
				throw new ArgumentNullException("s");
			}
			return DateTimeOffset.ParseExact(s, formats, DateTimeFormatInfo.InvariantInfo, DateTimeStyles.AllowLeadingWhite | DateTimeStyles.AllowTrailingWhite);
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x0009D17E File Offset: 0x0009BD7E
		public static Guid ToGuid(string s)
		{
			return new Guid(s);
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x0009D188 File Offset: 0x0009BD88
		internal static Exception TryToGuid(string s, out Guid result)
		{
			Exception result2 = null;
			result = Guid.Empty;
			try
			{
				result = new Guid(s);
			}
			catch (ArgumentException)
			{
				result2 = new FormatException(SR.Format(SR.XmlConvert_BadFormat, s, "Guid"));
			}
			catch (FormatException)
			{
				result2 = new FormatException(SR.Format(SR.XmlConvert_BadFormat, s, "Guid"));
			}
			return result2;
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x0009D200 File Offset: 0x0009BE00
		private static DateTime SwitchToLocalTime(DateTime value)
		{
			DateTime result;
			switch (value.Kind)
			{
			case DateTimeKind.Unspecified:
				result = new DateTime(value.Ticks, DateTimeKind.Local);
				break;
			case DateTimeKind.Utc:
				result = value.ToLocalTime();
				break;
			case DateTimeKind.Local:
				result = value;
				break;
			default:
				result = value;
				break;
			}
			return result;
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x0009D24C File Offset: 0x0009BE4C
		private static DateTime SwitchToUtcTime(DateTime value)
		{
			DateTime result;
			switch (value.Kind)
			{
			case DateTimeKind.Unspecified:
				result = new DateTime(value.Ticks, DateTimeKind.Utc);
				break;
			case DateTimeKind.Utc:
				result = value;
				break;
			case DateTimeKind.Local:
				result = value.ToUniversalTime();
				break;
			default:
				result = value;
				break;
			}
			return result;
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x0009D298 File Offset: 0x0009BE98
		internal static Uri ToUri(string s)
		{
			if (!string.IsNullOrEmpty(s))
			{
				s = XmlConvert.TrimString(s);
				if (s.Length == 0 || s.IndexOf("##", StringComparison.Ordinal) != -1)
				{
					throw new FormatException(SR.Format(SR.XmlConvert_BadFormat, s, "Uri"));
				}
			}
			Uri result;
			if (!Uri.TryCreate(s, UriKind.RelativeOrAbsolute, out result))
			{
				throw new FormatException(SR.Format(SR.XmlConvert_BadFormat, s, "Uri"));
			}
			return result;
		}

		// Token: 0x06000BDA RID: 3034 RVA: 0x0009D304 File Offset: 0x0009BF04
		internal static Exception TryToUri(string s, out Uri result)
		{
			result = null;
			if (s != null && s.Length > 0)
			{
				s = XmlConvert.TrimString(s);
				if (s.Length == 0 || s.IndexOf("##", StringComparison.Ordinal) != -1)
				{
					return new FormatException(SR.Format(SR.XmlConvert_BadFormat, s, "Uri"));
				}
			}
			if (!Uri.TryCreate(s, UriKind.RelativeOrAbsolute, out result))
			{
				return new FormatException(SR.Format(SR.XmlConvert_BadFormat, s, "Uri"));
			}
			return null;
		}

		// Token: 0x06000BDB RID: 3035 RVA: 0x0009D378 File Offset: 0x0009BF78
		internal static bool StrEqual(char[] chars, int strPos1, int strLen1, string str2)
		{
			if (strLen1 != str2.Length)
			{
				return false;
			}
			int num = 0;
			while (num < strLen1 && chars[strPos1 + num] == str2[num])
			{
				num++;
			}
			return num == strLen1;
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x0009D3AE File Offset: 0x0009BFAE
		internal static string TrimString(string value)
		{
			return value.Trim(XmlConvert.WhitespaceChars);
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x0009D3BB File Offset: 0x0009BFBB
		internal static string TrimStringStart(string value)
		{
			return value.TrimStart(XmlConvert.WhitespaceChars);
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x0009D3C8 File Offset: 0x0009BFC8
		internal static string TrimStringEnd(string value)
		{
			return value.TrimEnd(XmlConvert.WhitespaceChars);
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x0009D3D5 File Offset: 0x0009BFD5
		internal static string[] SplitString(string value)
		{
			return value.Split(XmlConvert.WhitespaceChars, StringSplitOptions.RemoveEmptyEntries);
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x0009D3E3 File Offset: 0x0009BFE3
		internal static string[] SplitString(string value, StringSplitOptions splitStringOptions)
		{
			return value.Split(XmlConvert.WhitespaceChars, splitStringOptions);
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x0009D3F1 File Offset: 0x0009BFF1
		internal static bool IsNegativeZero(double value)
		{
			return value == 0.0 && XmlConvert.DoubleToInt64Bits(value) == XmlConvert.DoubleToInt64Bits(--0.0);
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x0009D418 File Offset: 0x0009C018
		private unsafe static long DoubleToInt64Bits(double value)
		{
			return *(long*)(&value);
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x0009D41E File Offset: 0x0009C01E
		internal static void VerifyCharData(string data, ExceptionType exceptionType)
		{
			XmlConvert.VerifyCharData(data, exceptionType, exceptionType);
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x0009D428 File Offset: 0x0009C028
		internal static void VerifyCharData(string data, ExceptionType invCharExceptionType, ExceptionType invSurrogateExceptionType)
		{
			if (data == null || data.Length == 0)
			{
				return;
			}
			int num = 0;
			int length = data.Length;
			for (;;)
			{
				if (num >= length || !XmlConvert.s_xmlCharType.IsCharData(data[num]))
				{
					if (num == length)
					{
						break;
					}
					char ch = data[num];
					if (!XmlCharType.IsHighSurrogate((int)ch))
					{
						goto IL_90;
					}
					if (num + 1 == length)
					{
						goto Block_5;
					}
					ch = data[num + 1];
					if (!XmlCharType.IsLowSurrogate((int)ch))
					{
						goto IL_75;
					}
					num += 2;
				}
				else
				{
					num++;
				}
			}
			return;
			Block_5:
			throw XmlConvert.CreateException(SR.Xml_InvalidSurrogateMissingLowChar, invSurrogateExceptionType, 0, num + 1);
			IL_75:
			throw XmlConvert.CreateInvalidSurrogatePairException(data[num + 1], data[num], invSurrogateExceptionType, 0, num + 1);
			IL_90:
			throw XmlConvert.CreateInvalidCharException(data, num, invCharExceptionType);
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x0009D4D0 File Offset: 0x0009C0D0
		internal static void VerifyCharData(char[] data, int offset, int len, ExceptionType exceptionType)
		{
			if (data == null || len == 0)
			{
				return;
			}
			int num = offset;
			int num2 = offset + len;
			for (;;)
			{
				if (num >= num2 || !XmlConvert.s_xmlCharType.IsCharData(data[num]))
				{
					if (num == num2)
					{
						break;
					}
					char ch = data[num];
					if (!XmlCharType.IsHighSurrogate((int)ch))
					{
						goto IL_78;
					}
					if (num + 1 == num2)
					{
						goto Block_5;
					}
					ch = data[num + 1];
					if (!XmlCharType.IsLowSurrogate((int)ch))
					{
						goto IL_63;
					}
					num += 2;
				}
				else
				{
					num++;
				}
			}
			return;
			Block_5:
			throw XmlConvert.CreateException(SR.Xml_InvalidSurrogateMissingLowChar, exceptionType, 0, offset - num + 1);
			IL_63:
			throw XmlConvert.CreateInvalidSurrogatePairException(data[num + 1], data[num], exceptionType, 0, offset - num + 1);
			IL_78:
			throw XmlConvert.CreateInvalidCharException(data, len, num, exceptionType);
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x0009D560 File Offset: 0x0009C160
		internal static string EscapeValueForDebuggerDisplay(string value)
		{
			StringBuilder stringBuilder = null;
			int i = 0;
			int num = 0;
			while (i < value.Length)
			{
				char c = value[i];
				if (c < ' ' || c == '"')
				{
					if (stringBuilder == null)
					{
						stringBuilder = new StringBuilder(value.Length + 4);
					}
					if (i - num > 0)
					{
						stringBuilder.Append(value, num, i - num);
					}
					num = i + 1;
					switch (c)
					{
					case '\t':
						stringBuilder.Append("\\t");
						goto IL_A9;
					case '\n':
						stringBuilder.Append("\\n");
						goto IL_A9;
					case '\v':
					case '\f':
						break;
					case '\r':
						stringBuilder.Append("\\r");
						goto IL_A9;
					default:
						if (c == '"')
						{
							stringBuilder.Append("\\\"");
							goto IL_A9;
						}
						break;
					}
					stringBuilder.Append(c);
				}
				IL_A9:
				i++;
			}
			if (stringBuilder == null)
			{
				return value;
			}
			if (i - num > 0)
			{
				stringBuilder.Append(value, num, i - num);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x0009D643 File Offset: 0x0009C243
		internal static Exception CreateException(string res, ExceptionType exceptionType, int lineNo, int linePos)
		{
			if (exceptionType != ExceptionType.ArgumentException)
			{
				if (exceptionType != ExceptionType.XmlException)
				{
				}
				return new XmlException(res, string.Empty, lineNo, linePos);
			}
			return new ArgumentException(res);
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x0009D662 File Offset: 0x0009C262
		internal static Exception CreateException(string res, string arg, ExceptionType exceptionType)
		{
			return XmlConvert.CreateException(res, arg, exceptionType, 0, 0);
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x0009D66E File Offset: 0x0009C26E
		internal static Exception CreateException(string res, string arg, ExceptionType exceptionType, int lineNo, int linePos)
		{
			if (exceptionType != ExceptionType.ArgumentException)
			{
				if (exceptionType != ExceptionType.XmlException)
				{
				}
				return new XmlException(res, arg, lineNo, linePos);
			}
			return new ArgumentException(string.Format(res, arg));
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x0009D690 File Offset: 0x0009C290
		internal static Exception CreateException(string res, string[] args, ExceptionType exceptionType)
		{
			return XmlConvert.CreateException(res, args, exceptionType, 0, 0);
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x0009D69C File Offset: 0x0009C29C
		internal static Exception CreateException(string res, string[] args, ExceptionType exceptionType, int lineNo, int linePos)
		{
			if (exceptionType != ExceptionType.ArgumentException)
			{
				if (exceptionType != ExceptionType.XmlException)
				{
				}
				return new XmlException(res, args, lineNo, linePos);
			}
			return new ArgumentException(string.Format(res, args));
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x0009D6CB File Offset: 0x0009C2CB
		internal static Exception CreateInvalidSurrogatePairException(char low, char hi)
		{
			return XmlConvert.CreateInvalidSurrogatePairException(low, hi, ExceptionType.ArgumentException);
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x0009D6D5 File Offset: 0x0009C2D5
		internal static Exception CreateInvalidSurrogatePairException(char low, char hi, ExceptionType exceptionType)
		{
			return XmlConvert.CreateInvalidSurrogatePairException(low, hi, exceptionType, 0, 0);
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x0009D6E4 File Offset: 0x0009C2E4
		internal static Exception CreateInvalidSurrogatePairException(char low, char hi, ExceptionType exceptionType, int lineNo, int linePos)
		{
			string[] array = new string[2];
			int num = 0;
			uint num2 = (uint)hi;
			array[num] = num2.ToString("X", CultureInfo.InvariantCulture);
			int num3 = 1;
			num2 = (uint)low;
			array[num3] = num2.ToString("X", CultureInfo.InvariantCulture);
			string[] args = array;
			return XmlConvert.CreateException(SR.Xml_InvalidSurrogatePairWithArgs, args, exceptionType, lineNo, linePos);
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x0009D733 File Offset: 0x0009C333
		internal static Exception CreateInvalidHighSurrogateCharException(char hi)
		{
			return XmlConvert.CreateInvalidHighSurrogateCharException(hi, ExceptionType.ArgumentException);
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x0009D73C File Offset: 0x0009C33C
		internal static Exception CreateInvalidHighSurrogateCharException(char hi, ExceptionType exceptionType)
		{
			return XmlConvert.CreateInvalidHighSurrogateCharException(hi, exceptionType, 0, 0);
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x0009D748 File Offset: 0x0009C348
		internal static Exception CreateInvalidHighSurrogateCharException(char hi, ExceptionType exceptionType, int lineNo, int linePos)
		{
			string xml_InvalidSurrogateHighChar = SR.Xml_InvalidSurrogateHighChar;
			uint num = (uint)hi;
			return XmlConvert.CreateException(xml_InvalidSurrogateHighChar, num.ToString("X", CultureInfo.InvariantCulture), exceptionType, lineNo, linePos);
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x0009D775 File Offset: 0x0009C375
		internal static Exception CreateInvalidCharException(char[] data, int length, int invCharPos, ExceptionType exceptionType)
		{
			return XmlConvert.CreateException(SR.Xml_InvalidCharacter, XmlException.BuildCharExceptionArgs(data, length, invCharPos), exceptionType, 0, invCharPos + 1);
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x0009D78E File Offset: 0x0009C38E
		internal static Exception CreateInvalidCharException(string data, int invCharPos)
		{
			return XmlConvert.CreateInvalidCharException(data, invCharPos, ExceptionType.ArgumentException);
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x0009D798 File Offset: 0x0009C398
		internal static Exception CreateInvalidCharException(string data, int invCharPos, ExceptionType exceptionType)
		{
			return XmlConvert.CreateException(SR.Xml_InvalidCharacter, XmlException.BuildCharExceptionArgs(data, invCharPos), exceptionType, 0, invCharPos + 1);
		}

		// Token: 0x06000BF5 RID: 3061 RVA: 0x0009D7B0 File Offset: 0x0009C3B0
		internal static Exception CreateInvalidCharException(char invChar, char nextChar)
		{
			return XmlConvert.CreateInvalidCharException(invChar, nextChar, ExceptionType.ArgumentException);
		}

		// Token: 0x06000BF6 RID: 3062 RVA: 0x0009D7BA File Offset: 0x0009C3BA
		internal static Exception CreateInvalidCharException(char invChar, char nextChar, ExceptionType exceptionType)
		{
			return XmlConvert.CreateException(SR.Xml_InvalidCharacter, XmlException.BuildCharExceptionArgs(invChar, nextChar), exceptionType);
		}

		// Token: 0x06000BF7 RID: 3063 RVA: 0x0009D7CE File Offset: 0x0009C3CE
		internal static Exception CreateInvalidNameCharException(string name, int index, ExceptionType exceptionType)
		{
			return XmlConvert.CreateException((index == 0) ? SR.Xml_BadStartNameChar : SR.Xml_BadNameChar, XmlException.BuildCharExceptionArgs(name, index), exceptionType, 0, index + 1);
		}

		// Token: 0x06000BF8 RID: 3064 RVA: 0x0009D7F0 File Offset: 0x0009C3F0
		internal static ArgumentException CreateInvalidNameArgumentException(string name, string argumentName)
		{
			if (name != null)
			{
				return new ArgumentException(SR.Xml_EmptyName, argumentName);
			}
			return new ArgumentNullException(argumentName);
		}

		// Token: 0x040004C9 RID: 1225
		private static XmlCharType s_xmlCharType = XmlCharType.Instance;

		// Token: 0x040004CA RID: 1226
		private static readonly CultureInfo s_invariantCultureInfo = CultureInfo.InvariantCulture;

		// Token: 0x040004CB RID: 1227
		internal static char[] crt = new char[]
		{
			'\n',
			'\r',
			'\t'
		};

		// Token: 0x040004CC RID: 1228
		private static volatile Regex s_encodeCharPattern;

		// Token: 0x040004CD RID: 1229
		private static volatile Regex s_decodeCharPattern;

		// Token: 0x040004CE RID: 1230
		private static volatile string[] s_allDateTimeFormats;

		// Token: 0x040004CF RID: 1231
		internal static readonly char[] WhitespaceChars = new char[]
		{
			' ',
			'\t',
			'\n',
			'\r'
		};
	}
}
