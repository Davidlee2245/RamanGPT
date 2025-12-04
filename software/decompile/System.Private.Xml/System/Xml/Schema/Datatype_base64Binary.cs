using System;

namespace System.Xml.Schema
{
	// Token: 0x020002FA RID: 762
	internal class Datatype_base64Binary : Datatype_anySimpleType
	{
		// Token: 0x06001F2C RID: 7980 RVA: 0x0010D338 File Offset: 0x0010BF38
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlMiscConverter.Create(schemaType);
		}

		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x06001F2D RID: 7981 RVA: 0x0010D6BA File Offset: 0x0010C2BA
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return DatatypeImplementation.binaryFacetsChecker;
			}
		}

		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x06001F2E RID: 7982 RVA: 0x0010D774 File Offset: 0x0010C374
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Base64Binary;
			}
		}

		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x06001F2F RID: 7983 RVA: 0x0010D778 File Offset: 0x0010C378
		public override Type ValueType
		{
			get
			{
				return Datatype_base64Binary.s_atomicValueType;
			}
		}

		// Token: 0x1700098C RID: 2444
		// (get) Token: 0x06001F30 RID: 7984 RVA: 0x0010D77F File Offset: 0x0010C37F
		internal override Type ListValueType
		{
			get
			{
				return Datatype_base64Binary.s_listValueType;
			}
		}

		// Token: 0x1700098D RID: 2445
		// (get) Token: 0x06001F31 RID: 7985 RVA: 0x000705DA File Offset: 0x0006F1DA
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Collapse;
			}
		}

		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x06001F32 RID: 7986 RVA: 0x0010C9BA File Offset: 0x0010B5BA
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return RestrictionFlags.Length | RestrictionFlags.MinLength | RestrictionFlags.MaxLength | RestrictionFlags.Pattern | RestrictionFlags.Enumeration | RestrictionFlags.WhiteSpace;
			}
		}

		// Token: 0x06001F33 RID: 7987 RVA: 0x0010D6D3 File Offset: 0x0010C2D3
		internal override int Compare(object value1, object value2)
		{
			return base.Compare((byte[])value1, (byte[])value2);
		}

		// Token: 0x06001F34 RID: 7988 RVA: 0x0010D788 File Offset: 0x0010C388
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = DatatypeImplementation.binaryFacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				byte[] array = null;
				try
				{
					array = Convert.FromBase64String(s);
				}
				catch (ArgumentException result)
				{
					return result;
				}
				catch (FormatException result2)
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

		// Token: 0x040010BF RID: 4287
		private static readonly Type s_atomicValueType = typeof(byte[]);

		// Token: 0x040010C0 RID: 4288
		private static readonly Type s_listValueType = typeof(byte[][]);
	}
}
