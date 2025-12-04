using System;

namespace System.Xml.Schema
{
	// Token: 0x020002FC RID: 764
	internal class Datatype_QName : Datatype_anySimpleType
	{
		// Token: 0x06001F43 RID: 8003 RVA: 0x0010D338 File Offset: 0x0010BF38
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlMiscConverter.Create(schemaType);
		}

		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x06001F44 RID: 8004 RVA: 0x0010D8B2 File Offset: 0x0010C4B2
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return DatatypeImplementation.qnameFacetsChecker;
			}
		}

		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x06001F45 RID: 8005 RVA: 0x0010D8B9 File Offset: 0x0010C4B9
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.QName;
			}
		}

		// Token: 0x17000998 RID: 2456
		// (get) Token: 0x06001F46 RID: 8006 RVA: 0x000EAEFF File Offset: 0x000E9AFF
		public override XmlTokenizedType TokenizedType
		{
			get
			{
				return XmlTokenizedType.QName;
			}
		}

		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x06001F47 RID: 8007 RVA: 0x0010C9BA File Offset: 0x0010B5BA
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return RestrictionFlags.Length | RestrictionFlags.MinLength | RestrictionFlags.MaxLength | RestrictionFlags.Pattern | RestrictionFlags.Enumeration | RestrictionFlags.WhiteSpace;
			}
		}

		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x06001F48 RID: 8008 RVA: 0x0010D8BD File Offset: 0x0010C4BD
		public override Type ValueType
		{
			get
			{
				return Datatype_QName.s_atomicValueType;
			}
		}

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x06001F49 RID: 8009 RVA: 0x0010D8C4 File Offset: 0x0010C4C4
		internal override Type ListValueType
		{
			get
			{
				return Datatype_QName.s_listValueType;
			}
		}

		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x06001F4A RID: 8010 RVA: 0x000705DA File Offset: 0x0006F1DA
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Collapse;
			}
		}

		// Token: 0x06001F4B RID: 8011 RVA: 0x0010D8CC File Offset: 0x0010C4CC
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			if (s == null || s.Length == 0)
			{
				return new XmlSchemaException(SR.Sch_EmptyAttributeValue, string.Empty);
			}
			Exception ex = DatatypeImplementation.qnameFacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				XmlQualifiedName xmlQualifiedName = null;
				try
				{
					string text;
					xmlQualifiedName = XmlQualifiedName.Parse(s, nsmgr, out text);
				}
				catch (ArgumentException result)
				{
					return result;
				}
				catch (XmlException result2)
				{
					return result2;
				}
				ex = DatatypeImplementation.qnameFacetsChecker.CheckValueFacets(xmlQualifiedName, this);
				if (ex == null)
				{
					typedValue = xmlQualifiedName;
					return null;
				}
			}
			return ex;
		}

		// Token: 0x040010C3 RID: 4291
		private static readonly Type s_atomicValueType = typeof(XmlQualifiedName);

		// Token: 0x040010C4 RID: 4292
		private static readonly Type s_listValueType = typeof(XmlQualifiedName[]);
	}
}
