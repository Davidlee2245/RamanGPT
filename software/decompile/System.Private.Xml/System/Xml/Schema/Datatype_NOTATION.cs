using System;

namespace System.Xml.Schema
{
	// Token: 0x02000308 RID: 776
	internal class Datatype_NOTATION : Datatype_anySimpleType
	{
		// Token: 0x06001F6D RID: 8045 RVA: 0x0010D338 File Offset: 0x0010BF38
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlMiscConverter.Create(schemaType);
		}

		// Token: 0x170009B0 RID: 2480
		// (get) Token: 0x06001F6E RID: 8046 RVA: 0x0010D8B2 File Offset: 0x0010C4B2
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return DatatypeImplementation.qnameFacetsChecker;
			}
		}

		// Token: 0x170009B1 RID: 2481
		// (get) Token: 0x06001F6F RID: 8047 RVA: 0x0010DA09 File Offset: 0x0010C609
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Notation;
			}
		}

		// Token: 0x170009B2 RID: 2482
		// (get) Token: 0x06001F70 RID: 8048 RVA: 0x000E899D File Offset: 0x000E759D
		public override XmlTokenizedType TokenizedType
		{
			get
			{
				return XmlTokenizedType.NOTATION;
			}
		}

		// Token: 0x170009B3 RID: 2483
		// (get) Token: 0x06001F71 RID: 8049 RVA: 0x0010C9BA File Offset: 0x0010B5BA
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return RestrictionFlags.Length | RestrictionFlags.MinLength | RestrictionFlags.MaxLength | RestrictionFlags.Pattern | RestrictionFlags.Enumeration | RestrictionFlags.WhiteSpace;
			}
		}

		// Token: 0x170009B4 RID: 2484
		// (get) Token: 0x06001F72 RID: 8050 RVA: 0x0010DA0D File Offset: 0x0010C60D
		public override Type ValueType
		{
			get
			{
				return Datatype_NOTATION.s_atomicValueType;
			}
		}

		// Token: 0x170009B5 RID: 2485
		// (get) Token: 0x06001F73 RID: 8051 RVA: 0x0010DA14 File Offset: 0x0010C614
		internal override Type ListValueType
		{
			get
			{
				return Datatype_NOTATION.s_listValueType;
			}
		}

		// Token: 0x170009B6 RID: 2486
		// (get) Token: 0x06001F74 RID: 8052 RVA: 0x000705DA File Offset: 0x0006F1DA
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Collapse;
			}
		}

		// Token: 0x06001F75 RID: 8053 RVA: 0x0010D8CC File Offset: 0x0010C4CC
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			if (s == null || s.Length == 0)
			{
				return new XmlSchemaException(SR.Sch_EmptyAttributeValue, string.Empty);
			}
			Exception ex = DatatypeImplementation.qnameFacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				XmlQualifiedName xmlQualifiedName = null;
				try
				{
					string text;
					xmlQualifiedName = XmlQualifiedName.Parse(s, nsmgr, out text);
				}
				catch (ArgumentException result)
				{
					return result;
				}
				catch (XmlException result2)
				{
					return result2;
				}
				ex = DatatypeImplementation.qnameFacetsChecker.CheckValueFacets(xmlQualifiedName, this);
				if (ex == null)
				{
					typedValue = xmlQualifiedName;
					return null;
				}
			}
			return ex;
		}

		// Token: 0x06001F76 RID: 8054 RVA: 0x0010DA1C File Offset: 0x0010C61C
		internal override void VerifySchemaValid(XmlSchemaObjectTable notations, XmlSchemaObject caller)
		{
			for (Datatype_NOTATION datatype_NOTATION = this; datatype_NOTATION != null; datatype_NOTATION = (Datatype_NOTATION)datatype_NOTATION.Base)
			{
				if (datatype_NOTATION.Restriction != null && (datatype_NOTATION.Restriction.Flags & RestrictionFlags.Enumeration) != (RestrictionFlags)0)
				{
					for (int i = 0; i < datatype_NOTATION.Restriction.Enumeration.Count; i++)
					{
						XmlQualifiedName name = (XmlQualifiedName)datatype_NOTATION.Restriction.Enumeration[i];
						if (!notations.Contains(name))
						{
							throw new XmlSchemaException(SR.Sch_NotationRequired, caller);
						}
					}
					return;
				}
			}
			throw new XmlSchemaException(SR.Sch_NotationRequired, caller);
		}

		// Token: 0x040010C5 RID: 4293
		private static readonly Type s_atomicValueType = typeof(XmlQualifiedName);

		// Token: 0x040010C6 RID: 4294
		private static readonly Type s_listValueType = typeof(XmlQualifiedName[]);
	}
}
