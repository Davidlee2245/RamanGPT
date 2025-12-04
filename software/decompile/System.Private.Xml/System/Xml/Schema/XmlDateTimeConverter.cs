using System;

namespace System.Xml.Schema
{
	// Token: 0x020003BC RID: 956
	internal class XmlDateTimeConverter : XmlBaseConverter
	{
		// Token: 0x06002705 RID: 9989 RVA: 0x0012F368 File Offset: 0x0012DF68
		protected XmlDateTimeConverter(XmlSchemaType schemaType) : base(schemaType)
		{
		}

		// Token: 0x06002706 RID: 9990 RVA: 0x001304B0 File Offset: 0x0012F0B0
		public static XmlValueConverter Create(XmlSchemaType schemaType)
		{
			return new XmlDateTimeConverter(schemaType);
		}

		// Token: 0x06002707 RID: 9991 RVA: 0x001304B8 File Offset: 0x0012F0B8
		public override DateTime ToDateTime(DateTimeOffset value)
		{
			return XmlBaseConverter.DateTimeOffsetToDateTime(value);
		}

		// Token: 0x06002708 RID: 9992 RVA: 0x001304C0 File Offset: 0x0012F0C0
		public override DateTime ToDateTime(string value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			DateTime result;
			switch (base.TypeCode)
			{
			case XmlTypeCode.Time:
				result = XmlBaseConverter.StringToTime(value);
				break;
			case XmlTypeCode.Date:
				result = XmlBaseConverter.StringToDate(value);
				break;
			case XmlTypeCode.GYearMonth:
				result = XmlBaseConverter.StringToGYearMonth(value);
				break;
			case XmlTypeCode.GYear:
				result = XmlBaseConverter.StringToGYear(value);
				break;
			case XmlTypeCode.GMonthDay:
				result = XmlBaseConverter.StringToGMonthDay(value);
				break;
			case XmlTypeCode.GDay:
				result = XmlBaseConverter.StringToGDay(value);
				break;
			case XmlTypeCode.GMonth:
				result = XmlBaseConverter.StringToGMonth(value);
				break;
			default:
				result = XmlBaseConverter.StringToDateTime(value);
				break;
			}
			return result;
		}

		// Token: 0x06002709 RID: 9993 RVA: 0x00130550 File Offset: 0x0012F150
		public override DateTime ToDateTime(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			Type type = value.GetType();
			if (type == XmlBaseConverter.DateTimeType)
			{
				return (DateTime)value;
			}
			if (type == XmlBaseConverter.DateTimeOffsetType)
			{
				return this.ToDateTime((DateTimeOffset)value);
			}
			if (type == XmlBaseConverter.StringType)
			{
				return this.ToDateTime((string)value);
			}
			if (type == XmlBaseConverter.XmlAtomicValueType)
			{
				return ((XmlAtomicValue)value).ValueAsDateTime;
			}
			return (DateTime)this.ChangeListType(value, XmlBaseConverter.DateTimeType, null);
		}

		// Token: 0x0600270A RID: 9994 RVA: 0x001305E5 File Offset: 0x0012F1E5
		public override DateTimeOffset ToDateTimeOffset(DateTime value)
		{
			return new DateTimeOffset(value);
		}

		// Token: 0x0600270B RID: 9995 RVA: 0x001305F0 File Offset: 0x0012F1F0
		public override DateTimeOffset ToDateTimeOffset(string value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			DateTimeOffset result;
			switch (base.TypeCode)
			{
			case XmlTypeCode.Time:
				result = XmlBaseConverter.StringToTimeOffset(value);
				break;
			case XmlTypeCode.Date:
				result = XmlBaseConverter.StringToDateOffset(value);
				break;
			case XmlTypeCode.GYearMonth:
				result = XmlBaseConverter.StringToGYearMonthOffset(value);
				break;
			case XmlTypeCode.GYear:
				result = XmlBaseConverter.StringToGYearOffset(value);
				break;
			case XmlTypeCode.GMonthDay:
				result = XmlBaseConverter.StringToGMonthDayOffset(value);
				break;
			case XmlTypeCode.GDay:
				result = XmlBaseConverter.StringToGDayOffset(value);
				break;
			case XmlTypeCode.GMonth:
				result = XmlBaseConverter.StringToGMonthOffset(value);
				break;
			default:
				result = XmlBaseConverter.StringToDateTimeOffset(value);
				break;
			}
			return result;
		}

