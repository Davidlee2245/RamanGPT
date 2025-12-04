using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Schema;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x02000529 RID: 1321
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class XsltConvert
	{
		// Token: 0x0600340D RID: 13325 RVA: 0x001752F0 File Offset: 0x00173EF0
		public static bool ToBoolean(XPathItem item)
		{
			if (item.IsNode)
			{
				return true;
			}
			Type valueType = item.ValueType;
			if (valueType == XsltConvert.StringType)
			{
				return item.Value.Length != 0;
			}
			if (valueType == XsltConvert.DoubleType)
			{
				double valueAsDouble = item.ValueAsDouble;
				return valueAsDouble < 0.0 || 0.0 < valueAsDouble;
			}
			return item.ValueAsBoolean;
		}

		// Token: 0x0600340E RID: 13326 RVA: 0x0017535F File Offset: 0x00173F5F
		public static bool ToBoolean(IList<XPathItem> listItems)
		{
			return listItems.Count != 0 && XsltConvert.ToBoolean(listItems[0]);
		}

		// Token: 0x0600340F RID: 13327 RVA: 0x00175377 File Offset: 0x00173F77
		public static double ToDouble(string value)
		{
			return XPathConvert.StringToDouble(value);
		}

		// Token: 0x06003410 RID: 13328 RVA: 0x00175380 File Offset: 0x00173F80
		public static double ToDouble(XPathItem item)
		{
			if (item.IsNode)
			{
				return XPathConvert.StringToDouble(item.Value);
			}
			Type valueType = item.ValueType;
			if (valueType == XsltConvert.StringType)
			{
				return XPathConvert.StringToDouble(item.Value);
			}
			if (valueType == XsltConvert.DoubleType)
			{
				return item.ValueAsDouble;
			}
			if (!item.ValueAsBoolean)
			{
				return 0.0;
			}
			return 1.0;
		}

		// Token: 0x06003411 RID: 13329 RVA: 0x001753F0 File Offset: 0x00173FF0
		public static double ToDouble(IList<XPathItem> listItems)
		{
			if (listItems.Count == 0)
			{
				return double.NaN;
			}
			return XsltConvert.ToDouble(listItems[0]);
		}

		// Token: 0x06003412 RID: 13330 RVA: 0x00175410 File Offset: 0x00174010
		public static XPathNavigator ToNode(XPathItem item)
		{
			if (!item.IsNode)
			{
				XPathDocument xpathDocument = new XPathDocument();
				XmlRawWriter xmlRawWriter = xpathDocument.LoadFromWriter(XPathDocument.LoadFlags.AtomizeNames, string.Empty);
				xmlRawWriter.WriteString(XsltConvert.ToString(item));
				xmlRawWriter.Close();
				return xpathDocument.CreateNavigator();
			}
			RtfNavigator rtfNavigator = item as RtfNavigator;
			if (rtfNavigator != null)
			{
				return rtfNavigator.ToNavigator();
			}
			return (XPathNavigator)item;
		}

		// Token: 0x06003413 RID: 13331 RVA: 0x00175468 File Offset: 0x00174068
		public static XPathNavigator ToNode(IList<XPathItem> listItems)
		{
			if (listItems.Count == 1)
			{
				return XsltConvert.ToNode(listItems[0]);
			}
			throw new XslTransformException(SR.Xslt_NodeSetNotNode, new string[]
			{
				string.Empty
			});
		}

		// Token: 0x06003414 RID: 13332 RVA: 0x00175498 File Offset: 0x00174098
		public static IList<XPathNavigator> ToNodeSet(XPathItem item)
		{
			return new XmlQueryNodeSequence(XsltConvert.ToNode(item));
		}

		// Token: 0x06003415 RID: 13333 RVA: 0x001754A5 File Offset: 0x001740A5
		public static IList<XPathNavigator> ToNodeSet(IList<XPathItem> listItems)
		{
			if (listItems.Count == 1)
			{
				return new XmlQueryNodeSequence(XsltConvert.ToNode(listItems[0]));
			}
			return XmlILStorageConverter.ItemsToNavigators(listItems);
		}

		// Token: 0x06003416 RID: 13334 RVA: 0x001754C8 File Offset: 0x001740C8
		public static string ToString(double value)
		{
			return XPathConvert.DoubleToString(value);
		}

		// Token: 0x06003417 RID: 13335 RVA: 0x001754D0 File Offset: 0x001740D0
		public static string ToString(XPathItem item)
		{
			if (!item.IsNode && item.ValueType == XsltConvert.DoubleType)
			{
				return XPathConvert.DoubleToString(item.ValueAsDouble);
			}
			return item.Value;
		}

		// Token: 0x06003418 RID: 13336 RVA: 0x001754FE File Offset: 0x001740FE
		public static string ToString(IList<XPathItem> listItems)
		{
			if (listItems.Count == 0)
			{
				return string.Empty;
			}
			return XsltConvert.ToString(listItems[0]);
		}

		// Token: 0x06003419 RID: 13337 RVA: 0x0012EBC0 File Offset: 0x0012D7C0
		public static string ToString(DateTime value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.DateTime).ToString();
		}

		// Token: 0x0600341A RID: 13338 RVA: 0x0017551A File Offset: 0x0017411A
		public static double ToDouble(decimal value)
		{
			return (double)value;
		}

		// Token: 0x0600341B RID: 13339 RVA: 0x00175523 File Offset: 0x00174123
		public static double ToDouble(int value)
		{
			return (double)value;
		}

		// Token: 0x0600341C RID: 13340 RVA: 0x00175523 File Offset: 0x00174123
		public static double ToDouble(long value)
		{
			return (double)value;
		}

		// Token: 0x0600341D RID: 13341 RVA: 0x00175527 File Offset: 0x00174127
		public static decimal ToDecimal(double value)
		{
			return (decimal)value;
		}

		// Token: 0x0600341E RID: 13342 RVA: 0x0017552F File Offset: 0x0017412F
		public static int ToInt(double value)
		{
			return checked((int)value);
		}

		// Token: 0x0600341F RID: 13343 RVA: 0x00175533 File Offset: 0x00174133
		public static long ToLong(double value)
		{
			return checked((long)value);
		}

		// Token: 0x06003420 RID: 13344 RVA: 0x0012F182 File Offset: 0x0012DD82
		public static DateTime ToDateTime(string value)
		{
			return new XsdDateTime(value, XsdDateTimeFlags.AllXsd);
		}

		// Token: 0x06003421 RID: 13345 RVA: 0x00175538 File Offset: 0x00174138
		internal static XmlAtomicValue ConvertToType(XmlAtomicValue value, XmlQueryType destinationType)
		{
			XmlTypeCode typeCode = destinationType.TypeCode;
			switch (typeCode)
			{
			case XmlTypeCode.String:
				switch (value.XmlType.TypeCode)
				{
				case XmlTypeCode.String:
				case XmlTypeCode.Boolean:
				case XmlTypeCode.Double:
					return new XmlAtomicValue(destinationType.SchemaType, XsltConvert.ToString(value));
				case XmlTypeCode.DateTime:
					return new XmlAtomicValue(destinationType.SchemaType, XsltConvert.ToString(value.ValueAsDateTime));
				}
				break;
			case XmlTypeCode.Boolean:
			{
				XmlTypeCode typeCode2 = value.XmlType.TypeCode;
				if (typeCode2 - XmlTypeCode.String <= 1 || typeCode2 == XmlTypeCode.Double)
				{
					return new XmlAtomicValue(destinationType.SchemaType, XsltConvert.ToBoolean(value));
				}
				break;
			}
			case XmlTypeCode.Decimal:
				if (value.XmlType.TypeCode == XmlTypeCode.Double)
				{
					return new XmlAtomicValue(destinationType.SchemaType, XsltConvert.ToDecimal(value.ValueAsDouble));
				}
				break;
			case XmlTypeCode.Float:
			case XmlTypeCode.Duration:
				break;
			case XmlTypeCode.Double:
			{
				XmlTypeCode typeCode3 = value.XmlType.TypeCode;
				switch (typeCode3)
				{
				case XmlTypeCode.String:
				case XmlTypeCode.Boolean:
				case XmlTypeCode.Double:
					return new XmlAtomicValue(destinationType.SchemaType, XsltConvert.ToDouble(value));
				case XmlTypeCode.Decimal:
					return new XmlAtomicValue(destinationType.SchemaType, XsltConvert.ToDouble((decimal)value.ValueAs(XsltConvert.DecimalType, null)));
				case XmlTypeCode.Float:
					break;
				default:
					if (typeCode3 - XmlTypeCode.Long <= 1)
					{
						return new XmlAtomicValue(destinationType.SchemaType, XsltConvert.ToDouble(value.ValueAsLong));
					}
					break;
				}
				break;
			}
			case XmlTypeCode.DateTime:
				if (value.XmlType.TypeCode == XmlTypeCode.String)
				{
					return new XmlAtomicValue(destinationType.SchemaType, XsltConvert.ToDateTime(value.Value));
				}
				break;
			default:
				if (typeCode - XmlTypeCode.Long <= 1)
				{
					if (value.XmlType.TypeCode == XmlTypeCode.Double)
					{
						return new XmlAtomicValue(destinationType.SchemaType, XsltConvert.ToLong(value.ValueAsDouble));
					}
				}
				break;
			}
			return value;
		}

		// Token: 0x06003422 RID: 13346 RVA: 0x00175708 File Offset: 0x00174308
		public static IList<XPathNavigator> EnsureNodeSet(IList<XPathItem> listItems)
		{
			if (listItems.Count == 1)
			{
				XPathItem xpathItem = listItems[0];
				if (!xpathItem.IsNode)
				{
					throw new XslTransformException(SR.XPath_NodeSetExpected, new string[]
					{
						string.Empty
					});
				}
				if (xpathItem is RtfNavigator)
				{
					throw new XslTransformException(SR.XPath_RtfInPathExpr, new string[]
					{
						string.Empty
					});
				}
			}
			return XmlILStorageConverter.ItemsToNavigators(listItems);
		}

		// Token: 0x06003423 RID: 13347 RVA: 0x00175770 File Offset: 0x00174370
		internal static XmlQueryType InferXsltType(Type clrType)
		{
			if (clrType == XsltConvert.BooleanType)
			{
				return XmlQueryTypeFactory.BooleanX;
			}
			if (clrType == XsltConvert.ByteType)
			{
				return XmlQueryTypeFactory.DoubleX;
			}
			if (clrType == XsltConvert.DecimalType)
			{
				return XmlQueryTypeFactory.DoubleX;
			}
			if (clrType == XsltConvert.DateTimeType)
			{
				return XmlQueryTypeFactory.StringX;
			}
			if (clrType == XsltConvert.DoubleType)
			{
				return XmlQueryTypeFactory.DoubleX;
			}
			if (clrType == XsltConvert.Int16Type)
			{
				return XmlQueryTypeFactory.DoubleX;
			}
			if (clrType == XsltConvert.Int32Type)
			{
				return XmlQueryTypeFactory.DoubleX;
			}
			if (clrType == XsltConvert.Int64Type)
			{
				return XmlQueryTypeFactory.DoubleX;
			}
			if (clrType == XsltConvert.IXPathNavigableType)
			{
				return XmlQueryTypeFactory.NodeNotRtf;
			}
			if (clrType == XsltConvert.SByteType)
			{
				return XmlQueryTypeFactory.DoubleX;
			}
			if (clrType == XsltConvert.SingleType)
			{
				return XmlQueryTypeFactory.DoubleX;
			}
			if (clrType == XsltConvert.StringType)
			{
				return XmlQueryTypeFactory.StringX;
			}
			if (clrType == XsltConvert.UInt16Type)
			{
				return XmlQueryTypeFactory.DoubleX;
			}
			if (clrType == XsltConvert.UInt32Type)
			{
				return XmlQueryTypeFactory.DoubleX;
			}
			if (clrType == XsltConvert.UInt64Type)
			{
				return XmlQueryTypeFactory.DoubleX;
			}
			if (clrType == XsltConvert.XPathNavigatorArrayType)
			{
				return XmlQueryTypeFactory.NodeSDod;
			}
			if (clrType == XsltConvert.XPathNavigatorType)
			{
				return XmlQueryTypeFactory.NodeNotRtf;
			}
			if (clrType == XsltConvert.XPathNodeIteratorType)
			{
				return XmlQueryTypeFactory.NodeSDod;
			}
			if (clrType.IsEnum)
			{
				return XmlQueryTypeFactory.DoubleX;
			}
			if (clrType == XsltConvert.VoidType)
			{
				return XmlQueryTypeFactory.Empty;
			}
			return XmlQueryTypeFactory.ItemS;
		}

		// Token: 0x04001D24 RID: 7460
		internal static readonly Type BooleanType = typeof(bool);

		// Token: 0x04001D25 RID: 7461
		internal static readonly Type ByteArrayType = typeof(byte[]);

		// Token: 0x04001D26 RID: 7462
		internal static readonly Type ByteType = typeof(byte);

		// Token: 0x04001D27 RID: 7463
		internal static readonly Type DateTimeType = typeof(DateTime);

		// Token: 0x04001D28 RID: 7464
		internal static readonly Type DecimalType = typeof(decimal);

		// Token: 0x04001D29 RID: 7465
		internal static readonly Type DoubleType = typeof(double);

		// Token: 0x04001D2A RID: 7466
		internal static readonly Type ICollectionType = typeof(ICollection);

		// Token: 0x04001D2B RID: 7467
		internal static readonly Type IEnumerableType = typeof(IEnumerable);

		// Token: 0x04001D2C RID: 7468
		internal static readonly Type IListType = typeof(IList);

		// Token: 0x04001D2D RID: 7469
		internal static readonly Type Int16Type = typeof(short);

		// Token: 0x04001D2E RID: 7470
		internal static readonly Type Int32Type = typeof(int);

		// Token: 0x04001D2F RID: 7471
		internal static readonly Type Int64Type = typeof(long);

		// Token: 0x04001D30 RID: 7472
		internal static readonly Type IXPathNavigableType = typeof(IXPathNavigable);

		// Token: 0x04001D31 RID: 7473
		internal static readonly Type ObjectType = typeof(object);

		// Token: 0x04001D32 RID: 7474
		internal static readonly Type SByteType = typeof(sbyte);

		// Token: 0x04001D33 RID: 7475
		internal static readonly Type SingleType = typeof(float);

		// Token: 0x04001D34 RID: 7476
		internal static readonly Type StringType = typeof(string);

		// Token: 0x04001D35 RID: 7477
		internal static readonly Type TimeSpanType = typeof(TimeSpan);

		// Token: 0x04001D36 RID: 7478
		internal static readonly Type UInt16Type = typeof(ushort);

		// Token: 0x04001D37 RID: 7479
		internal static readonly Type UInt32Type = typeof(uint);

		// Token: 0x04001D38 RID: 7480
		internal static readonly Type UInt64Type = typeof(ulong);

		// Token: 0x04001D39 RID: 7481
		internal static readonly Type UriType = typeof(Uri);

		// Token: 0x04001D3A RID: 7482
		internal static readonly Type VoidType = typeof(void);

		// Token: 0x04001D3B RID: 7483
		internal static readonly Type XmlAtomicValueType = typeof(XmlAtomicValue);

		// Token: 0x04001D3C RID: 7484
		internal static readonly Type XmlQualifiedNameType = typeof(XmlQualifiedName);

		// Token: 0x04001D3D RID: 7485
		internal static readonly Type XPathItemType = typeof(XPathItem);

		// Token: 0x04001D3E RID: 7486
		internal static readonly Type XPathNavigatorArrayType = typeof(XPathNavigator[]);

		// Token: 0x04001D3F RID: 7487
		internal static readonly Type XPathNavigatorType = typeof(XPathNavigator);

		// Token: 0x04001D40 RID: 7488
		internal static readonly Type XPathNodeIteratorType = typeof(XPathNodeIterator);
	}
}
