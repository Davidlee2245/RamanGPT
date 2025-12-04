using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x0200036B RID: 875
	[Nullable(0)]
	[NullableContext(1)]
	public class XmlSchemaComplexType : XmlSchemaType
	{
		// Token: 0x0600238D RID: 9101 RVA: 0x00125604 File Offset: 0x00124204
		private static XmlSchemaComplexType CreateUntypedAnyType()
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			xmlSchemaComplexType.SetQualifiedName(new XmlQualifiedName("untypedAny", "http://www.w3.org/2003/11/xpath-datatypes"));
			xmlSchemaComplexType.IsMixed = true;
			xmlSchemaComplexType.SetContentTypeParticle(XmlSchemaComplexType.s_anyTypeLax.ContentTypeParticle);
			xmlSchemaComplexType.SetContentType(XmlSchemaContentType.Mixed);
			xmlSchemaComplexType.ElementDecl = SchemaElementDecl.CreateAnyTypeElementDecl();
			xmlSchemaComplexType.ElementDecl.SchemaType = xmlSchemaComplexType;
			xmlSchemaComplexType.ElementDecl.ContentValidator = XmlSchemaComplexType.AnyTypeContentValidator;
			return xmlSchemaComplexType;
		}

		// Token: 0x0600238E RID: 9102 RVA: 0x00125674 File Offset: 0x00124274
		private static XmlSchemaComplexType CreateAnyType(XmlSchemaContentProcessing processContents)
		{
			XmlSchemaComplexType xmlSchemaComplexType = new XmlSchemaComplexType();
			xmlSchemaComplexType.SetQualifiedName(DatatypeImplementation.QnAnyType);
			XmlSchemaAny xmlSchemaAny = new XmlSchemaAny();
			xmlSchemaAny.MinOccurs = 0m;
			xmlSchemaAny.MaxOccurs = decimal.MaxValue;
			xmlSchemaAny.ProcessContents = processContents;
			xmlSchemaAny.BuildNamespaceList(null);
			xmlSchemaComplexType.SetContentTypeParticle(new XmlSchemaSequence
			{
				Items = 
				{
					xmlSchemaAny
				}
			});
			xmlSchemaComplexType.SetContentType(XmlSchemaContentType.Mixed);
			xmlSchemaComplexType.ElementDecl = SchemaElementDecl.CreateAnyTypeElementDecl();
			xmlSchemaComplexType.ElementDecl.SchemaType = xmlSchemaComplexType;
			ParticleContentValidator particleContentValidator = new ParticleContentValidator(XmlSchemaContentType.Mixed);
			particleContentValidator.Start();
			particleContentValidator.OpenGroup();
			particleContentValidator.AddNamespaceList(xmlSchemaAny.NamespaceList, xmlSchemaAny);
			particleContentValidator.AddStar();
			particleContentValidator.CloseGroup();
			ContentValidator contentValidator = particleContentValidator.Finish(true);
			xmlSchemaComplexType.ElementDecl.ContentValidator = contentValidator;
			XmlSchemaAnyAttribute xmlSchemaAnyAttribute = new XmlSchemaAnyAttribute();
			xmlSchemaAnyAttribute.ProcessContents = processContents;
			xmlSchemaAnyAttribute.BuildNamespaceList(null);
			xmlSchemaComplexType.SetAttributeWildcard(xmlSchemaAnyAttribute);
			xmlSchemaComplexType.ElementDecl.AnyAttribute = xmlSchemaAnyAttribute;
			return xmlSchemaComplexType;
		}

		// Token: 0x17000ADA RID: 2778
		// (get) Token: 0x06002390 RID: 9104 RVA: 0x00125786 File Offset: 0x00124386
		[XmlIgnore]
		internal static XmlSchemaComplexType AnyType
		{
			get
			{
				return XmlSchemaComplexType.s_anyTypeLax;
			}
		}

		// Token: 0x17000ADB RID: 2779
		// (get) Token: 0x06002391 RID: 9105 RVA: 0x0012578D File Offset: 0x0012438D
		[XmlIgnore]
		internal static XmlSchemaComplexType UntypedAnyType
		{
			get
			{
				return XmlSchemaComplexType.s_untypedAnyType;
			}
		}

		// Token: 0x17000ADC RID: 2780
		// (get) Token: 0x06002392 RID: 9106 RVA: 0x00125794 File Offset: 0x00124394
		[XmlIgnore]
		internal static XmlSchemaComplexType AnyTypeSkip
		{
			get
			{
				return XmlSchemaComplexType.s_anyTypeSkip;
			}
		}

		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x06002393 RID: 9107 RVA: 0x0012579B File Offset: 0x0012439B
		internal static ContentValidator AnyTypeContentValidator
		{
			get
			{
				return XmlSchemaComplexType.s_anyTypeLax.ElementDecl.ContentValidator;
			}
		}

		// Token: 0x17000ADE RID: 2782
		// (get) Token: 0x06002394 RID: 9108 RVA: 0x001257AC File Offset: 0x001243AC
		// (set) Token: 0x06002395 RID: 9109 RVA: 0x001257B9 File Offset: 0x001243B9
		[XmlAttribute("abstract")]
		[DefaultValue(false)]
		public bool IsAbstract
		{
			get
			{
				return (this._pvFlags & 4) > 0;
			}
			set
			{
				if (value)
				{
					this._pvFlags |= 4;
					return;
				}
				this._pvFlags = (byte)((int)this._pvFlags & -5);
			}
		}

		// Token: 0x17000ADF RID: 2783
		// (get) Token: 0x06002396 RID: 9110 RVA: 0x001257DE File Offset: 0x001243DE
		// (set) Token: 0x06002397 RID: 9111 RVA: 0x001257E6 File Offset: 0x001243E6
		[XmlAttribute("block")]
		[DefaultValue(XmlSchemaDerivationMethod.None)]
		public XmlSchemaDerivationMethod Block
		{
			get
			{
				return this._block;
			}
			set
			{
				this._block = value;
			}
		}

		// Token: 0x17000AE0 RID: 2784
		// (get) Token: 0x06002398 RID: 9112 RVA: 0x001257EF File Offset: 0x001243EF
		// (set) Token: 0x06002399 RID: 9113 RVA: 0x001257FC File Offset: 0x001243FC
		[DefaultValue(false)]
		[XmlAttribute("mixed")]
		public override bool IsMixed
		{
			get
			{
				return (this._pvFlags & 2) > 0;
			}
			set
			{
				if (value)
				{
					this._pvFlags |= 2;
					return;
				}
				this._pvFlags = (byte)((int)this._pvFlags & -3);
			}
		}

		// Token: 0x17000AE1 RID: 2785
		// (get) Token: 0x0600239A RID: 9114 RVA: 0x00125821 File Offset: 0x00124421
		// (set) Token: 0x0600239B RID: 9115 RVA: 0x00125829 File Offset: 0x00124429
		[Nullable(2)]
		[XmlElement("simpleContent", typeof(XmlSchemaSimpleContent))]
		[XmlElement("complexContent", typeof(XmlSchemaComplexContent))]
		public XmlSchemaContentModel ContentModel
		{
			[NullableContext(2)]
			get
			{
				return this._contentModel;
			}
			[NullableContext(2)]
			set
			{
				this._contentModel = value;
			}
		}

		// Token: 0x17000AE2 RID: 2786
		// (get) Token: 0x0600239C RID: 9116 RVA: 0x00125832 File Offset: 0x00124432
		// (set) Token: 0x0600239D RID: 9117 RVA: 0x0012583A File Offset: 0x0012443A
		[Nullable(2)]
		[XmlElement("group", typeof(XmlSchemaGroupRef))]
		[XmlElement("choice", typeof(XmlSchemaChoice))]
		[XmlElement("all", typeof(XmlSchemaAll))]
		[XmlElement("sequence", typeof(XmlSchemaSequence))]
		public XmlSchemaParticle Particle
		{
			[NullableContext(2)]
			get
			{
				return this._particle;
			}
			[NullableContext(2)]
			set
			{
				this._particle = value;
			}
		}

		// Token: 0x17000AE3 RID: 2787
		// (get) Token: 0x0600239E RID: 9118 RVA: 0x00125843 File Offset: 0x00124443
		[XmlElement("attribute", typeof(XmlSchemaAttribute))]
		[XmlElement("attributeGroup", typeof(XmlSchemaAttributeGroupRef))]
		public XmlSchemaObjectCollection Attributes
		{
			get
			{
				if (this._attributes == null)
				{
					this._attributes = new XmlSchemaObjectCollection();
				}
				return this._attributes;
			}
		}

		// Token: 0x17000AE4 RID: 2788
		// (get) Token: 0x0600239F RID: 9119 RVA: 0x0012585E File Offset: 0x0012445E
		// (set) Token: 0x060023A0 RID: 9120 RVA: 0x00125866 File Offset: 0x00124466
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

		// Token: 0x17000AE5 RID: 2789
		// (get) Token: 0x060023A1 RID: 9121 RVA: 0x0012586F File Offset: 0x0012446F
		[XmlIgnore]
		public XmlSchemaContentType ContentType
		{
			get
			{
				return base.SchemaContentType;
			}
		}

		// Token: 0x17000AE6 RID: 2790
		// (get) Token: 0x060023A2 RID: 9122 RVA: 0x00125877 File Offset: 0x00124477
		[XmlIgnore]
		public XmlSchemaParticle ContentTypeParticle
		{
			get
			{
				return this._contentTypeParticle;
			}
		}

		// Token: 0x17000AE7 RID: 2791
		// (get) Token: 0x060023A3 RID: 9123 RVA: 0x0012587F File Offset: 0x0012447F
		[XmlIgnore]
		public XmlSchemaDerivationMethod BlockResolved
		{
			get
			{
				return this._blockResolved;
			}
		}

		// Token: 0x17000AE8 RID: 2792
		// (get) Token: 0x060023A4 RID: 9124 RVA: 0x00125887 File Offset: 0x00124487
		[XmlIgnore]
		public XmlSchemaObjectTable AttributeUses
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

		// Token: 0x17000AE9 RID: 2793
		// (get) Token: 0x060023A5 RID: 9125 RVA: 0x001258A2 File Offset: 0x001244A2
		[XmlIgnore]
		[Nullable(2)]
		public XmlSchemaAnyAttribute AttributeWildcard
		{
			[NullableContext(2)]
			get
			{
				return this._attributeWildcard;
			}
		}

		// Token: 0x17000AEA RID: 2794
		// (get) Token: 0x060023A6 RID: 9126 RVA: 0x001258AA File Offset: 0x001244AA
		[XmlIgnore]
		internal XmlSchemaObjectTable LocalElements
		{
			get
			{
				if (this._localElements == null)
				{
					this._localElements = new XmlSchemaObjectTable();
				}
				return this._localElements;
			}
		}

		// Token: 0x060023A7 RID: 9127 RVA: 0x001258C5 File Offset: 0x001244C5
		internal void SetContentTypeParticle(XmlSchemaParticle value)
		{
			this._contentTypeParticle = value;
		}

		// Token: 0x060023A8 RID: 9128 RVA: 0x001258CE File Offset: 0x001244CE
		internal void SetBlockResolved(XmlSchemaDerivationMethod value)
		{
			this._blockResolved = value;
		}

		// Token: 0x060023A9 RID: 9129 RVA: 0x001258D7 File Offset: 0x001244D7
		internal void SetAttributeWildcard(XmlSchemaAnyAttribute value)
		{
			this._attributeWildcard = value;
		}

		// Token: 0x17000AEB RID: 2795
		// (get) Token: 0x060023AA RID: 9130 RVA: 0x001258E0 File Offset: 0x001244E0
		// (set) Token: 0x060023AB RID: 9131 RVA: 0x001258ED File Offset: 0x001244ED
		internal bool HasWildCard
		{
			get
			{
				return (this._pvFlags & 1) > 0;
			}
			set
			{
				if (value)
				{
					this._pvFlags |= 1;
					return;
				}
				this._pvFlags = (byte)((int)this._pvFlags & -2);
			}
		}

		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x060023AC RID: 9132 RVA: 0x00125914 File Offset: 0x00124514
		internal override XmlQualifiedName DerivedFrom
		{
			get
			{
				if (this._contentModel == null)
				{
					return XmlQualifiedName.Empty;
				}
				if (this._contentModel.Content is XmlSchemaComplexContentRestriction)
				{
					return ((XmlSchemaComplexContentRestriction)this._contentModel.Content).BaseTypeName;
				}
				if (this._contentModel.Content is XmlSchemaComplexContentExtension)
				{
					return ((XmlSchemaComplexContentExtension)this._contentModel.Content).BaseTypeName;
				}
				if (this._contentModel.Content is XmlSchemaSimpleContentRestriction)
				{
					return ((XmlSchemaSimpleContentRestriction)this._contentModel.Content).BaseTypeName;
				}
				if (this._contentModel.Content is XmlSchemaSimpleContentExtension)
				{
					return ((XmlSchemaSimpleContentExtension)this._contentModel.Content).BaseTypeName;
				}
				return XmlQualifiedName.Empty;
			}
		}

		// Token: 0x060023AD RID: 9133 RVA: 0x001259D4 File Offset: 0x001245D4
		internal void SetAttributes(XmlSchemaObjectCollection newAttributes)
		{
			this._attributes = newAttributes;
		}

		// Token: 0x060023AE RID: 9134 RVA: 0x001259E0 File Offset: 0x001245E0
		internal bool ContainsIdAttribute(bool findAll)
		{
			int num = 0;
			foreach (object obj in this.AttributeUses.Values)
			{
				XmlSchemaAttribute xmlSchemaAttribute = (XmlSchemaAttribute)obj;
				if (xmlSchemaAttribute.Use != XmlSchemaUse.Prohibited)
				{
					XmlSchemaDatatype datatype = xmlSchemaAttribute.Datatype;
					if (datatype != null && datatype.TypeCode == XmlTypeCode.Id)
					{
						num++;
						if (num > 1)
						{
							break;
						}
					}
				}
			}
			if (!findAll)
			{
				return num > 0;
			}
			return num > 1;
		}

		// Token: 0x060023AF RID: 9135 RVA: 0x00125A70 File Offset: 0x00124670
		internal override XmlSchemaObject Clone()
		{
			return this.Clone(null);
		}

		// Token: 0x060023B0 RID: 9136 RVA: 0x00125A7C File Offset: 0x0012467C
		internal XmlSchemaObject Clone(XmlSchema parentSchema)
		{
			XmlSchemaComplexType xmlSchemaComplexType = (XmlSchemaComplexType)base.MemberwiseClone();
			if (xmlSchemaComplexType.ContentModel != null)
			{
				XmlSchemaSimpleContent xmlSchemaSimpleContent = xmlSchemaComplexType.ContentModel as XmlSchemaSimpleContent;
				if (xmlSchemaSimpleContent != null)
				{
					XmlSchemaSimpleContent xmlSchemaSimpleContent2 = (XmlSchemaSimpleContent)xmlSchemaSimpleContent.Clone();
					XmlSchemaSimpleContentExtension xmlSchemaSimpleContentExtension = xmlSchemaSimpleContent.Content as XmlSchemaSimpleContentExtension;
					if (xmlSchemaSimpleContentExtension != null)
					{
						XmlSchemaSimpleContentExtension xmlSchemaSimpleContentExtension2 = (XmlSchemaSimpleContentExtension)xmlSchemaSimpleContentExtension.Clone();
						xmlSchemaSimpleContentExtension2.BaseTypeName = xmlSchemaSimpleContentExtension.BaseTypeName.Clone();
						xmlSchemaSimpleContentExtension2.SetAttributes(XmlSchemaComplexType.CloneAttributes(xmlSchemaSimpleContentExtension.Attributes));
						xmlSchemaSimpleContent2.Content = xmlSchemaSimpleContentExtension2;
					}
					else
					{
						XmlSchemaSimpleContentRestriction xmlSchemaSimpleContentRestriction = (XmlSchemaSimpleContentRestriction)xmlSchemaSimpleContent.Content;
						XmlSchemaSimpleContentRestriction xmlSchemaSimpleContentRestriction2 = (XmlSchemaSimpleContentRestriction)xmlSchemaSimpleContentRestriction.Clone();
						xmlSchemaSimpleContentRestriction2.BaseTypeName = xmlSchemaSimpleContentRestriction.BaseTypeName.Clone();
						xmlSchemaSimpleContentRestriction2.SetAttributes(XmlSchemaComplexType.CloneAttributes(xmlSchemaSimpleContentRestriction.Attributes));
						xmlSchemaSimpleContent2.Content = xmlSchemaSimpleContentRestriction2;
					}
					xmlSchemaComplexType.ContentModel = xmlSchemaSimpleContent2;
				}
				else
				{
					XmlSchemaComplexContent xmlSchemaComplexContent = (XmlSchemaComplexContent)xmlSchemaComplexType.ContentModel;
					XmlSchemaComplexContent xmlSchemaComplexContent2 = (XmlSchemaComplexContent)xmlSchemaComplexContent.Clone();
					XmlSchemaComplexContentExtension xmlSchemaComplexContentExtension = xmlSchemaComplexContent.Content as XmlSchemaComplexContentExtension;
					if (xmlSchemaComplexContentExtension != null)
					{
						XmlSchemaComplexContentExtension xmlSchemaComplexContentExtension2 = (XmlSchemaComplexContentExtension)xmlSchemaComplexContentExtension.Clone();
						xmlSchemaComplexContentExtension2.BaseTypeName = xmlSchemaComplexContentExtension.BaseTypeName.Clone();
						xmlSchemaComplexContentExtension2.SetAttributes(XmlSchemaComplexType.CloneAttributes(xmlSchemaComplexContentExtension.Attributes));
						if (XmlSchemaComplexType.HasParticleRef(xmlSchemaComplexContentExtension.Particle, parentSchema))
						{
							xmlSchemaComplexContentExtension2.Particle = XmlSchemaComplexType.CloneParticle(xmlSchemaComplexContentExtension.Particle, parentSchema);
						}
						xmlSchemaComplexContent2.Content = xmlSchemaComplexContentExtension2;
					}
					else
					{
						XmlSchemaComplexContentRestriction xmlSchemaComplexContentRestriction = xmlSchemaComplexContent.Content as XmlSchemaComplexContentRestriction;
						XmlSchemaComplexContentRestriction xmlSchemaComplexContentRestriction2 = (XmlSchemaComplexContentRestriction)xmlSchemaComplexContentRestriction.Clone();
						xmlSchemaComplexContentRestriction2.BaseTypeName = xmlSchemaComplexContentRestriction.BaseTypeName.Clone();
						xmlSchemaComplexContentRestriction2.SetAttributes(XmlSchemaComplexType.CloneAttributes(xmlSchemaComplexContentRestriction.Attributes));
						if (XmlSchemaComplexType.HasParticleRef(xmlSchemaComplexContentRestriction2.Particle, parentSchema))
						{
							xmlSchemaComplexContentRestriction2.Particle = XmlSchemaComplexType.CloneParticle(xmlSchemaComplexContentRestriction2.Particle, parentSchema);
						}
						xmlSchemaComplexContent2.Content = xmlSchemaComplexContentRestriction2;
					}
					xmlSchemaComplexType.ContentModel = xmlSchemaComplexContent2;
				}
			}
			else
			{
				if (XmlSchemaComplexType.HasParticleRef(xmlSchemaComplexType.Particle, parentSchema))
				{
					xmlSchemaComplexType.Particle = XmlSchemaComplexType.CloneParticle(xmlSchemaComplexType.Particle, parentSchema);
				}
				xmlSchemaComplexType.SetAttributes(XmlSchemaComplexType.CloneAttributes(xmlSchemaComplexType.Attributes));
			}
			xmlSchemaComplexType.ClearCompiledState();
			return xmlSchemaComplexType;
		}

		// Token: 0x060023B1 RID: 9137 RVA: 0x00125C9C File Offset: 0x0012489C
		private void ClearCompiledState()
		{
			this._attributeUses = null;
			this._localElements = null;
			this._attributeWildcard = null;
			this._contentTypeParticle = XmlSchemaParticle.Empty;
			this._blockResolved = XmlSchemaDerivationMethod.None;
		}

		// Token: 0x060023B2 RID: 9138 RVA: 0x00125CCC File Offset: 0x001248CC
		internal static XmlSchemaObjectCollection CloneAttributes(XmlSchemaObjectCollection attributes)
		{
			if (XmlSchemaComplexType.HasAttributeQNameRef(attributes))
			{
				XmlSchemaObjectCollection xmlSchemaObjectCollection = attributes.Clone();
				for (int i = 0; i < attributes.Count; i++)
				{
					XmlSchemaObject xmlSchemaObject = attributes[i];
					XmlSchemaAttributeGroupRef xmlSchemaAttributeGroupRef = xmlSchemaObject as XmlSchemaAttributeGroupRef;
					if (xmlSchemaAttributeGroupRef != null)
					{
						XmlSchemaAttributeGroupRef xmlSchemaAttributeGroupRef2 = (XmlSchemaAttributeGroupRef)xmlSchemaAttributeGroupRef.Clone();
						xmlSchemaAttributeGroupRef2.RefName = xmlSchemaAttributeGroupRef.RefName.Clone();
						xmlSchemaObjectCollection[i] = xmlSchemaAttributeGroupRef2;
					}
					else
					{
						XmlSchemaAttribute xmlSchemaAttribute = xmlSchemaObject as XmlSchemaAttribute;
						if (!xmlSchemaAttribute.RefName.IsEmpty || !xmlSchemaAttribute.SchemaTypeName.IsEmpty)
						{
							xmlSchemaObjectCollection[i] = xmlSchemaAttribute.Clone();
						}
					}
				}
				return xmlSchemaObjectCollection;
			}
			return attributes;
		}

		// Token: 0x060023B3 RID: 9139 RVA: 0x00125D74 File Offset: 0x00124974
		private static XmlSchemaObjectCollection CloneGroupBaseParticles(XmlSchemaObjectCollection groupBaseParticles, XmlSchema parentSchema)
		{
			XmlSchemaObjectCollection xmlSchemaObjectCollection = groupBaseParticles.Clone();
			for (int i = 0; i < groupBaseParticles.Count; i++)
			{
				XmlSchemaParticle particle = (XmlSchemaParticle)groupBaseParticles[i];
				xmlSchemaObjectCollection[i] = XmlSchemaComplexType.CloneParticle(particle, parentSchema);
			}
			return xmlSchemaObjectCollection;
		}

		// Token: 0x060023B4 RID: 9140 RVA: 0x00125DB8 File Offset: 0x001249B8
		[return: NotNullIfNotNull("particle")]
		internal static XmlSchemaParticle CloneParticle(XmlSchemaParticle particle, XmlSchema parentSchema)
		{
			XmlSchemaGroupBase xmlSchemaGroupBase = particle as XmlSchemaGroupBase;
			if (xmlSchemaGroupBase != null)
			{
				XmlSchemaObjectCollection items = XmlSchemaComplexType.CloneGroupBaseParticles(xmlSchemaGroupBase.Items, parentSchema);
				XmlSchemaGroupBase xmlSchemaGroupBase2 = (XmlSchemaGroupBase)xmlSchemaGroupBase.Clone();
				xmlSchemaGroupBase2.SetItems(items);
				return xmlSchemaGroupBase2;
			}
			if (particle is XmlSchemaGroupRef)
			{
				XmlSchemaGroupRef xmlSchemaGroupRef = (XmlSchemaGroupRef)particle.Clone();
				xmlSchemaGroupRef.RefName = xmlSchemaGroupRef.RefName.Clone();
				return xmlSchemaGroupRef;
			}
			XmlSchemaElement xmlSchemaElement = particle as XmlSchemaElement;
			if (xmlSchemaElement != null && (!xmlSchemaElement.RefName.IsEmpty || !xmlSchemaElement.SchemaTypeName.IsEmpty || XmlSchemaComplexType.GetResolvedElementForm(parentSchema, xmlSchemaElement) == XmlSchemaForm.Qualified))
			{
				return (XmlSchemaElement)xmlSchemaElement.Clone(parentSchema);
			}
			return particle;
		}

		// Token: 0x060023B5 RID: 9141 RVA: 0x00125E60 File Offset: 0x00124A60
		private static XmlSchemaForm GetResolvedElementForm(XmlSchema parentSchema, XmlSchemaElement element)
		{
			if (element.Form == XmlSchemaForm.None && parentSchema != null)
			{
				return parentSchema.ElementFormDefault;
			}
			return element.Form;
		}

		// Token: 0x060023B6 RID: 9142 RVA: 0x00125E7C File Offset: 0x00124A7C
		internal static bool HasParticleRef(XmlSchemaParticle particle, XmlSchema parentSchema)
		{
			XmlSchemaGroupBase xmlSchemaGroupBase = particle as XmlSchemaGroupBase;
			if (xmlSchemaGroupBase != null)
			{
				bool flag = false;
				int num = 0;
				while (num < xmlSchemaGroupBase.Items.Count && !flag)
				{
					XmlSchemaParticle xmlSchemaParticle = (XmlSchemaParticle)xmlSchemaGroupBase.Items[num++];
					if (xmlSchemaParticle is XmlSchemaGroupRef)
					{
						flag = true;
					}
					else
					{
						XmlSchemaElement xmlSchemaElement = xmlSchemaParticle as XmlSchemaElement;
						flag = ((xmlSchemaElement != null && (!xmlSchemaElement.RefName.IsEmpty || !xmlSchemaElement.SchemaTypeName.IsEmpty || XmlSchemaComplexType.GetResolvedElementForm(parentSchema, xmlSchemaElement) == XmlSchemaForm.Qualified)) || XmlSchemaComplexType.HasParticleRef(xmlSchemaParticle, parentSchema));
					}
				}
				return flag;
			}
			return particle is XmlSchemaGroupRef;
		}

		// Token: 0x060023B7 RID: 9143 RVA: 0x00125F18 File Offset: 0x00124B18
		internal static bool HasAttributeQNameRef(XmlSchemaObjectCollection attributes)
		{
			for (int i = 0; i < attributes.Count; i++)
			{
				if (attributes[i] is XmlSchemaAttributeGroupRef)
				{
					return true;
				}
				XmlSchemaAttribute xmlSchemaAttribute = attributes[i] as XmlSchemaAttribute;
				if (!xmlSchemaAttribute.RefName.IsEmpty || !xmlSchemaAttribute.SchemaTypeName.IsEmpty)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0400139A RID: 5018
		private static readonly XmlSchemaComplexType s_anyTypeLax = XmlSchemaComplexType.CreateAnyType(XmlSchemaContentProcessing.Lax);

		// Token: 0x0400139B RID: 5019
		private static readonly XmlSchemaComplexType s_anyTypeSkip = XmlSchemaComplexType.CreateAnyType(XmlSchemaContentProcessing.Skip);

		// Token: 0x0400139C RID: 5020
		private static readonly XmlSchemaComplexType s_untypedAnyType = XmlSchemaComplexType.CreateUntypedAnyType();

		// Token: 0x0400139D RID: 5021
		private XmlSchemaDerivationMethod _block = XmlSchemaDerivationMethod.None;

		// Token: 0x0400139E RID: 5022
		private XmlSchemaContentModel _contentModel;

		// Token: 0x0400139F RID: 5023
		private XmlSchemaParticle _particle;

		// Token: 0x040013A0 RID: 5024
		private XmlSchemaObjectCollection _attributes;

		// Token: 0x040013A1 RID: 5025
		private XmlSchemaAnyAttribute _anyAttribute;

		// Token: 0x040013A2 RID: 5026
		private XmlSchemaParticle _contentTypeParticle = XmlSchemaParticle.Empty;

		// Token: 0x040013A3 RID: 5027
		private XmlSchemaDerivationMethod _blockResolved;

		// Token: 0x040013A4 RID: 5028
		private XmlSchemaObjectTable _localElements;

		// Token: 0x040013A5 RID: 5029
		private XmlSchemaObjectTable _attributeUses;

		// Token: 0x040013A6 RID: 5030
		private XmlSchemaAnyAttribute _attributeWildcard;

		// Token: 0x040013A7 RID: 5031
		private byte _pvFlags;
	}
}
