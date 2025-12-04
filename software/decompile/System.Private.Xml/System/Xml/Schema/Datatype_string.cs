using System;

namespace System.Xml.Schema
{
	// Token: 0x020002E4 RID: 740
	internal class Datatype_string : Datatype_anySimpleType
	{
		// Token: 0x06001EBE RID: 7870 RVA: 0x0010D030 File Offset: 0x0010BC30
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlStringConverter.Create(schemaType);
		}

		// Token: 0x17000951 RID: 2385
		// (get) Token: 0x06001EBF RID: 7871 RVA: 0x00070238 File Offset: 0x0006EE38
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Preserve;
			}
		}

		// Token: 0x17000952 RID: 2386
		// (get) Token: 0x06001EC0 RID: 7872 RVA: 0x0010D038 File Offset: 0x0010BC38
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return DatatypeImplementation.stringFacetsChecker;
			}
		}

		// Token: 0x17000953 RID: 2387
		// (get) Token: 0x06001EC1 RID: 7873 RVA: 0x0009F692 File Offset: 0x0009E292
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.String;
			}
		}

		// Token: 0x17000954 RID: 2388
		// (get) Token: 0x06001EC2 RID: 7874 RVA: 0x00070238 File Offset: 0x0006EE38
		public override XmlTokenizedType TokenizedType
		{
			get
			{
				return XmlTokenizedType.CDATA;
			}
		}

		// Token: 0x17000955 RID: 2389
		// (get) Token: 0x06001EC3 RID: 7875 RVA: 0x0010C9BA File Offset: 0x0010B5BA
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return RestrictionFlags.Length | RestrictionFlags.MinLength | RestrictionFlags.MaxLength | RestrictionFlags.Pattern | RestrictionFlags.Enumeration | RestrictionFlags.WhiteSpace;
			}
		}

		// Token: 0x06001EC4 RID: 7876 RVA: 0x0010D040 File Offset: 0x0010BC40
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = DatatypeImplementation.stringFacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				ex = DatatypeImplementation.stringFacetsChecker.CheckValueFacets(s, this);
				if (ex == null)
				{
					typedValue = s;
					return null;
				}
			}
			return ex;
		}
	}
}
