using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x020003A9 RID: 937
	[Nullable(0)]
	[NullableContext(1)]
	public class XmlSchemaSimpleTypeRestriction : XmlSchemaSimpleTypeContent
	{
		// Token: 0x17000B92 RID: 2962
		// (get) Token: 0x06002577 RID: 9591 RVA: 0x00129E66 File Offset: 0x00128A66
		// (set) Token: 0x06002578 RID: 9592 RVA: 0x00129E6E File Offset: 0x00128A6E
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

		// Token: 0x17000B93 RID: 2963
		// (get) Token: 0x06002579 RID: 9593 RVA: 0x00129E87 File Offset: 0x00128A87
		// (set) Token: 0x0600257A RID: 9594 RVA: 0x00129E8F File Offset: 0x00128A8F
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

		// Token: 0x17000B94 RID: 2964
		// (get) Token: 0x0600257B RID: 9595 RVA: 0x00129E98 File Offset: 0x00128A98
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

		// Token: 0x0600257C RID: 9596 RVA: 0x00129EA0 File Offset: 0x00128AA0
		internal override XmlSchemaObject Clone()
		{
			XmlSchemaSimpleTypeRestriction xmlSchemaSimpleTypeRestriction = (XmlSchemaSimpleTypeRestriction)base.MemberwiseClone();
			xmlSchemaSimpleTypeRestriction.BaseTypeName = this._baseTypeName.Clone();
			return xmlSchemaSimpleTypeRestriction;
		}

		// Token: 0x0400145E RID: 5214
		private XmlQualifiedName _baseTypeName = XmlQualifiedName.Empty;

		// Token: 0x0400145F RID: 5215
		private XmlSchemaSimpleType _baseType;

		// Token: 0x04001460 RID: 5216
		private readonly XmlSchemaObjectCollection _facets = new XmlSchemaObjectCollection();
	}
}
