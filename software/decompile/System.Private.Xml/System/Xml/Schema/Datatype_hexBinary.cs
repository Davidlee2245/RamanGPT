using System;

namespace System.Xml.Schema
{
	// Token: 0x020002F9 RID: 761
	internal class Datatype_hexBinary : Datatype_anySimpleType
	{
		// Token: 0x06001F21 RID: 7969 RVA: 0x0010D338 File Offset: 0x0010BF38
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlMiscConverter.Create(schemaType);
		}

		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x06001F22 RID: 7970 RVA: 0x0010D6BA File Offset: 0x0010C2BA
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return DatatypeImplementation.binaryFacetsChecker;
			}
		}

		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x06001F23 RID: 7971 RVA: 0x0010D6C1 File Offset: 0x0010C2C1
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.HexBinary;
			}
		}

		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x06001F24 RID: 7972 RVA: 0x0010D6C5 File Offset: 0x0010C2C5
		public override Type ValueType
		{
			get
			{
				return Datatype_hexBinary.s_atomicValueType;
			}
		}

		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x06001F25 RID: 7973 RVA: 0x0010D6CC File Offset: 0x0010C2CC
		internal override Type ListValueType
		{
			get
			{
				return Datatype_hexBinary.s_listValueType;
			}
		}

		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x06001F26 RID: 7974 RVA: 0x000705DA File Offset: 0x0006F1DA
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Collapse;
			}
		}

		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x06001F27 RID: 7975 RVA: 0x0010C9BA File Offset: 0x0010B5BA
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return RestrictionFlags.Length | RestrictionFlags.MinLength | RestrictionFlags.MaxLength | RestrictionFlags.Pattern | RestrictionFlags.Enumeration | RestrictionFlags.WhiteSpace;
			}
		}

		// Token: 0x06001F28 RID: 7976 RVA: 0x0010D6D3 File Offset: 0x0010C2D3
		internal override int Compare(object value1, object value2)
		{
			return base.Compare((byte[])value1, (byte[])value2);
		}

		// Token: 0x06001F29 RID: 7977 RVA: 0x0010D6E8 File Offset: 0x0010C2E8
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = DatatypeImplementation.binaryFacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				byte[] array = null;
				try
				{
					array = XmlConvert.FromBinHexString(s, false);
				}
				catch (ArgumentException result)
				{
					return result;
				}
				catch (XmlException result2)
				{
					return result2;
				}
				ex = DatatypeImplementation.binaryFacetsChecker.CheckValueFacets(array, this);
				if (ex == null)
				{
					typedValue = array;
					return null;
				}
			}
			return ex;
		}

		// Token: 0x040010BD RID: 4285
		private static readonly Type s_atomicValueType = typeof(byte[]);

		// Token: 0x040010BE RID: 4286
		private static readonly Type s_listValueType = typeof(byte[][]);
	}
}
