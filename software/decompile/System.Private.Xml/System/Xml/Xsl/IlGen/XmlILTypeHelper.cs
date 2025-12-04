using System;
using System.Collections.Generic;
using System.Xml.XPath;

namespace System.Xml.Xsl.IlGen
{
	// Token: 0x02000570 RID: 1392
	internal class XmlILTypeHelper
	{
		// Token: 0x060038DD RID: 14557 RVA: 0x001883E8 File Offset: 0x00186FE8
		public static Type GetStorageType(XmlQueryType qyTyp)
		{
			Type type;
			if (qyTyp.IsSingleton)
			{
				type = XmlILTypeHelper.s_typeCodeToStorage[(int)qyTyp.TypeCode];
				if (!qyTyp.IsStrict && type != typeof(XPathNavigator))
				{
					return typeof(XPathItem);
				}
			}
			else
			{
				type = XmlILTypeHelper.s_typeCodeToCachedStorage[(int)qyTyp.TypeCode];
				if (!qyTyp.IsStrict && type != typeof(IList<XPathNavigator>))
				{
					return typeof(IList<XPathItem>);
				}
			}
			return type;
		}

		// Token: 0x0400202C RID: 8236
		private static readonly Type[] s_typeCodeToStorage = new Type[]
		{
			typeof(XPathItem),
			typeof(XPathItem),
			typeof(XPathNavigator),
			typeof(XPathNavigator),
			typeof(XPathNavigator),
			typeof(XPathNavigator),
			typeof(XPathNavigator),
			typeof(XPathNavigator),
			typeof(XPathNavigator),
			typeof(XPathNavigator),
			typeof(XPathItem),
			typeof(string),
			typeof(string),
			typeof(bool),
			typeof(decimal),
			typeof(float),
			typeof(double),
			typeof(string),
			typeof(DateTime),
			typeof(DateTime),
			typeof(DateTime),
			typeof(DateTime),
			typeof(DateTime),
			typeof(DateTime),
			typeof(DateTime),
			typeof(DateTime),
			typeof(byte[]),
			typeof(byte[]),
			typeof(string),
			typeof(XmlQualifiedName),
			typeof(XmlQualifiedName),
			typeof(string),
			typeof(string),
			typeof(string),
			typeof(string),
			typeof(string),
			typeof(string),
			typeof(string),
			typeof(string),
			typeof(string),
			typeof(long),
			typeof(decimal),
			typeof(decimal),
			typeof(long),
			typeof(int),
			typeof(int),
			typeof(int),
			typeof(decimal),
			typeof(decimal),
			typeof(long),
			typeof(int),
			typeof(int),
			typeof(decimal),
			typeof(TimeSpan),
			typeof(TimeSpan)
		};

		// Token: 0x0400202D RID: 8237
		private static readonly Type[] s_typeCodeToCachedStorage = new Type[]
		{
			typeof(IList<XPathItem>),
			typeof(IList<XPathItem>),
			typeof(IList<XPathNavigator>),
			typeof(IList<XPathNavigator>),
			typeof(IList<XPathNavigator>),
			typeof(IList<XPathNavigator>),
			typeof(IList<XPathNavigator>),
			typeof(IList<XPathNavigator>),
			typeof(IList<XPathNavigator>),
			typeof(IList<XPathNavigator>),
			typeof(IList<XPathItem>),
			typeof(IList<string>),
			typeof(IList<string>),
			typeof(IList<bool>),
			typeof(IList<decimal>),
			typeof(IList<float>),
			typeof(IList<double>),
			typeof(IList<string>),
			typeof(IList<DateTime>),
			typeof(IList<DateTime>),
			typeof(IList<DateTime>),
			typeof(IList<DateTime>),
			typeof(IList<DateTime>),
			typeof(IList<DateTime>),
			typeof(IList<DateTime>),
			typeof(IList<DateTime>),
			typeof(IList<byte[]>),
			typeof(IList<byte[]>),
			typeof(IList<string>),
			typeof(IList<XmlQualifiedName>),
			typeof(IList<XmlQualifiedName>),
			typeof(IList<string>),
			typeof(IList<string>),
			typeof(IList<string>),
			typeof(IList<string>),
			typeof(IList<string>),
			typeof(IList<string>),
			typeof(IList<string>),
			typeof(IList<string>),
			typeof(IList<string>),
			typeof(IList<long>),
			typeof(IList<decimal>),
			typeof(IList<decimal>),
			typeof(IList<long>),
			typeof(IList<int>),
			typeof(IList<int>),
			typeof(IList<int>),
			typeof(IList<decimal>),
			typeof(IList<decimal>),
			typeof(IList<long>),
			typeof(IList<int>),
			typeof(IList<int>),
			typeof(IList<decimal>),
			typeof(IList<TimeSpan>),
			typeof(IList<TimeSpan>)
		};
	}
}
