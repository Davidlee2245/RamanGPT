using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x0200036A RID: 874
	[NullableContext(2)]
	[Nullable(0)]
	public class XmlSchemaComplexContentRestriction : XmlSchemaContent
	{
		// Token: 0x17000AD6 RID: 2774
		// (get) Token: 0x06002384 RID: 9092 RVA: 0x00125592 File Offset: 0x00124192
		// (set) Token: 0x06002385 RID: 9093 RVA: 0x0012559A File Offset: 0x0012419A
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

		// Token: 0x17000AD7 RID: 2775
		// (get) Token: 0x06002386 RID: 9094 RVA: 0x001255B3 File Offset: 0x001241B3
		// (set) Token: 0x06002387 RID: 9095 RVA: 0x001255BB File Offset: 0x001241BB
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

		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x06002388 RID: 9096 RVA: 0x001255C4 File Offset: 0x001241C4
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

		// Token: 0x17000AD9 RID: 2777
		// (get) Token: 0x06002389 RID: 9097 RVA: 0x001255CC File Offset: 0x001241CC
		// (set) Token: 0x0600238A RID: 9098 RVA: 0x001255D4 File Offset: 0x001241D4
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

		// Token: 0x0600238B RID: 9099 RVA: 0x001255DD File Offset: 0x001241DD
		internal void SetAttributes(XmlSchemaObjectCollection newAttributes)
		{
			this._attributes = newAttributes;
		}

		// Token: 0x04001396 RID: 5014
		private XmlSchemaParticle _particle;

		// Token: 0x04001397 RID: 5015
		private XmlSchemaObjectCollection _attributes = new XmlSchemaObjectCollection();

		// Token: 0x04001398 RID: 5016
		private XmlSchemaAnyAttribute _anyAttribute;

		// Token: 0x04001399 RID: 5017
		private XmlQualifiedName _baseTypeName = XmlQualifiedName.Empty;
	}
}
