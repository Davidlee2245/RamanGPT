using System;

namespace System.Xml.Schema
{
	// Token: 0x020002E7 RID: 743
	internal class Datatype_double : Datatype_anySimpleType
	{
		// Token: 0x06001EDC RID: 7900 RVA: 0x0010D112 File Offset: 0x0010BD12
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlNumeric2Converter.Create(schemaType);
		}

		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x06001EDD RID: 7901 RVA: 0x0010D11A File Offset: 0x0010BD1A
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return DatatypeImplementation.numeric2FacetsChecker;
			}
		}

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x06001EDE RID: 7902 RVA: 0x00072418 File Offset: 0x00071018
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Double;
			}
		}

		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x06001EDF RID: 7903 RVA: 0x0010D1CA File Offset: 0x0010BDCA
		public override Type ValueType
		{
			get
			{
				return Datatype_double.s_atomicValueType;
			}
		}

		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x06001EE0 RID: 7904 RVA: 0x0010D1D1 File Offset: 0x0010BDD1
		internal override Type ListValueType
		{
			get
			{
				return Datatype_double.s_listValueType;
			}
		}

		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x06001EE1 RID: 7905 RVA: 0x000705DA File Offset: 0x0006F1DA
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Collapse;
			}
		}

		// Token: 0x17000967 RID: 2407
		// (get) Token: 0x06001EE2 RID: 7906 RVA: 0x0010D133 File Offset: 0x0010BD33
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return RestrictionFlags.Pattern | RestrictionFlags.Enumeration | RestrictionFlags.WhiteSpace | RestrictionFlags.MaxInclusive | RestrictionFlags.MaxExclusive | RestrictionFlags.MinInclusive | RestrictionFlags.MinExclusive;
			}
		}

		// Token: 0x06001EE3 RID: 7907 RVA: 0x0010D1D8 File Offset: 0x0010BDD8
		internal override int Compare(object value1, object value2)
		{
			return ((double)value1).CompareTo((double)value2);
		}

		// Token: 0x06001EE4 RID: 7908 RVA: 0x0010D1FC File Offset: 0x0010BDFC
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = DatatypeImplementation.numeric2FacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				double num;
				ex = XmlConvert.TryToDouble(s, out num);
				if (ex == null)
				{
					ex = DatatypeImplementation.numeric2FacetsChecker.CheckValueFacets(num, this);
					if (ex == null)
					{
						typedValue = num;
						return null;
					}
				}
			}
			return ex;
		}

		// Token: 0x040010B3 RID: 4275
		private static readonly Type s_atomicValueType = typeof(double);

		// Token: 0x040010B4 RID: 4276
		private static readonly Type s_listValueType = typeof(double[]);
	}
}
