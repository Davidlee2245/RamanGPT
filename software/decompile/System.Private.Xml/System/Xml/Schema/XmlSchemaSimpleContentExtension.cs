using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x020003A4 RID: 932
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlSchemaSimpleContentExtension : XmlSchemaContent
	{
		// Token: 0x17000B85 RID: 2949
		// (get) Token: 0x06002558 RID: 9560 RVA: 0x00129C7A File Offset: 0x0012887A
		// (set) Token: 0x06002559 RID: 9561 RVA: 0x00129C82 File Offset: 0x00128882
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

		// Token: 0x17000B86 RID: 2950
		// (get) Token: 0x0600255A RID: 9562 RVA: 0x00129C9B File Offset: 0x0012889B
		[XmlElement("attribute", typeof(XmlSchemaAttribute))]
		[XmlElement("attributeGroup", typeof(XmlSchemaAttributeGroupRef))]
		public XmlSchemaObjectCollection Attributes
		{
			get
			{
				return this._attributes;
			}
		}

		// Token: 0x17000B87 RID: 2951
		// (get) Token: 0x0600255B RID: 9563 RVA: 0x00129CA3 File Offset: 0x001288A3
		// (set) Token: 0x0600255C RID: 9564 RVA: 0x00129CAB File Offset: 0x001288AB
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

		// Token: 0x0600255D RID: 9565 RVA: 0x00129CB4 File Offset: 0x001288B4
		internal void SetAttributes(XmlSchemaObjectCollection newAttributes)
		{
			this._attributes = newAttributes;
		}

		// Token: 0x04001452 RID: 5202
		private XmlSchemaObjectCollection _attributes = new XmlSchemaObjectCollection();

		// Token: 0x04001453 RID: 5203
		private XmlSchemaAnyAttribute _anyAttribute;

		// Token: 0x04001454 RID: 5204
		private XmlQualifiedName _baseTypeName = XmlQualifiedName.Empty;
	}
}
