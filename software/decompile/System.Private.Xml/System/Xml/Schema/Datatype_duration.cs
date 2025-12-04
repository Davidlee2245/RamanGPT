using System;

namespace System.Xml.Schema
{
	// Token: 0x020002E9 RID: 745
	internal class Datatype_duration : Datatype_anySimpleType
	{
		// Token: 0x06001EF2 RID: 7922 RVA: 0x0010D338 File Offset: 0x0010BF38
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlMiscConverter.Create(schemaType);
		}

		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x06001EF3 RID: 7923 RVA: 0x0010D340 File Offset: 0x0010BF40
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return DatatypeImplementation.durationFacetsChecker;
			}
		}

		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x06001EF4 RID: 7924 RVA: 0x000E8C0B File Offset: 0x000E780B
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Duration;
			}
		}

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x06001EF5 RID: 7925 RVA: 0x0010D347 File Offset: 0x0010BF47
		public override Type ValueType
		{
			get
			{
				return Datatype_duration.s_atomicValueType;
			}
		}

		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x06001EF6 RID: 7926 RVA: 0x0010D34E File Offset: 0x0010BF4E
		internal override Type ListValueType
		{
			get
			{
				return Datatype_duration.s_listValueType;
			}
		}

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x06001EF7 RID: 7927 RVA: 0x000705DA File Offset: 0x0006F1DA
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Collapse;
			}
		}

		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x06001EF8 RID: 7928 RVA: 0x0010D133 File Offset: 0x0010BD33
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return RestrictionFlags.Pattern | RestrictionFlags.Enumeration | RestrictionFlags.WhiteSpace | RestrictionFlags.MaxInclusive | RestrictionFlags.MaxExclusive | RestrictionFlags.MinInclusive | RestrictionFlags.MinExclusive;
			}
		}

		// Token: 0x06001EF9 RID: 7929 RVA: 0x0010D358 File Offset: 0x0010BF58
		internal override int Compare(object value1, object value2)
		{
			return ((TimeSpan)value1).CompareTo((TimeSpan)value2);
		}

		// Token: 0x06001EFA RID: 7930 RVA: 0x0010D37C File Offset: 0x0010BF7C
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			if (s == null || s.Length == 0)
			{
				return new XmlSchemaException(SR.Sch_EmptyAttributeValue, string.Empty);
			}
			Exception ex = DatatypeImplementation.durationFacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				TimeSpan timeSpan;
				ex = XmlConvert.TryToTimeSpan(s, out timeSpan);
				if (ex == null)
				{
					ex = DatatypeImplementation.durationFacetsChecker.CheckValueFacets(timeSpan, this);
					if (ex == null)
					{
						typedValue = timeSpan;
						return null;
					}
				}
			}
			return ex;
		}

		// Token: 0x040010B8 RID: 4280
		private static readonly Type s_atomicValueType = typeof(TimeSpan);

		// Token: 0x040010B9 RID: 4281
		private static readonly Type s_listValueType = typeof(TimeSpan[]);
	}
}
