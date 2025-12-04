using System;
using System.Collections;
using System.Xml.XPath;

namespace System.Xml.Schema
{
	// Token: 0x020003B9 RID: 953
	internal abstract class XmlBaseConverter : XmlValueConverter
	{
		// Token: 0x06002665 RID: 9829 RVA: 0x0012E2B4 File Offset: 0x0012CEB4
		protected XmlBaseConverter(XmlSchemaType schemaType)
		{
			XmlSchemaDatatype datatype = schemaType.Datatype;
			while (schemaType != null && !(schemaType is XmlSchemaSimpleType))
			{
				schemaType = schemaType.BaseXmlSchemaType;
			}
			if (schemaType == null)
			{
				schemaType = XmlSchemaType.GetBuiltInSimpleType(datatype.TypeCode);
			}
			this._schemaType = schemaType;
			this._typeCode = schemaType.TypeCode;
			this._clrTypeDefault = schemaType.Datatype.ValueType;
		}

		// Token: 0x06002666 RID: 9830 RVA: 0x0012E318 File Offset: 0x0012CF18
		protected XmlBaseConverter(XmlTypeCode typeCode)
		{
			if (typeCode != XmlTypeCode.Item)
			{
				if (typeCode != XmlTypeCode.Node)
				{
					if (typeCode == XmlTypeCode.AnyAtomicType)
					{
						this._clrTypeDefault = XmlBaseConverter.XmlAtomicValueType;
					}
				}
				else
				{
					this._clrTypeDefault = XmlBaseConverter.XPathNavigatorType;
				}
			}
			else
			{
				this._clrTypeDefault = XmlBaseConverter.XPathItemType;
			}
			this._typeCode = typeCode;
		}

		// Token: 0x06002667 RID: 9831 RVA: 0x0012E366 File Offset: 0x0012CF66
		protected XmlBaseConverter(XmlBaseConverter converterAtomic)
		{
			this._schemaType = converterAtomic._schemaType;
			this._typeCode = converterAtomic._typeCode;
			this._clrTypeDefault = Array.CreateInstance(converterAtomic.DefaultClrType, 0).GetType();
		}

		// Token: 0x06002668 RID: 9832 RVA: 0x0012E39D File Offset: 0x0012CF9D
		protected XmlBaseConverter(XmlBaseConverter converterAtomic, Type clrTypeDefault)
		{
			this._schemaType = converterAtomic._schemaType;
			this._typeCode = converterAtomic._typeCode;
			this._clrTypeDefault = clrTypeDefault;
		}

		// Token: 0x06002669 RID: 9833 RVA: 0x0012E3C4 File Offset: 0x0012CFC4
		public override bool ToBoolean(DateTime value)
		{
			return (bool)this.ChangeType(value, XmlBaseConverter.BooleanType, null);
		}

		// Token: 0x0600266A RID: 9834 RVA: 0x0012E3DD File Offset: 0x0012CFDD
		public override bool ToBoolean(double value)
		{
			return (bool)this.ChangeType(value, XmlBaseConverter.BooleanType, null);
		}

		// Token: 0x0600266B RID: 9835 RVA: 0x0012E3F6 File Offset: 0x0012CFF6
		public override bool ToBoolean(int value)
		{
			return (bool)this.ChangeType(value, XmlBaseConverter.BooleanType, null);
		}

		// Token: 0x0600266C RID: 9836 RVA: 0x0012E40F File Offset: 0x0012D00F
		public override bool ToBoolean(long value)
		{
			return (bool)this.ChangeType(value, XmlBaseConverter.BooleanType, null);
		}

		// Token: 0x0600266D RID: 9837 RVA: 0x0012E428 File Offset: 0x0012D028
		public override bool ToBoolean(string value)
		{
			return (bool)this.ChangeType(value, XmlBaseConverter.BooleanType, null);
		}

		// Token: 0x0600266E RID: 9838 RVA: 0x0012E428 File Offset: 0x0012D028
		public override bool ToBoolean(object value)
		{
			return (bool)this.ChangeType(value, XmlBaseConverter.BooleanType, null);
		}

