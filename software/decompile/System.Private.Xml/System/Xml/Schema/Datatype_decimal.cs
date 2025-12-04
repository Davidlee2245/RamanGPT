using System;

namespace System.Xml.Schema
{
	// Token: 0x020002E8 RID: 744
	internal class Datatype_decimal : Datatype_anySimpleType
	{
		// Token: 0x06001EE7 RID: 7911 RVA: 0x0010D266 File Offset: 0x0010BE66
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlNumeric10Converter.Create(schemaType);
		}

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x06001EE8 RID: 7912 RVA: 0x0010D26E File Offset: 0x0010BE6E
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return Datatype_decimal.s_numeric10FacetsChecker;
			}
		}

		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x06001EE9 RID: 7913 RVA: 0x000F25A5 File Offset: 0x000F11A5
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Decimal;
			}
		}

		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x06001EEA RID: 7914 RVA: 0x0010D275 File Offset: 0x0010BE75
		public override Type ValueType
		{
			get
			{
				return Datatype_decimal.s_atomicValueType;
			}
		}

		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x06001EEB RID: 7915 RVA: 0x0010D27C File Offset: 0x0010BE7C
		internal override Type ListValueType
		{
			get
			{
				return Datatype_decimal.s_listValueType;
			}
		}

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x06001EEC RID: 7916 RVA: 0x000705DA File Offset: 0x0006F1DA
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Collapse;
			}
		}

		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x06001EED RID: 7917 RVA: 0x0010D283 File Offset: 0x0010BE83
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return RestrictionFlags.Pattern | RestrictionFlags.Enumeration | RestrictionFlags.WhiteSpace | RestrictionFlags.MaxInclusive | RestrictionFlags.MaxExclusive | RestrictionFlags.MinInclusive | RestrictionFlags.MinExclusive | RestrictionFlags.TotalDigits | RestrictionFlags.FractionDigits;
			}
		}

		// Token: 0x06001EEE RID: 7918 RVA: 0x0010D28C File Offset: 0x0010BE8C
		internal override int Compare(object value1, object value2)
		{
			return ((decimal)value1).CompareTo((decimal)value2);
		}

		// Token: 0x06001EEF RID: 7919 RVA: 0x0010D2B0 File Offset: 0x0010BEB0
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = Datatype_decimal.s_numeric10FacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				decimal num;
				ex = XmlConvert.TryToDecimal(s, out num);
				if (ex == null)
				{
					ex = Datatype_decimal.s_numeric10FacetsChecker.CheckValueFacets(num, this);
					if (ex == null)
					{
						typedValue = num;
						return null;
					}
				}
			}
			return ex;
		}

		// Token: 0x040010B5 RID: 4277
		private static readonly Type s_atomicValueType = typeof(decimal);

		// Token: 0x040010B6 RID: 4278
		private static readonly Type s_listValueType = typeof(decimal[]);

		// Token: 0x040010B7 RID: 4279
		private static readonly FacetsChecker s_numeric10FacetsChecker = new Numeric10FacetsChecker(decimal.MinValue, decimal.MaxValue);
	}
}
