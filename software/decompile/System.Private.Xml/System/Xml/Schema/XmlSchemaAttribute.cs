using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x02000361 RID: 865
	[NullableContext(2)]
	[Nullable(0)]
	public class XmlSchemaAttribute : XmlSchemaAnnotated
	{
		// Token: 0x17000AA5 RID: 2725
		// (get) Token: 0x0600230F RID: 8975 RVA: 0x00124B65 File Offset: 0x00123765
		// (set) Token: 0x06002310 RID: 8976 RVA: 0x00124B6D File Offset: 0x0012376D
		[DefaultValue(null)]
		[XmlAttribute("default")]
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

		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x06002311 RID: 8977 RVA: 0x00124B76 File Offset: 0x00123776
		// (set) Token: 0x06002312 RID: 8978 RVA: 0x00124B7E File Offset: 0x0012377E
		[XmlAttribute("fixed")]
		[DefaultValue(null)]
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

		// Token: 0x17000AA7 RID: 2727
		// (get) Token: 0x06002313 RID: 8979 RVA: 0x00124B87 File Offset: 0x00123787
		// (set) Token: 0x06002314 RID: 8980 RVA: 0x00124B8F File Offset: 0x0012378F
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

		// Token: 0x17000AA8 RID: 2728
		// (get) Token: 0x06002315 RID: 8981 RVA: 0x00124B98 File Offset: 0x00123798
		// (set) Token: 0x06002316 RID: 8982 RVA: 0x00124BA0 File Offset: 0x001237A0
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

		// Token: 0x17000AA9 RID: 2729
		// (get) Token: 0x06002317 RID: 8983 RVA: 0x00124BA9 File Offset: 0x001237A9
		// (set) Token: 0x06002318 RID: 8984 RVA: 0x00124BB1 File Offset: 0x001237B1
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
			set
			{
				this._refName = ((value == null) ? XmlQualifiedName.Empty : value);
			}
		}

		// Token: 0x17000AAA RID: 2730
		// (get) Token: 0x06002319 RID: 8985 RVA: 0x00124BCA File Offset: 0x001237CA
		// (set) Token: 0x0600231A RID: 8986 RVA: 0x00124BD2 File Offset: 0x001237D2
		[Nullable(1)]
		[XmlAttribute("type")]
		public XmlQualifiedName SchemaTypeName
		{
			[NullableContext(1)]
			get
			{
				return this._typeName;
			}
			[NullableContext(1)]
			set
			{
				this._typeName = ((value == null) ? XmlQualifiedName.Empty : value);
			}
		}

		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x0600231B RID: 8987 RVA: 0x00124BEB File Offset: 0x001237EB
		// (set) Token: 0x0600231C RID: 8988 RVA: 0x00124BF3 File Offset: 0x001237F3
		[XmlElement("simpleType")]
		public XmlSchemaSimpleType SchemaType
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

		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x0600231D RID: 8989 RVA: 0x00124BFC File Offset: 0x001237FC
		// (set) Token: 0x0600231E RID: 8990 RVA: 0x00124C04 File Offset: 0x00123804
		[XmlAttribute("use")]
		[DefaultValue(XmlSchemaUse.None)]
		public XmlSchemaUse Use
		{
			get
			{
				return this._use;
			}
			set
			{
				this._use = value;
			}
		}

		// Token: 0x17000AAD RID: 2733
		// (get) Token: 0x0600231F RID: 8991 RVA: 0x00124C0D File Offset: 0x0012380D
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

		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x06002320 RID: 8992 RVA: 0x00124C15 File Offset: 0x00123815
		[XmlIgnore]
		[Obsolete("This property has been deprecated. Please use AttributeSchemaType property that returns a strongly typed attribute type. https://go.microsoft.com/fwlink/?linkid=14202")]
		public object AttributeType
		{
			get
			{
				if (this._attributeType == null)
				{
					return null;
				}
				if (this._attributeType.QualifiedName.Namespace == "http://www.w3.org/2001/XMLSchema")
				{
					return this._attributeType.Datatype;
				}
				return this._attributeType;
			}
		}

		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x06002321 RID: 8993 RVA: 0x00124C4F File Offset: 0x0012384F
		[XmlIgnore]
		public XmlSchemaSimpleType AttributeSchemaType
		{
			get
			{
				return this._attributeType;
			}
		}

		// Token: 0x06002322 RID: 8994 RVA: 0x00124C58 File Offset: 0x00123858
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

		// Token: 0x17000AB0 RID: 2736
		// (get) Token: 0x06002323 RID: 8995 RVA: 0x00124C8F File Offset: 0x0012388F
		[XmlIgnore]
		internal XmlSchemaDatatype Datatype
		{
			get
			{
				if (this._attributeType != null)
				{
					return this._attributeType.Datatype;
				}
				return null;
			}
		}

		// Token: 0x06002324 RID: 8996 RVA: 0x00124CA6 File Offset: 0x001238A6
		internal void SetQualifiedName(XmlQualifiedName value)
		{
			this._qualifiedName = value;
		}

		// Token: 0x06002325 RID: 8997 RVA: 0x00124CAF File Offset: 0x001238AF
		internal void SetAttributeType(XmlSchemaSimpleType value)
		{
			this._attributeType = value;
		}

		// Token: 0x17000AB1 RID: 2737
		// (get) Token: 0x06002326 RID: 8998 RVA: 0x00124CB8 File Offset: 0x001238B8
		// (set) Token: 0x06002327 RID: 8999 RVA: 0x00124CC0 File Offset: 0x001238C0
		internal SchemaAttDef AttDef
		{
			get
			{
				return this._attDef;
			}
			set
			{
				this._attDef = value;
			}
		}

		// Token: 0x17000AB2 RID: 2738
		// (get) Token: 0x06002328 RID: 9000 RVA: 0x00124CC9 File Offset: 0x001238C9
		internal bool HasDefault
		{
			get
			{
				return this._defaultValue != null;
			}
		}

		// Token: 0x17000AB3 RID: 2739
		// (get) Token: 0x06002329 RID: 9001 RVA: 0x00124CD4 File Offset: 0x001238D4
		// (set) Token: 0x0600232A RID: 9002 RVA: 0x00124CDC File Offset: 0x001238DC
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

		// Token: 0x0600232B RID: 9003 RVA: 0x00124CE8 File Offset: 0x001238E8
		internal override XmlSchemaObject Clone()
		{
			XmlSchemaAttribute xmlSchemaAttribute = (XmlSchemaAttribute)base.MemberwiseClone();
			xmlSchemaAttribute._refName = this._refName.Clone();
			xmlSchemaAttribute._typeName = this._typeName.Clone();
			xmlSchemaAttribute._qualifiedName = this._qualifiedName.Clone();
			return xmlSchemaAttribute;
		}

		// Token: 0x0400136F RID: 4975
		private string _defaultValue;

		// Token: 0x04001370 RID: 4976
		private string _fixedValue;

		// Token: 0x04001371 RID: 4977
		private string _name;

		// Token: 0x04001372 RID: 4978
		private XmlSchemaForm _form;

		// Token: 0x04001373 RID: 4979
		private XmlSchemaUse _use;

		// Token: 0x04001374 RID: 4980
		private XmlQualifiedName _refName = XmlQualifiedName.Empty;

		// Token: 0x04001375 RID: 4981
		private XmlQualifiedName _typeName = XmlQualifiedName.Empty;

		// Token: 0x04001376 RID: 4982
		private XmlQualifiedName _qualifiedName = XmlQualifiedName.Empty;

		// Token: 0x04001377 RID: 4983
		private XmlSchemaSimpleType _type;

		// Token: 0x04001378 RID: 4984
		private XmlSchemaSimpleType _attributeType;

		// Token: 0x04001379 RID: 4985
		private SchemaAttDef _attDef;
	}
}
