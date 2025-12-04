using System;

namespace System.Xml.Schema
{
	// Token: 0x020002EC RID: 748
	internal class Datatype_dateTimeBase : Datatype_anySimpleType
	{
		// Token: 0x06001F03 RID: 7939 RVA: 0x0010D4FC File Offset: 0x0010C0FC
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlDateTimeConverter.Create(schemaType);
		}

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x06001F04 RID: 7940 RVA: 0x0010D504 File Offset: 0x0010C104
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return DatatypeImplementation.dateTimeFacetsChecker;
			}
		}

		// Token: 0x17000977 RID: 2423
		// (get) Token: 0x06001F05 RID: 7941 RVA: 0x0010D50B File Offset: 0x0010C10B
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.DateTime;
			}
		}

		// Token: 0x06001F06 RID: 7942 RVA: 0x0010D50F File Offset: 0x0010C10F
		internal Datatype_dateTimeBase(XsdDateTimeFlags dateTimeFlags)
		{
			this._dateTimeFlags = dateTimeFlags;
		}

		// Token: 0x17000978 RID: 2424
		// (get) Token: 0x06001F07 RID: 7943 RVA: 0x0010D51E File Offset: 0x0010C11E
		public override Type ValueType
		{
			get
			{
				return Datatype_dateTimeBase.s_atomicValueType;
			}
		}

		// Token: 0x17000979 RID: 2425
		// (get) Token: 0x06001F08 RID: 7944 RVA: 0x0010D525 File Offset: 0x0010C125
		internal override Type ListValueType
		{
			get
			{
				return Datatype_dateTimeBase.s_listValueType;
			}
		}

		// Token: 0x1700097A RID: 2426
		// (get) Token: 0x06001F09 RID: 7945 RVA: 0x000705DA File Offset: 0x0006F1DA
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Collapse;
			}
		}

		// Token: 0x1700097B RID: 2427
		// (get) Token: 0x06001F0A RID: 7946 RVA: 0x0010D133 File Offset: 0x0010BD33
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return RestrictionFlags.Pattern | RestrictionFlags.Enumeration | RestrictionFlags.WhiteSpace | RestrictionFlags.MaxInclusive | RestrictionFlags.MaxExclusive | RestrictionFlags.MinInclusive | RestrictionFlags.MinExclusive;
			}
		}

		// Token: 0x06001F0B RID: 7947 RVA: 0x0010D52C File Offset: 0x0010C12C
		internal override int Compare(object value1, object value2)
		{
			DateTime dateTime = (DateTime)value1;
			DateTime value3 = (DateTime)value2;
			if (dateTime.Kind == DateTimeKind.Unspecified || value3.Kind == DateTimeKind.Unspecified)
			{
				return dateTime.CompareTo(value3);
			}
			return dateTime.ToUniversalTime().CompareTo(value3.ToUniversalTime());
		}

		// Token: 0x06001F0C RID: 7948 RVA: 0x0010D578 File Offset: 0x0010C178
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = DatatypeImplementation.dateTimeFacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				XsdDateTime xdt;
				if (!XsdDateTime.TryParse(s, this._dateTimeFlags, out xdt))
				{
					ex = new FormatException(SR.Format(SR.XmlConvert_BadFormat, s, this._dateTimeFlags.ToString()));
				}
				else
				{
					DateTime dateTime = DateTime.MinValue;
					try
					{
						dateTime = xdt;
					}
					catch (ArgumentException result)
					{
						return result;
					}
					ex = DatatypeImplementation.dateTimeFacetsChecker.CheckValueFacets(dateTime, this);
					if (ex == null)
					{
						typedValue = dateTime;
						return null;
					}
				}
			}
			return ex;
		}

		// Token: 0x040010BA RID: 4282
		private static readonly Type s_atomicValueType = typeof(DateTime);

		// Token: 0x040010BB RID: 4283
		private static readonly Type s_listValueType = typeof(DateTime[]);

		// Token: 0x040010BC RID: 4284
		private readonly XsdDateTimeFlags _dateTimeFlags;
	}
}
