using System;

namespace System.Xml.Schema
{
	// Token: 0x020002E1 RID: 737
	internal class Datatype_anySimpleType : DatatypeImplementation
	{
		// Token: 0x06001EAA RID: 7850 RVA: 0x0010CFBC File Offset: 0x0010BBBC
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlUntypedConverter.Untyped;
		}

		// Token: 0x17000946 RID: 2374
		// (get) Token: 0x06001EAB RID: 7851 RVA: 0x0010C4C6 File Offset: 0x0010B0C6
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return DatatypeImplementation.miscFacetsChecker;
			}
		}

		// Token: 0x17000947 RID: 2375
		// (get) Token: 0x06001EAC RID: 7852 RVA: 0x0010CFC3 File Offset: 0x0010BBC3
		public override Type ValueType
		{
			get
			{
				return Datatype_anySimpleType.s_atomicValueType;
			}
		}

		// Token: 0x17000948 RID: 2376
		// (get) Token: 0x06001EAD RID: 7853 RVA: 0x000EAEFF File Offset: 0x000E9AFF
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.AnyAtomicType;
			}
		}

		// Token: 0x17000949 RID: 2377
		// (get) Token: 0x06001EAE RID: 7854 RVA: 0x0010CFCA File Offset: 0x0010BBCA
		internal override Type ListValueType
		{
			get
			{
				return Datatype_anySimpleType.s_listValueType;
			}
		}

		// Token: 0x1700094A RID: 2378
		// (get) Token: 0x06001EAF RID: 7855 RVA: 0x0009F692 File Offset: 0x0009E292
		public override XmlTokenizedType TokenizedType
		{
			get
			{
				return XmlTokenizedType.None;
			}
		}

		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x06001EB0 RID: 7856 RVA: 0x00070238 File Offset: 0x0006EE38
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return (RestrictionFlags)0;
			}
		}

		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x06001EB1 RID: 7857 RVA: 0x000705DA File Offset: 0x0006F1DA
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Collapse;
			}
		}

		// Token: 0x06001EB2 RID: 7858 RVA: 0x0010CFD1 File Offset: 0x0010BBD1
		internal override int Compare(object value1, object value2)
		{
			return string.Compare(value1.ToString(), value2.ToString(), StringComparison.Ordinal);
		}

		// Token: 0x06001EB3 RID: 7859 RVA: 0x0010CFE5 File Offset: 0x0010BBE5
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = XmlComplianceUtil.NonCDataNormalize(s);
			return null;
		}

		// Token: 0x040010AD RID: 4269
		private static readonly Type s_atomicValueType = typeof(string);

		// Token: 0x040010AE RID: 4270
		private static readonly Type s_listValueType = typeof(string[]);
	}
}
