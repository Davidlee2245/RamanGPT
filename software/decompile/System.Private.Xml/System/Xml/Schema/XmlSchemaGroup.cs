using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x02000386 RID: 902
	[NullableContext(2)]
	[Nullable(0)]
	public class XmlSchemaGroup : XmlSchemaAnnotated
	{
		// Token: 0x17000B27 RID: 2855
		// (get) Token: 0x06002454 RID: 9300 RVA: 0x00126DE6 File Offset: 0x001259E6
		// (set) Token: 0x06002455 RID: 9301 RVA: 0x00126DEE File Offset: 0x001259EE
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

		// Token: 0x17000B28 RID: 2856
		// (get) Token: 0x06002456 RID: 9302 RVA: 0x00126DF7 File Offset: 0x001259F7
		// (set) Token: 0x06002457 RID: 9303 RVA: 0x00126DFF File Offset: 0x001259FF
		[XmlElement("all", typeof(XmlSchemaAll))]
		[XmlElement("choice", typeof(XmlSchemaChoice))]
		[XmlElement("sequence", typeof(XmlSchemaSequence))]
		public XmlSchemaGroupBase Particle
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

		// Token: 0x17000B29 RID: 2857
		// (get) Token: 0x06002458 RID: 9304 RVA: 0x00126E08 File Offset: 0x00125A08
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

		// Token: 0x17000B2A RID: 2858
		// (get) Token: 0x06002459 RID: 9305 RVA: 0x00126E10 File Offset: 0x00125A10
		// (set) Token: 0x0600245A RID: 9306 RVA: 0x00126E18 File Offset: 0x00125A18
		[XmlIgnore]
		internal XmlSchemaParticle CanonicalParticle
		{
			get
			{
				return this._canonicalParticle;
			}
			set
			{
				this._canonicalParticle = value;
			}
		}

		// Token: 0x17000B2B RID: 2859
		// (get) Token: 0x0600245B RID: 9307 RVA: 0x00126E21 File Offset: 0x00125A21
		// (set) Token: 0x0600245C RID: 9308 RVA: 0x00126E29 File Offset: 0x00125A29
		[XmlIgnore]
		internal XmlSchemaGroup Redefined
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

		// Token: 0x17000B2C RID: 2860
		// (get) Token: 0x0600245D RID: 9309 RVA: 0x00126E32 File Offset: 0x00125A32
		// (set) Token: 0x0600245E RID: 9310 RVA: 0x00126E3A File Offset: 0x00125A3A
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

		// Token: 0x17000B2D RID: 2861
		// (get) Token: 0x0600245F RID: 9311 RVA: 0x00126E43 File Offset: 0x00125A43
		// (set) Token: 0x06002460 RID: 9312 RVA: 0x00126E4B File Offset: 0x00125A4B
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

		// Token: 0x06002461 RID: 9313 RVA: 0x00126E54 File Offset: 0x00125A54
		internal void SetQualifiedName(XmlQualifiedName value)
		{
			this._qname = value;
		}

		// Token: 0x06002462 RID: 9314 RVA: 0x00126E5D File Offset: 0x00125A5D
		internal override XmlSchemaObject Clone()
		{
			return this.Clone(null);
		}

		// Token: 0x06002463 RID: 9315 RVA: 0x00126E68 File Offset: 0x00125A68
		internal XmlSchemaObject Clone(XmlSchema parentSchema)
		{
			XmlSchemaGroup xmlSchemaGroup = (XmlSchemaGroup)base.MemberwiseClone();
			if (XmlSchemaComplexType.HasParticleRef(this._particle, parentSchema))
			{
				xmlSchemaGroup._particle = (XmlSchemaComplexType.CloneParticle(this._particle, parentSchema) as XmlSchemaGroupBase);
			}
			xmlSchemaGroup._canonicalParticle = XmlSchemaParticle.Empty;
			return xmlSchemaGroup;
		}

		// Token: 0x040013F6 RID: 5110
		private string _name;

		// Token: 0x040013F7 RID: 5111
		private XmlSchemaGroupBase _particle;

		// Token: 0x040013F8 RID: 5112
		private XmlSchemaParticle _canonicalParticle;

		// Token: 0x040013F9 RID: 5113
		private XmlQualifiedName _qname = XmlQualifiedName.Empty;

		// Token: 0x040013FA RID: 5114
		private XmlSchemaGroup _redefined;

		// Token: 0x040013FB RID: 5115
		private int _selfReferenceCount;
	}
}
