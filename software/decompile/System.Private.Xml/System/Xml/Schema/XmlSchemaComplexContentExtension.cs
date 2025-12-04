using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x02000369 RID: 873
	[NullableContext(2)]
	[Nullable(0)]
	public class XmlSchemaComplexContentExtension : XmlSchemaContent
	{
		// Token: 0x17000AD2 RID: 2770
		// (get) Token: 0x0600237B RID: 9083 RVA: 0x00125520 File Offset: 0x00124120
		// (set) Token: 0x0600237C RID: 9084 RVA: 0x00125528 File Offset: 0x00124128
		[Nullable(1)]
		[XmlAttribute("base")]
		public XmlQualifiedName BaseTypeName
		{
			[NullableContext(1)]
			get
			{
				return this._baseTypeName;
			}
			[NullableContext(1)]
			set
			{
				this._baseTypeName = ((value == null) ? XmlQualifiedName.Empty : value);
			}
		}

		// Token: 0x17000AD3 RID: 2771
		// (get) Token: 0x0600237D RID: 9085 RVA: 0x00125541 File Offset: 0x00124141
		// (set) Token: 0x0600237E RID: 9086 RVA: 0x00125549 File Offset: 0x00124149
		[XmlElement("choice", typeof(XmlSchemaChoice))]
		[XmlElement("group", typeof(XmlSchemaGroupRef))]
		[XmlElement("all", typeof(XmlSchemaAll))]
		[XmlElement("sequence", typeof(XmlSchemaSequence))]
		public XmlSchemaParticle Particle
		{
			get
			{
				return this._particle;
			}
			set
			{
				this._particle = value;
			}
		}

		// Token: 0x17000AD4 RID: 2772
		// (get) Token: 0x0600237F RID: 9087 RVA: 0x00125552 File Offset: 0x00124152
		[Nullable(1)]
		[XmlElement("attribute", typeof(XmlSchemaAttribute))]
		[XmlElement("attributeGroup", typeof(XmlSchemaAttributeGroupRef))]
		public XmlSchemaObjectCollection Attributes
		{
			[NullableContext(1)]
			get
			{
				return this._attributes;
			}
		}

		// Token: 0x17000AD5 RID: 2773
		// (get) Token: 0x06002380 RID: 9088 RVA: 0x0012555A File Offset: 0x0012415A
		// (set) Token: 0x06002381 RID: 9089 RVA: 0x00125562 File Offset: 0x00124162
		[XmlElement("anyAttribute")]
		public XmlSchemaAnyAttribute AnyAttribute
		{
			get
			{
				return this._anyAttribute;
			}
			set
			{
				this._anyAttribute = value;
			}
		}

		// Token: 0x06002382 RID: 9090 RVA: 0x0012556B File Offset: 0x0012416B
		internal void SetAttributes(XmlSchemaObjectCollection newAttributes)
		{
			this._attributes = newAttributes;
		}

		// Token: 0x04001392 RID: 5010
		private XmlSchemaParticle _particle;

		// Token: 0x04001393 RID: 5011
		private XmlSchemaObjectCollection _attributes = new XmlSchemaObjectCollection();

		// Token: 0x04001394 RID: 5012
		private XmlSchemaAnyAttribute _anyAttribute;

		// Token: 0x04001395 RID: 5013
		private XmlQualifiedName _baseTypeName = XmlQualifiedName.Empty;
	}
}