		// Token: 0x0600266F RID: 9839 RVA: 0x0012E43C File Offset: 0x0012D03C
		public override DateTime ToDateTime(bool value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x06002670 RID: 9840 RVA: 0x0012E455 File Offset: 0x0012D055
		public override DateTime ToDateTime(DateTimeOffset value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x06002671 RID: 9841 RVA: 0x0012E46E File Offset: 0x0012D06E
		public override DateTime ToDateTime(double value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x06002672 RID: 9842 RVA: 0x0012E487 File Offset: 0x0012D087
		public override DateTime ToDateTime(int value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x06002673 RID: 9843 RVA: 0x0012E4A0 File Offset: 0x0012D0A0
		public override DateTime ToDateTime(long value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x06002674 RID: 9844 RVA: 0x0012E4B9 File Offset: 0x0012D0B9
		public override DateTime ToDateTime(string value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x06002675 RID: 9845 RVA: 0x0012E4B9 File Offset: 0x0012D0B9
		public override DateTime ToDateTime(object value)
		{
			return (DateTime)this.ChangeType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x06002676 RID: 9846 RVA: 0x0012E4CD File Offset: 0x0012D0CD
		public override DateTimeOffset ToDateTimeOffset(DateTime value)
		{
			return (DateTimeOffset)this.ChangeType(value, XmlBaseConverter.DateTimeOffsetType, null);
		}

		// Token: 0x06002677 RID: 9847 RVA: 0x0012E4E6 File Offset: 0x0012D0E6
		public override DateTimeOffset ToDateTimeOffset(string value)
		{
			return (DateTimeOffset)this.ChangeType(value, XmlBaseConverter.DateTimeOffsetType, null);
		}

		// Token: 0x06002678 RID: 9848 RVA: 0x0012E4E6 File Offset: 0x0012D0E6
		public override DateTimeOffset ToDateTimeOffset(object value)
		{
			return (DateTimeOffset)this.ChangeType(value, XmlBaseConverter.DateTimeOffsetType, null);
		}

		// Token: 0x06002679 RID: 9849 RVA: 0x0012E4FA File Offset: 0x0012D0FA
		public override decimal ToDecimal(string value)
		{
			return (decimal)this.ChangeType(value, XmlBaseConverter.DecimalType, null);
		}

		// Token: 0x0600267A RID: 9850 RVA: 0x0012E4FA File Offset: 0x0012D0FA
		public override decimal ToDecimal(object value)
		{
			return (decimal)this.ChangeType(value, XmlBaseConverter.DecimalType, null);
		}

		// Token: 0x0600267B RID: 9851 RVA: 0x0012E50E File Offset: 0x0012D10E
		public override double ToDouble(bool value)
		{
			return (double)this.ChangeType(value, XmlBaseConverter.DoubleType, null);
		}

		// Token: 0x0600267C RID: 9852 RVA: 0x0012E527 File Offset: 0x0012D127
		public override double ToDouble(DateTime value)
		{
			return (double)this.ChangeType(value, XmlBaseConverter.DoubleType, null);
		}

		// Token: 0x0600267D RID: 9853 RVA: 0x0012E540 File Offset: 0x0012D140
		public override double ToDouble(int value)
		{
			return (double)this.ChangeType(value, XmlBaseConverter.DoubleType, null);
		}

		// Token: 0x0600267E RID: 9854 RVA: 0x0012E559 File Offset: 0x0012D159
		public override double ToDouble(long value)
		{
			return (double)this.ChangeType(value, XmlBaseConverter.DoubleType, null);
		}

		// Token: 0x0600267F RID: 9855 RVA: 0x0012E572 File Offset: 0x0012D172
		public override double ToDouble(string value)
		{
			return (double)this.ChangeType(value, XmlBaseConverter.DoubleType, null);
		}

		// Token: 0x06002680 RID: 9856 RVA: 0x0012E572 File Offset: 0x0012D172
		public override double ToDouble(object value)
		{
			return (double)this.ChangeType(value, XmlBaseConverter.DoubleType, null);
		}

		// Token: 0x06002681 RID: 9857 RVA: 0x0012E586 File Offset: 0x0012D186
		public override int ToInt32(bool value)
		{
			return (int)this.ChangeType(value, XmlBaseConverter.Int32Type, null);
		}

		// Token: 0x06002682 RID: 9858 RVA: 0x0012E59F File Offset: 0x0012D19F
		public override int ToInt32(DateTime value)
		{
			return (int)this.ChangeType(value, XmlBaseConverter.Int32Type, null);
		}

		// Token: 0x06002683 RID: 9859 RVA: 0x0012E5B8 File Offset: 0x0012D1B8
		public override int ToInt32(double value)
		{
			return (int)this.ChangeType(value, XmlBaseConverter.Int32Type, null);
		}

		// Token: 0x06002684 RID: 9860 RVA: 0x0012E5D1 File Offset: 0x0012D1D1
		public override int ToInt32(long value)
		{
			return (int)this.ChangeType(value, XmlBaseConverter.Int32Type, null);
		}

		// Token: 0x06002685 RID: 9861 RVA: 0x0012E5EA File Offset: 0x0012D1EA
		public override int ToInt32(string value)
		{
			return (int)this.ChangeType(value, XmlBaseConverter.Int32Type, null);
		}

		// Token: 0x06002686 RID: 9862 RVA: 0x0012E5EA File Offset: 0x0012D1EA
		public override int ToInt32(object value)
		{
			return (int)this.ChangeType(value, XmlBaseConverter.Int32Type, null);
		}

		// Token: 0x06002687 RID: 9863 RVA: 0x0012E5FE File Offset: 0x0012D1FE
		public override long ToInt64(bool value)
		{
			return (long)this.ChangeType(value, XmlBaseConverter.Int64Type, null);
		}

		// Token: 0x06002688 RID: 9864 RVA: 0x0012E617 File Offset: 0x0012D217
		public override long ToInt64(DateTime value)
		{
			return (long)this.ChangeType(value, XmlBaseConverter.Int64Type, null);
		}

		// Token: 0x06002689 RID: 9865 RVA: 0x0012E630 File Offset: 0x0012D230
		public override long ToInt64(double value)
		{
			return (long)this.ChangeType(value, XmlBaseConverter.Int64Type, null);
		}

		// Token: 0x0600268A RID: 9866 RVA: 0x0012E649 File Offset: 0x0012D249
		public override long ToInt64(int value)
		{
			return (long)this.ChangeType(value, XmlBaseConverter.Int64Type, null);
		}

		// Token: 0x0600268B RID: 9867 RVA: 0x0012E662 File Offset: 0x0012D262
		public override long ToInt64(string value)
		{
			return (long)this.ChangeType(value, XmlBaseConverter.Int64Type, null);
		}

		// Token: 0x0600268C RID: 9868 RVA: 0x0012E662 File Offset: 0x0012D262
		public override long ToInt64(object value)
		{
			return (long)this.ChangeType(value, XmlBaseConverter.Int64Type, null);
		}

		// Token: 0x0600268D RID: 9869 RVA: 0x0012E676 File Offset: 0x0012D276
		public override float ToSingle(double value)
		{
			return (float)this.ChangeType(value, XmlBaseConverter.SingleType, null);
		}

		// Token: 0x0600268E RID: 9870 RVA: 0x0012E68F File Offset: 0x0012D28F
		public override float ToSingle(string value)
		{
			return (float)this.ChangeType(value, XmlBaseConverter.SingleType, null);
		}

		// Token: 0x0600268F RID: 9871 RVA: 0x0012E68F File Offset: 0x0012D28F
		public override float ToSingle(object value)
		{
			return (float)this.ChangeType(value, XmlBaseConverter.SingleType, null);
		}

		// Token: 0x06002690 RID: 9872 RVA: 0x0012E6A3 File Offset: 0x0012D2A3
		public override string ToString(bool value)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, null);
		}

		// Token: 0x06002691 RID: 9873 RVA: 0x0012E6BC File Offset: 0x0012D2BC
		public override string ToString(DateTime value)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, null);
		}

		// Token: 0x06002692 RID: 9874 RVA: 0x0012E6D5 File Offset: 0x0012D2D5
		public override string ToString(DateTimeOffset value)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, null);
		}

		// Token: 0x06002693 RID: 9875 RVA: 0x0012E6EE File Offset: 0x0012D2EE
		public override string ToString(decimal value)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, null);
		}