		// Token: 0x0600270C RID: 9996 RVA: 0x00130680 File Offset: 0x0012F280
		public override DateTimeOffset ToDateTimeOffset(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			Type type = value.GetType();
			if (type == XmlBaseConverter.DateTimeType)
			{
				return this.ToDateTimeOffset((DateTime)value);
			}
			if (type == XmlBaseConverter.DateTimeOffsetType)
			{
				return (DateTimeOffset)value;
			}
			if (type == XmlBaseConverter.StringType)
			{
				return this.ToDateTimeOffset((string)value);
			}
			if (type == XmlBaseConverter.XmlAtomicValueType)
			{
				return ((XmlAtomicValue)value).ValueAsDateTime;
			}
			return (DateTimeOffset)this.ChangeListType(value, XmlBaseConverter.DateTimeOffsetType, null);
		}

		// Token: 0x0600270D RID: 9997 RVA: 0x0013071C File Offset: 0x0012F31C
		public override string ToString(DateTime value)
		{
			string result;
			switch (base.TypeCode)
			{
			case XmlTypeCode.Time:
				result = XmlBaseConverter.TimeToString(value);
				break;
			case XmlTypeCode.Date:
				result = XmlBaseConverter.DateToString(value);
				break;
			case XmlTypeCode.GYearMonth:
				result = XmlBaseConverter.GYearMonthToString(value);
				break;
			case XmlTypeCode.GYear:
				result = XmlBaseConverter.GYearToString(value);
				break;
			case XmlTypeCode.GMonthDay:
				result = XmlBaseConverter.GMonthDayToString(value);
				break;
			case XmlTypeCode.GDay:
				result = XmlBaseConverter.GDayToString(value);
				break;
			case XmlTypeCode.GMonth:
				result = XmlBaseConverter.GMonthToString(value);
				break;
			default:
				result = XmlBaseConverter.DateTimeToString(value);
				break;
			}
			return result;
		}

		// Token: 0x0600270E RID: 9998 RVA: 0x001307A0 File Offset: 0x0012F3A0
		public override string ToString(DateTimeOffset value)
		{
			string result;
			switch (base.TypeCode)
			{
			case XmlTypeCode.Time:
				result = XmlBaseConverter.TimeOffsetToString(value);
				break;
			case XmlTypeCode.Date:
				result = XmlBaseConverter.DateOffsetToString(value);
				break;
			case XmlTypeCode.GYearMonth:
				result = XmlBaseConverter.GYearMonthOffsetToString(value);
				break;
			case XmlTypeCode.GYear:
				result = XmlBaseConverter.GYearOffsetToString(value);
				break;
			case XmlTypeCode.GMonthDay:
				result = XmlBaseConverter.GMonthDayOffsetToString(value);
				break;
			case XmlTypeCode.GDay:
				result = XmlBaseConverter.GDayOffsetToString(value);
				break;
			case XmlTypeCode.GMonth:
				result = XmlBaseConverter.GMonthOffsetToString(value);
				break;
			default:
				result = XmlBaseConverter.DateTimeOffsetToString(value);
				break;
			}
			return result;
		}

		// Token: 0x0600270F RID: 9999 RVA: 0x00130824 File Offset: 0x0012F424
		public override string ToString(object value, IXmlNamespaceResolver nsResolver)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			Type type = value.GetType();
			if (type == XmlBaseConverter.DateTimeType)
			{
				return this.ToString((DateTime)value);
			}
			if (type == XmlBaseConverter.DateTimeOffsetType)
			{
				return this.ToString((DateTimeOffset)value);
			}
			if (type == XmlBaseConverter.StringType)
			{
				return (string)value;
			}
			if (type == XmlBaseConverter.XmlAtomicValueType)
			{
				return ((XmlAtomicValue)value).Value;
			}
			return (string)this.ChangeListType(value, XmlBaseConverter.StringType, nsResolver);
		}

