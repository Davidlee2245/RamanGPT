using System;

namespace System.Xml.Schema
{
	// Token: 0x020003C5 RID: 965
	internal class XmlUntypedStringConverter
	{
		// Token: 0x06002777 RID: 10103 RVA: 0x00133B10 File Offset: 0x00132710
		private XmlUntypedStringConverter(bool listsAllowed)
		{
			this._listsAllowed = listsAllowed;
			if (listsAllowed)
			{
				this._listItemConverter = new XmlUntypedStringConverter(false);
			}
		}

		// Token: 0x06002778 RID: 10104 RVA: 0x00133B30 File Offset: 0x00132730
		internal object FromString(string value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (destinationType == XmlUntypedStringConverter.s_objectType)
			{
				destinationType = typeof(string);
			}
			if (destinationType == XmlUntypedStringConverter.s_booleanType)
			{
				return XmlConvert.ToBoolean(value);
			}
			if (destinationType == XmlUntypedStringConverter.s_byteType)
			{
				return this.Int32ToByte(XmlConvert.ToInt32(value));
			}
			if (destinationType == XmlUntypedStringConverter.s_byteArrayType)
			{
				return this.StringToBase64Binary(value);
			}
			if (destinationType == XmlUntypedStringConverter.s_dateTimeType)
			{
				return XmlUntypedStringConverter.StringToDateTime(value);
			}
			if (destinationType == XmlUntypedStringConverter.s_dateTimeOffsetType)
			{
				return XmlUntypedStringConverter.StringToDateTimeOffset(value);
			}
			if (destinationType == XmlUntypedStringConverter.s_decimalType)
			{
				return XmlConvert.ToDecimal(value);
			}
			if (destinationType == XmlUntypedStringConverter.s_doubleType)
			{
				return XmlConvert.ToDouble(value);
			}
			if (destinationType == XmlUntypedStringConverter.s_int16Type)
			{
				return this.Int32ToInt16(XmlConvert.ToInt32(value));
			}
			if (destinationType == XmlUntypedStringConverter.s_int32Type)
			{
				return XmlConvert.ToInt32(value);
			}
			if (destinationType == XmlUntypedStringConverter.s_int64Type)
			{
				return XmlConvert.ToInt64(value);
			}
			if (destinationType == XmlUntypedStringConverter.s_SByteType)
			{
				return this.Int32ToSByte(XmlConvert.ToInt32(value));
			}
			if (destinationType == XmlUntypedStringConverter.s_singleType)
			{
				return XmlConvert.ToSingle(value);
			}
			if (destinationType == XmlUntypedStringConverter.s_timeSpanType)
			{
				return this.StringToDuration(value);
			}
			if (destinationType == XmlUntypedStringConverter.s_UInt16Type)
			{
				return this.Int32ToUInt16(XmlConvert.ToInt32(value));
			}
			if (destinationType == XmlUntypedStringConverter.s_UInt32Type)
			{
				return this.Int64ToUInt32(XmlConvert.ToInt64(value));
			}
			if (destinationType == XmlUntypedStringConverter.s_UInt64Type)
			{
				return this.DecimalToUInt64(XmlConvert.ToDecimal(value));
			}
			if (destinationType == XmlUntypedStringConverter.s_uriType)
			{
				return XmlConvert.ToUri(value);
			}
			if (destinationType == XmlUntypedStringConverter.s_xmlQualifiedNameType)
			{
				return XmlUntypedStringConverter.StringToQName(value, nsResolver);
			}
			if (destinationType == XmlUntypedStringConverter.s_stringType)
			{
				return value;
			}
			return this.StringToListType(value, destinationType, nsResolver);
		}

		// Token: 0x06002779 RID: 10105 RVA: 0x00133D6C File Offset: 0x0013296C
		private byte Int32ToByte(int value)
		{
			if (value < 0 || value > 255)
			{
				string xmlConvert_Overflow = SR.XmlConvert_Overflow;
				object[] args = new string[]
				{
					XmlConvert.ToString(value),
					"Byte"
				};
				throw new OverflowException(SR.Format(xmlConvert_Overflow, args));
			}
			return (byte)value;
		}