		// Token: 0x06002694 RID: 9876 RVA: 0x0012E707 File Offset: 0x0012D307
		public override string ToString(double value)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, null);
		}

		// Token: 0x06002695 RID: 9877 RVA: 0x0012E720 File Offset: 0x0012D320
		public override string ToString(int value)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, null);
		}

		// Token: 0x06002696 RID: 9878 RVA: 0x0012E739 File Offset: 0x0012D339
		public override string ToString(long value)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, null);
		}

		// Token: 0x06002697 RID: 9879 RVA: 0x0012E752 File Offset: 0x0012D352
		public override string ToString(float value)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, null);
		}

		// Token: 0x06002698 RID: 9880 RVA: 0x0012E76B File Offset: 0x0012D36B
		public override string ToString(object value, IXmlNamespaceResolver nsResolver)
		{
			return (string)this.ChangeType(value, XmlBaseConverter.StringType, nsResolver);
		}

		// Token: 0x06002699 RID: 9881 RVA: 0x0012E77F File Offset: 0x0012D37F
		public override string ToString(object value)
		{
			return this.ToString(value, null);
		}

		// Token: 0x0600269A RID: 9882 RVA: 0x0012E789 File Offset: 0x0012D389
		public override object ChangeType(bool value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x0600269B RID: 9883 RVA: 0x0012E799 File Offset: 0x0012D399
		public override object ChangeType(DateTime value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x0600269C RID: 9884 RVA: 0x0012E7A9 File Offset: 0x0012D3A9
		public override object ChangeType(decimal value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x0600269D RID: 9885 RVA: 0x0012E7B9 File Offset: 0x0012D3B9
		public override object ChangeType(double value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x0600269E RID: 9886 RVA: 0x0012E7C9 File Offset: 0x0012D3C9
		public override object ChangeType(int value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x0600269F RID: 9887 RVA: 0x0012E7D9 File Offset: 0x0012D3D9
		public override object ChangeType(long value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x060026A0 RID: 9888 RVA: 0x0012E7E9 File Offset: 0x0012D3E9
		public override object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			return this.ChangeType(value, destinationType, nsResolver);
		}

		// Token: 0x060026A1 RID: 9889 RVA: 0x0012E7F4 File Offset: 0x0012D3F4
		public override object ChangeType(object value, Type destinationType)
		{
			return this.ChangeType(value, destinationType, null);
		}

		// Token: 0x17000BBA RID: 3002
		// (get) Token: 0x060026A2 RID: 9890 RVA: 0x0012E7FF File Offset: 0x0012D3FF
		protected XmlSchemaType SchemaType
		{
			get
			{
				return this._schemaType;
			}
		}

		// Token: 0x17000BBB RID: 3003
		// (get) Token: 0x060026A3 RID: 9891 RVA: 0x0012E807 File Offset: 0x0012D407
		protected XmlTypeCode TypeCode
		{
			get
			{
				return this._typeCode;
			}
		}

		// Token: 0x17000BBC RID: 3004
		// (get) Token: 0x060026A4 RID: 9892 RVA: 0x0012E810 File Offset: 0x0012D410
		protected string XmlTypeName
		{
			get
			{
				XmlSchemaType xmlSchemaType = this._schemaType;
				if (xmlSchemaType != null)
				{
					while (xmlSchemaType.QualifiedName.IsEmpty)
					{
						xmlSchemaType = xmlSchemaType.BaseXmlSchemaType;
					}
					return XmlBaseConverter.QNameToString(xmlSchemaType.QualifiedName);
				}
				if (this._typeCode == XmlTypeCode.Node)
				{
					return "node";
				}
				if (this._typeCode == XmlTypeCode.AnyAtomicType)
				{
					return "xdt:anyAtomicType";
				}
				return "item";
			}
		}

		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x060026A5 RID: 9893 RVA: 0x0012E86D File Offset: 0x0012D46D
		protected Type DefaultClrType
		{
			get
			{
				return this._clrTypeDefault;
			}
		}

		// Token: 0x060026A6 RID: 9894 RVA: 0x0012E875 File Offset: 0x0012D475
		protected static bool IsDerivedFrom(Type derivedType, Type baseType)
		{
			while (derivedType != null)
			{
				if (derivedType == baseType)
				{
					return true;
				}
				derivedType = derivedType.BaseType;
			}
			return false;
		}

		// Token: 0x060026A7 RID: 9895 RVA: 0x0012E898 File Offset: 0x0012D498
		protected Exception CreateInvalidClrMappingException(Type sourceType, Type destinationType)
		{
			if (sourceType == destinationType)
			{
				return new InvalidCastException(SR.Format(SR.XmlConvert_TypeBadMapping, this.XmlTypeName, sourceType.Name));
			}
			return new InvalidCastException(SR.Format(SR.XmlConvert_TypeBadMapping2, this.XmlTypeName, sourceType.Name, destinationType.Name));
		}

		// Token: 0x060026A8 RID: 9896 RVA: 0x0012E8EC File Offset: 0x0012D4EC
		protected static string QNameToString(XmlQualifiedName name)
		{
			if (name.Namespace.Length == 0)
			{
				return name.Name;
			}
			if (name.Namespace == "http://www.w3.org/2001/XMLSchema")
			{
				return "xs:" + name.Name;
			}
			if (name.Namespace == "http://www.w3.org/2003/11/xpath-datatypes")
			{
				return "xdt:" + name.Name;
			}
			return "{" + name.Namespace + "}" + name.Name;
		}

		// Token: 0x060026A9 RID: 9897 RVA: 0x0012E96E File Offset: 0x0012D56E
		protected virtual object ChangeListType(object value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			throw this.CreateInvalidClrMappingException(value.GetType(), destinationType);
		}

		// Token: 0x060026AA RID: 9898 RVA: 0x0012E97D File Offset: 0x0012D57D
		protected static byte[] StringToBase64Binary(string value)
		{
			return Convert.FromBase64String(XmlConvert.TrimString(value));
		}

		// Token: 0x060026AB RID: 9899 RVA: 0x0012E98A File Offset: 0x0012D58A
		protected static DateTime StringToDate(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.Date);
		}

		// Token: 0x060026AC RID: 9900 RVA: 0x0012E998 File Offset: 0x0012D598
		protected static DateTime StringToDateTime(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.DateTime);
		}

		// Token: 0x060026AD RID: 9901 RVA: 0x0012E9A8 File Offset: 0x0012D5A8
		protected static TimeSpan StringToDayTimeDuration(string value)
		{
			return new XsdDuration(value, XsdDuration.DurationType.DayTimeDuration).ToTimeSpan(XsdDuration.DurationType.DayTimeDuration);
		}

		// Token: 0x060026AE RID: 9902 RVA: 0x0012E9C8 File Offset: 0x0012D5C8
		protected static TimeSpan StringToDuration(string value)
		{
			return new XsdDuration(value, XsdDuration.DurationType.Duration).ToTimeSpan(XsdDuration.DurationType.Duration);
		}

		// Token: 0x060026AF RID: 9903 RVA: 0x0012E9E5 File Offset: 0x0012D5E5
		protected static DateTime StringToGDay(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GDay);
		}

		// Token: 0x060026B0 RID: 9904 RVA: 0x0012E9F4 File Offset: 0x0012D5F4
		protected static DateTime StringToGMonth(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GMonth);
		}

		// Token: 0x060026B1 RID: 9905 RVA: 0x0012EA06 File Offset: 0x0012D606
		protected static DateTime StringToGMonthDay(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GMonthDay);
		}

		// Token: 0x060026B2 RID: 9906 RVA: 0x0012EA15 File Offset: 0x0012D615
		protected static DateTime StringToGYear(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GYear);
		}

		// Token: 0x060026B3 RID: 9907 RVA: 0x0012EA24 File Offset: 0x0012D624
		protected static DateTime StringToGYearMonth(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GYearMonth);
		}

		// Token: 0x060026B4 RID: 9908 RVA: 0x0012EA32 File Offset: 0x0012D632
		protected static DateTimeOffset StringToDateOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.Date);
		}

		// Token: 0x060026B5 RID: 9909 RVA: 0x0012EA40 File Offset: 0x0012D640
		protected static DateTimeOffset StringToDateTimeOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.DateTime);
		}

		// Token: 0x060026B6 RID: 9910 RVA: 0x0012EA4E File Offset: 0x0012D64E
		protected static DateTimeOffset StringToGDayOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GDay);
		}

		// Token: 0x060026B7 RID: 9911 RVA: 0x0012EA5D File Offset: 0x0012D65D
		protected static DateTimeOffset StringToGMonthOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GMonth);
		}

		// Token: 0x060026B8 RID: 9912 RVA: 0x0012EA6F File Offset: 0x0012D66F
		protected static DateTimeOffset StringToGMonthDayOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GMonthDay);
		}

		// Token: 0x060026B9 RID: 9913 RVA: 0x0012EA7E File Offset: 0x0012D67E
		protected static DateTimeOffset StringToGYearOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GYear);
		}

		// Token: 0x060026BA RID: 9914 RVA: 0x0012EA8D File Offset: 0x0012D68D
		protected static DateTimeOffset StringToGYearMonthOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GYearMonth);
		}

		// Token: 0x060026BB RID: 9915 RVA: 0x0012EA9C File Offset: 0x0012D69C
		protected static byte[] StringToHexBinary(string value)
		{
			byte[] result;
			try
			{
				result = XmlConvert.FromBinHexString(XmlConvert.TrimString(value), false);
			}
			catch (XmlException ex)
			{
				throw new FormatException(ex.Message);
			}
			return result;
		}

		// Token: 0x060026BC RID: 9916 RVA: 0x0012EAD8 File Offset: 0x0012D6D8
		protected static XmlQualifiedName StringToQName(string value, IXmlNamespaceResolver nsResolver)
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

		// Token: 0x060026BD RID: 9917 RVA: 0x0012EB50 File Offset: 0x0012D750
		protected static DateTime StringToTime(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.Time);
		}

		// Token: 0x060026BE RID: 9918 RVA: 0x0012EB5E File Offset: 0x0012D75E
		protected static DateTimeOffset StringToTimeOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.Time);
		}

		// Token: 0x060026BF RID: 9919 RVA: 0x0012EB6C File Offset: 0x0012D76C
		protected static TimeSpan StringToYearMonthDuration(string value)
		{
			return new XsdDuration(value, XsdDuration.DurationType.YearMonthDuration).ToTimeSpan(XsdDuration.DurationType.YearMonthDuration);
		}

		// Token: 0x060026C0 RID: 9920 RVA: 0x0012EB89 File Offset: 0x0012D789
		protected static string AnyUriToString(Uri value)
		{
			return value.OriginalString;
		}

		// Token: 0x060026C1 RID: 9921 RVA: 0x0012EB91 File Offset: 0x0012D791
		protected static string Base64BinaryToString(byte[] value)
		{
			return Convert.ToBase64String(value);
		}

		// Token: 0x060026C2 RID: 9922 RVA: 0x0012EB9C File Offset: 0x0012D79C
		protected static string DateToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.Date).ToString();
		}

		// Token: 0x060026C3 RID: 9923 RVA: 0x0012EBC0 File Offset: 0x0012D7C0
		protected static string DateTimeToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.DateTime).ToString();
		}

		// Token: 0x060026C4 RID: 9924 RVA: 0x0012EBE4 File Offset: 0x0012D7E4
		protected static string DayTimeDurationToString(TimeSpan value)
		{
			return new XsdDuration(value, XsdDuration.DurationType.DayTimeDuration).ToString(XsdDuration.DurationType.DayTimeDuration);
		}

		// Token: 0x060026C5 RID: 9925 RVA: 0x0012EC04 File Offset: 0x0012D804
		protected static string DurationToString(TimeSpan value)
		{
			return new XsdDuration(value, XsdDuration.DurationType.Duration).ToString(XsdDuration.DurationType.Duration);
		}

		// Token: 0x060026C6 RID: 9926 RVA: 0x0012EC24 File Offset: 0x0012D824
		protected static string GDayToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GDay).ToString();
		}

		// Token: 0x060026C7 RID: 9927 RVA: 0x0012EC48 File Offset: 0x0012D848
		protected static string GMonthToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GMonth).ToString();
		}

		// Token: 0x060026C8 RID: 9928 RVA: 0x0012EC70 File Offset: 0x0012D870
		protected static string GMonthDayToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GMonthDay).ToString();
		}

		// Token: 0x060026C9 RID: 9929 RVA: 0x0012EC94 File Offset: 0x0012D894
		protected static string GYearToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GYear).ToString();
		}

		// Token: 0x060026CA RID: 9930 RVA: 0x0012ECB8 File Offset: 0x0012D8B8
		protected static string GYearMonthToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GYearMonth).ToString();
		}

		// Token: 0x060026CB RID: 9931 RVA: 0x0012ECDC File Offset: 0x0012D8DC
		protected static string DateOffsetToString(DateTimeOffset value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.Date).ToString();
		}

		// Token: 0x060026CC RID: 9932 RVA: 0x0012ED00 File Offset: 0x0012D900
		protected static string DateTimeOffsetToString(DateTimeOffset value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.DateTime).ToString();
		}

		// Token: 0x060026CD RID: 9933 RVA: 0x0012ED24 File Offset: 0x0012D924
		protected static string GDayOffsetToString(DateTimeOffset value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GDay).ToString();
		}

		// Token: 0x060026CE RID: 9934 RVA: 0x0012ED48 File Offset: 0x0012D948
		protected static string GMonthOffsetToString(DateTimeOffset value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GMonth).ToString();
		}

		// Token: 0x060026CF RID: 9935 RVA: 0x0012ED70 File Offset: 0x0012D970
		protected static string GMonthDayOffsetToString(DateTimeOffset value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GMonthDay).ToString();
		}

		// Token: 0x060026D0 RID: 9936 RVA: 0x0012ED94 File Offset: 0x0012D994
		protected static string GYearOffsetToString(DateTimeOffset value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GYear).ToString();
		}

		// Token: 0x060026D1 RID: 9937 RVA: 0x0012EDB8 File Offset: 0x0012D9B8
		protected static string GYearMonthOffsetToString(DateTimeOffset value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.GYearMonth).ToString();
		}

		// Token: 0x060026D2 RID: 9938 RVA: 0x0012EDDC File Offset: 0x0012D9DC
		protected static string QNameToString(XmlQualifiedName qname, IXmlNamespaceResolver nsResolver)
		{
			if (nsResolver == null)
			{
				return "{" + qname.Namespace + "}" + qname.Name;
			}
			string text = nsResolver.LookupPrefix(qname.Namespace);
			if (text == null)
			{
				throw new InvalidCastException(SR.Format(SR.XmlConvert_TypeNoPrefix, qname, qname.Namespace));
			}
			if (text.Length == 0)
			{
				return qname.Name;
			}
			return text + ":" + qname.Name;
		}

		// Token: 0x060026D3 RID: 9939 RVA: 0x0012EE50 File Offset: 0x0012DA50
		protected static string TimeToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.Time).ToString();
		}

		// Token: 0x060026D4 RID: 9940 RVA: 0x0012EE74 File Offset: 0x0012DA74
		protected static string TimeOffsetToString(DateTimeOffset value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.Time).ToString();
		}

		// Token: 0x060026D5 RID: 9941 RVA: 0x0012EE98 File Offset: 0x0012DA98
		protected static string YearMonthDurationToString(TimeSpan value)
		{
			return new XsdDuration(value, XsdDuration.DurationType.YearMonthDuration).ToString(XsdDuration.DurationType.YearMonthDuration);
		}

		// Token: 0x060026D6 RID: 9942 RVA: 0x0012EEB5 File Offset: 0x0012DAB5
		internal static DateTime DateTimeOffsetToDateTime(DateTimeOffset value)
		{
			return value.LocalDateTime;
		}

		// Token: 0x060026D7 RID: 9943 RVA: 0x0012EEC0 File Offset: 0x0012DAC0
		internal static int DecimalToInt32(decimal value)
		{
			if (value < -2147483648m || value > 2147483647m)
			{
				string xmlConvert_Overflow = SR.XmlConvert_Overflow;
				object[] args = new string[]
				{
					XmlConvert.ToString(value),
					"Int32"
				};
				throw new OverflowException(SR.Format(xmlConvert_Overflow, args));
			}
			return (int)value;
		}

		// Token: 0x060026D8 RID: 9944 RVA: 0x0012EF20 File Offset: 0x0012DB20
		protected static long DecimalToInt64(decimal value)
		{
			if (value < -9223372036854775808m || value > 9223372036854775807m)
			{
				string xmlConvert_Overflow = SR.XmlConvert_Overflow;
				object[] args = new string[]
				{
					XmlConvert.ToString(value),
					"Int64"
				};
				throw new OverflowException(SR.Format(xmlConvert_Overflow, args));
			}
			return (long)value;
		}

		// Token: 0x060026D9 RID: 9945 RVA: 0x0012EF88 File Offset: 0x0012DB88
		protected static ulong DecimalToUInt64(decimal value)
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

		// Token: 0x060026DA RID: 9946 RVA: 0x0012EFE0 File Offset: 0x0012DBE0
		protected static byte Int32ToByte(int value)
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

		// Token: 0x060026DB RID: 9947 RVA: 0x0012F024 File Offset: 0x0012DC24
		protected static short Int32ToInt16(int value)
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

		// Token: 0x060026DC RID: 9948 RVA: 0x0012F06C File Offset: 0x0012DC6C
		protected static sbyte Int32ToSByte(int value)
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

		// Token: 0x060026DD RID: 9949 RVA: 0x0012F0B0 File Offset: 0x0012DCB0
		protected static ushort Int32ToUInt16(int value)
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

		// Token: 0x060026DE RID: 9950 RVA: 0x0012F0F4 File Offset: 0x0012DCF4
		protected static int Int64ToInt32(long value)
		{
			if (value < -2147483648L || value > 2147483647L)
			{
				string xmlConvert_Overflow = SR.XmlConvert_Overflow;
				object[] args = new string[]
				{
					XmlConvert.ToString(value),
					"Int32"
				};
				throw new OverflowException(SR.Format(xmlConvert_Overflow, args));
			}
			return (int)value;
		}

		// Token: 0x060026DF RID: 9951 RVA: 0x0012F140 File Offset: 0x0012DD40
		protected static uint Int64ToUInt32(long value)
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

		// Token: 0x060026E0 RID: 9952 RVA: 0x0012F182 File Offset: 0x0012DD82
		protected static DateTime UntypedAtomicToDateTime(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.AllXsd);
		}

		// Token: 0x060026E1 RID: 9953 RVA: 0x0012F194 File Offset: 0x0012DD94
		protected static DateTimeOffset UntypedAtomicToDateTimeOffset(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.AllXsd);
		}

		// Token: 0x04001500 RID: 5376
		private readonly XmlSchemaType _schemaType;

		// Token: 0x04001501 RID: 5377
		private readonly XmlTypeCode _typeCode;

		// Token: 0x04001502 RID: 5378
		private readonly Type _clrTypeDefault;

		// Token: 0x04001503 RID: 5379
		protected static readonly Type ICollectionType = typeof(ICollection);

		// Token: 0x04001504 RID: 5380
		protected static readonly Type IEnumerableType = typeof(IEnumerable);

		// Token: 0x04001505 RID: 5381
		protected static readonly Type IListType = typeof(IList);

		// Token: 0x04001506 RID: 5382
		protected static readonly Type ObjectArrayType = typeof(object[]);

		// Token: 0x04001507 RID: 5383
		protected static readonly Type StringArrayType = typeof(string[]);

		// Token: 0x04001508 RID: 5384
		protected static readonly Type XmlAtomicValueArrayType = typeof(XmlAtomicValue[]);

		// Token: 0x04001509 RID: 5385
		protected static readonly Type DecimalType = typeof(decimal);

		// Token: 0x0400150A RID: 5386
		protected static readonly Type Int32Type = typeof(int);

		// Token: 0x0400150B RID: 5387
		protected static readonly Type Int64Type = typeof(long);

		// Token: 0x0400150C RID: 5388
		protected static readonly Type StringType = typeof(string);

		// Token: 0x0400150D RID: 5389
		protected static readonly Type XmlAtomicValueType = typeof(XmlAtomicValue);

		// Token: 0x0400150E RID: 5390
		protected static readonly Type ObjectType = typeof(object);

		// Token: 0x0400150F RID: 5391
		protected static readonly Type ByteType = typeof(byte);

		// Token: 0x04001510 RID: 5392
		protected static readonly Type Int16Type = typeof(short);

		// Token: 0x04001511 RID: 5393
		protected static readonly Type SByteType = typeof(sbyte);

		// Token: 0x04001512 RID: 5394
		protected static readonly Type UInt16Type = typeof(ushort);

		// Token: 0x04001513 RID: 5395
		protected static readonly Type UInt32Type = typeof(uint);

		// Token: 0x04001514 RID: 5396
		protected static readonly Type UInt64Type = typeof(ulong);

		// Token: 0x04001515 RID: 5397
		protected static readonly Type XPathItemType = typeof(XPathItem);

		// Token: 0x04001516 RID: 5398
		protected static readonly Type DoubleType = typeof(double);

		// Token: 0x04001517 RID: 5399
		protected static readonly Type SingleType = typeof(float);

		// Token: 0x04001518 RID: 5400
		protected static readonly Type DateTimeType = typeof(DateTime);

		// Token: 0x04001519 RID: 5401
		protected static readonly Type DateTimeOffsetType = typeof(DateTimeOffset);

		// Token: 0x0400151A RID: 5402
		protected static readonly Type BooleanType = typeof(bool);

		// Token: 0x0400151B RID: 5403
		protected static readonly Type ByteArrayType = typeof(byte[]);

		// Token: 0x0400151C RID: 5404
		protected static readonly Type XmlQualifiedNameType = typeof(XmlQualifiedName);

		// Token: 0x0400151D RID: 5405
		protected static readonly Type UriType = typeof(Uri);

		// Token: 0x0400151E RID: 5406
		protected static readonly Type TimeSpanType = typeof(TimeSpan);

		// Token: 0x0400151F RID: 5407
		protected static readonly Type XPathNavigatorType = typeof(XPathNavigator);
	}
}
