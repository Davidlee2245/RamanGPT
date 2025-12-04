using System;
using System.Collections;

namespace System.Xml.Schema
{
	// Token: 0x020002DF RID: 735
	internal class Datatype_List : Datatype_anySimpleType
	{
		// Token: 0x06001E90 RID: 7824 RVA: 0x0010C810 File Offset: 0x0010B410
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			XmlSchemaType xmlSchemaType = null;
			XmlSchemaComplexType xmlSchemaComplexType = schemaType as XmlSchemaComplexType;
			XmlSchemaSimpleType xmlSchemaSimpleType;
			if (xmlSchemaComplexType != null)
			{
				do
				{
					xmlSchemaSimpleType = (xmlSchemaComplexType.BaseXmlSchemaType as XmlSchemaSimpleType);
					if (xmlSchemaSimpleType != null)
					{
						break;
					}
					xmlSchemaComplexType = (xmlSchemaComplexType.BaseXmlSchemaType as XmlSchemaComplexType);
					if (xmlSchemaComplexType == null)
					{
						break;
					}
				}
				while (xmlSchemaComplexType != XmlSchemaComplexType.AnyType);
			}
			else
			{
				xmlSchemaSimpleType = (schemaType as XmlSchemaSimpleType);
			}
			if (xmlSchemaSimpleType != null)
			{
				XmlSchemaSimpleTypeList xmlSchemaSimpleTypeList;
				for (;;)
				{
					xmlSchemaSimpleTypeList = (xmlSchemaSimpleType.Content as XmlSchemaSimpleTypeList);
					if (xmlSchemaSimpleTypeList != null)
					{
						break;
					}
					xmlSchemaSimpleType = (xmlSchemaSimpleType.BaseXmlSchemaType as XmlSchemaSimpleType);
					if (xmlSchemaSimpleType == null || xmlSchemaSimpleType == DatatypeImplementation.AnySimpleType)
					{
						goto IL_6D;
					}
				}
				xmlSchemaType = xmlSchemaSimpleTypeList.BaseItemType;
			}
			IL_6D:
			if (xmlSchemaType == null)
			{
				xmlSchemaType = DatatypeImplementation.GetSimpleTypeFromTypeCode(schemaType.Datatype.TypeCode);
			}
			return XmlListConverter.Create(xmlSchemaType.ValueConverter);
		}

		// Token: 0x06001E91 RID: 7825 RVA: 0x0010C8A9 File Offset: 0x0010B4A9
		internal Datatype_List(DatatypeImplementation type, int minListSize)
		{
			this._itemType = type;
			this._minListSize = minListSize;
		}

