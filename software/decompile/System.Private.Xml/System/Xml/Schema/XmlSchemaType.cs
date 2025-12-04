using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x020003AD RID: 941
	[Nullable(0)]
	[NullableContext(2)]
	public class XmlSchemaType : XmlSchemaAnnotated
	{
		// Token: 0x0600258B RID: 9611 RVA: 0x00129FDE File Offset: 0x00128BDE
		[NullableContext(1)]
		[return: Nullable(2)]
		public static XmlSchemaSimpleType GetBuiltInSimpleType(XmlQualifiedName qualifiedName)
		{
			if (qualifiedName == null)
			{
				throw new ArgumentNullException("qualifiedName");
			}
			return DatatypeImplementation.GetSimpleTypeFromXsdType(qualifiedName);
		}

		// Token: 0x0600258C RID: 9612 RVA: 0x00129FFA File Offset: 0x00128BFA
		[NullableContext(1)]
		public static XmlSchemaSimpleType GetBuiltInSimpleType(XmlTypeCode typeCode)
		{
			return DatatypeImplementation.GetSimpleTypeFromTypeCode(typeCode);
		}

		// Token: 0x0600258D RID: 9613 RVA: 0x0012A002 File Offset: 0x00128C02
		public static XmlSchemaComplexType GetBuiltInComplexType(XmlTypeCode typeCode)
		{
			if (typeCode == XmlTypeCode.Item)
			{
				return XmlSchemaComplexType.AnyType;
			}
			return null;
		}

		// Token: 0x0600258E RID: 9614 RVA: 0x0012A010 File Offset: 0x00128C10
		[NullableContext(1)]
		[return: Nullable(2)]
		public static XmlSchemaComplexType GetBuiltInComplexType(XmlQualifiedName qualifiedName)
		{
			if (qualifiedName == null)
			{
				throw new ArgumentNullException("qualifiedName");
			}
			if (qualifiedName.Equals(XmlSchemaComplexType.AnyType.QualifiedName))
			{
				return XmlSchemaComplexType.AnyType;
			}
			if (qualifiedName.Equals(XmlSchemaComplexType.UntypedAnyType.QualifiedName))
			{
				return XmlSchemaComplexType.UntypedAnyType;
			}
			return null;
		}

		// Token: 0x17000B9B RID: 2971
		// (get) Token: 0x0600258F RID: 9615 RVA: 0x0012A062 File Offset: 0x00128C62
		// (set) Token: 0x06002590 RID: 9616 RVA: 0x0012A06A File Offset: 0x00128C6A
		[XmlAttribute("name")]
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x17000B9C RID: 2972
		// (get) Token: 0x06002591 RID: 9617 RVA: 0x0012A073 File Offset: 0x00128C73
		// (set) Token: 0x06002592 RID: 9618 RVA: 0x0012A07B File Offset: 0x00128C7B
		[XmlAttribute("final")]
		[DefaultValue(XmlSchemaDerivationMethod.None)]
		public XmlSchemaDerivationMethod Final
		{
			get
			{
				return this._final;
			}
			set
			{
				this._final = value;
			}
		}

		// Token: 0x17000B9D RID: 2973
		// (get) Token: 0x06002593 RID: 9619 RVA: 0x0012A084 File Offset: 0x00128C84
		[Nullable(1)]
		[XmlIgnore]
		public XmlQualifiedName QualifiedName
		{
			[NullableContext(1)]
			get
			{
				return this._qname;
			}
		}

		// Token: 0x17000B9E RID: 2974
		// (get) Token: 0x06002594 RID: 9620 RVA: 0x0012A08E File Offset: 0x00128C8E
		[XmlIgnore]
		public XmlSchemaDerivationMethod FinalResolved
		{
			get
			{
				return this._finalResolved;
			}
		}

		// Token: 0x17000B9F RID: 2975
		// (get) Token: 0x06002595 RID: 9621 RVA: 0x0012A096 File Offset: 0x00128C96
		[XmlIgnore]
		[Obsolete("This property has been deprecated. Please use BaseXmlSchemaType property that returns a strongly typed base schema type. https://go.microsoft.com/fwlink/?linkid=14202")]
		public object BaseSchemaType
		{
			get
			{
				if (this._baseSchemaType == null)
				{
					return null;
				}
				if (this._baseSchemaType.QualifiedName.Namespace == "http://www.w3.org/2001/XMLSchema")
				{
					return this._baseSchemaType.Datatype;
				}
				return this._baseSchemaType;
			}
		}

		// Token: 0x17000BA0 RID: 2976
		// (get) Token: 0x06002596 RID: 9622 RVA: 0x0012A0D0 File Offset: 0x00128CD0
		[XmlIgnore]
		public XmlSchemaType BaseXmlSchemaType
		{
			get
			{
				return this._baseSchemaType;
			}
		}

		// Token: 0x17000BA1 RID: 2977
		// (get) Token: 0x06002597 RID: 9623 RVA: 0x0012A0D8 File Offset: 0x00128CD8
		[XmlIgnore]
		public XmlSchemaDerivationMethod DerivedBy
		{
			get
			{
				return this._derivedBy;
			}
		}

		// Token: 0x17000BA2 RID: 2978
		// (get) Token: 0x06002598 RID: 9624 RVA: 0x0012A0E0 File Offset: 0x00128CE0
		[XmlIgnore]
		public XmlSchemaDatatype Datatype
		{
			get
			{
				return this._datatype;
			}
		}

		// Token: 0x17000BA3 RID: 2979
		// (get) Token: 0x06002599 RID: 9625 RVA: 0x00070238 File Offset: 0x0006EE38
		// (set) Token: 0x0600259A RID: 9626 RVA: 0x00070D8A File Offset: 0x0006F98A
		[XmlIgnore]
		public virtual bool IsMixed
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x17000BA4 RID: 2980
		// (get) Token: 0x0600259B RID: 9627 RVA: 0x0012A0E8 File Offset: 0x00128CE8
		[XmlIgnore]
		public XmlTypeCode TypeCode
		{
			get
			{
				if (this == XmlSchemaComplexType.AnyType)
				{
					return XmlTypeCode.Item;
				}
				if (this._datatype == null)
				{
					return XmlTypeCode.None;
				}
				return this._datatype.TypeCode;
			}
		}

		// Token: 0x17000BA5 RID: 2981
		// (get) Token: 0x0600259C RID: 9628 RVA: 0x0012A109 File Offset: 0x00128D09
		[Nullable(1)]
		[XmlIgnore]
		internal XmlValueConverter ValueConverter
		{
			get
			{
				if (this._datatype == null)
				{
					return XmlUntypedConverter.Untyped;
				}
				return this._datatype.ValueConverter;
			}
		}

		// Token: 0x0600259D RID: 9629 RVA: 0x00124C58 File Offset: 0x00123858
		[return: NotNullIfNotNull("schemaSet")]
		internal XmlReader Validate(XmlReader reader, XmlResolver resolver, XmlSchemaSet schemaSet, ValidationEventHandler valEventHandler)
		{
			if (schemaSet != null)
			{
				XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
				xmlReaderSettings.ValidationType = ValidationType.Schema;
				xmlReaderSettings.Schemas = schemaSet;
				xmlReaderSettings.ValidationEventHandler += valEventHandler;
				return new XsdValidatingReader(reader, resolver, xmlReaderSettings, this);
			}
			return null;
		}

		// Token: 0x17000BA6 RID: 2982
		// (get) Token: 0x0600259E RID: 9630 RVA: 0x0012A124 File Offset: 0x00128D24
		internal XmlSchemaContentType SchemaContentType
		{
			get
			{
				return this._contentType;
			}
		}

		// Token: 0x0600259F RID: 9631 RVA: 0x0012A12C File Offset: 0x00128D2C
		internal void SetQualifiedName(XmlQualifiedName value)
		{
			this._qname = value;
		}

		// Token: 0x060025A0 RID: 9632 RVA: 0x0012A137 File Offset: 0x00128D37
		internal void SetFinalResolved(XmlSchemaDerivationMethod value)
		{
			this._finalResolved = value;
		}

		// Token: 0x060025A1 RID: 9633 RVA: 0x0012A140 File Offset: 0x00128D40
		internal void SetBaseSchemaType(XmlSchemaType value)
		{
			this._baseSchemaType = value;
		}

		// Token: 0x060025A2 RID: 9634 RVA: 0x0012A149 File Offset: 0x00128D49
		internal void SetDerivedBy(XmlSchemaDerivationMethod value)
		{
			this._derivedBy = value;
		}

		// Token: 0x060025A3 RID: 9635 RVA: 0x0012A152 File Offset: 0x00128D52
		internal void SetDatatype(XmlSchemaDatatype value)
		{
			this._datatype = value;
		}

		// Token: 0x17000BA7 RID: 2983
		// (get) Token: 0x060025A4 RID: 9636 RVA: 0x0012A15B File Offset: 0x00128D5B
		// (set) Token: 0x060025A5 RID: 9637 RVA: 0x0012A165 File Offset: 0x00128D65
		internal SchemaElementDecl ElementDecl
		{
			get
			{
				return this._elementDecl;
			}
			set
			{
				this._elementDecl = value;
			}
		}

		// Token: 0x17000BA8 RID: 2984
		// (get) Token: 0x060025A6 RID: 9638 RVA: 0x0012A170 File Offset: 0x00128D70
		// (set) Token: 0x060025A7 RID: 9639 RVA: 0x0012A178 File Offset: 0x00128D78
		[XmlIgnore]
		internal XmlSchemaType Redefined
		{
			get
			{
				return this._redefined;
			}
			set
			{
				this._redefined = value;
			}
		}

		// Token: 0x17000BA9 RID: 2985
		// (get) Token: 0x060025A8 RID: 9640 RVA: 0x0012A181 File Offset: 0x00128D81
		[Nullable(1)]
		internal virtual XmlQualifiedName DerivedFrom
		{
			get
			{
				return XmlQualifiedName.Empty;
			}
		}

		// Token: 0x060025A9 RID: 9641 RVA: 0x0012A188 File Offset: 0x00128D88
		internal void SetContentType(XmlSchemaContentType value)
		{
			this._contentType = value;
		}

		// Token: 0x060025AA RID: 9642 RVA: 0x0012A194 File Offset: 0x00128D94
		public static bool IsDerivedFrom(XmlSchemaType derivedType, XmlSchemaType baseType, XmlSchemaDerivationMethod except)
		{
			if (derivedType == null || baseType == null)
			{
				return false;
			}
			if (derivedType == baseType)
			{
				return true;
			}
			if (baseType == XmlSchemaComplexType.AnyType)
			{
				return true;
			}
			XmlSchemaSimpleType xmlSchemaSimpleType;
			XmlSchemaSimpleType xmlSchemaSimpleType2;
			for (;;)
			{
				xmlSchemaSimpleType = (derivedType as XmlSchemaSimpleType);
				xmlSchemaSimpleType2 = (baseType as XmlSchemaSimpleType);
				if (xmlSchemaSimpleType2 != null && xmlSchemaSimpleType != null)
				{
					break;
				}
				if ((except & derivedType.DerivedBy) != XmlSchemaDerivationMethod.Empty)
				{
					return false;
				}
				derivedType = derivedType.BaseXmlSchemaType;
				if (derivedType == baseType)
				{
					return true;
				}
				if (derivedType == null)
				{
					return false;
				}
			}
			return xmlSchemaSimpleType2 == DatatypeImplementation.AnySimpleType || ((except & derivedType.DerivedBy) == XmlSchemaDerivationMethod.Empty && xmlSchemaSimpleType.Datatype.IsDerivedFrom(xmlSchemaSimpleType2.Datatype));
		}

		// Token: 0x060025AB RID: 9643 RVA: 0x0012A216 File Offset: 0x00128E16
		internal static bool IsDerivedFromDatatype(XmlSchemaDatatype derivedDataType, XmlSchemaDatatype baseDataType, XmlSchemaDerivationMethod except)
		{
			return DatatypeImplementation.AnySimpleType.Datatype == baseDataType || derivedDataType.IsDerivedFrom(baseDataType);
		}

		// Token: 0x17000BAA RID: 2986
		// (get) Token: 0x060025AC RID: 9644 RVA: 0x0012A22E File Offset: 0x00128E2E
		// (set) Token: 0x060025AD RID: 9645 RVA: 0x0012A236 File Offset: 0x00128E36
		[XmlIgnore]
		internal override string NameAttribute
		{
			get
			{
				return this.Name;
			}
			set
			{
				this.Name = value;
			}
		}

		// Token: 0x04001467 RID: 5223
		private string _name;

		// Token: 0x04001468 RID: 5224
		private XmlSchemaDerivationMethod _final = XmlSchemaDerivationMethod.None;

		// Token: 0x04001469 RID: 5225
		private XmlSchemaDerivationMethod _derivedBy;

		// Token: 0x0400146A RID: 5226
		private XmlSchemaType _baseSchemaType;

		// Token: 0x0400146B RID: 5227
		private XmlSchemaDatatype _datatype;

		// Token: 0x0400146C RID: 5228
		private XmlSchemaDerivationMethod _finalResolved;

		// Token: 0x0400146D RID: 5229
		private volatile SchemaElementDecl _elementDecl;

		// Token: 0x0400146E RID: 5230
		private volatile XmlQualifiedName _qname = XmlQualifiedName.Empty;

		// Token: 0x0400146F RID: 5231
		private XmlSchemaType _redefined;

		// Token: 0x04001470 RID: 5232
		private XmlSchemaContentType _contentType;
	}
}