		// Token: 0x0600277A RID: 10106 RVA: 0x00133DB0 File Offset: 0x001329B0
		private short Int32ToInt16(int value)
		{
			if (value < -32768 || value > 32767)
			{
				string xmlConvert_Overflow = SR.XmlConvert_Overflow;
				object[] args = new string[]
				{
					XmlConvert.ToString(value),
					"Int16"
				};
				throw new OverflowException(SR.Format(xmlConvert_Overflow, args));
			}
			return (short)value;
		}

		// Token: 0x0600277B RID: 10107 RVA: 0x00133DF8 File Offset: 0x001329F8
		private sbyte Int32ToSByte(int value)
		{
			if (value < -128 || value > 127)
			{
				string xmlConvert_Overflow = SR.XmlConvert_Overflow;
				object[] args = new string[]
				{
					XmlConvert.ToString(value),
					"SByte"
				};
				throw new OverflowException(SR.Format(xmlConvert_Overflow, args));
			}
			return (sbyte)value;
		}

		// Token: 0x0600277C RID: 10108 RVA: 0x00133E3C File Offset: 0x00132A3C
		private ushort Int32ToUInt16(int value)
		{
			if (value < 0 || value > 65535)
			{
				string xmlConvert_Overflow = SR.XmlConvert_Overflow;
				object[] args = new string[]
				{
					XmlConvert.ToString(value),
					"UInt16"
				};
				throw new OverflowException(SR.Format(xmlConvert_Overflow, args));
			}
			return (ushort)value;
		}

		// Token: 0x0600277D RID: 10109 RVA: 0x00133E80 File Offset: 0x00132A80
		private uint Int64ToUInt32(long value)
		{
			if (value < 0L || value > (long)((ulong)-1))
			{
				string xmlConvert_Overflow = SR.XmlConvert_Overflow;
				object[] args = new string[]
				{
					XmlConvert.ToString(value),
					"UInt32"
				};
				throw new OverflowException(SR.Format(xmlConvert_Overflow, args));
			}
			return (uint)value;
		}

		// Token: 0x0600277E RID: 10110 RVA: 0x00133EC4 File Offset: 0x00132AC4
		private ulong DecimalToUInt64(decimal value)
		{
			if (value < 0m || value > 18446744073709551615m)
			{
				string xmlConvert_Overflow = SR.XmlConvert_Overflow;
				object[] args = new string[]
				{
					XmlConvert.ToString(value),
					"UInt64"
				};
				throw new OverflowException(SR.Format(xmlConvert_Overflow, args));
			}
			return (ulong)value;
		}

		// Token: 0x0600277F RID: 10111 RVA: 0x00133F1C File Offset: 0x00132B1C
		private byte[] StringToBase64Binary(string value)
		{
			return Convert.FromBase64String(XmlConvert.TrimString(value));
		}

		// Token: 0x06002780 RID: 10112 RVA: 0x0012F182 File Offset: 0x0012DD82
		private static DateTime StringToDateTime(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.AllXsd);
		}