		// Token: 0x06002710 RID: 10000 RVA: 0x001308BC File Offset: 0x0012F4BC
		public override object ChangeType(DateTime value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (destinationType == XmlBaseConverter.ObjectType)
			{
				destinationType = base.DefaultClrType;
			}
			if (destinationType == XmlBaseConverter.DateTimeType)
			{
				return value;
			}
			if (destinationType == XmlBaseConverter.DateTimeOffsetType)
			{
				return this.ToDateTimeOffset(value);
			}
			if (destinationType == XmlBaseConverter.StringType)
			{
				return this.ToString(value);
			}
			if (destinationType == XmlBaseConverter.XmlAtomicValueType)
			{
				return new XmlAtomicValue(base.SchemaType, value);
			}
			if (destinationType == XmlBaseConverter.XPathItemType)
			{
				return new XmlAtomicValue(base.SchemaType, value);
			}
			return this.ChangeListType(value, destinationType, null);
		}

		// Token: 0x06002711 RID: 10001 RVA: 0x00130978 File Offset: 0x0012F578
		public override object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (destinationType == XmlBaseConverter.ObjectType)
			{
				destinationType = base.DefaultClrType;
			}
			if (destinationType == XmlBaseConverter.DateTimeType)
			{
				return this.ToDateTime(value);
			}
			if (destinationType == XmlBaseConverter.DateTimeOffsetType)
			{
				return this.ToDateTimeOffset(value);
			}
			if (destinationType == XmlBaseConverter.StringType)
			{
				return value;
			}
			if (destinationType == XmlBaseConverter.XmlAtomicValueType)
			{
				return new XmlAtomicValue(base.SchemaType, value);
			}
			if (destinationType == XmlBaseConverter.XPathItemType)
			{
				return new XmlAtomicValue(base.SchemaType, value);
			}
			return this.ChangeListType(value, destinationType, nsResolver);
		}

		// Token: 0x06002712 RID: 10002 RVA: 0x00130A3C File Offset: 0x0012F63C
		public override object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			Type type = value.GetType();
			if (destinationType == XmlBaseConverter.ObjectType)
			{
				destinationType = base.DefaultClrType;
			}
			if (destinationType == XmlBaseConverter.DateTimeType)
			{
				return this.ToDateTime(value);
			}
			if (destinationType == XmlBaseConverter.DateTimeOffsetType)
			{
				return this.ToDateTimeOffset(value);
			}
			if (destinationType == XmlBaseConverter.StringType)
			{
				return this.ToString(value, nsResolver);
			}
			if (destinationType == XmlBaseConverter.XmlAtomicValueType)
			{
				if (type == XmlBaseConverter.DateTimeType)
				{
					return new XmlAtomicValue(base.SchemaType, (DateTime)value);
				}
				if (type == XmlBaseConverter.DateTimeOffsetType)
				{
					return new XmlAtomicValue(base.SchemaType, (DateTimeOffset)value);
				}
				if (type == XmlBaseConverter.StringType)
				{
					return new XmlAtomicValue(base.SchemaType, (string)value);
				}
				if (type == XmlBaseConverter.XmlAtomicValueType)
				{
					return (XmlAtomicValue)value;
				}
			}
			if (destinationType == XmlBaseConverter.XPathItemType)
			{
				if (type == XmlBaseConverter.DateTimeType)
				{
					return new XmlAtomicValue(base.SchemaType, (DateTime)value);
				}
				if (type == XmlBaseConverter.DateTimeOffsetType)
				{
					return new XmlAtomicValue(base.SchemaType, (DateTimeOffset)value);
				}
				if (type == XmlBaseConverter.StringType)
				{
					return new XmlAtomicValue(base.SchemaType, (string)value);
				}
				if (type == XmlBaseConverter.XmlAtomicValueType)
				{
					return (XmlAtomicValue)value;
				}
			}
			return this.ChangeListType(value, destinationType, nsResolver);
		}
	}
}
