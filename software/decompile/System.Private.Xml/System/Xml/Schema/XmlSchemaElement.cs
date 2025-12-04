using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x02000373 RID: 883
	[NullableContext(2)]
	[Nullable(0)]
	public class XmlSchemaElement : XmlSchemaParticle
	{
		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x060023E5 RID: 9189 RVA: 0x001265A0 File Offset: 0x001251A0
		// (set) Token: 0x060023E6 RID: 9190 RVA: 0x001265A8 File Offset: 0x001251A8
		[DefaultValue(false)]
		[XmlAttribute("abstract")]
		public bool IsAbstract
		{
			get
			{
				return this._isAbstract;
			}
			set
			{
				this._isAbstract = value;
				this._hasAbstractAttribute = true;
			}
		}

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x060023E7 RID: 9191 RVA: 0x001265B8 File Offset: 0x001251B8
		// (set) Token: 0x060023E8 RID: 9192 RVA: 0x001265C0 File Offset: 0x001251C0
		[DefaultValue(XmlSchemaDerivationMethod.None)]
		[XmlAttribute("block")]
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

		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x060023E9 RID: 9193 RVA: 0x001265C9 File Offset: 0x001251C9
		// (set) Token: 0x060023EA RID: 9194 RVA: 0x001265D1 File Offset: 0x001251D1
		[XmlAttribute("default")]
		[DefaultValue(null)]
		public string DefaultValue
		{
			get
			{
				return this._defaultValue;
			}
			set
			{
				this._defaultValue = value;
			}
		}

		// Token: 0x17000AFF RID: 2815
		// (get) Token: 0x060023EB RID: 9195 RVA: 0x001265DA File Offset: 0x001251DA
		// (set) Token: 0x060023EC RID: 9196 RVA: 0x001265E2 File Offset: 0x001251E2
		[DefaultValue(XmlSchemaDerivationMethod.None)]
		[XmlAttribute("final")]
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

		// Token: 0x17000B00 RID: 2816
		// (get) Token: 0x060023ED RID: 9197 RVA: 0x001265EB File Offset: 0x001251EB
		// (set) Token: 0x060023EE RID: 9198 RVA: 0x001265F3 File Offset: 0x001251F3
		[DefaultValue(null)]
		[XmlAttribute("fixed")]
		public string FixedValue
		{
			get
			{
				return this._fixedValue;
			}
			set
			{
				this._fixedValue = value;
			}
		}

		// Token: 0x17000B01 RID: 2817
		// (get) Token: 0x060023EF RID: 9199 RVA: 0x001265FC File Offset: 0x001251FC
		// (set) Token: 0x060023F0 RID: 9200 RVA: 0x00126604 File Offset: 0x00125204
		[XmlAttribute("form")]
		[DefaultValue(XmlSchemaForm.None)]
		public XmlSchemaForm Form
		{
			get
			{
				return this._form;
			}
			set
			{
				this._form = value;
			}
		}

		// Token: 0x17000B02 RID: 2818
		// (get) Token: 0x060023F1 RID: 9201 RVA: 0x0012660D File Offset: 0x0012520D
		// (set) Token: 0x060023F2 RID: 9202 RVA: 0x00126615 File Offset: 0x00125215
		[DefaultValue("")]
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

		// Token: 0x17000B03 RID: 2819
		// (get) Token: 0x060023F3 RID: 9203 RVA: 0x0012661E File Offset: 0x0012521E
		// (set) Token: 0x060023F4 RID: 9204 RVA: 0x00126626 File Offset: 0x00125226
		[DefaultValue(false)]
		[XmlAttribute("nillable")]
		public bool IsNillable
		{
			get
			{
				return this._isNillable;
			}
			set
			{
				this._isNillable = value;
				this._hasNillableAttribute = true;
			}
		}

		// Token: 0x17000B04 RID: 2820
		// (get) Token: 0x060023F5 RID: 9205 RVA: 0x00126636 File Offset: 0x00125236
		[XmlIgnore]
		internal bool HasNillableAttribute
		{
			get
			{
				return this._hasNillableAttribute;
			}
		}

		// Token: 0x17000B05 RID: 2821
		// (get) Token: 0x060023F6 RID: 9206 RVA: 0x0012663E File Offset: 0x0012523E
		[XmlIgnore]
		internal bool HasAbstractAttribute
		{
			get
			{
				return this._hasAbstractAttribute;
			}
		}

		// Token: 0x17000B06 RID: 2822
		// (get) Token: 0x060023F7 RID: 9207 RVA: 0x00126646 File Offset: 0x00125246
		// (set) Token: 0x060023F8 RID: 9208 RVA: 0x0012664E File Offset: 0x0012524E
		[Nullable(1)]
		[XmlAttribute("ref")]
		public XmlQualifiedName RefName
		{
			[NullableContext(1)]
			get
			{
				return this._refName;
			}
			[NullableContext(1)]
			[param: AllowNull]
			set
			{
				this._refName = ((value == null) ? XmlQualifiedName.Empty : value);
			}
		}

		// Token: 0x17000B07 RID: 2823
		// (get) Token: 0x060023F9 RID: 9209 RVA: 0x00126667 File Offset: 0x00125267
		// (set) Token: 0x060023FA RID: 9210 RVA: 0x0012666F File Offset: 0x0012526F
		[Nullable(1)]
		[XmlAttribute("substitutionGroup")]
		public XmlQualifiedName SubstitutionGroup
		{
			[NullableContext(1)]
			get
			{
				return this._substitutionGroup;
			}
			[NullableContext(1)]
			[param: AllowNull]
			set
			{
				this._substitutionGroup = ((value == null) ? XmlQualifiedName.Empty : value);
			}
		}

		// Token: 0x17000B08 RID: 2824
		// (get) Token: 0x060023FB RID: 9211 RVA: 0x00126688 File Offset: 0x00125288
		// (set) Token: 0x060023FC RID: 9212 RVA: 0x00126690 File Offset: 0x00125290
		[XmlAttribute("type")]
		[Nullable(1)]
		public XmlQualifiedName SchemaTypeName
		{
			[NullableContext(1)]
			get
			{
				return this._typeName;
			}
			[NullableContext(1)]
			[param: AllowNull]
			set
			{
				this._typeName = ((value == null) ? XmlQualifiedName.Empty : value);
			}
		}

		// Token: 0x17000B09 RID: 2825
		// (get) Token: 0x060023FD RID: 9213 RVA: 0x001266A9 File Offset: 0x001252A9
		// (set) Token: 0x060023FE RID: 9214 RVA: 0x001266B1 File Offset: 0x001252B1
		[XmlElement("complexType", typeof(XmlSchemaComplexType))]
		[XmlElement("simpleType", typeof(XmlSchemaSimpleType))]
		public XmlSchemaType SchemaType
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x17000B0A RID: 2826
		// (get) Token: 0x060023FF RID: 9215 RVA: 0x001266BA File Offset: 0x001252BA
		[Nullable(1)]
		[XmlElement("key", typeof(XmlSchemaKey))]
		[XmlElement("keyref", typeof(XmlSchemaKeyref))]
		[XmlElement("unique", typeof(XmlSchemaUnique))]
		public XmlSchemaObjectCollection Constraints
		{
			[NullableContext(1)]
			get
			{
				if (this._constraints == null)
				{
					this._constraints = new XmlSchemaObjectCollection();
				}
				return this._constraints;
			}
		}

		// Token: 0x17000B0B RID: 2827
		// (get) Token: 0x06002400 RID: 9216 RVA: 0x001266D5 File Offset: 0x001252D5
		[Nullable(1)]
		[XmlIgnore]
		public XmlQualifiedName QualifiedName
		{
			[NullableContext(1)]
			get
			{
				return this._qualifiedName;
			}
		}

		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x06002401 RID: 9217 RVA: 0x001266DD File Offset: 0x001252DD
		[Obsolete("This property has been deprecated. Please use ElementSchemaType property that returns a strongly typed element type. https://go.microsoft.com/fwlink/?linkid=14202")]
		[XmlIgnore]
		public object ElementType
		{
			get
			{
				if (this._elementType == null)
				{
					return null;
				}
				if (this._elementType.QualifiedName.Namespace == "http://www.w3.org/2001/XMLSchema")
				{
					return this._elementType.Datatype;
				}
				return this._elementType;
			}
		}

		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x06002402 RID: 9218 RVA: 0x00126717 File Offset: 0x00125317
		[XmlIgnore]
		public XmlSchemaType ElementSchemaType
		{
			get
			{
				return this._elementType;
			}
		}

		// Token: 0x17000B0E RID: 2830
		// (get) Token: 0x06002403 RID: 9219 RVA: 0x0012671F File Offset: 0x0012531F
		[XmlIgnore]
		public XmlSchemaDerivationMethod BlockResolved
		{
			get
			{
				return this._blockResolved;
			}
		}

		// Token: 0x17000B0F RID: 2831
		// (get) Token: 0x06002404 RID: 9220 RVA: 0x00126727 File Offset: 0x00125327
		[XmlIgnore]
		public XmlSchemaDerivationMethod FinalResolved
		{
			get
			{
				return this._finalResolved;
			}
		}

		// Token: 0x06002405 RID: 9221 RVA: 0x00124C58 File Offset: 0x00123858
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

		// Token: 0x06002406 RID: 9222 RVA: 0x0012672F File Offset: 0x0012532F
		internal void SetQualifiedName(XmlQualifiedName value)
		{
			this._qualifiedName = value;
		}

		// Token: 0x06002407 RID: 9223 RVA: 0x00126738 File Offset: 0x00125338
		internal void SetElementType(XmlSchemaType value)
		{
			this._elementType = value;
		}

		// Token: 0x06002408 RID: 9224 RVA: 0x00126741 File Offset: 0x00125341
		internal void SetBlockResolved(XmlSchemaDerivationMethod value)
		{
			this._blockResolved = value;
		}

		// Token: 0x06002409 RID: 9225 RVA: 0x0012674A File Offset: 0x0012534A
		internal void SetFinalResolved(XmlSchemaDerivationMethod value)
		{
			this._finalResolved = value;
		}

		// Token: 0x17000B10 RID: 2832
		// (get) Token: 0x0600240A RID: 9226 RVA: 0x00126753 File Offset: 0x00125353
		[XmlIgnore]
		internal bool HasDefault
		{
			get
			{
				return this._defaultValue != null && this._defaultValue.Length > 0;
			}
		}

		// Token: 0x17000B11 RID: 2833
		// (get) Token: 0x0600240B RID: 9227 RVA: 0x0012676D File Offset: 0x0012536D
		internal bool HasConstraints
		{
			get
			{
				return this._constraints != null && this._constraints.Count > 0;
			}
		}

		// Token: 0x17000B12 RID: 2834
		// (get) Token: 0x0600240C RID: 9228 RVA: 0x00126787 File Offset: 0x00125387
		// (set) Token: 0x0600240D RID: 9229 RVA: 0x0012678F File Offset: 0x0012538F
		internal bool IsLocalTypeDerivationChecked
		{
			get
			{
				return this._isLocalTypeDerivationChecked;
			}
			set
			{
				this._isLocalTypeDerivationChecked = value;
			}
		}

		// Token: 0x17000B13 RID: 2835
		// (get) Token: 0x0600240E RID: 9230 RVA: 0x00126798 File Offset: 0x00125398
		// (set) Token: 0x0600240F RID: 9231 RVA: 0x001267A0 File Offset: 0x001253A0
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

		// Token: 0x17000B14 RID: 2836
		// (get) Token: 0x06002410 RID: 9232 RVA: 0x001267A9 File Offset: 0x001253A9
		// (set) Token: 0x06002411 RID: 9233 RVA: 0x001267B1 File Offset: 0x001253B1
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

		// Token: 0x17000B15 RID: 2837
		// (get) Token: 0x06002412 RID: 9234 RVA: 0x001267BA File Offset: 0x001253BA
		[Nullable(1)]
		[XmlIgnore]
		internal override string NameString
		{
			get
			{
				return this._qualifiedName.ToString();
			}
		}

		// Token: 0x06002413 RID: 9235 RVA: 0x001267C7 File Offset: 0x001253C7
		internal override XmlSchemaObject Clone()
		{
			return this.Clone(null);
		}

		// Token: 0x06002414 RID: 9236 RVA: 0x001267D0 File Offset: 0x001253D0
		internal XmlSchemaObject Clone(XmlSchema parentSchema)
		{
			XmlSchemaElement xmlSchemaElement = (XmlSchemaElement)base.MemberwiseClone();
			xmlSchemaElement._refName = this._refName.Clone();
			xmlSchemaElement._substitutionGroup = this._substitutionGroup.Clone();
			xmlSchemaElement._typeName = this._typeName.Clone();
			xmlSchemaElement._qualifiedName = this._qualifiedName.Clone();
			XmlSchemaComplexType xmlSchemaComplexType = this._type as XmlSchemaComplexType;
			if (xmlSchemaComplexType != null && xmlSchemaComplexType.QualifiedName.IsEmpty)
			{
				xmlSchemaElement._type = (XmlSchemaType)xmlSchemaComplexType.Clone(parentSchema);
			}
			xmlSchemaElement._constraints = null;
			return xmlSchemaElement;
		}

		// Token: 0x040013BF RID: 5055
		private bool _isAbstract;

		// Token: 0x040013C0 RID: 5056
		private bool _hasAbstractAttribute;

		// Token: 0x040013C1 RID: 5057
		private bool _isNillable;

		// Token: 0x040013C2 RID: 5058
		private bool _hasNillableAttribute;

		// Token: 0x040013C3 RID: 5059
		private bool _isLocalTypeDerivationChecked;

		// Token: 0x040013C4 RID: 5060
		private XmlSchemaDerivationMethod _block = XmlSchemaDerivationMethod.None;

		// Token: 0x040013C5 RID: 5061
		private XmlSchemaDerivationMethod _final = XmlSchemaDerivationMethod.None;

		// Token: 0x040013C6 RID: 5062
		private XmlSchemaForm _form;

		// Token: 0x040013C7 RID: 5063
		private string _defaultValue;

		// Token: 0x040013C8 RID: 5064
		private string _fixedValue;

		// Token: 0x040013C9 RID: 5065
		private string _name;

		// Token: 0x040013CA RID: 5066
		private XmlQualifiedName _refName = XmlQualifiedName.Empty;

		// Token: 0x040013CB RID: 5067
		private XmlQualifiedName _substitutionGroup = XmlQualifiedName.Empty;

		// Token: 0x040013CC RID: 5068
		private XmlQualifiedName _typeName = XmlQualifiedName.Empty;

		// Token: 0x040013CD RID: 5069
		private XmlSchemaType _type;

		// Token: 0x040013CE RID: 5070
		private XmlQualifiedName _qualifiedName = XmlQualifiedName.Empty;

		// Token: 0x040013CF RID: 5071
		private XmlSchemaType _elementType;

		// Token: 0x040013D0 RID: 5072
		private XmlSchemaDerivationMethod _blockResolved;

		// Token: 0x040013D1 RID: 5073
		private XmlSchemaDerivationMethod _finalResolved;

		// Token: 0x040013D2 RID: 5074
		private XmlSchemaObjectCollection _constraints;

		// Token: 0x040013D3 RID: 5075
		private SchemaElementDecl _elementDecl;
	}
}