		// Token: 0x06001E92 RID: 7826 RVA: 0x0010C8C0 File Offset: 0x0010B4C0
		internal override int Compare(object value1, object value2)
		{
			Array array = (Array)value1;
			Array array2 = (Array)value2;
			int length = array.Length;
			if (length != array2.Length)
			{
				return -1;
			}
			XmlAtomicValue[] array3 = array as XmlAtomicValue[];
			if (array3 != null)
			{
				XmlAtomicValue[] array4 = array2 as XmlAtomicValue[];
				for (int i = 0; i < array3.Length; i++)
				{
					XmlSchemaType xmlType = array3[i].XmlType;
					if (xmlType != array4[i].XmlType || !xmlType.Datatype.IsEqual(array3[i].TypedValue, array4[i].TypedValue))
					{
						return -1;
					}
				}
				return 0;
			}
			for (int j = 0; j < array.Length; j++)
			{
				if (this._itemType.Compare(array.GetValue(j), array2.GetValue(j)) != 0)
				{
					return -1;
				}
			}
			return 0;
		}

		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x06001E93 RID: 7827 RVA: 0x0010C984 File Offset: 0x0010B584
		public override Type ValueType
		{
			get
			{
				return this.ListValueType;
			}
		}

		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x06001E94 RID: 7828 RVA: 0x0010C98C File Offset: 0x0010B58C
		public override XmlTokenizedType TokenizedType
		{
			get
			{
				return this._itemType.TokenizedType;
			}
		}

		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x06001E95 RID: 7829 RVA: 0x0010C999 File Offset: 0x0010B599
		internal override Type ListValueType
		{
			get
			{
				return this._itemType.ListValueType;
			}
		}

		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x06001E96 RID: 7830 RVA: 0x0010C9A6 File Offset: 0x0010B5A6
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return DatatypeImplementation.listFacetsChecker;
			}
		}

		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x06001E97 RID: 7831 RVA: 0x0010C9AD File Offset: 0x0010B5AD
		public override XmlTypeCode TypeCode
		{
			get
			{
				return this._itemType.TypeCode;
			}
		}

		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x06001E98 RID: 7832 RVA: 0x0010C9BA File Offset: 0x0010B5BA
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return RestrictionFlags.Length | RestrictionFlags.MinLength | RestrictionFlags.MaxLength | RestrictionFlags.Pattern | RestrictionFlags.Enumeration | RestrictionFlags.WhiteSpace;
			}
		}

		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x06001E99 RID: 7833 RVA: 0x0010C9BE File Offset: 0x0010B5BE
		internal DatatypeImplementation ItemType
		{
			get
			{
				return this._itemType;
			}
		}

		// Token: 0x06001E9A RID: 7834 RVA: 0x0010C9C8 File Offset: 0x0010B5C8
		internal override Exception TryParseValue(object value, XmlNameTable nameTable, IXmlNamespaceResolver namespaceResolver, out object typedValue)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			string text = value as string;
			typedValue = null;
			if (text != null)
			{
				return this.TryParseValue(text, nameTable, namespaceResolver, out typedValue);
			}
			Exception ex;
			try
			{
				object obj = this.ValueConverter.ChangeType(value, this.ValueType, namespaceResolver);
				Array array = obj as Array;
				bool hasLexicalFacets = this._itemType.HasLexicalFacets;
				bool hasValueFacets = this._itemType.HasValueFacets;
				FacetsChecker facetsChecker = this._itemType.FacetsChecker;
				XmlValueConverter valueConverter = this._itemType.ValueConverter;
				for (int i = 0; i < array.Length; i++)
				{
					object value2 = array.GetValue(i);
					if (hasLexicalFacets)
					{
						string text2 = (string)valueConverter.ChangeType(value2, typeof(string), namespaceResolver);
						ex = facetsChecker.CheckLexicalFacets(ref text2, this._itemType);
						if (ex != null)
						{
							return ex;
						}
					}
					if (hasValueFacets)
					{
						ex = facetsChecker.CheckValueFacets(value2, this._itemType);
						if (ex != null)
						{
							return ex;
						}
					}
				}
				if (this.HasLexicalFacets)
				{
					string text3 = (string)this.ValueConverter.ChangeType(obj, typeof(string), namespaceResolver);
					ex = DatatypeImplementation.listFacetsChecker.CheckLexicalFacets(ref text3, this);
					if (ex != null)
					{
						return ex;
					}
				}
				if (this.HasValueFacets)
				{
					ex = DatatypeImplementation.listFacetsChecker.CheckValueFacets(obj, this);
					if (ex != null)
					{
						return ex;
					}
				}
				typedValue = obj;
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

		// Token: 0x06001E9B RID: 7835 RVA: 0x0010CBA0 File Offset: 0x0010B7A0
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = DatatypeImplementation.listFacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				ArrayList arrayList = new ArrayList();
				object obj2;
				if (this._itemType.Variety == XmlSchemaDatatypeVariety.Union)
				{
					string[] array = XmlConvert.SplitString(s);
					for (int i = 0; i < array.Length; i++)
					{
						object obj;
						ex = this._itemType.TryParseValue(array[i], nameTable, nsmgr, out obj);
						if (ex != null)
						{
							return ex;
						}
						XsdSimpleValue xsdSimpleValue = (XsdSimpleValue)obj;
						arrayList.Add(new XmlAtomicValue(xsdSimpleValue.XmlType, xsdSimpleValue.TypedValue, nsmgr));
					}
					obj2 = arrayList.ToArray(typeof(XmlAtomicValue));
				}
				else
				{
					string[] array2 = XmlConvert.SplitString(s);
					for (int j = 0; j < array2.Length; j++)
					{
						ex = this._itemType.TryParseValue(array2[j], nameTable, nsmgr, out typedValue);
						if (ex != null)
						{
							return ex;
						}
						arrayList.Add(typedValue);
					}
					obj2 = arrayList.ToArray(this._itemType.ValueType);
				}
				if (arrayList.Count < this._minListSize)
				{
					return new XmlSchemaException(SR.Sch_EmptyAttributeValue, string.Empty);
				}
				ex = DatatypeImplementation.listFacetsChecker.CheckValueFacets(obj2, this);
				if (ex == null)
				{
					typedValue = obj2;
					return null;
				}
			}
			return ex;
		}

		// Token: 0x040010A8 RID: 4264
		private readonly DatatypeImplementation _itemType;

		// Token: 0x040010A9 RID: 4265
		private readonly int _minListSize;
	}
}
