using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x02000362 RID: 866
	[NullableContext(2)]
	[Nullable(0)]
	public class XmlSchemaAttributeGroup : XmlSchemaAnnotated
	{
		// Token: 0x17000AB4 RID: 2740
		// (get) Token: 0x0600232D RID: 9005 RVA: 0x00124D5E File Offset: 0x0012395E
		// (set) Token: 0x0600232E RID: 9006 RVA: 0x00124D66 File Offset: 0x00123966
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

		// Token: 0x17000AB5 RID: 2741
		// (get) Token: 0x0600232F RID: 9007 RVA: 0x00124D6F File Offset: 0x0012396F
		[XmlElement("attribute", typeof(XmlSchemaAttribute))]
		[Nullable(1)]
		[XmlElement("attributeGroup", typeof(XmlSchemaAttributeGroupRef))]
		public XmlSchemaObjectCollection Attributes
		{
			[NullableContext(1)]
			get
			{
				return this._attributes;
			}
		}

		// Token: 0x17000AB6 RID: 2742
		// (get) Token: 0x06002330 RID: 9008 RVA: 0x00124D77 File Offset: 0x00123977
		// (set) Token: 0x06002331 RID: 9009 RVA: 0x00124D7F File Offset: 0x0012397F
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

		// Token: 0x17000AB7 RID: 2743
		// (get) Token: 0x06002332 RID: 9010 RVA: 0x00124D88 File Offset: 0x00123988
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

		// Token: 0x17000AB8 RID: 2744
		// (get) Token: 0x06002333 RID: 9011 RVA: 0x00124D90 File Offset: 0x00123990
		[Nullable(1)]
		[XmlIgnore]
		internal XmlSchemaObjectTable AttributeUses
		{
			get
			{
				if (this._attributeUses == null)
				{
					this._attributeUses = new XmlSchemaObjectTable();
				}
				return this._attributeUses;
			}
		}

		// Token: 0x17000AB9 RID: 2745
		// (get) Token: 0x06002334 RID: 9012 RVA: 0x00124DAB File Offset: 0x001239AB
		// (set) Token: 0x06002335 RID: 9013 RVA: 0x00124DB3 File Offset: 0x001239B3
		[XmlIgnore]
		internal XmlSchemaAnyAttribute AttributeWildcard
		{
			get
			{
				return this._attributeWildcard;
			}
			set
			{
				this._attributeWildcard = value;
			}
		}

		// Token: 0x17000ABA RID: 2746
		// (get) Token: 0x06002336 RID: 9014 RVA: 0x00124DBC File Offset: 0x001239BC
		[XmlIgnore]
		public XmlSchemaAttributeGroup RedefinedAttributeGroup
		{
			get
			{
				return this._redefined;
			}
		}

		// Token: 0x17000ABB RID: 2747
		// (get) Token: 0x06002337 RID: 9015 RVA: 0x00124DBC File Offset: 0x001239BC
		// (set) Token: 0x06002338 RID: 9016 RVA: 0x00124DC4 File Offset: 0x001239C4
		[XmlIgnore]
		internal XmlSchemaAttributeGroup Redefined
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

		// Token: 0x17000ABC RID: 2748
		// (get) Token: 0x06002339 RID: 9017 RVA: 0x00124DCD File Offset: 0x001239CD
		// (set) Token: 0x0600233A RID: 9018 RVA: 0x00124DD5 File Offset: 0x001239D5
		[XmlIgnore]
		internal int SelfReferenceCount
		{
			get
			{
				return this._selfReferenceCount;
			}
			set
			{
				this._selfReferenceCount = value;
			}
		}

		// Token: 0x17000ABD RID: 2749
		// (get) Token: 0x0600233B RID: 9019 RVA: 0x00124DDE File Offset: 0x001239DE
		// (set) Token: 0x0600233C RID: 9020 RVA: 0x00124DE6 File Offset: 0x001239E6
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

		// Token: 0x0600233D RID: 9021 RVA: 0x00124DEF File Offset: 0x001239EF
		internal void SetQualifiedName(XmlQualifiedName value)
		{
			this._qname = value;
		}

		// Token: 0x0600233E RID: 9022 RVA: 0x00124DF8 File Offset: 0x001239F8
		internal override XmlSchemaObject Clone()
		{
			XmlSchemaAttributeGroup xmlSchemaAttributeGroup = (XmlSchemaAttributeGroup)base.MemberwiseClone();
			if (XmlSchemaComplexType.HasAttributeQNameRef(this._attributes))
			{
				xmlSchemaAttributeGroup._attributes = XmlSchemaComplexType.CloneAttributes(this._attributes);
				xmlSchemaAttributeGroup._attributeUses = null;
			}
			return xmlSchemaAttributeGroup;
		}

		// Token: 0x0400137A RID: 4986
		private string _name;

		// Token: 0x0400137B RID: 4987
		private XmlSchemaObjectCollection _attributes = new XmlSchemaObjectCollection();

		// Token: 0x0400137C RID: 4988
		private XmlSchemaAnyAttribute _anyAttribute;

		// Token: 0x0400137D RID: 4989
		private XmlQualifiedName _qname = XmlQualifiedName.Empty;

		// Token: 0x0400137E RID: 4990
		private XmlSchemaAttributeGroup _redefined;

		// Token: 0x0400137F RID: 4991
		private XmlSchemaObjectTable _attributeUses;

		// Token: 0x04001380 RID: 4992
		private XmlSchemaAnyAttribute _attributeWildcard;

		// Token: 0x04001381 RID: 4993
		private int _selfReferenceCount;
	}
}
