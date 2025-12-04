using System;

namespace System.Xml.Schema
{
	// Token: 0x020002E6 RID: 742
	internal class Datatype_float : Datatype_anySimpleType
	{
		// Token: 0x06001ED1 RID: 7889 RVA: 0x0010D112 File Offset: 0x0010BD12
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlNumeric2Converter.Create(schemaType);
		}

		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x06001ED2 RID: 7890 RVA: 0x0010D11A File Offset: 0x0010BD1A
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return DatatypeImplementation.numeric2FacetsChecker;
			}
		}

		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x06001ED3 RID: 7891 RVA: 0x0010D121 File Offset: 0x0010BD21
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Float;
			}
		}

		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x06001ED4 RID: 7892 RVA: 0x0010D125 File Offset: 0x0010BD25
		public override Type ValueType
		{
			get
			{
				return Datatype_float.s_atomicValueType;
			}
		}

		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x06001ED5 RID: 7893 RVA: 0x0010D12C File Offset: 0x0010BD2C
		internal override Type ListValueType
		{
			get
			{
				return Datatype_float.s_listValueType;
			}
		}

		// Token: 0x17000960 RID: 2400
		// (get) Token: 0x06001ED6 RID: 7894 RVA: 0x000705DA File Offset: 0x0006F1DA
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Collapse;
			}
		}

		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x06001ED7 RID: 7895 RVA: 0x0010D133 File Offset: 0x0010BD33
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return RestrictionFlags.Pattern | RestrictionFlags.Enumeration | RestrictionFlags.WhiteSpace | RestrictionFlags.MaxInclusive | RestrictionFlags.MaxExclusive | RestrictionFlags.MinInclusive | RestrictionFlags.MinExclusive;
			}
		}

		// Token: 0x06001ED8 RID: 7896 RVA: 0x0010D13C File Offset: 0x0010BD3C
		internal override int Compare(object value1, object value2)
		{
			return ((float)value1).CompareTo((float)value2);
		}

		// Token: 0x06001ED9 RID: 7897 RVA: 0x0010D160 File Offset: 0x0010BD60
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = DatatypeImplementation.numeric2FacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				float num;
				ex = XmlConvert.TryToSingle(s, out num);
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

		// Token: 0x040010B1 RID: 4273
		private static readonly Type s_atomicValueType = typeof(float);

		// Token: 0x040010B2 RID: 4274
		private static readonly Type s_listValueType = typeof(float[]);
	}
}
