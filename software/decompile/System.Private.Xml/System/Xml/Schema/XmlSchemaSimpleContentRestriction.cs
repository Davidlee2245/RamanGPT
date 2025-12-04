using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x020003A5 RID: 933
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlSchemaSimpleContentRestriction : XmlSchemaContent
	{
		// Token: 0x17000B88 RID: 2952
		// (get) Token: 0x0600255F RID: 9567 RVA: 0x00129CDB File Offset: 0x001288DB
		// (set) Token: 0x06002560 RID: 9568 RVA: 0x00129CE3 File Offset: 0x001288E3
		[XmlAttribute("base")]
		public XmlQualifiedName BaseTypeName
		{
			get
			{
				return this._baseTypeName;
			}
			set
			{
				this._baseTypeName = ((value == null) ? XmlQualifiedName.Empty : value);
			}
		}

		// Token: 0x17000B89 RID: 2953
		// (get) Token: 0x06002561 RID: 9569 RVA: 0x00129CFC File Offset: 0x001288FC
		// (set) Token: 0x06002562 RID: 9570 RVA: 0x00129D04 File Offset: 0x00128904
		[Nullable(2)]
		[XmlElement("simpleType", typeof(XmlSchemaSimpleType))]
		public XmlSchemaSimpleType BaseType
		{
			[NullableContext(2)]
			get
			{
				return this._baseType;
			}
			[NullableContext(2)]
			set
			{
				this._baseType = value;
			}
		}

		// Token: 0x17000B8A RID: 2954
		// (get) Token: 0x06002563 RID: 9571 RVA: 0x00129D0D File Offset: 0x0012890D
		[XmlElement("minInclusive", typeof(XmlSchemaMinInclusiveFacet))]
		[XmlElement("minLength", typeof(XmlSchemaMinLengthFacet))]
		[XmlElement("maxLength", typeof(XmlSchemaMaxLengthFacet))]
		[XmlElement("pattern", typeof(XmlSchemaPatternFacet))]
		[XmlElement("enumeration", typeof(XmlSchemaEnumerationFacet))]
		[XmlElement("maxInclusive", typeof(XmlSchemaMaxInclusiveFacet))]
		[XmlElement("maxExclusive", typeof(XmlSchemaMaxExclusiveFacet))]
		[XmlElement("length", typeof(XmlSchemaLengthFacet))]
		[XmlElement("minExclusive", typeof(XmlSchemaMinExclusiveFacet))]
		[XmlElement("totalDigits", typeof(XmlSchemaTotalDigitsFacet))]
		[XmlElement("fractionDigits", typeof(XmlSchemaFractionDigitsFacet))]
		[XmlElement("whiteSpace", typeof(XmlSchemaWhiteSpaceFacet))]
		public XmlSchemaObjectCollection Facets
		{
			get
			{
				return this._facets;
			}
		}

		// Token: 0x17000B8B RID: 2955
		// (get) Token: 0x06002564 RID: 9572 RVA: 0x00129D15 File Offset: 0x00128915
		[XmlElement("attribute", typeof(XmlSchemaAttribute))]
		[XmlElement("attributeGroup", typeof(XmlSchemaAttributeGroupRef))]
		public XmlSchemaObjectCollection Attributes
		{
			get
			{
				return this._attributes;
			}
		}

		// Token: 0x17000B8C RID: 2956
		// (get) Token: 0x06002565 RID: 9573 RVA: 0x00129D1D File Offset: 0x0012891D
		// (set) Token: 0x06002566 RID: 9574 RVA: 0x00129D25 File Offset: 0x00128925
		[Nullable(2)]
		[XmlElement("anyAttribute")]
		public XmlSchemaAnyAttribute AnyAttribute
		{
			[NullableContext(2)]
			get
			{
				return this._anyAttribute;
			}
			[NullableContext(2)]
			set
			{
				this._anyAttribute = value;
			}
		}

		// Token: 0x06002567 RID: 9575 RVA: 0x00129D2E File Offset: 0x0012892E
		internal void SetAttributes(XmlSchemaObjectCollection newAttributes)
		{
			this._attributes = newAttributes;
		}

		// Token: 0x04001455 RID: 5205
		private XmlQualifiedName _baseTypeName = XmlQualifiedName.Empty;

		// Token: 0x04001456 RID: 5206
		private XmlSchemaSimpleType _baseType;

		// Token: 0x04001457 RID: 5207
		private readonly XmlSchemaObjectCollection _facets = new XmlSchemaObjectCollection();

		// Token: 0x04001458 RID: 5208
		private XmlSchemaObjectCollection _attributes = new XmlSchemaObjectCollection();

		// Token: 0x04001459 RID: 5209
		private XmlSchemaAnyAttribute _anyAttribute;
	}
}
