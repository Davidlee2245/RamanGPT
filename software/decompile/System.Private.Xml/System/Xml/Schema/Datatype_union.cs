using System;

namespace System.Xml.Schema
{
	// Token: 0x020002E0 RID: 736
	internal class Datatype_union : Datatype_anySimpleType
	{
		// Token: 0x06001E9C RID: 7836 RVA: 0x0010CCC9 File Offset: 0x0010B8C9
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlUnionConverter.Create(schemaType);
		}

		// Token: 0x06001E9D RID: 7837 RVA: 0x0010CCD1 File Offset: 0x0010B8D1
		internal Datatype_union(XmlSchemaSimpleType[] types)
		{
			this._types = types;
		}

		// Token: 0x06001E9E RID: 7838 RVA: 0x0010CCE0 File Offset: 0x0010B8E0
		internal override int Compare(object value1, object value2)
		{
			XsdSimpleValue xsdSimpleValue = value1 as XsdSimpleValue;
			XsdSimpleValue xsdSimpleValue2 = value2 as XsdSimpleValue;
			if (xsdSimpleValue == null || xsdSimpleValue2 == null)
			{
				return -1;
			}
			XmlSchemaType xmlType = xsdSimpleValue.XmlType;
			XmlSchemaType xmlType2 = xsdSimpleValue2.XmlType;
			if (xmlType == xmlType2)
			{
				XmlSchemaDatatype datatype = xmlType.Datatype;
				return datatype.Compare(xsdSimpleValue.TypedValue, xsdSimpleValue2.TypedValue);
			}
			return -1;
		}

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x06001E9F RID: 7839 RVA: 0x0010CD32 File Offset: 0x0010B932
		public override Type ValueType
		{
			get
			{
				return Datatype_union.s_atomicValueType;
			}
		}

		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x06001EA0 RID: 7840 RVA: 0x000EAEFF File Offset: 0x000E9AFF
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.AnyAtomicType;
			}
		}

		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x06001EA1 RID: 7841 RVA: 0x0010CD39 File Offset: 0x0010B939
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return DatatypeImplementation.unionFacetsChecker;
			}
		}

		// Token: 0x17000943 RID: 2371
		// (get) Token: 0x06001EA2 RID: 7842 RVA: 0x0010CD40 File Offset: 0x0010B940
		internal override Type ListValueType
		{
			get
			{
				return Datatype_union.s_listValueType;
			}
		}

		// Token: 0x17000944 RID: 2372
		// (get) Token: 0x06001EA3 RID: 7843 RVA: 0x0010CD47 File Offset: 0x0010B947
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return RestrictionFlags.Pattern | RestrictionFlags.Enumeration;
			}
		}

		// Token: 0x17000945 RID: 2373
		// (get) Token: 0x06001EA4 RID: 7844 RVA: 0x0010CD4B File Offset: 0x0010B94B
		internal XmlSchemaSimpleType[] BaseMemberTypes
		{
			get
			{
				return this._types;
			}
		}

		// Token: 0x06001EA5 RID: 7845 RVA: 0x0010CD54 File Offset: 0x0010B954
		internal bool HasAtomicMembers()
		{
			for (int i = 0; i < this._types.Length; i++)
			{
				if (this._types[i].Datatype.Variety == XmlSchemaDatatypeVariety.List)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001EA6 RID: 7846 RVA: 0x0010CD8C File Offset: 0x0010B98C
		internal bool IsUnionBaseOf(DatatypeImplementation derivedType)
		{
			for (int i = 0; i < this._types.Length; i++)
			{
				if (derivedType.IsDerivedFrom(this._types[i].Datatype))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001EA7 RID: 7847 RVA: 0x0010CDC4 File Offset: 0x0010B9C4
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			XmlSchemaSimpleType xmlSchemaSimpleType = null;
			typedValue = null;
			Exception ex = DatatypeImplementation.unionFacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				for (int i = 0; i < this._types.Length; i++)
				{
					if (this._types[i].Datatype.TryParseValue(s, nameTable, nsmgr, out typedValue) == null)
					{
						xmlSchemaSimpleType = this._types[i];
						break;
					}
				}
				if (xmlSchemaSimpleType == null)
				{
					ex = new XmlSchemaException(SR.Sch_UnionFailedEx, s);
				}
				else
				{
					typedValue = new XsdSimpleValue(xmlSchemaSimpleType, typedValue);
					ex = DatatypeImplementation.unionFacetsChecker.CheckValueFacets(typedValue, this);
					if (ex == null)
					{
						return null;
					}
				}
			}
			return ex;
		}

		// Token: 0x06001EA8 RID: 7848 RVA: 0x0010CE54 File Offset: 0x0010BA54
		internal override Exception TryParseValue(object value, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			typedValue = null;
			string text = value as string;
			if (text != null)
			{
				return this.TryParseValue(text, nameTable, nsmgr, out typedValue);
			}
			object obj = null;
			XmlSchemaSimpleType st = null;
			for (int i = 0; i < this._types.Length; i++)
			{
				if (this._types[i].Datatype.TryParseValue(value, nameTable, nsmgr, out obj) == null)
				{
					st = this._types[i];
					break;
				}
			}
			Exception ex;
			if (obj != null)
			{
				try
				{
					if (this.HasLexicalFacets)
					{
						string text2 = (string)this.ValueConverter.ChangeType(obj, typeof(string), nsmgr);
						ex = DatatypeImplementation.unionFacetsChecker.CheckLexicalFacets(ref text2, this);
						if (ex != null)
						{
							return ex;
						}
					}
					typedValue = new XsdSimpleValue(st, obj);
					if (this.HasValueFacets)
					{
						ex = DatatypeImplementation.unionFacetsChecker.CheckValueFacets(typedValue, this);
						if (ex != null)
						{
							return ex;
						}
					}
					return null;
				}
				catch (FormatException ex2)
				{
					ex = ex2;
				}
				catch (InvalidCastException ex3)
				{
					ex = ex3;
				}
				catch (OverflowException ex4)
				{
					ex = ex4;
				}
				catch (ArgumentException ex5)
				{
					ex = ex5;
				}
				return ex;
			}
			ex = new XmlSchemaException(SR.Sch_UnionFailedEx, value.ToString());
			return ex;
		}

		// Token: 0x040010AA RID: 4266
		private static readonly Type s_atomicValueType = typeof(object);

		// Token: 0x040010AB RID: 4267
		private static readonly Type s_listValueType = typeof(object[]);

		// Token: 0x040010AC RID: 4268
		private readonly XmlSchemaSimpleType[] _types;
	}
}
