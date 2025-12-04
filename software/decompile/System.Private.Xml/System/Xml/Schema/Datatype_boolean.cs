using System;

namespace System.Xml.Schema
{
	// Token: 0x020002E5 RID: 741
	internal class Datatype_boolean : Datatype_anySimpleType
	{
		// Token: 0x06001EC6 RID: 7878 RVA: 0x0010D079 File Offset: 0x0010BC79
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlBooleanConverter.Create(schemaType);
		}

		// Token: 0x17000956 RID: 2390
		// (get) Token: 0x06001EC7 RID: 7879 RVA: 0x0010C4C6 File Offset: 0x0010B0C6
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return DatatypeImplementation.miscFacetsChecker;
			}
		}

		// Token: 0x17000957 RID: 2391
		// (get) Token: 0x06001EC8 RID: 7880 RVA: 0x000F285C File Offset: 0x000F145C
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Boolean;
			}
		}

		// Token: 0x17000958 RID: 2392
		// (get) Token: 0x06001EC9 RID: 7881 RVA: 0x0010D081 File Offset: 0x0010BC81
		public override Type ValueType
		{
			get
			{
				return Datatype_boolean.s_atomicValueType;
			}
		}

		// Token: 0x17000959 RID: 2393
		// (get) Token: 0x06001ECA RID: 7882 RVA: 0x0010D088 File Offset: 0x0010BC88
		internal override Type ListValueType
		{
			get
			{
				return Datatype_boolean.s_listValueType;
			}
		}

		// Token: 0x1700095A RID: 2394
		// (get) Token: 0x06001ECB RID: 7883 RVA: 0x000705DA File Offset: 0x0006F1DA
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Collapse;
			}
		}

		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x06001ECC RID: 7884 RVA: 0x0010D08F File Offset: 0x0010BC8F
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return RestrictionFlags.Pattern | RestrictionFlags.WhiteSpace;
			}
		}

		// Token: 0x06001ECD RID: 7885 RVA: 0x0010D094 File Offset: 0x0010BC94
		internal override int Compare(object value1, object value2)
		{
			return ((bool)value1).CompareTo((bool)value2);
		}

		// Token: 0x06001ECE RID: 7886 RVA: 0x0010D0B8 File Offset: 0x0010BCB8
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = DatatypeImplementation.miscFacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				bool flag;
				ex = XmlConvert.TryToBoolean(s, out flag);
				if (ex == null)
				{
					typedValue = flag;
					return null;
				}
			}
			return ex;
		}

		// Token: 0x040010AF RID: 4271
		private static readonly Type s_atomicValueType = typeof(bool);

		// Token: 0x040010B0 RID: 4272
		private static readonly Type s_listValueType = typeof(bool[]);
	}
}