		// Token: 0x06002781 RID: 10113 RVA: 0x0012F194 File Offset: 0x0012DD94
		private static DateTimeOffset StringToDateTimeOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.AllXsd);
		}

		// Token: 0x06002782 RID: 10114 RVA: 0x00133F2C File Offset: 0x00132B2C
		private TimeSpan StringToDuration(string value)
		{
			return new XsdDuration(value, XsdDuration.DurationType.Duration).ToTimeSpan(XsdDuration.DurationType.Duration);
		}

		// Token: 0x06002783 RID: 10115 RVA: 0x0012EAD8 File Offset: 0x0012D6D8
		private static XmlQualifiedName StringToQName(string value, IXmlNamespaceResolver nsResolver)
		{
			value = value.Trim();
			string text;
			string name;
			try
			{
				ValidateNames.ParseQNameThrow(value, out text, out name);
			}
			catch (XmlException ex)
			{
				throw new FormatException(ex.Message);
			}
			if (nsResolver == null)
			{
				throw new InvalidCastException(SR.Format(SR.XmlConvert_TypeNoNamespace, value, text));
			}
			string text2 = nsResolver.LookupNamespace(text);
			if (text2 == null)
			{
				throw new InvalidCastException(SR.Format(SR.XmlConvert_TypeNoNamespace, value, text));
			}
			return new XmlQualifiedName(name, text2);
		}

		// Token: 0x06002784 RID: 10116 RVA: 0x00133F4C File Offset: 0x00132B4C
		private object StringToListType(string value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			if (this._listsAllowed && destinationType.IsArray)
			{
				Type elementType = destinationType.GetElementType();
				if (elementType == XmlUntypedStringConverter.s_objectType)
				{
					return this.ToArray<object>(XmlConvert.SplitString(value, StringSplitOptions.RemoveEmptyEntries), nsResolver);
				}
				if (elementType == XmlUntypedStringConverter.s_booleanType)
				{
					return this.ToArray<bool>(XmlConvert.SplitString(value, StringSplitOptions.RemoveEmptyEntries), nsResolver);
				}
				if (elementType == XmlUntypedStringConverter.s_byteType)
				{
					return this.ToArray<byte>(XmlConvert.SplitString(value, StringSplitOptions.RemoveEmptyEntries), nsResolver);
				}
				if (elementType == XmlUntypedStringConverter.s_byteArrayType)
				{
					return this.ToArray<byte[]>(XmlConvert.SplitString(value, StringSplitOptions.RemoveEmptyEntries), nsResolver);
				}
				if (elementType == XmlUntypedStringConverter.s_dateTimeType)
				{
					return this.ToArray<DateTime>(XmlConvert.SplitString(value, StringSplitOptions.RemoveEmptyEntries), nsResolver);
				}
				if (elementType == XmlUntypedStringConverter.s_dateTimeOffsetType)
				{
					return this.ToArray<DateTimeOffset>(XmlConvert.SplitString(value, StringSplitOptions.RemoveEmptyEntries), nsResolver);
				}
				if (elementType == XmlUntypedStringConverter.s_decimalType)
				{
					return this.ToArray<decimal>(XmlConvert.SplitString(value, StringSplitOptions.RemoveEmptyEntries), nsResolver);
				}
				if (elementType == XmlUntypedStringConverter.s_doubleType)
				{
					return this.ToArray<double>(XmlConvert.SplitString(value, StringSplitOptions.RemoveEmptyEntries), nsResolver);
				}
				if (elementType == XmlUntypedStringConverter.s_int16Type)
				{
					return this.ToArray<short>(XmlConvert.SplitString(value, StringSplitOptions.RemoveEmptyEntries), nsResolver);
				}
				if (elementType == XmlUntypedStringConverter.s_int32Type)
				{
					return this.ToArray<int>(XmlConvert.SplitString(value, StringSplitOptions.RemoveEmptyEntries), nsResolver);
				}
				if (elementType == XmlUntypedStringConverter.s_int64Type)
				{
					return this.ToArray<long>(XmlConvert.SplitString(value, StringSplitOptions.RemoveEmptyEntries), nsResolver);
				}
				if (elementType == XmlUntypedStringConverter.s_SByteType)
				{
					return this.ToArray<sbyte>(XmlConvert.SplitString(value, StringSplitOptions.RemoveEmptyEntries), nsResolver);
				}
				if (elementType == XmlUntypedStringConverter.s_singleType)
				{
					return this.ToArray<float>(XmlConvert.SplitString(value, StringSplitOptions.RemoveEmptyEntries), nsResolver);
				}
				if (elementType == XmlUntypedStringConverter.s_stringType)
				{
					return this.ToArray<string>(XmlConvert.SplitString(value, StringSplitOptions.RemoveEmptyEntries), nsResolver);
				}
				if (elementType == XmlUntypedStringConverter.s_timeSpanType)
				{
					return this.ToArray<TimeSpan>(XmlConvert.SplitString(value, StringSplitOptions.RemoveEmptyEntries), nsResolver);
				}
				if (elementType == XmlUntypedStringConverter.s_UInt16Type)
				{
					return this.ToArray<ushort>(XmlConvert.SplitString(value, StringSplitOptions.RemoveEmptyEntries), nsResolver);
				}
				if (elementType == XmlUntypedStringConverter.s_UInt32Type)
				{
					return this.ToArray<uint>(XmlConvert.SplitString(value, StringSplitOptions.RemoveEmptyEntries), nsResolver);
				}
				if (elementType == XmlUntypedStringConverter.s_UInt64Type)
				{
					return this.ToArray<ulong>(XmlConvert.SplitString(value, StringSplitOptions.RemoveEmptyEntries), nsResolver);
				}
				if (elementType == XmlUntypedStringConverter.s_uriType)
				{
					return this.ToArray<Uri>(XmlConvert.SplitString(value, StringSplitOptions.RemoveEmptyEntries), nsResolver);
				}
				if (elementType == XmlUntypedStringConverter.s_xmlQualifiedNameType)
				{
					return this.ToArray<XmlQualifiedName>(XmlConvert.SplitString(value, StringSplitOptions.RemoveEmptyEntries), nsResolver);
				}
			}
			throw this.CreateInvalidClrMappingException(typeof(string), destinationType);
		}

		// Token: 0x06002785 RID: 10117 RVA: 0x001341B8 File Offset: 0x00132DB8
		private T[] ToArray<T>(string[] stringArray, IXmlNamespaceResolver nsResolver)
		{
			T[] array = new T[stringArray.Length];
			for (int i = 0; i < stringArray.Length; i++)
			{
				array[i] = (T)((object)this._listItemConverter.FromString(stringArray[i], typeof(T), nsResolver));
			}
			return array;
		}

		// Token: 0x06002786 RID: 10118 RVA: 0x00134202 File Offset: 0x00132E02
		private Exception CreateInvalidClrMappingException(Type sourceType, Type destinationType)
		{
			return new InvalidCastException(SR.Format(SR.XmlConvert_TypeListBadMapping2, "xdt:untypedAtomic", sourceType.Name, destinationType.Name));
		}

		// Token: 0x0400152B RID: 5419
		private readonly bool _listsAllowed;

		// Token: 0x0400152C RID: 5420
		private readonly XmlUntypedStringConverter _listItemConverter;

		// Token: 0x0400152D RID: 5421
		private static readonly Type s_decimalType = typeof(decimal);

		// Token: 0x0400152E RID: 5422
		private static readonly Type s_int32Type = typeof(int);

		// Token: 0x0400152F RID: 5423
		private static readonly Type s_int64Type = typeof(long);

		// Token: 0x04001530 RID: 5424
		private static readonly Type s_stringType = typeof(string);

		// Token: 0x04001531 RID: 5425
		private static readonly Type s_objectType = typeof(object);

		// Token: 0x04001532 RID: 5426
		private static readonly Type s_byteType = typeof(byte);

		// Token: 0x04001533 RID: 5427
		private static readonly Type s_int16Type = typeof(short);

		// Token: 0x04001534 RID: 5428
		private static readonly Type s_SByteType = typeof(sbyte);

		// Token: 0x04001535 RID: 5429
		private static readonly Type s_UInt16Type = typeof(ushort);

		// Token: 0x04001536 RID: 5430
		private static readonly Type s_UInt32Type = typeof(uint);

		// Token: 0x04001537 RID: 5431
		private static readonly Type s_UInt64Type = typeof(ulong);

		// Token: 0x04001538 RID: 5432
		private static readonly Type s_doubleType = typeof(double);

		// Token: 0x04001539 RID: 5433
		private static readonly Type s_singleType = typeof(float);

		// Token: 0x0400153A RID: 5434
		private static readonly Type s_dateTimeType = typeof(DateTime);

		// Token: 0x0400153B RID: 5435
		private static readonly Type s_dateTimeOffsetType = typeof(DateTimeOffset);

		// Token: 0x0400153C RID: 5436
		private static readonly Type s_booleanType = typeof(bool);

		// Token: 0x0400153D RID: 5437
		private static readonly Type s_byteArrayType = typeof(byte[]);

		// Token: 0x0400153E RID: 5438
		private static readonly Type s_xmlQualifiedNameType = typeof(XmlQualifiedName);

		// Token: 0x0400153F RID: 5439
		private static readonly Type s_uriType = typeof(Uri);

		// Token: 0x04001540 RID: 5440
		private static readonly Type s_timeSpanType = typeof(TimeSpan);

		// Token: 0x04001541 RID: 5441
		internal static XmlUntypedStringConverter Instance = new XmlUntypedStringConverter(true);
	}
}
