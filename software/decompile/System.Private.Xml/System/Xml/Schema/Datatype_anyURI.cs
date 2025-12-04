using System;

namespace System.Xml.Schema
{
	// Token: 0x020002FB RID: 763
	internal class Datatype_anyURI : Datatype_anySimpleType
	{
		// Token: 0x06001F37 RID: 7991 RVA: 0x0010D338 File Offset: 0x0010BF38
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlMiscConverter.Create(schemaType);
		}

		// Token: 0x1700098F RID: 2447
		// (get) Token: 0x06001F38 RID: 7992 RVA: 0x0010D038 File Offset: 0x0010BC38
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return DatatypeImplementation.stringFacetsChecker;
			}
		}

		// Token: 0x17000990 RID: 2448
		// (get) Token: 0x06001F39 RID: 7993 RVA: 0x0010D814 File Offset: 0x0010C414
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.AnyUri;
			}
		}

		// Token: 0x17000991 RID: 2449
		// (get) Token: 0x06001F3A RID: 7994 RVA: 0x0010D818 File Offset: 0x0010C418
		public override Type ValueType
		{
			get
			{
				return Datatype_anyURI.s_atomicValueType;
			}
		}

		// Token: 0x17000992 RID: 2450
		// (get) Token: 0x06001F3B RID: 7995 RVA: 0x0007108E File Offset: 0x0006FC8E
		internal override bool HasValueFacets
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000993 RID: 2451
		// (get) Token: 0x06001F3C RID: 7996 RVA: 0x0010D81F File Offset: 0x0010C41F
		internal override Type ListValueType
		{
			get
			{
				return Datatype_anyURI.s_listValueType;
			}
		}

		// Token: 0x17000994 RID: 2452
		// (get) Token: 0x06001F3D RID: 7997 RVA: 0x000705DA File Offset: 0x0006F1DA
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Collapse;
			}
		}

		// Token: 0x17000995 RID: 2453
		// (get) Token: 0x06001F3E RID: 7998 RVA: 0x0010C9BA File Offset: 0x0010B5BA
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return RestrictionFlags.Length | RestrictionFlags.MinLength | RestrictionFlags.MaxLength | RestrictionFlags.Pattern | RestrictionFlags.Enumeration | RestrictionFlags.WhiteSpace;
			}
		}

		// Token: 0x06001F3F RID: 7999 RVA: 0x0010D826 File Offset: 0x0010C426
		internal override int Compare(object value1, object value2)
		{
			if (!((Uri)value1).Equals((Uri)value2))
			{
				return -1;
			}
			return 0;
		}

		// Token: 0x06001F40 RID: 8000 RVA: 0x0010D840 File Offset: 0x0010C440
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = DatatypeImplementation.stringFacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				Uri uri;
				ex = XmlConvert.TryToUri(s, out uri);
				if (ex == null)
				{
					string originalString = uri.OriginalString;
					ex = ((StringFacetsChecker)DatatypeImplementation.stringFacetsChecker).CheckValueFacets(originalString, this, false);
					if (ex == null)
					{
						typedValue = uri;
						return null;
					}
				}
			}
			return ex;
		}

		// Token: 0x040010C1 RID: 4289
		private static readonly Type s_atomicValueType = typeof(Uri);

		// Token: 0x040010C2 RID: 4290
		private static readonly Type s_listValueType = typeof(Uri[]);
	}
}
