using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Xml.Schema
{
	// Token: 0x020003C6 RID: 966
	internal sealed class XsdBuilder : SchemaBuilder
	{
		// Token: 0x06002788 RID: 10120 RVA: 0x00134368 File Offset: 0x00132F68
		internal XsdBuilder(XmlReader reader, XmlNamespaceManager curmgr, XmlSchema schema, XmlNameTable nameTable, SchemaNames schemaNames, ValidationEventHandler eventhandler)
		{
			this._reader = reader;
			this._schema = schema;
			this._xso = schema;
			this._namespaceManager = new XsdBuilder.BuilderNamespaceManager(curmgr, reader);
			this._validationEventHandler = eventhandler;
			this._nameTable = nameTable;
			this._schemaNames = schemaNames;
			this._stateHistory = new HWStack(10);
			this._currentEntry = XsdBuilder.s_schemaEntries[0];
			this._positionInfo = PositionInfo.GetPositionInfo(reader);
		}

		// Token: 0x06002789 RID: 10121 RVA: 0x00134400 File Offset: 0x00133000
		internal override bool ProcessElement(string prefix, string name, string ns)
		{
			XmlQualifiedName xmlQualifiedName = new XmlQualifiedName(name, ns);
			if (this.GetNextState(xmlQualifiedName))
			{
				this.Push();
				this._xso = null;
				this._currentEntry.InitFunc(this, null);
				this.RecordPosition();
				return true;
			}
			if (!this.IsSkipableElement(xmlQualifiedName))
			{
				this.SendValidationEvent(SR.Sch_UnsupportedElement, xmlQualifiedName.ToString());
			}
			return false;
		}

		// Token: 0x0600278A RID: 10122 RVA: 0x00134464 File Offset: 0x00133064
		internal override void ProcessAttribute(string prefix, string name, string ns, string value)
		{
			XmlQualifiedName xmlQualifiedName = new XmlQualifiedName(name, ns);
			if (this._currentEntry.Attributes != null)
			{
				for (int i = 0; i < this._currentEntry.Attributes.Length; i++)
				{
					XsdBuilder.XsdAttributeEntry xsdAttributeEntry = this._currentEntry.Attributes[i];
					if (this._schemaNames.TokenToQName[(int)xsdAttributeEntry.Attribute].Equals(xmlQualifiedName))
					{
						try
						{
							xsdAttributeEntry.BuildFunc(this, value);
						}
						catch (XmlSchemaException ex)
						{
							ex.SetSource(this._reader.BaseURI, this._positionInfo.LineNumber, this._positionInfo.LinePosition);
							this.SendValidationEvent(SR.Sch_InvalidXsdAttributeDatatypeValue, new string[]
							{
								name,
								ex.Message
							}, XmlSeverityType.Error);
						}
						return;
					}
				}
			}
			if (!(ns != this._schemaNames.NsXs) || ns.Length == 0)
			{
				this.SendValidationEvent(SR.Sch_UnsupportedAttribute, xmlQualifiedName.ToString());
				return;
			}
			if (ns == this._schemaNames.NsXmlNs)
			{
				if (this._namespaces == null)
				{
					this._namespaces = new Dictionary<string, string>();
				}
				this._namespaces.Add((name == this._schemaNames.QnXmlNs.Name) ? string.Empty : name, value);
				return;
			}
			XmlAttribute xmlAttribute = new XmlAttribute(prefix, name, ns, this._schema.Document);
			xmlAttribute.Value = value;
			this._unhandledAttributes.Add(xmlAttribute);
		}

		// Token: 0x0600278B RID: 10123 RVA: 0x001345EC File Offset: 0x001331EC
		internal override bool IsContentParsed()
		{
			return this._currentEntry.ParseContent;
		}

		// Token: 0x0600278C RID: 10124 RVA: 0x001345F9 File Offset: 0x001331F9
		internal override void ProcessMarkup(XmlNode[] markup)
		{
			this._markup = markup;
		}

		// Token: 0x0600278D RID: 10125 RVA: 0x00134602 File Offset: 0x00133202
		internal override void ProcessCData(string value)
		{
			this.SendValidationEvent(SR.Sch_TextNotAllowed, value);
		}

		// Token: 0x0600278E RID: 10126 RVA: 0x00134610 File Offset: 0x00133210
		internal override void StartChildren()
		{
			if (this._xso != null)
			{
				if (this._namespaces != null && this._namespaces.Count > 0)
				{
					this._xso.Namespaces.Namespaces = this._namespaces;
					this._namespaces = null;
				}
				if (this._unhandledAttributes.Count != 0)
				{
					this._xso.SetUnhandledAttributes((XmlAttribute[])this._unhandledAttributes.ToArray(typeof(XmlAttribute)));
					this._unhandledAttributes.Clear();
				}
			}
		}

		// Token: 0x0600278F RID: 10127 RVA: 0x00134695 File Offset: 0x00133295
		internal override void EndChildren()
		{
			if (this._currentEntry.EndChildFunc != null)
			{
				this._currentEntry.EndChildFunc(this);
			}
			this.Pop();
		}

		// Token: 0x06002790 RID: 10128 RVA: 0x001346BC File Offset: 0x001332BC
		private void Push()
		{
			this._stateHistory.Push();
			this._stateHistory[this._stateHistory.Length - 1] = this._currentEntry;
			this._containerStack.Push(this.GetContainer(this._currentEntry.CurrentState));
			this._currentEntry = this._nextEntry;
			if (this._currentEntry.Name != SchemaNames.Token.XsdAnnotation)
			{
				this._hasChild = false;
			}
		}

		// Token: 0x06002791 RID: 10129 RVA: 0x00134731 File Offset: 0x00133331
		private void Pop()
		{
			this._currentEntry = (XsdBuilder.XsdEntry)this._stateHistory.Pop();
			this.SetContainer(this._currentEntry.CurrentState, this._containerStack.Pop());
			this._hasChild = true;
		}

		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x06002792 RID: 10130 RVA: 0x0013476C File Offset: 0x0013336C
		private SchemaNames.Token CurrentElement
		{
			get
			{
				return this._currentEntry.Name;
			}
		}

		// Token: 0x17000BBF RID: 3007
		// (get) Token: 0x06002793 RID: 10131 RVA: 0x00134779 File Offset: 0x00133379
		private SchemaNames.Token ParentElement
		{
			get
			{
				return ((XsdBuilder.XsdEntry)this._stateHistory[this._stateHistory.Length - 1]).Name;
			}
		}

		// Token: 0x17000BC0 RID: 3008
		// (get) Token: 0x06002794 RID: 10132 RVA: 0x0013479D File Offset: 0x0013339D
		private XmlSchemaObject ParentContainer
		{
			get
			{
				return this._containerStack.Peek();
			}
		}

		// Token: 0x06002795 RID: 10133 RVA: 0x001347AC File Offset: 0x001333AC
		private XmlSchemaObject GetContainer(XsdBuilder.State state)
		{
			XmlSchemaObject result = null;
			switch (state)
			{
			case XsdBuilder.State.Schema:
				result = this._schema;
				break;
			case XsdBuilder.State.Annotation:
				result = this._annotation;
				break;
			case XsdBuilder.State.Include:
				result = this._include;
				break;
			case XsdBuilder.State.Import:
				result = this._import;
				break;
			case XsdBuilder.State.Element:
				result = this._element;
				break;
			case XsdBuilder.State.Attribute:
				result = this._attribute;
				break;
			case XsdBuilder.State.AttributeGroup:
				result = this._attributeGroup;
				break;
			case XsdBuilder.State.AttributeGroupRef:
				result = this._attributeGroupRef;
				break;
			case XsdBuilder.State.AnyAttribute:
				result = this._anyAttribute;
				break;
			case XsdBuilder.State.Group:
				result = this._group;
				break;
			case XsdBuilder.State.GroupRef:
				result = this._groupRef;
				break;
			case XsdBuilder.State.All:
				result = this._all;
				break;
			case XsdBuilder.State.Choice:
				result = this._choice;
				break;
			case XsdBuilder.State.Sequence:
				result = this._sequence;
				break;
			case XsdBuilder.State.Any:
				result = this._anyElement;
				break;
			case XsdBuilder.State.Notation:
				result = this._notation;
				break;
			case XsdBuilder.State.SimpleType:
				result = this._simpleType;
				break;
			case XsdBuilder.State.ComplexType:
				result = this._complexType;
				break;
			case XsdBuilder.State.ComplexContent:
				result = this._complexContent;
				break;
			case XsdBuilder.State.ComplexContentRestriction:
				result = this._complexContentRestriction;
				break;
			case XsdBuilder.State.ComplexContentExtension:
				result = this._complexContentExtension;
				break;
			case XsdBuilder.State.SimpleContent:
				result = this._simpleContent;
				break;
			case XsdBuilder.State.SimpleContentExtension:
				result = this._simpleContentExtension;
				break;
			case XsdBuilder.State.SimpleContentRestriction:
				result = this._simpleContentRestriction;
				break;
			case XsdBuilder.State.SimpleTypeUnion:
				result = this._simpleTypeUnion;
				break;
			case XsdBuilder.State.SimpleTypeList:
				result = this._simpleTypeList;
				break;
			case XsdBuilder.State.SimpleTypeRestriction:
				result = this._simpleTypeRestriction;
				break;
			case XsdBuilder.State.Unique:
			case XsdBuilder.State.Key:
			case XsdBuilder.State.KeyRef:
				result = this._identityConstraint;
				break;
			case XsdBuilder.State.Selector:
			case XsdBuilder.State.Field:
				result = this._xpath;
				break;
			case XsdBuilder.State.MinExclusive:
			case XsdBuilder.State.MinInclusive:
			case XsdBuilder.State.MaxExclusive:
			case XsdBuilder.State.MaxInclusive:
			case XsdBuilder.State.TotalDigits:
			case XsdBuilder.State.FractionDigits:
			case XsdBuilder.State.Length:
			case XsdBuilder.State.MinLength:
			case XsdBuilder.State.MaxLength:
			case XsdBuilder.State.Enumeration:
			case XsdBuilder.State.Pattern:
			case XsdBuilder.State.WhiteSpace:
				result = this._facet;
				break;
			case XsdBuilder.State.AppInfo:
				result = this._appInfo;
				break;
			case XsdBuilder.State.Documentation:
				result = this._documentation;
				break;
			case XsdBuilder.State.Redefine:
				result = this._redefine;
				break;
			}
			return result;
		}

		// Token: 0x06002796 RID: 10134 RVA: 0x001349E4 File Offset: 0x001335E4
		private void SetContainer(XsdBuilder.State state, object container)
		{
			switch (state)
			{
			case XsdBuilder.State.Root:
			case XsdBuilder.State.Schema:
				break;
			case XsdBuilder.State.Annotation:
				this._annotation = (XmlSchemaAnnotation)container;
				return;
			case XsdBuilder.State.Include:
				this._include = (XmlSchemaInclude)container;
				return;
			case XsdBuilder.State.Import:
				this._import = (XmlSchemaImport)container;
				return;
			case XsdBuilder.State.Element:
				this._element = (XmlSchemaElement)container;
				return;
			case XsdBuilder.State.Attribute:
				this._attribute = (XmlSchemaAttribute)container;
				return;
			case XsdBuilder.State.AttributeGroup:
				this._attributeGroup = (XmlSchemaAttributeGroup)container;
				return;
			case XsdBuilder.State.AttributeGroupRef:
				this._attributeGroupRef = (XmlSchemaAttributeGroupRef)container;
				return;
			case XsdBuilder.State.AnyAttribute:
				this._anyAttribute = (XmlSchemaAnyAttribute)container;
				return;
			case XsdBuilder.State.Group:
				this._group = (XmlSchemaGroup)container;
				return;
			case XsdBuilder.State.GroupRef:
				this._groupRef = (XmlSchemaGroupRef)container;
				return;
			case XsdBuilder.State.All:
				this._all = (XmlSchemaAll)container;
				return;
			case XsdBuilder.State.Choice:
				this._choice = (XmlSchemaChoice)container;
				return;
			case XsdBuilder.State.Sequence:
				this._sequence = (XmlSchemaSequence)container;
				return;
			case XsdBuilder.State.Any:
				this._anyElement = (XmlSchemaAny)container;
				return;
			case XsdBuilder.State.Notation:
				this._notation = (XmlSchemaNotation)container;
				return;
			case XsdBuilder.State.SimpleType:
				this._simpleType = (XmlSchemaSimpleType)container;
				return;
			case XsdBuilder.State.ComplexType:
				this._complexType = (XmlSchemaComplexType)container;
				return;
			case XsdBuilder.State.ComplexContent:
				this._complexContent = (XmlSchemaComplexContent)container;
				return;
			case XsdBuilder.State.ComplexContentRestriction:
				this._complexContentRestriction = (XmlSchemaComplexContentRestriction)container;
				return;
			case XsdBuilder.State.ComplexContentExtension:
				this._complexContentExtension = (XmlSchemaComplexContentExtension)container;
				return;
			case XsdBuilder.State.SimpleContent:
				this._simpleContent = (XmlSchemaSimpleContent)container;
				return;
			case XsdBuilder.State.SimpleContentExtension:
				this._simpleContentExtension = (XmlSchemaSimpleContentExtension)container;
				return;
			case XsdBuilder.State.SimpleContentRestriction:
				this._simpleContentRestriction = (XmlSchemaSimpleContentRestriction)container;
				return;
			case XsdBuilder.State.SimpleTypeUnion:
				this._simpleTypeUnion = (XmlSchemaSimpleTypeUnion)container;
				return;
			case XsdBuilder.State.SimpleTypeList:
				this._simpleTypeList = (XmlSchemaSimpleTypeList)container;
				return;
			case XsdBuilder.State.SimpleTypeRestriction:
				this._simpleTypeRestriction = (XmlSchemaSimpleTypeRestriction)container;
				return;
			case XsdBuilder.State.Unique:
			case XsdBuilder.State.Key:
			case XsdBuilder.State.KeyRef:
				this._identityConstraint = (XmlSchemaIdentityConstraint)container;
				return;
			case XsdBuilder.State.Selector:
			case XsdBuilder.State.Field:
				this._xpath = (XmlSchemaXPath)container;
				return;
			case XsdBuilder.State.MinExclusive:
			case XsdBuilder.State.MinInclusive:
			case XsdBuilder.State.MaxExclusive:
			case XsdBuilder.State.MaxInclusive:
			case XsdBuilder.State.TotalDigits:
			case XsdBuilder.State.FractionDigits:
			case XsdBuilder.State.Length:
			case XsdBuilder.State.MinLength:
			case XsdBuilder.State.MaxLength:
			case XsdBuilder.State.Enumeration:
			case XsdBuilder.State.Pattern:
			case XsdBuilder.State.WhiteSpace:
				this._facet = (XmlSchemaFacet)container;
				return;
			case XsdBuilder.State.AppInfo:
				this._appInfo = (XmlSchemaAppInfo)container;
				return;
			case XsdBuilder.State.Documentation:
				this._documentation = (XmlSchemaDocumentation)container;
				return;
			case XsdBuilder.State.Redefine:
				this._redefine = (XmlSchemaRedefine)container;
				break;
			default:
				return;
			}
		}

		// Token: 0x06002797 RID: 10135 RVA: 0x00134C57 File Offset: 0x00133857
		private static void BuildAnnotated_Id(XsdBuilder builder, string value)
		{
			builder._xso.IdAttribute = value;
		}

		// Token: 0x06002798 RID: 10136 RVA: 0x00134C65 File Offset: 0x00133865
		private static void BuildSchema_AttributeFormDefault(XsdBuilder builder, string value)
		{
			builder._schema.AttributeFormDefault = (XmlSchemaForm)builder.ParseEnum(value, "attributeFormDefault", XsdBuilder.s_formStringValues);
		}

		// Token: 0x06002799 RID: 10137 RVA: 0x00134C83 File Offset: 0x00133883
		private static void BuildSchema_ElementFormDefault(XsdBuilder builder, string value)
		{
			builder._schema.ElementFormDefault = (XmlSchemaForm)builder.ParseEnum(value, "elementFormDefault", XsdBuilder.s_formStringValues);
		}

		// Token: 0x0600279A RID: 10138 RVA: 0x00134CA1 File Offset: 0x001338A1
		private static void BuildSchema_TargetNamespace(XsdBuilder builder, string value)
		{
			builder._schema.TargetNamespace = value;
		}

		// Token: 0x0600279B RID: 10139 RVA: 0x00134CAF File Offset: 0x001338AF
		private static void BuildSchema_Version(XsdBuilder builder, string value)
		{
			builder._schema.Version = value;
		}

		// Token: 0x0600279C RID: 10140 RVA: 0x00134CBD File Offset: 0x001338BD
		private static void BuildSchema_FinalDefault(XsdBuilder builder, string value)
		{
			builder._schema.FinalDefault = (XmlSchemaDerivationMethod)builder.ParseBlockFinalEnum(value, "finalDefault");
		}

		// Token: 0x0600279D RID: 10141 RVA: 0x00134CD6 File Offset: 0x001338D6
		private static void BuildSchema_BlockDefault(XsdBuilder builder, string value)
		{
			builder._schema.BlockDefault = (XmlSchemaDerivationMethod)builder.ParseBlockFinalEnum(value, "blockDefault");
		}

		// Token: 0x0600279E RID: 10142 RVA: 0x00134CEF File Offset: 0x001338EF
		private static void InitSchema(XsdBuilder builder, string value)
		{
			builder._canIncludeImport = true;
			builder._xso = builder._schema;
		}

		// Token: 0x0600279F RID: 10143 RVA: 0x00134D04 File Offset: 0x00133904
		private static void InitInclude(XsdBuilder builder, string value)
		{
			if (!builder._canIncludeImport)
			{
				builder.SendValidationEvent(SR.Sch_IncludeLocation, null);
			}
			builder._xso = (builder._include = new XmlSchemaInclude());
			builder._schema.Includes.Add(builder._include);
		}

		// Token: 0x060027A0 RID: 10144 RVA: 0x00134D50 File Offset: 0x00133950
		private static void BuildInclude_SchemaLocation(XsdBuilder builder, string value)
		{
			builder._include.SchemaLocation = value;
		}

		// Token: 0x060027A1 RID: 10145 RVA: 0x00134D60 File Offset: 0x00133960
		private static void InitImport(XsdBuilder builder, string value)
		{
			if (!builder._canIncludeImport)
			{
				builder.SendValidationEvent(SR.Sch_ImportLocation, null);
			}
			builder._xso = (builder._import = new XmlSchemaImport());
			builder._schema.Includes.Add(builder._import);
		}

		// Token: 0x060027A2 RID: 10146 RVA: 0x00134DAC File Offset: 0x001339AC
		private static void BuildImport_Namespace(XsdBuilder builder, string value)
		{
			builder._import.Namespace = value;
		}

		// Token: 0x060027A3 RID: 10147 RVA: 0x00134DBA File Offset: 0x001339BA
		private static void BuildImport_SchemaLocation(XsdBuilder builder, string value)
		{
			builder._import.SchemaLocation = value;
		}

		// Token: 0x060027A4 RID: 10148 RVA: 0x00134DC8 File Offset: 0x001339C8
		private static void InitRedefine(XsdBuilder builder, string value)
		{
			if (!builder._canIncludeImport)
			{
				builder.SendValidationEvent(SR.Sch_RedefineLocation, null);
			}
			builder._xso = (builder._redefine = new XmlSchemaRedefine());
			builder._schema.Includes.Add(builder._redefine);
		}

		// Token: 0x060027A5 RID: 10149 RVA: 0x00134E14 File Offset: 0x00133A14
		private static void BuildRedefine_SchemaLocation(XsdBuilder builder, string value)
		{
			builder._redefine.SchemaLocation = value;
		}

		// Token: 0x060027A6 RID: 10150 RVA: 0x00134E22 File Offset: 0x00133A22
		private static void EndRedefine(XsdBuilder builder)
		{
			builder._canIncludeImport = true;
		}

		// Token: 0x060027A7 RID: 10151 RVA: 0x00134E2C File Offset: 0x00133A2C
		private static void InitAttribute(XsdBuilder builder, string value)
		{
			builder._xso = (builder._attribute = new XmlSchemaAttribute());
			if (builder.ParentElement == SchemaNames.Token.XsdSchema)
			{
				builder._schema.Items.Add(builder._attribute);
			}
			else
			{
				builder.AddAttribute(builder._attribute);
			}
			builder._canIncludeImport = false;
		}

		// Token: 0x060027A8 RID: 10152 RVA: 0x00134E83 File Offset: 0x00133A83
		private static void BuildAttribute_Default(XsdBuilder builder, string value)
		{
			builder._attribute.DefaultValue = value;
		}

		// Token: 0x060027A9 RID: 10153 RVA: 0x00134E91 File Offset: 0x00133A91
		private static void BuildAttribute_Fixed(XsdBuilder builder, string value)
		{
			builder._attribute.FixedValue = value;
		}

		// Token: 0x060027AA RID: 10154 RVA: 0x00134E9F File Offset: 0x00133A9F
		private static void BuildAttribute_Form(XsdBuilder builder, string value)
		{
			builder._attribute.Form = (XmlSchemaForm)builder.ParseEnum(value, "form", XsdBuilder.s_formStringValues);
		}

		// Token: 0x060027AB RID: 10155 RVA: 0x00134EBD File Offset: 0x00133ABD
		private static void BuildAttribute_Use(XsdBuilder builder, string value)
		{
			builder._attribute.Use = (XmlSchemaUse)builder.ParseEnum(value, "use", XsdBuilder.s_useStringValues);
		}

		// Token: 0x060027AC RID: 10156 RVA: 0x00134EDB File Offset: 0x00133ADB
		private static void BuildAttribute_Ref(XsdBuilder builder, string value)
		{
			builder._attribute.RefName = builder.ParseQName(value, "ref");
		}

		// Token: 0x060027AD RID: 10157 RVA: 0x00134EF4 File Offset: 0x00133AF4
		private static void BuildAttribute_Name(XsdBuilder builder, string value)
		{
			builder._attribute.Name = value;
		}

		// Token: 0x060027AE RID: 10158 RVA: 0x00134F02 File Offset: 0x00133B02
		private static void BuildAttribute_Type(XsdBuilder builder, string value)
		{
			builder._attribute.SchemaTypeName = builder.ParseQName(value, "type");
		}

		// Token: 0x060027AF RID: 10159 RVA: 0x00134F1C File Offset: 0x00133B1C
		private static void InitElement(XsdBuilder builder, string value)
		{
			builder._xso = (builder._element = new XmlSchemaElement());
			builder._canIncludeImport = false;
			SchemaNames.Token parentElement = builder.ParentElement;
			if (parentElement == SchemaNames.Token.XsdSchema)
			{
				builder._schema.Items.Add(builder._element);
				return;
			}
			switch (parentElement)
			{
			case SchemaNames.Token.XsdAll:
				builder._all.Items.Add(builder._element);
				return;
			case SchemaNames.Token.XsdChoice:
				builder._choice.Items.Add(builder._element);
				return;
			case SchemaNames.Token.XsdSequence:
				builder._sequence.Items.Add(builder._element);
				return;
			default:
				return;
			}
		}

		// Token: 0x060027B0 RID: 10160 RVA: 0x00134FC5 File Offset: 0x00133BC5
		private static void BuildElement_Abstract(XsdBuilder builder, string value)
		{
			builder._element.IsAbstract = builder.ParseBoolean(value, "abstract");
		}

		// Token: 0x060027B1 RID: 10161 RVA: 0x00134FDE File Offset: 0x00133BDE
		private static void BuildElement_Block(XsdBuilder builder, string value)
		{
			builder._element.Block = (XmlSchemaDerivationMethod)builder.ParseBlockFinalEnum(value, "block");
		}

		// Token: 0x060027B2 RID: 10162 RVA: 0x00134FF7 File Offset: 0x00133BF7
		private static void BuildElement_Default(XsdBuilder builder, string value)
		{
			builder._element.DefaultValue = value;
		}

		// Token: 0x060027B3 RID: 10163 RVA: 0x00135005 File Offset: 0x00133C05
		private static void BuildElement_Form(XsdBuilder builder, string value)
		{
			builder._element.Form = (XmlSchemaForm)builder.ParseEnum(value, "form", XsdBuilder.s_formStringValues);
		}

		// Token: 0x060027B4 RID: 10164 RVA: 0x00135023 File Offset: 0x00133C23
		private static void BuildElement_SubstitutionGroup(XsdBuilder builder, string value)
		{
			builder._element.SubstitutionGroup = builder.ParseQName(value, "substitutionGroup");
		}

		// Token: 0x060027B5 RID: 10165 RVA: 0x0013503C File Offset: 0x00133C3C
		private static void BuildElement_Final(XsdBuilder builder, string value)
		{
			builder._element.Final = (XmlSchemaDerivationMethod)builder.ParseBlockFinalEnum(value, "final");
		}

		// Token: 0x060027B6 RID: 10166 RVA: 0x00135055 File Offset: 0x00133C55
		private static void BuildElement_Fixed(XsdBuilder builder, string value)
		{
			builder._element.FixedValue = value;
		}

		// Token: 0x060027B7 RID: 10167 RVA: 0x00135063 File Offset: 0x00133C63
		private static void BuildElement_MaxOccurs(XsdBuilder builder, string value)
		{
			builder.SetMaxOccurs(builder._element, value);
		}

		// Token: 0x060027B8 RID: 10168 RVA: 0x00135072 File Offset: 0x00133C72
		private static void BuildElement_MinOccurs(XsdBuilder builder, string value)
		{
			builder.SetMinOccurs(builder._element, value);
		}

		// Token: 0x060027B9 RID: 10169 RVA: 0x00135081 File Offset: 0x00133C81
		private static void BuildElement_Name(XsdBuilder builder, string value)
		{
			builder._element.Name = value;
		}

		// Token: 0x060027BA RID: 10170 RVA: 0x0013508F File Offset: 0x00133C8F
		private static void BuildElement_Nillable(XsdBuilder builder, string value)
		{
			builder._element.IsNillable = builder.ParseBoolean(value, "nillable");
		}

		// Token: 0x060027BB RID: 10171 RVA: 0x001350A8 File Offset: 0x00133CA8
		private static void BuildElement_Ref(XsdBuilder builder, string value)
		{
			builder._element.RefName = builder.ParseQName(value, "ref");
		}

		// Token: 0x060027BC RID: 10172 RVA: 0x001350C1 File Offset: 0x00133CC1
		private static void BuildElement_Type(XsdBuilder builder, string value)
		{
			builder._element.SchemaTypeName = builder.ParseQName(value, "type");
		}

		// Token: 0x060027BD RID: 10173 RVA: 0x001350DC File Offset: 0x00133CDC
		private static void InitSimpleType(XsdBuilder builder, string value)
		{
			builder._xso = (builder._simpleType = new XmlSchemaSimpleType());
			SchemaNames.Token parentElement = builder.ParentElement;
			if (parentElement <= SchemaNames.Token.XsdElement)
			{
				if (parentElement == SchemaNames.Token.XsdSchema)
				{
					builder._canIncludeImport = false;
					builder._schema.Items.Add(builder._simpleType);
					return;
				}
				if (parentElement != SchemaNames.Token.XsdElement)
				{
					return;
				}
				if (builder._element.SchemaType != null)
				{
					builder.SendValidationEvent(SR.Sch_DupXsdElement, "simpleType");
				}
				if (builder._element.Constraints.Count != 0)
				{
					builder.SendValidationEvent(SR.Sch_TypeAfterConstraints, null);
				}
				builder._element.SchemaType = builder._simpleType;
				return;
			}
			else
			{
				if (parentElement != SchemaNames.Token.XsdAttribute)
				{
					switch (parentElement)
					{
					case SchemaNames.Token.XsdSimpleContentRestriction:
						if (builder._simpleContentRestriction.BaseType != null)
						{
							builder.SendValidationEvent(SR.Sch_DupXsdElement, "simpleType");
						}
						if (builder._simpleContentRestriction.Attributes.Count != 0 || builder._simpleContentRestriction.AnyAttribute != null || builder._simpleContentRestriction.Facets.Count != 0)
						{
							builder.SendValidationEvent(SR.Sch_SimpleTypeRestriction, null);
						}
						builder._simpleContentRestriction.BaseType = builder._simpleType;
						return;
					case SchemaNames.Token.XsdSimpleTypeList:
						if (builder._simpleTypeList.ItemType != null)
						{
							builder.SendValidationEvent(SR.Sch_DupXsdElement, "simpleType");
						}
						builder._simpleTypeList.ItemType = builder._simpleType;
						return;
					case SchemaNames.Token.XsdSimpleTypeRestriction:
						if (builder._simpleTypeRestriction.BaseType != null)
						{
							builder.SendValidationEvent(SR.Sch_DupXsdElement, "simpleType");
						}
						builder._simpleTypeRestriction.BaseType = builder._simpleType;
						return;
					case SchemaNames.Token.XsdSimpleTypeUnion:
						builder._simpleTypeUnion.BaseTypes.Add(builder._simpleType);
						break;
					case SchemaNames.Token.XsdWhitespace:
						break;
					case SchemaNames.Token.XsdRedefine:
						builder._redefine.Items.Add(builder._simpleType);
						return;
					default:
						return;
					}
					return;
				}
				if (builder._attribute.SchemaType != null)
				{
					builder.SendValidationEvent(SR.Sch_DupXsdElement, "simpleType");
				}
				builder._attribute.SchemaType = builder._simpleType;
				return;
			}
		}

		// Token: 0x060027BE RID: 10174 RVA: 0x001352D2 File Offset: 0x00133ED2
		private static void BuildSimpleType_Name(XsdBuilder builder, string value)
		{
			builder._simpleType.Name = value;
		}

		// Token: 0x060027BF RID: 10175 RVA: 0x001352E0 File Offset: 0x00133EE0
		private static void BuildSimpleType_Final(XsdBuilder builder, string value)
		{
			builder._simpleType.Final = (XmlSchemaDerivationMethod)builder.ParseBlockFinalEnum(value, "final");
		}

		// Token: 0x060027C0 RID: 10176 RVA: 0x001352FC File Offset: 0x00133EFC
		private static void InitSimpleTypeUnion(XsdBuilder builder, string value)
		{
			if (builder._simpleType.Content != null)
			{
				builder.SendValidationEvent(SR.Sch_DupSimpleTypeChild, null);
			}
			builder._xso = (builder._simpleTypeUnion = new XmlSchemaSimpleTypeUnion());
			builder._simpleType.Content = builder._simpleTypeUnion;
		}

		// Token: 0x060027C1 RID: 10177 RVA: 0x00135348 File Offset: 0x00133F48
		private static void BuildSimpleTypeUnion_MemberTypes(XsdBuilder builder, string value)
		{
			XmlSchemaDatatype xmlSchemaDatatype = XmlSchemaDatatype.FromXmlTokenizedTypeXsd(XmlTokenizedType.QName).DeriveByList(null);
			try
			{
				builder._simpleTypeUnion.MemberTypes = (XmlQualifiedName[])xmlSchemaDatatype.ParseValue(value, builder._nameTable, builder._namespaceManager);
			}
			catch (XmlSchemaException ex)
			{
				ex.SetSource(builder._reader.BaseURI, builder._positionInfo.LineNumber, builder._positionInfo.LinePosition);
				builder.SendValidationEvent(ex);
			}
		}

		// Token: 0x060027C2 RID: 10178 RVA: 0x001353CC File Offset: 0x00133FCC
		private static void InitSimpleTypeList(XsdBuilder builder, string value)
		{
			if (builder._simpleType.Content != null)
			{
				builder.SendValidationEvent(SR.Sch_DupSimpleTypeChild, null);
			}
			builder._xso = (builder._simpleTypeList = new XmlSchemaSimpleTypeList());
			builder._simpleType.Content = builder._simpleTypeList;
		}

		// Token: 0x060027C3 RID: 10179 RVA: 0x00135417 File Offset: 0x00134017
		private static void BuildSimpleTypeList_ItemType(XsdBuilder builder, string value)
		{
			builder._simpleTypeList.ItemTypeName = builder.ParseQName(value, "itemType");
		}

		// Token: 0x060027C4 RID: 10180 RVA: 0x00135430 File Offset: 0x00134030
		private static void InitSimpleTypeRestriction(XsdBuilder builder, string value)
		{
			if (builder._simpleType.Content != null)
			{
				builder.SendValidationEvent(SR.Sch_DupSimpleTypeChild, null);
			}
			builder._xso = (builder._simpleTypeRestriction = new XmlSchemaSimpleTypeRestriction());
			builder._simpleType.Content = builder._simpleTypeRestriction;
		}

		// Token: 0x060027C5 RID: 10181 RVA: 0x0013547B File Offset: 0x0013407B
		private static void BuildSimpleTypeRestriction_Base(XsdBuilder builder, string value)
		{
			builder._simpleTypeRestriction.BaseTypeName = builder.ParseQName(value, "base");
		}

		// Token: 0x060027C6 RID: 10182 RVA: 0x00135494 File Offset: 0x00134094
		private static void InitComplexType(XsdBuilder builder, string value)
		{
			builder._xso = (builder._complexType = new XmlSchemaComplexType());
			SchemaNames.Token parentElement = builder.ParentElement;
			if (parentElement == SchemaNames.Token.XsdSchema)
			{
				builder._canIncludeImport = false;
				builder._schema.Items.Add(builder._complexType);
				return;
			}
			if (parentElement == SchemaNames.Token.XsdElement)
			{
				if (builder._element.SchemaType != null)
				{
					builder.SendValidationEvent(SR.Sch_DupElement, "complexType");
				}
				if (builder._element.Constraints.Count != 0)
				{
					builder.SendValidationEvent(SR.Sch_TypeAfterConstraints, null);
				}
				builder._element.SchemaType = builder._complexType;
				return;
			}
			if (parentElement != SchemaNames.Token.XsdRedefine)
			{
				return;
			}
			builder._redefine.Items.Add(builder._complexType);
		}

		// Token: 0x060027C7 RID: 10183 RVA: 0x0013554F File Offset: 0x0013414F
		private static void BuildComplexType_Abstract(XsdBuilder builder, string value)
		{
			builder._complexType.IsAbstract = builder.ParseBoolean(value, "abstract");
		}

		// Token: 0x060027C8 RID: 10184 RVA: 0x00135568 File Offset: 0x00134168
		private static void BuildComplexType_Block(XsdBuilder builder, string value)
		{
			builder._complexType.Block = (XmlSchemaDerivationMethod)builder.ParseBlockFinalEnum(value, "block");
		}

		// Token: 0x060027C9 RID: 10185 RVA: 0x00135581 File Offset: 0x00134181
		private static void BuildComplexType_Final(XsdBuilder builder, string value)
		{
			builder._complexType.Final = (XmlSchemaDerivationMethod)builder.ParseBlockFinalEnum(value, "final");
		}

		// Token: 0x060027CA RID: 10186 RVA: 0x0013559A File Offset: 0x0013419A
		private static void BuildComplexType_Mixed(XsdBuilder builder, string value)
		{
			builder._complexType.IsMixed = builder.ParseBoolean(value, "mixed");
		}

		// Token: 0x060027CB RID: 10187 RVA: 0x001355B3 File Offset: 0x001341B3
		private static void BuildComplexType_Name(XsdBuilder builder, string value)
		{
			builder._complexType.Name = value;
		}

		// Token: 0x060027CC RID: 10188 RVA: 0x001355C4 File Offset: 0x001341C4
		private static void InitComplexContent(XsdBuilder builder, string value)
		{
			if (builder._complexType.ContentModel != null || builder._complexType.Particle != null || builder._complexType.Attributes.Count != 0 || builder._complexType.AnyAttribute != null)
			{
				builder.SendValidationEvent(SR.Sch_ComplexTypeContentModel, "complexContent");
			}
			builder._xso = (builder._complexContent = new XmlSchemaComplexContent());
			builder._complexType.ContentModel = builder._complexContent;
		}

		// Token: 0x060027CD RID: 10189 RVA: 0x0013563F File Offset: 0x0013423F
		private static void BuildComplexContent_Mixed(XsdBuilder builder, string value)
		{
			builder._complexContent.IsMixed = builder.ParseBoolean(value, "mixed");
		}

		// Token: 0x060027CE RID: 10190 RVA: 0x00135658 File Offset: 0x00134258
		private static void InitComplexContentExtension(XsdBuilder builder, string value)
		{
			if (builder._complexContent.Content != null)
			{
				builder.SendValidationEvent(SR.Sch_ComplexContentContentModel, "extension");
			}
			builder._xso = (builder._complexContentExtension = new XmlSchemaComplexContentExtension());
			builder._complexContent.Content = builder._complexContentExtension;
		}

		// Token: 0x060027CF RID: 10191 RVA: 0x001356A7 File Offset: 0x001342A7
		private static void BuildComplexContentExtension_Base(XsdBuilder builder, string value)
		{
			builder._complexContentExtension.BaseTypeName = builder.ParseQName(value, "base");
		}

		// Token: 0x060027D0 RID: 10192 RVA: 0x001356C0 File Offset: 0x001342C0
		private static void InitComplexContentRestriction(XsdBuilder builder, string value)
		{
			builder._xso = (builder._complexContentRestriction = new XmlSchemaComplexContentRestriction());
			builder._complexContent.Content = builder._complexContentRestriction;
		}

		// Token: 0x060027D1 RID: 10193 RVA: 0x001356F2 File Offset: 0x001342F2
		private static void BuildComplexContentRestriction_Base(XsdBuilder builder, string value)
		{
			builder._complexContentRestriction.BaseTypeName = builder.ParseQName(value, "base");
		}

		// Token: 0x060027D2 RID: 10194 RVA: 0x0013570C File Offset: 0x0013430C
		private static void InitSimpleContent(XsdBuilder builder, string value)
		{
			if (builder._complexType.ContentModel != null || builder._complexType.Particle != null || builder._complexType.Attributes.Count != 0 || builder._complexType.AnyAttribute != null)
			{
				builder.SendValidationEvent(SR.Sch_ComplexTypeContentModel, "simpleContent");
			}
			builder._xso = (builder._simpleContent = new XmlSchemaSimpleContent());
			builder._complexType.ContentModel = builder._simpleContent;
		}

		// Token: 0x060027D3 RID: 10195 RVA: 0x00135788 File Offset: 0x00134388
		private static void InitSimpleContentExtension(XsdBuilder builder, string value)
		{
			if (builder._simpleContent.Content != null)
			{
				builder.SendValidationEvent(SR.Sch_DupElement, "extension");
			}
			builder._xso = (builder._simpleContentExtension = new XmlSchemaSimpleContentExtension());
			builder._simpleContent.Content = builder._simpleContentExtension;
		}

		// Token: 0x060027D4 RID: 10196 RVA: 0x001357D7 File Offset: 0x001343D7
		private static void BuildSimpleContentExtension_Base(XsdBuilder builder, string value)
		{
			builder._simpleContentExtension.BaseTypeName = builder.ParseQName(value, "base");
		}

		// Token: 0x060027D5 RID: 10197 RVA: 0x001357F0 File Offset: 0x001343F0
		private static void InitSimpleContentRestriction(XsdBuilder builder, string value)
		{
			if (builder._simpleContent.Content != null)
			{
				builder.SendValidationEvent(SR.Sch_DupElement, "restriction");
			}
			builder._xso = (builder._simpleContentRestriction = new XmlSchemaSimpleContentRestriction());
			builder._simpleContent.Content = builder._simpleContentRestriction;
		}

		// Token: 0x060027D6 RID: 10198 RVA: 0x0013583F File Offset: 0x0013443F
		private static void BuildSimpleContentRestriction_Base(XsdBuilder builder, string value)
		{
			builder._simpleContentRestriction.BaseTypeName = builder.ParseQName(value, "base");
		}

		// Token: 0x060027D7 RID: 10199 RVA: 0x00135858 File Offset: 0x00134458
		private static void InitAttributeGroup(XsdBuilder builder, string value)
		{
			builder._canIncludeImport = false;
			builder._xso = (builder._attributeGroup = new XmlSchemaAttributeGroup());
			SchemaNames.Token parentElement = builder.ParentElement;
			if (parentElement == SchemaNames.Token.XsdSchema)
			{
				builder._schema.Items.Add(builder._attributeGroup);
				return;
			}
			if (parentElement != SchemaNames.Token.XsdRedefine)
			{
				return;
			}
			builder._redefine.Items.Add(builder._attributeGroup);
		}

		// Token: 0x060027D8 RID: 10200 RVA: 0x001358C1 File Offset: 0x001344C1
		private static void BuildAttributeGroup_Name(XsdBuilder builder, string value)
		{
			builder._attributeGroup.Name = value;
		}

		// Token: 0x060027D9 RID: 10201 RVA: 0x001358D0 File Offset: 0x001344D0
		private static void InitAttributeGroupRef(XsdBuilder builder, string value)
		{
			builder._xso = (builder._attributeGroupRef = new XmlSchemaAttributeGroupRef());
			builder.AddAttribute(builder._attributeGroupRef);
		}

		// Token: 0x060027DA RID: 10202 RVA: 0x001358FD File Offset: 0x001344FD
		private static void BuildAttributeGroupRef_Ref(XsdBuilder builder, string value)
		{
			builder._attributeGroupRef.RefName = builder.ParseQName(value, "ref");
		}

		// Token: 0x060027DB RID: 10203 RVA: 0x00135918 File Offset: 0x00134518
		private static void InitAnyAttribute(XsdBuilder builder, string value)
		{
			builder._xso = (builder._anyAttribute = new XmlSchemaAnyAttribute());
			SchemaNames.Token parentElement = builder.ParentElement;
			if (parentElement != SchemaNames.Token.xsdAttributeGroup)
			{
				if (parentElement == SchemaNames.Token.XsdComplexType)
				{
					if (builder._complexType.ContentModel != null)
					{
						builder.SendValidationEvent(SR.Sch_AttributeMutuallyExclusive, "anyAttribute");
					}
					if (builder._complexType.AnyAttribute != null)
					{
						builder.SendValidationEvent(SR.Sch_DupElement, "anyAttribute");
					}
					builder._complexType.AnyAttribute = builder._anyAttribute;
					return;
				}
				switch (parentElement)
				{
				case SchemaNames.Token.XsdComplexContentExtension:
					if (builder._complexContentExtension.AnyAttribute != null)
					{
						builder.SendValidationEvent(SR.Sch_DupElement, "anyAttribute");
					}
					builder._complexContentExtension.AnyAttribute = builder._anyAttribute;
					return;
				case SchemaNames.Token.XsdComplexContentRestriction:
					if (builder._complexContentRestriction.AnyAttribute != null)
					{
						builder.SendValidationEvent(SR.Sch_DupElement, "anyAttribute");
					}
					builder._complexContentRestriction.AnyAttribute = builder._anyAttribute;
					return;
				case SchemaNames.Token.XsdSimpleContent:
					break;
				case SchemaNames.Token.XsdSimpleContentExtension:
					if (builder._simpleContentExtension.AnyAttribute != null)
					{
						builder.SendValidationEvent(SR.Sch_DupElement, "anyAttribute");
					}
					builder._simpleContentExtension.AnyAttribute = builder._anyAttribute;
					return;
				case SchemaNames.Token.XsdSimpleContentRestriction:
					if (builder._simpleContentRestriction.AnyAttribute != null)
					{
						builder.SendValidationEvent(SR.Sch_DupElement, "anyAttribute");
					}
					builder._simpleContentRestriction.AnyAttribute = builder._anyAttribute;
					return;
				default:
					return;
				}
			}
			else
			{
				if (builder._attributeGroup.AnyAttribute != null)
				{
					builder.SendValidationEvent(SR.Sch_DupElement, "anyAttribute");
				}
				builder._attributeGroup.AnyAttribute = builder._anyAttribute;
			}
		}

		// Token: 0x060027DC RID: 10204 RVA: 0x00135AA1 File Offset: 0x001346A1
		private static void BuildAnyAttribute_Namespace(XsdBuilder builder, string value)
		{
			builder._anyAttribute.Namespace = value;
		}

		// Token: 0x060027DD RID: 10205 RVA: 0x00135AAF File Offset: 0x001346AF
		private static void BuildAnyAttribute_ProcessContents(XsdBuilder builder, string value)
		{
			builder._anyAttribute.ProcessContents = (XmlSchemaContentProcessing)builder.ParseEnum(value, "processContents", XsdBuilder.s_processContentsStringValues);
		}

		// Token: 0x060027DE RID: 10206 RVA: 0x00135AD0 File Offset: 0x001346D0
		private static void InitGroup(XsdBuilder builder, string value)
		{
			builder._xso = (builder._group = new XmlSchemaGroup());
			builder._canIncludeImport = false;
			SchemaNames.Token parentElement = builder.ParentElement;
			if (parentElement == SchemaNames.Token.XsdSchema)
			{
				builder._schema.Items.Add(builder._group);
				return;
			}
			if (parentElement != SchemaNames.Token.XsdRedefine)
			{
				return;
			}
			builder._redefine.Items.Add(builder._group);
		}

		// Token: 0x060027DF RID: 10207 RVA: 0x00135B39 File Offset: 0x00134739
		private static void BuildGroup_Name(XsdBuilder builder, string value)
		{
			builder._group.Name = value;
		}

		// Token: 0x060027E0 RID: 10208 RVA: 0x00135B48 File Offset: 0x00134748
		private static void InitGroupRef(XsdBuilder builder, string value)
		{
			builder._xso = (builder._particle = (builder._groupRef = new XmlSchemaGroupRef()));
			builder.AddParticle(builder._groupRef);
		}

		// Token: 0x060027E1 RID: 10209 RVA: 0x00135B7E File Offset: 0x0013477E
		private static void BuildParticle_MaxOccurs(XsdBuilder builder, string value)
		{
			builder.SetMaxOccurs(builder._particle, value);
		}

		// Token: 0x060027E2 RID: 10210 RVA: 0x00135B8D File Offset: 0x0013478D
		private static void BuildParticle_MinOccurs(XsdBuilder builder, string value)
		{
			builder.SetMinOccurs(builder._particle, value);
		}

		// Token: 0x060027E3 RID: 10211 RVA: 0x00135B9C File Offset: 0x0013479C
		private static void BuildGroupRef_Ref(XsdBuilder builder, string value)
		{
			builder._groupRef.RefName = builder.ParseQName(value, "ref");
		}

		// Token: 0x060027E4 RID: 10212 RVA: 0x00135BB8 File Offset: 0x001347B8
		private static void InitAll(XsdBuilder builder, string value)
		{
			builder._xso = (builder._particle = (builder._all = new XmlSchemaAll()));
			builder.AddParticle(builder._all);
		}

		// Token: 0x060027E5 RID: 10213 RVA: 0x00135BF0 File Offset: 0x001347F0
		private static void InitChoice(XsdBuilder builder, string value)
		{
			builder._xso = (builder._particle = (builder._choice = new XmlSchemaChoice()));
			builder.AddParticle(builder._choice);
		}

		// Token: 0x060027E6 RID: 10214 RVA: 0x00135C28 File Offset: 0x00134828
		private static void InitSequence(XsdBuilder builder, string value)
		{
			builder._xso = (builder._particle = (builder._sequence = new XmlSchemaSequence()));
			builder.AddParticle(builder._sequence);
		}

		// Token: 0x060027E7 RID: 10215 RVA: 0x00135C60 File Offset: 0x00134860
		private static void InitAny(XsdBuilder builder, string value)
		{
			builder._xso = (builder._particle = (builder._anyElement = new XmlSchemaAny()));
			builder.AddParticle(builder._anyElement);
		}

		// Token: 0x060027E8 RID: 10216 RVA: 0x00135C96 File Offset: 0x00134896
		private static void BuildAny_Namespace(XsdBuilder builder, string value)
		{
			builder._anyElement.Namespace = value;
		}

		// Token: 0x060027E9 RID: 10217 RVA: 0x00135CA4 File Offset: 0x001348A4
		private static void BuildAny_ProcessContents(XsdBuilder builder, string value)
		{
			builder._anyElement.ProcessContents = (XmlSchemaContentProcessing)builder.ParseEnum(value, "processContents", XsdBuilder.s_processContentsStringValues);
		}

		// Token: 0x060027EA RID: 10218 RVA: 0x00135CC4 File Offset: 0x001348C4
		private static void InitNotation(XsdBuilder builder, string value)
		{
			builder._xso = (builder._notation = new XmlSchemaNotation());
			builder._canIncludeImport = false;
			builder._schema.Items.Add(builder._notation);
		}

		// Token: 0x060027EB RID: 10219 RVA: 0x00135D03 File Offset: 0x00134903
		private static void BuildNotation_Name(XsdBuilder builder, string value)
		{
			builder._notation.Name = value;
		}

		// Token: 0x060027EC RID: 10220 RVA: 0x00135D11 File Offset: 0x00134911
		private static void BuildNotation_Public(XsdBuilder builder, string value)
		{
			builder._notation.Public = value;
		}

		// Token: 0x060027ED RID: 10221 RVA: 0x00135D1F File Offset: 0x0013491F
		private static void BuildNotation_System(XsdBuilder builder, string value)
		{
			builder._notation.System = value;
		}

		// Token: 0x060027EE RID: 10222 RVA: 0x00135D30 File Offset: 0x00134930
		private static void InitFacet(XsdBuilder builder, string value)
		{
			switch (builder.CurrentElement)
			{
			case SchemaNames.Token.XsdMinExclusive:
				builder._facet = new XmlSchemaMinExclusiveFacet();
				break;
			case SchemaNames.Token.XsdMinInclusive:
				builder._facet = new XmlSchemaMinInclusiveFacet();
				break;
			case SchemaNames.Token.XsdMaxExclusive:
				builder._facet = new XmlSchemaMaxExclusiveFacet();
				break;
			case SchemaNames.Token.XsdMaxInclusive:
				builder._facet = new XmlSchemaMaxInclusiveFacet();
				break;
			case SchemaNames.Token.XsdTotalDigits:
				builder._facet = new XmlSchemaTotalDigitsFacet();
				break;
			case SchemaNames.Token.XsdFractionDigits:
				builder._facet = new XmlSchemaFractionDigitsFacet();
				break;
			case SchemaNames.Token.XsdLength:
				builder._facet = new XmlSchemaLengthFacet();
				break;
			case SchemaNames.Token.XsdMinLength:
				builder._facet = new XmlSchemaMinLengthFacet();
				break;
			case SchemaNames.Token.XsdMaxLength:
				builder._facet = new XmlSchemaMaxLengthFacet();
				break;
			case SchemaNames.Token.XsdEnumeration:
				builder._facet = new XmlSchemaEnumerationFacet();
				break;
			case SchemaNames.Token.XsdPattern:
				builder._facet = new XmlSchemaPatternFacet();
				break;
			case SchemaNames.Token.XsdWhitespace:
				builder._facet = new XmlSchemaWhiteSpaceFacet();
				break;
			}
			builder._xso = builder._facet;
			if (SchemaNames.Token.XsdSimpleTypeRestriction == builder.ParentElement)
			{
				builder._simpleTypeRestriction.Facets.Add(builder._facet);
				return;
			}
			if (builder._simpleContentRestriction.Attributes.Count != 0 || builder._simpleContentRestriction.AnyAttribute != null)
			{
				builder.SendValidationEvent(SR.Sch_InvalidFacetPosition, null);
			}
			builder._simpleContentRestriction.Facets.Add(builder._facet);
		}

		// Token: 0x060027EF RID: 10223 RVA: 0x00135EBE File Offset: 0x00134ABE
		private static void BuildFacet_Fixed(XsdBuilder builder, string value)
		{
			builder._facet.IsFixed = builder.ParseBoolean(value, "fixed");
		}

		// Token: 0x060027F0 RID: 10224 RVA: 0x00135ED7 File Offset: 0x00134AD7
		private static void BuildFacet_Value(XsdBuilder builder, string value)
		{
			builder._facet.Value = value;
		}

		// Token: 0x060027F1 RID: 10225 RVA: 0x00135EE8 File Offset: 0x00134AE8
		private static void InitIdentityConstraint(XsdBuilder builder, string value)
		{
			if (!builder._element.RefName.IsEmpty)
			{
				builder.SendValidationEvent(SR.Sch_ElementRef, null);
			}
			switch (builder.CurrentElement)
			{
			case SchemaNames.Token.XsdUnique:
				builder._xso = (builder._identityConstraint = new XmlSchemaUnique());
				break;
			case SchemaNames.Token.XsdKey:
				builder._xso = (builder._identityConstraint = new XmlSchemaKey());
				break;
			case SchemaNames.Token.XsdKeyref:
				builder._xso = (builder._identityConstraint = new XmlSchemaKeyref());
				break;
			}
			builder._element.Constraints.Add(builder._identityConstraint);
		}

		// Token: 0x060027F2 RID: 10226 RVA: 0x00135F88 File Offset: 0x00134B88
		private static void BuildIdentityConstraint_Name(XsdBuilder builder, string value)
		{
			builder._identityConstraint.Name = value;
		}

		// Token: 0x060027F3 RID: 10227 RVA: 0x00135F96 File Offset: 0x00134B96
		private static void BuildIdentityConstraint_Refer(XsdBuilder builder, string value)
		{
			if (builder._identityConstraint is XmlSchemaKeyref)
			{
				((XmlSchemaKeyref)builder._identityConstraint).Refer = builder.ParseQName(value, "refer");
				return;
			}
			builder.SendValidationEvent(SR.Sch_UnsupportedAttribute, "refer");
		}

		// Token: 0x060027F4 RID: 10228 RVA: 0x00135FD4 File Offset: 0x00134BD4
		private static void InitSelector(XsdBuilder builder, string value)
		{
			builder._xso = (builder._xpath = new XmlSchemaXPath());
			if (builder._identityConstraint.Selector == null)
			{
				builder._identityConstraint.Selector = builder._xpath;
				return;
			}
			builder.SendValidationEvent(SR.Sch_DupSelector, builder._identityConstraint.Name);
		}

		// Token: 0x060027F5 RID: 10229 RVA: 0x0013602A File Offset: 0x00134C2A
		private static void BuildSelector_XPath(XsdBuilder builder, string value)
		{
			builder._xpath.XPath = value;
		}

		// Token: 0x060027F6 RID: 10230 RVA: 0x00136038 File Offset: 0x00134C38
		private static void InitField(XsdBuilder builder, string value)
		{
			builder._xso = (builder._xpath = new XmlSchemaXPath());
			if (builder._identityConstraint.Selector == null)
			{
				builder.SendValidationEvent(SR.Sch_SelectorBeforeFields, builder._identityConstraint.Name);
			}
			builder._identityConstraint.Fields.Add(builder._xpath);
		}

		// Token: 0x060027F7 RID: 10231 RVA: 0x0013602A File Offset: 0x00134C2A
		private static void BuildField_XPath(XsdBuilder builder, string value)
		{
			builder._xpath.XPath = value;
		}

		// Token: 0x060027F8 RID: 10232 RVA: 0x00136094 File Offset: 0x00134C94
		private static void InitAnnotation(XsdBuilder builder, string value)
		{
			if (builder._hasChild && builder.ParentElement != SchemaNames.Token.XsdSchema && builder.ParentElement != SchemaNames.Token.XsdRedefine)
			{
				builder.SendValidationEvent(SR.Sch_AnnotationLocation, null);
			}
			builder._xso = (builder._annotation = new XmlSchemaAnnotation());
			builder.ParentContainer.AddAnnotation(builder._annotation);
		}

		// Token: 0x060027F9 RID: 10233 RVA: 0x001360F0 File Offset: 0x00134CF0
		private static void InitAppinfo(XsdBuilder builder, string value)
		{
			builder._xso = (builder._appInfo = new XmlSchemaAppInfo());
			builder._annotation.Items.Add(builder._appInfo);
			builder._markup = Array.Empty<XmlNode>();
		}

		// Token: 0x060027FA RID: 10234 RVA: 0x00136133 File Offset: 0x00134D33
		private static void BuildAppinfo_Source(XsdBuilder builder, string value)
		{
			builder._appInfo.Source = XsdBuilder.ParseUriReference(value);
		}

		// Token: 0x060027FB RID: 10235 RVA: 0x00136146 File Offset: 0x00134D46
		private static void EndAppinfo(XsdBuilder builder)
		{
			builder._appInfo.Markup = builder._markup;
		}

		// Token: 0x060027FC RID: 10236 RVA: 0x0013615C File Offset: 0x00134D5C
		private static void InitDocumentation(XsdBuilder builder, string value)
		{
			builder._xso = (builder._documentation = new XmlSchemaDocumentation());
			builder._annotation.Items.Add(builder._documentation);
			builder._markup = Array.Empty<XmlNode>();
		}

		// Token: 0x060027FD RID: 10237 RVA: 0x0013619F File Offset: 0x00134D9F
		private static void BuildDocumentation_Source(XsdBuilder builder, string value)
		{
			builder._documentation.Source = XsdBuilder.ParseUriReference(value);
		}

		// Token: 0x060027FE RID: 10238 RVA: 0x001361B4 File Offset: 0x00134DB4
		private static void BuildDocumentation_XmlLang(XsdBuilder builder, string value)
		{
			try
			{
				builder._documentation.Language = value;
			}
			catch (XmlSchemaException ex)
			{
				ex.SetSource(builder._reader.BaseURI, builder._positionInfo.LineNumber, builder._positionInfo.LinePosition);
				builder.SendValidationEvent(ex);
			}
		}

		// Token: 0x060027FF RID: 10239 RVA: 0x00136210 File Offset: 0x00134E10
		private static void EndDocumentation(XsdBuilder builder)
		{
			builder._documentation.Markup = builder._markup;
		}

		// Token: 0x06002800 RID: 10240 RVA: 0x00136224 File Offset: 0x00134E24
		private void AddAttribute(XmlSchemaObject value)
		{
			SchemaNames.Token parentElement = this.ParentElement;
			if (parentElement != SchemaNames.Token.xsdAttributeGroup)
			{
				if (parentElement == SchemaNames.Token.XsdComplexType)
				{
					if (this._complexType.ContentModel != null)
					{
						this.SendValidationEvent(SR.Sch_AttributeMutuallyExclusive, "attribute");
					}
					if (this._complexType.AnyAttribute != null)
					{
						this.SendValidationEvent(SR.Sch_AnyAttributeLastChild, null);
					}
					this._complexType.Attributes.Add(value);
					return;
				}
				switch (parentElement)
				{
				case SchemaNames.Token.XsdComplexContentExtension:
					if (this._complexContentExtension.AnyAttribute != null)
					{
						this.SendValidationEvent(SR.Sch_AnyAttributeLastChild, null);
					}
					this._complexContentExtension.Attributes.Add(value);
					return;
				case SchemaNames.Token.XsdComplexContentRestriction:
					if (this._complexContentRestriction.AnyAttribute != null)
					{
						this.SendValidationEvent(SR.Sch_AnyAttributeLastChild, null);
					}
					this._complexContentRestriction.Attributes.Add(value);
					return;
				case SchemaNames.Token.XsdSimpleContent:
					break;
				case SchemaNames.Token.XsdSimpleContentExtension:
					if (this._simpleContentExtension.AnyAttribute != null)
					{
						this.SendValidationEvent(SR.Sch_AnyAttributeLastChild, null);
					}
					this._simpleContentExtension.Attributes.Add(value);
					return;
				case SchemaNames.Token.XsdSimpleContentRestriction:
					if (this._simpleContentRestriction.AnyAttribute != null)
					{
						this.SendValidationEvent(SR.Sch_AnyAttributeLastChild, null);
					}
					this._simpleContentRestriction.Attributes.Add(value);
					return;
				default:
					return;
				}
			}
			else
			{
				if (this._attributeGroup.AnyAttribute != null)
				{
					this.SendValidationEvent(SR.Sch_AnyAttributeLastChild, null);
				}
				this._attributeGroup.Attributes.Add(value);
			}
		}

		// Token: 0x06002801 RID: 10241 RVA: 0x00136388 File Offset: 0x00134F88
		private void AddParticle(XmlSchemaParticle particle)
		{
			SchemaNames.Token parentElement = this.ParentElement;
			if (parentElement <= SchemaNames.Token.XsdSequence)
			{
				if (parentElement == SchemaNames.Token.XsdGroup)
				{
					if (this._group.Particle != null)
					{
						this.SendValidationEvent(SR.Sch_DupGroupParticle, "particle");
					}
					this._group.Particle = (XmlSchemaGroupBase)particle;
					return;
				}
				if (parentElement - SchemaNames.Token.XsdChoice > 1)
				{
					return;
				}
				((XmlSchemaGroupBase)this.ParentContainer).Items.Add(particle);
				return;
			}
			else
			{
				if (parentElement == SchemaNames.Token.XsdComplexType)
				{
					if (this._complexType.ContentModel != null || this._complexType.Attributes.Count != 0 || this._complexType.AnyAttribute != null || this._complexType.Particle != null)
					{
						this.SendValidationEvent(SR.Sch_ComplexTypeContentModel, "complexType");
					}
					this._complexType.Particle = particle;
					return;
				}
				if (parentElement == SchemaNames.Token.XsdComplexContentExtension)
				{
					if (this._complexContentExtension.Particle != null || this._complexContentExtension.Attributes.Count != 0 || this._complexContentExtension.AnyAttribute != null)
					{
						this.SendValidationEvent(SR.Sch_ComplexContentContentModel, "ComplexContentExtension");
					}
					this._complexContentExtension.Particle = particle;
					return;
				}
				if (parentElement != SchemaNames.Token.XsdComplexContentRestriction)
				{
					return;
				}
				if (this._complexContentRestriction.Particle != null || this._complexContentRestriction.Attributes.Count != 0 || this._complexContentRestriction.AnyAttribute != null)
				{
					this.SendValidationEvent(SR.Sch_ComplexContentContentModel, "ComplexContentExtension");
				}
				this._complexContentRestriction.Particle = particle;
				return;
			}
		}

		// Token: 0x06002802 RID: 10242 RVA: 0x001364F8 File Offset: 0x001350F8
		private bool GetNextState(XmlQualifiedName qname)
		{
			if (this._currentEntry.NextStates != null)
			{
				for (int i = 0; i < this._currentEntry.NextStates.Length; i++)
				{
					int num = (int)this._currentEntry.NextStates[i];
					if (this._schemaNames.TokenToQName[(int)XsdBuilder.s_schemaEntries[num].Name].Equals(qname))
					{
						this._nextEntry = XsdBuilder.s_schemaEntries[num];
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06002803 RID: 10243 RVA: 0x00136568 File Offset: 0x00135168
		private bool IsSkipableElement(XmlQualifiedName qname)
		{
			return this.CurrentElement == SchemaNames.Token.XsdDocumentation || this.CurrentElement == SchemaNames.Token.XsdAppInfo;
		}

		// Token: 0x06002804 RID: 10244 RVA: 0x00136580 File Offset: 0x00135180
		private void SetMinOccurs(XmlSchemaParticle particle, string value)
		{
			try
			{
				particle.MinOccursString = value;
			}
			catch (Exception)
			{
				this.SendValidationEvent(SR.Sch_MinOccursInvalidXsd, null);
			}
		}

		// Token: 0x06002805 RID: 10245 RVA: 0x001365B8 File Offset: 0x001351B8
		private void SetMaxOccurs(XmlSchemaParticle particle, string value)
		{
			try
			{
				particle.MaxOccursString = value;
			}
			catch (Exception)
			{
				this.SendValidationEvent(SR.Sch_MaxOccursInvalidXsd, null);
			}
		}

		// Token: 0x06002806 RID: 10246 RVA: 0x001365F0 File Offset: 0x001351F0
		private bool ParseBoolean(string value, string attributeName)
		{
			bool result;
			try
			{
				result = XmlConvert.ToBoolean(value);
			}
			catch (Exception)
			{
				this.SendValidationEvent(SR.Sch_InvalidXsdAttributeValue, attributeName, value, null);
				result = false;
			}
			return result;
		}

		// Token: 0x06002807 RID: 10247 RVA: 0x0013662C File Offset: 0x0013522C
		private int ParseEnum(string value, string attributeName, string[] values)
		{
			string text = value.Trim();
			for (int i = 0; i < values.Length; i++)
			{
				if (values[i] == text)
				{
					return i + 1;
				}
			}
			this.SendValidationEvent(SR.Sch_InvalidXsdAttributeValue, attributeName, text, null);
			return 0;
		}

		// Token: 0x06002808 RID: 10248 RVA: 0x0013666C File Offset: 0x0013526C
		private XmlQualifiedName ParseQName(string value, string attributeName)
		{
			XmlQualifiedName result;
			try
			{
				value = XmlComplianceUtil.NonCDataNormalize(value);
				string text;
				result = XmlQualifiedName.Parse(value, this._namespaceManager, out text);
			}
			catch (Exception)
			{
				this.SendValidationEvent(SR.Sch_InvalidXsdAttributeValue, attributeName, value, null);
				result = XmlQualifiedName.Empty;
			}
			return result;
		}

		// Token: 0x06002809 RID: 10249 RVA: 0x001366BC File Offset: 0x001352BC
		private int ParseBlockFinalEnum(string value, string attributeName)
		{
			int num = 0;
			string[] array = XmlConvert.SplitString(value);
			for (int i = 0; i < array.Length; i++)
			{
				bool flag = false;
				int j = 0;
				while (j < XsdBuilder.s_derivationMethodStrings.Length)
				{
					if (array[i] == XsdBuilder.s_derivationMethodStrings[j])
					{
						if ((num & XsdBuilder.s_derivationMethodValues[j]) != 0 && (num & XsdBuilder.s_derivationMethodValues[j]) != XsdBuilder.s_derivationMethodValues[j])
						{
							this.SendValidationEvent(SR.Sch_InvalidXsdAttributeValue, attributeName, value, null);
							return 0;
						}
						num |= XsdBuilder.s_derivationMethodValues[j];
						flag = true;
						break;
					}
					else
					{
						j++;
					}
				}
				if (!flag)
				{
					this.SendValidationEvent(SR.Sch_InvalidXsdAttributeValue, attributeName, value, null);
					return 0;
				}
				if (num == 255 && value.Length > 4)
				{
					this.SendValidationEvent(SR.Sch_InvalidXsdAttributeValue, attributeName, value, null);
					return 0;
				}
			}
			return num;
		}

		// Token: 0x0600280A RID: 10250 RVA: 0x0007140D File Offset: 0x0007000D
		private static string ParseUriReference(string s)
		{
			return s;
		}

		// Token: 0x0600280B RID: 10251 RVA: 0x00136784 File Offset: 0x00135384
		private void SendValidationEvent(string code, string arg0, string arg1, string arg2)
		{
			this.SendValidationEvent(new XmlSchemaException(code, new string[]
			{
				arg0,
				arg1,
				arg2
			}, this._reader.BaseURI, this._positionInfo.LineNumber, this._positionInfo.LinePosition));
		}

		// Token: 0x0600280C RID: 10252 RVA: 0x001367D1 File Offset: 0x001353D1
		private void SendValidationEvent(string code, string msg)
		{
			this.SendValidationEvent(new XmlSchemaException(code, msg, this._reader.BaseURI, this._positionInfo.LineNumber, this._positionInfo.LinePosition));
		}

		// Token: 0x0600280D RID: 10253 RVA: 0x00136801 File Offset: 0x00135401
		private void SendValidationEvent(string code, string[] args, XmlSeverityType severity)
		{
			this.SendValidationEvent(new XmlSchemaException(code, args, this._reader.BaseURI, this._positionInfo.LineNumber, this._positionInfo.LinePosition), severity);
		}

		// Token: 0x0600280E RID: 10254 RVA: 0x00136834 File Offset: 0x00135434
		private void SendValidationEvent(XmlSchemaException e, XmlSeverityType severity)
		{
			XmlSchema schema = this._schema;
			int errorCount = schema.ErrorCount;
			schema.ErrorCount = errorCount + 1;
			e.SetSchemaObject(this._schema);
			if (this._validationEventHandler != null)
			{
				this._validationEventHandler(null, new ValidationEventArgs(e, severity));
				return;
			}
			if (severity == XmlSeverityType.Error)
			{
				throw e;
			}
		}

		// Token: 0x0600280F RID: 10255 RVA: 0x00136883 File Offset: 0x00135483
		private void SendValidationEvent(XmlSchemaException e)
		{
			this.SendValidationEvent(e, XmlSeverityType.Error);
		}

		// Token: 0x06002810 RID: 10256 RVA: 0x00136890 File Offset: 0x00135490
		private void RecordPosition()
		{
			this._xso.SourceUri = this._reader.BaseURI;
			this._xso.LineNumber = this._positionInfo.LineNumber;
			this._xso.LinePosition = this._positionInfo.LinePosition;
			if (this._xso != this._schema)
			{
				this._xso.Parent = this.ParentContainer;
			}
		}

		// Token: 0x04001542 RID: 5442
		private static readonly XsdBuilder.State[] s_schemaElement = new XsdBuilder.State[]
		{
			XsdBuilder.State.Schema
		};

		// Token: 0x04001543 RID: 5443
		private static readonly XsdBuilder.State[] s_schemaSubelements = new XsdBuilder.State[]
		{
			XsdBuilder.State.Annotation,
			XsdBuilder.State.Include,
			XsdBuilder.State.Import,
			XsdBuilder.State.Redefine,
			XsdBuilder.State.ComplexType,
			XsdBuilder.State.SimpleType,
			XsdBuilder.State.Element,
			XsdBuilder.State.Attribute,
			XsdBuilder.State.AttributeGroup,
			XsdBuilder.State.Group,
			XsdBuilder.State.Notation
		};

		// Token: 0x04001544 RID: 5444
		private static readonly XsdBuilder.State[] s_attributeSubelements = new XsdBuilder.State[]
		{
			XsdBuilder.State.Annotation,
			XsdBuilder.State.SimpleType
		};

		// Token: 0x04001545 RID: 5445
		private static readonly XsdBuilder.State[] s_elementSubelements = new XsdBuilder.State[]
		{
			XsdBuilder.State.Annotation,
			XsdBuilder.State.SimpleType,
			XsdBuilder.State.ComplexType,
			XsdBuilder.State.Unique,
			XsdBuilder.State.Key,
			XsdBuilder.State.KeyRef
		};

		// Token: 0x04001546 RID: 5446
		private static readonly XsdBuilder.State[] s_complexTypeSubelements = new XsdBuilder.State[]
		{
			XsdBuilder.State.Annotation,
			XsdBuilder.State.SimpleContent,
			XsdBuilder.State.ComplexContent,
			XsdBuilder.State.GroupRef,
			XsdBuilder.State.All,
			XsdBuilder.State.Choice,
			XsdBuilder.State.Sequence,
			XsdBuilder.State.Attribute,
			XsdBuilder.State.AttributeGroupRef,
			XsdBuilder.State.AnyAttribute
		};

		// Token: 0x04001547 RID: 5447
		private static readonly XsdBuilder.State[] s_simpleContentSubelements = new XsdBuilder.State[]
		{
			XsdBuilder.State.Annotation,
			XsdBuilder.State.SimpleContentRestriction,
			XsdBuilder.State.SimpleContentExtension
		};

		// Token: 0x04001548 RID: 5448
		private static readonly XsdBuilder.State[] s_simpleContentExtensionSubelements = new XsdBuilder.State[]
		{
			XsdBuilder.State.Annotation,
			XsdBuilder.State.Attribute,
			XsdBuilder.State.AttributeGroupRef,
			XsdBuilder.State.AnyAttribute
		};

		// Token: 0x04001549 RID: 5449
		private static readonly XsdBuilder.State[] s_simpleContentRestrictionSubelements = new XsdBuilder.State[]
		{
			XsdBuilder.State.Annotation,
			XsdBuilder.State.SimpleType,
			XsdBuilder.State.Enumeration,
			XsdBuilder.State.Length,
			XsdBuilder.State.MaxExclusive,
			XsdBuilder.State.MaxInclusive,
			XsdBuilder.State.MaxLength,
			XsdBuilder.State.MinExclusive,
			XsdBuilder.State.MinInclusive,
			XsdBuilder.State.MinLength,
			XsdBuilder.State.Pattern,
			XsdBuilder.State.TotalDigits,
			XsdBuilder.State.FractionDigits,
			XsdBuilder.State.WhiteSpace,
			XsdBuilder.State.Attribute,
			XsdBuilder.State.AttributeGroupRef,
			XsdBuilder.State.AnyAttribute
		};

		// Token: 0x0400154A RID: 5450
		private static readonly XsdBuilder.State[] s_complexContentSubelements = new XsdBuilder.State[]
		{
			XsdBuilder.State.Annotation,
			XsdBuilder.State.ComplexContentRestriction,
			XsdBuilder.State.ComplexContentExtension
		};

		// Token: 0x0400154B RID: 5451
		private static readonly XsdBuilder.State[] s_complexContentExtensionSubelements = new XsdBuilder.State[]
		{
			XsdBuilder.State.Annotation,
			XsdBuilder.State.GroupRef,
			XsdBuilder.State.All,
			XsdBuilder.State.Choice,
			XsdBuilder.State.Sequence,
			XsdBuilder.State.Attribute,
			XsdBuilder.State.AttributeGroupRef,
			XsdBuilder.State.AnyAttribute
		};

		// Token: 0x0400154C RID: 5452
		private static readonly XsdBuilder.State[] s_complexContentRestrictionSubelements = new XsdBuilder.State[]
		{
			XsdBuilder.State.Annotation,
			XsdBuilder.State.GroupRef,
			XsdBuilder.State.All,
			XsdBuilder.State.Choice,
			XsdBuilder.State.Sequence,
			XsdBuilder.State.Attribute,
			XsdBuilder.State.AttributeGroupRef,
			XsdBuilder.State.AnyAttribute
		};

		// Token: 0x0400154D RID: 5453
		private static readonly XsdBuilder.State[] s_simpleTypeSubelements = new XsdBuilder.State[]
		{
			XsdBuilder.State.Annotation,
			XsdBuilder.State.SimpleTypeList,
			XsdBuilder.State.SimpleTypeRestriction,
			XsdBuilder.State.SimpleTypeUnion
		};

		// Token: 0x0400154E RID: 5454
		private static readonly XsdBuilder.State[] s_simpleTypeRestrictionSubelements = new XsdBuilder.State[]
		{
			XsdBuilder.State.Annotation,
			XsdBuilder.State.SimpleType,
			XsdBuilder.State.Enumeration,
			XsdBuilder.State.Length,
			XsdBuilder.State.MaxExclusive,
			XsdBuilder.State.MaxInclusive,
			XsdBuilder.State.MaxLength,
			XsdBuilder.State.MinExclusive,
			XsdBuilder.State.MinInclusive,
			XsdBuilder.State.MinLength,
			XsdBuilder.State.Pattern,
			XsdBuilder.State.TotalDigits,
			XsdBuilder.State.FractionDigits,
			XsdBuilder.State.WhiteSpace
		};

		// Token: 0x0400154F RID: 5455
		private static readonly XsdBuilder.State[] s_simpleTypeListSubelements = new XsdBuilder.State[]
		{
			XsdBuilder.State.Annotation,
			XsdBuilder.State.SimpleType
		};

		// Token: 0x04001550 RID: 5456
		private static readonly XsdBuilder.State[] s_simpleTypeUnionSubelements = new XsdBuilder.State[]
		{
			XsdBuilder.State.Annotation,
			XsdBuilder.State.SimpleType
		};

		// Token: 0x04001551 RID: 5457
		private static readonly XsdBuilder.State[] s_redefineSubelements = new XsdBuilder.State[]
		{
			XsdBuilder.State.Annotation,
			XsdBuilder.State.AttributeGroup,
			XsdBuilder.State.ComplexType,
			XsdBuilder.State.Group,
			XsdBuilder.State.SimpleType
		};

		// Token: 0x04001552 RID: 5458
		private static readonly XsdBuilder.State[] s_attributeGroupSubelements = new XsdBuilder.State[]
		{
			XsdBuilder.State.Annotation,
			XsdBuilder.State.Attribute,
			XsdBuilder.State.AttributeGroupRef,
			XsdBuilder.State.AnyAttribute
		};

		// Token: 0x04001553 RID: 5459
		private static readonly XsdBuilder.State[] s_groupSubelements = new XsdBuilder.State[]
		{
			XsdBuilder.State.Annotation,
			XsdBuilder.State.All,
			XsdBuilder.State.Choice,
			XsdBuilder.State.Sequence
		};

		// Token: 0x04001554 RID: 5460
		private static readonly XsdBuilder.State[] s_allSubelements = new XsdBuilder.State[]
		{
			XsdBuilder.State.Annotation,
			XsdBuilder.State.Element
		};

		// Token: 0x04001555 RID: 5461
		private static readonly XsdBuilder.State[] s_choiceSequenceSubelements = new XsdBuilder.State[]
		{
			XsdBuilder.State.Annotation,
			XsdBuilder.State.Element,
			XsdBuilder.State.GroupRef,
			XsdBuilder.State.Choice,
			XsdBuilder.State.Sequence,
			XsdBuilder.State.Any
		};

		// Token: 0x04001556 RID: 5462
		private static readonly XsdBuilder.State[] s_identityConstraintSubelements = new XsdBuilder.State[]
		{
			XsdBuilder.State.Annotation,
			XsdBuilder.State.Selector,
			XsdBuilder.State.Field
		};

		// Token: 0x04001557 RID: 5463
		private static readonly XsdBuilder.State[] s_annotationSubelements = new XsdBuilder.State[]
		{
			XsdBuilder.State.AppInfo,
			XsdBuilder.State.Documentation
		};

		// Token: 0x04001558 RID: 5464
		private static readonly XsdBuilder.State[] s_annotatedSubelements = new XsdBuilder.State[]
		{
			XsdBuilder.State.Annotation
		};

		// Token: 0x04001559 RID: 5465
		private static readonly XsdBuilder.XsdAttributeEntry[] s_schemaAttributes = new XsdBuilder.XsdAttributeEntry[]
		{
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaAttributeFormDefault, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildSchema_AttributeFormDefault)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaElementFormDefault, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildSchema_ElementFormDefault)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaTargetNamespace, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildSchema_TargetNamespace)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaId, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAnnotated_Id)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaVersion, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildSchema_Version)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaFinalDefault, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildSchema_FinalDefault)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaBlockDefault, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildSchema_BlockDefault))
		};

		// Token: 0x0400155A RID: 5466
		private static readonly XsdBuilder.XsdAttributeEntry[] s_attributeAttributes = new XsdBuilder.XsdAttributeEntry[]
		{
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaDefault, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAttribute_Default)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaFixed, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAttribute_Fixed)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaForm, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAttribute_Form)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaId, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAnnotated_Id)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaName, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAttribute_Name)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaRef, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAttribute_Ref)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaType, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAttribute_Type)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaUse, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAttribute_Use))
		};

		// Token: 0x0400155B RID: 5467
		private static readonly XsdBuilder.XsdAttributeEntry[] s_elementAttributes = new XsdBuilder.XsdAttributeEntry[]
		{
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaAbstract, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildElement_Abstract)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaBlock, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildElement_Block)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaDefault, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildElement_Default)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaFinal, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildElement_Final)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaFixed, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildElement_Fixed)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaForm, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildElement_Form)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaId, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAnnotated_Id)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaMaxOccurs, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildElement_MaxOccurs)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaMinOccurs, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildElement_MinOccurs)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaName, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildElement_Name)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaNillable, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildElement_Nillable)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaRef, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildElement_Ref)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaSubstitutionGroup, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildElement_SubstitutionGroup)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaType, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildElement_Type))
		};

		// Token: 0x0400155C RID: 5468
		private static readonly XsdBuilder.XsdAttributeEntry[] s_complexTypeAttributes = new XsdBuilder.XsdAttributeEntry[]
		{
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaAbstract, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildComplexType_Abstract)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaBlock, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildComplexType_Block)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaFinal, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildComplexType_Final)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaId, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAnnotated_Id)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaMixed, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildComplexType_Mixed)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaName, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildComplexType_Name))
		};

		// Token: 0x0400155D RID: 5469
		private static readonly XsdBuilder.XsdAttributeEntry[] s_simpleContentAttributes = new XsdBuilder.XsdAttributeEntry[]
		{
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaId, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAnnotated_Id))
		};

		// Token: 0x0400155E RID: 5470
		private static readonly XsdBuilder.XsdAttributeEntry[] s_simpleContentExtensionAttributes = new XsdBuilder.XsdAttributeEntry[]
		{
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaBase, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildSimpleContentExtension_Base)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaId, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAnnotated_Id))
		};

		// Token: 0x0400155F RID: 5471
		private static readonly XsdBuilder.XsdAttributeEntry[] s_simpleContentRestrictionAttributes = new XsdBuilder.XsdAttributeEntry[]
		{
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaBase, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildSimpleContentRestriction_Base)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaId, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAnnotated_Id))
		};

		// Token: 0x04001560 RID: 5472
		private static readonly XsdBuilder.XsdAttributeEntry[] s_complexContentAttributes = new XsdBuilder.XsdAttributeEntry[]
		{
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaId, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAnnotated_Id)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaMixed, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildComplexContent_Mixed))
		};

		// Token: 0x04001561 RID: 5473
		private static readonly XsdBuilder.XsdAttributeEntry[] s_complexContentExtensionAttributes = new XsdBuilder.XsdAttributeEntry[]
		{
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaBase, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildComplexContentExtension_Base)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaId, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAnnotated_Id))
		};

		// Token: 0x04001562 RID: 5474
		private static readonly XsdBuilder.XsdAttributeEntry[] s_complexContentRestrictionAttributes = new XsdBuilder.XsdAttributeEntry[]
		{
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaBase, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildComplexContentRestriction_Base)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaId, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAnnotated_Id))
		};

		// Token: 0x04001563 RID: 5475
		private static readonly XsdBuilder.XsdAttributeEntry[] s_simpleTypeAttributes = new XsdBuilder.XsdAttributeEntry[]
		{
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaId, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAnnotated_Id)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaFinal, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildSimpleType_Final)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaName, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildSimpleType_Name))
		};

		// Token: 0x04001564 RID: 5476
		private static readonly XsdBuilder.XsdAttributeEntry[] s_simpleTypeRestrictionAttributes = new XsdBuilder.XsdAttributeEntry[]
		{
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaBase, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildSimpleTypeRestriction_Base)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaId, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAnnotated_Id))
		};

		// Token: 0x04001565 RID: 5477
		private static readonly XsdBuilder.XsdAttributeEntry[] s_simpleTypeUnionAttributes = new XsdBuilder.XsdAttributeEntry[]
		{
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaId, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAnnotated_Id)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaMemberTypes, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildSimpleTypeUnion_MemberTypes))
		};

		// Token: 0x04001566 RID: 5478
		private static readonly XsdBuilder.XsdAttributeEntry[] s_simpleTypeListAttributes = new XsdBuilder.XsdAttributeEntry[]
		{
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaId, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAnnotated_Id)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaItemType, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildSimpleTypeList_ItemType))
		};

		// Token: 0x04001567 RID: 5479
		private static readonly XsdBuilder.XsdAttributeEntry[] s_attributeGroupAttributes = new XsdBuilder.XsdAttributeEntry[]
		{
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaId, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAnnotated_Id)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaName, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAttributeGroup_Name))
		};

		// Token: 0x04001568 RID: 5480
		private static readonly XsdBuilder.XsdAttributeEntry[] s_attributeGroupRefAttributes = new XsdBuilder.XsdAttributeEntry[]
		{
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaId, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAnnotated_Id)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaRef, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAttributeGroupRef_Ref))
		};

		// Token: 0x04001569 RID: 5481
		private static readonly XsdBuilder.XsdAttributeEntry[] s_groupAttributes = new XsdBuilder.XsdAttributeEntry[]
		{
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaId, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAnnotated_Id)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaName, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildGroup_Name))
		};

		// Token: 0x0400156A RID: 5482
		private static readonly XsdBuilder.XsdAttributeEntry[] s_groupRefAttributes = new XsdBuilder.XsdAttributeEntry[]
		{
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaId, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAnnotated_Id)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaMaxOccurs, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildParticle_MaxOccurs)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaMinOccurs, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildParticle_MinOccurs)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaRef, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildGroupRef_Ref))
		};

		// Token: 0x0400156B RID: 5483
		private static readonly XsdBuilder.XsdAttributeEntry[] s_particleAttributes = new XsdBuilder.XsdAttributeEntry[]
		{
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaId, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAnnotated_Id)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaMaxOccurs, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildParticle_MaxOccurs)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaMinOccurs, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildParticle_MinOccurs))
		};

		// Token: 0x0400156C RID: 5484
		private static readonly XsdBuilder.XsdAttributeEntry[] s_anyAttributes = new XsdBuilder.XsdAttributeEntry[]
		{
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaId, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAnnotated_Id)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaMaxOccurs, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildParticle_MaxOccurs)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaMinOccurs, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildParticle_MinOccurs)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaNamespace, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAny_Namespace)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaProcessContents, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAny_ProcessContents))
		};

		// Token: 0x0400156D RID: 5485
		private static readonly XsdBuilder.XsdAttributeEntry[] s_identityConstraintAttributes = new XsdBuilder.XsdAttributeEntry[]
		{
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaId, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAnnotated_Id)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaName, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildIdentityConstraint_Name)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaRefer, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildIdentityConstraint_Refer))
		};

		// Token: 0x0400156E RID: 5486
		private static readonly XsdBuilder.XsdAttributeEntry[] s_selectorAttributes = new XsdBuilder.XsdAttributeEntry[]
		{
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaId, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAnnotated_Id)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaXPath, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildSelector_XPath))
		};

		// Token: 0x0400156F RID: 5487
		private static readonly XsdBuilder.XsdAttributeEntry[] s_fieldAttributes = new XsdBuilder.XsdAttributeEntry[]
		{
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaId, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAnnotated_Id)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaXPath, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildField_XPath))
		};

		// Token: 0x04001570 RID: 5488
		private static readonly XsdBuilder.XsdAttributeEntry[] s_notationAttributes = new XsdBuilder.XsdAttributeEntry[]
		{
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaId, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAnnotated_Id)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaName, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildNotation_Name)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaPublic, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildNotation_Public)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaSystem, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildNotation_System))
		};

		// Token: 0x04001571 RID: 5489
		private static readonly XsdBuilder.XsdAttributeEntry[] s_includeAttributes = new XsdBuilder.XsdAttributeEntry[]
		{
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaId, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAnnotated_Id)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaSchemaLocation, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildInclude_SchemaLocation))
		};

		// Token: 0x04001572 RID: 5490
		private static readonly XsdBuilder.XsdAttributeEntry[] s_importAttributes = new XsdBuilder.XsdAttributeEntry[]
		{
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaId, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAnnotated_Id)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaNamespace, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildImport_Namespace)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaSchemaLocation, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildImport_SchemaLocation))
		};

		// Token: 0x04001573 RID: 5491
		private static readonly XsdBuilder.XsdAttributeEntry[] s_facetAttributes = new XsdBuilder.XsdAttributeEntry[]
		{
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaId, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAnnotated_Id)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaFixed, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildFacet_Fixed)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaValue, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildFacet_Value))
		};

		// Token: 0x04001574 RID: 5492
		private static readonly XsdBuilder.XsdAttributeEntry[] s_anyAttributeAttributes = new XsdBuilder.XsdAttributeEntry[]
		{
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaId, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAnnotated_Id)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaNamespace, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAnyAttribute_Namespace)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaProcessContents, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAnyAttribute_ProcessContents))
		};

		// Token: 0x04001575 RID: 5493
		private static readonly XsdBuilder.XsdAttributeEntry[] s_documentationAttributes = new XsdBuilder.XsdAttributeEntry[]
		{
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaSource, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildDocumentation_Source)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.XmlLang, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildDocumentation_XmlLang))
		};

		// Token: 0x04001576 RID: 5494
		private static readonly XsdBuilder.XsdAttributeEntry[] s_appinfoAttributes = new XsdBuilder.XsdAttributeEntry[]
		{
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaSource, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAppinfo_Source))
		};

		// Token: 0x04001577 RID: 5495
		private static readonly XsdBuilder.XsdAttributeEntry[] s_redefineAttributes = new XsdBuilder.XsdAttributeEntry[]
		{
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaId, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAnnotated_Id)),
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaSchemaLocation, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildRedefine_SchemaLocation))
		};

		// Token: 0x04001578 RID: 5496
		private static readonly XsdBuilder.XsdAttributeEntry[] s_annotationAttributes = new XsdBuilder.XsdAttributeEntry[]
		{
			new XsdBuilder.XsdAttributeEntry(SchemaNames.Token.SchemaId, new XsdBuilder.XsdBuildFunction(XsdBuilder.BuildAnnotated_Id))
		};

		// Token: 0x04001579 RID: 5497
		private static readonly XsdBuilder.XsdEntry[] s_schemaEntries = new XsdBuilder.XsdEntry[]
		{
			new XsdBuilder.XsdEntry(SchemaNames.Token.Empty, XsdBuilder.State.Root, XsdBuilder.s_schemaElement, null, null, null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdSchema, XsdBuilder.State.Schema, XsdBuilder.s_schemaSubelements, XsdBuilder.s_schemaAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitSchema), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdAnnotation, XsdBuilder.State.Annotation, XsdBuilder.s_annotationSubelements, XsdBuilder.s_annotationAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitAnnotation), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdInclude, XsdBuilder.State.Include, XsdBuilder.s_annotatedSubelements, XsdBuilder.s_includeAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitInclude), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdImport, XsdBuilder.State.Import, XsdBuilder.s_annotatedSubelements, XsdBuilder.s_importAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitImport), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdElement, XsdBuilder.State.Element, XsdBuilder.s_elementSubelements, XsdBuilder.s_elementAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitElement), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdAttribute, XsdBuilder.State.Attribute, XsdBuilder.s_attributeSubelements, XsdBuilder.s_attributeAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitAttribute), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.xsdAttributeGroup, XsdBuilder.State.AttributeGroup, XsdBuilder.s_attributeGroupSubelements, XsdBuilder.s_attributeGroupAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitAttributeGroup), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.xsdAttributeGroup, XsdBuilder.State.AttributeGroupRef, XsdBuilder.s_annotatedSubelements, XsdBuilder.s_attributeGroupRefAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitAttributeGroupRef), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdAnyAttribute, XsdBuilder.State.AnyAttribute, XsdBuilder.s_annotatedSubelements, XsdBuilder.s_anyAttributeAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitAnyAttribute), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdGroup, XsdBuilder.State.Group, XsdBuilder.s_groupSubelements, XsdBuilder.s_groupAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitGroup), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdGroup, XsdBuilder.State.GroupRef, XsdBuilder.s_annotatedSubelements, XsdBuilder.s_groupRefAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitGroupRef), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdAll, XsdBuilder.State.All, XsdBuilder.s_allSubelements, XsdBuilder.s_particleAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitAll), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdChoice, XsdBuilder.State.Choice, XsdBuilder.s_choiceSequenceSubelements, XsdBuilder.s_particleAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitChoice), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdSequence, XsdBuilder.State.Sequence, XsdBuilder.s_choiceSequenceSubelements, XsdBuilder.s_particleAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitSequence), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdAny, XsdBuilder.State.Any, XsdBuilder.s_annotatedSubelements, XsdBuilder.s_anyAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitAny), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdNotation, XsdBuilder.State.Notation, XsdBuilder.s_annotatedSubelements, XsdBuilder.s_notationAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitNotation), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdSimpleType, XsdBuilder.State.SimpleType, XsdBuilder.s_simpleTypeSubelements, XsdBuilder.s_simpleTypeAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitSimpleType), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdComplexType, XsdBuilder.State.ComplexType, XsdBuilder.s_complexTypeSubelements, XsdBuilder.s_complexTypeAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitComplexType), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdComplexContent, XsdBuilder.State.ComplexContent, XsdBuilder.s_complexContentSubelements, XsdBuilder.s_complexContentAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitComplexContent), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdComplexContentRestriction, XsdBuilder.State.ComplexContentRestriction, XsdBuilder.s_complexContentRestrictionSubelements, XsdBuilder.s_complexContentRestrictionAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitComplexContentRestriction), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdComplexContentExtension, XsdBuilder.State.ComplexContentExtension, XsdBuilder.s_complexContentExtensionSubelements, XsdBuilder.s_complexContentExtensionAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitComplexContentExtension), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdSimpleContent, XsdBuilder.State.SimpleContent, XsdBuilder.s_simpleContentSubelements, XsdBuilder.s_simpleContentAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitSimpleContent), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdSimpleContentExtension, XsdBuilder.State.SimpleContentExtension, XsdBuilder.s_simpleContentExtensionSubelements, XsdBuilder.s_simpleContentExtensionAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitSimpleContentExtension), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdSimpleContentRestriction, XsdBuilder.State.SimpleContentRestriction, XsdBuilder.s_simpleContentRestrictionSubelements, XsdBuilder.s_simpleContentRestrictionAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitSimpleContentRestriction), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdSimpleTypeUnion, XsdBuilder.State.SimpleTypeUnion, XsdBuilder.s_simpleTypeUnionSubelements, XsdBuilder.s_simpleTypeUnionAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitSimpleTypeUnion), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdSimpleTypeList, XsdBuilder.State.SimpleTypeList, XsdBuilder.s_simpleTypeListSubelements, XsdBuilder.s_simpleTypeListAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitSimpleTypeList), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdSimpleTypeRestriction, XsdBuilder.State.SimpleTypeRestriction, XsdBuilder.s_simpleTypeRestrictionSubelements, XsdBuilder.s_simpleTypeRestrictionAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitSimpleTypeRestriction), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdUnique, XsdBuilder.State.Unique, XsdBuilder.s_identityConstraintSubelements, XsdBuilder.s_identityConstraintAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitIdentityConstraint), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdKey, XsdBuilder.State.Key, XsdBuilder.s_identityConstraintSubelements, XsdBuilder.s_identityConstraintAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitIdentityConstraint), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdKeyref, XsdBuilder.State.KeyRef, XsdBuilder.s_identityConstraintSubelements, XsdBuilder.s_identityConstraintAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitIdentityConstraint), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdSelector, XsdBuilder.State.Selector, XsdBuilder.s_annotatedSubelements, XsdBuilder.s_selectorAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitSelector), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdField, XsdBuilder.State.Field, XsdBuilder.s_annotatedSubelements, XsdBuilder.s_fieldAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitField), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdMinExclusive, XsdBuilder.State.MinExclusive, XsdBuilder.s_annotatedSubelements, XsdBuilder.s_facetAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitFacet), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdMinInclusive, XsdBuilder.State.MinInclusive, XsdBuilder.s_annotatedSubelements, XsdBuilder.s_facetAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitFacet), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdMaxExclusive, XsdBuilder.State.MaxExclusive, XsdBuilder.s_annotatedSubelements, XsdBuilder.s_facetAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitFacet), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdMaxInclusive, XsdBuilder.State.MaxInclusive, XsdBuilder.s_annotatedSubelements, XsdBuilder.s_facetAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitFacet), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdTotalDigits, XsdBuilder.State.TotalDigits, XsdBuilder.s_annotatedSubelements, XsdBuilder.s_facetAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitFacet), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdFractionDigits, XsdBuilder.State.FractionDigits, XsdBuilder.s_annotatedSubelements, XsdBuilder.s_facetAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitFacet), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdLength, XsdBuilder.State.Length, XsdBuilder.s_annotatedSubelements, XsdBuilder.s_facetAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitFacet), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdMinLength, XsdBuilder.State.MinLength, XsdBuilder.s_annotatedSubelements, XsdBuilder.s_facetAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitFacet), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdMaxLength, XsdBuilder.State.MaxLength, XsdBuilder.s_annotatedSubelements, XsdBuilder.s_facetAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitFacet), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdEnumeration, XsdBuilder.State.Enumeration, XsdBuilder.s_annotatedSubelements, XsdBuilder.s_facetAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitFacet), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdPattern, XsdBuilder.State.Pattern, XsdBuilder.s_annotatedSubelements, XsdBuilder.s_facetAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitFacet), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdWhitespace, XsdBuilder.State.WhiteSpace, XsdBuilder.s_annotatedSubelements, XsdBuilder.s_facetAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitFacet), null, true),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdAppInfo, XsdBuilder.State.AppInfo, null, XsdBuilder.s_appinfoAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitAppinfo), new XsdBuilder.XsdEndChildFunction(XsdBuilder.EndAppinfo), false),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdDocumentation, XsdBuilder.State.Documentation, null, XsdBuilder.s_documentationAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitDocumentation), new XsdBuilder.XsdEndChildFunction(XsdBuilder.EndDocumentation), false),
			new XsdBuilder.XsdEntry(SchemaNames.Token.XsdRedefine, XsdBuilder.State.Redefine, XsdBuilder.s_redefineSubelements, XsdBuilder.s_redefineAttributes, new XsdBuilder.XsdInitFunction(XsdBuilder.InitRedefine), new XsdBuilder.XsdEndChildFunction(XsdBuilder.EndRedefine), true)
		};

		// Token: 0x0400157A RID: 5498
		private static readonly int[] s_derivationMethodValues = new int[]
		{
			1,
			2,
			4,
			8,
			16,
			255
		};

		// Token: 0x0400157B RID: 5499
		private static readonly string[] s_derivationMethodStrings = new string[]
		{
			"substitution",
			"extension",
			"restriction",
			"list",
			"union",
			"#all"
		};

		// Token: 0x0400157C RID: 5500
		private static readonly string[] s_formStringValues = new string[]
		{
			"qualified",
			"unqualified"
		};

		// Token: 0x0400157D RID: 5501
		private static readonly string[] s_useStringValues = new string[]
		{
			"optional",
			"prohibited",
			"required"
		};

		// Token: 0x0400157E RID: 5502
		private static readonly string[] s_processContentsStringValues = new string[]
		{
			"skip",
			"lax",
			"strict"
		};

		// Token: 0x0400157F RID: 5503
		private readonly XmlReader _reader;

		// Token: 0x04001580 RID: 5504
		private readonly PositionInfo _positionInfo;

		// Token: 0x04001581 RID: 5505
		private XsdBuilder.XsdEntry _currentEntry;

		// Token: 0x04001582 RID: 5506
		private XsdBuilder.XsdEntry _nextEntry;

		// Token: 0x04001583 RID: 5507
		private bool _hasChild;

		// Token: 0x04001584 RID: 5508
		private readonly HWStack _stateHistory = new HWStack(10);

		// Token: 0x04001585 RID: 5509
		private readonly Stack<XmlSchemaObject> _containerStack = new Stack<XmlSchemaObject>();

		// Token: 0x04001586 RID: 5510
		private readonly XmlNameTable _nameTable;

		// Token: 0x04001587 RID: 5511
		private readonly SchemaNames _schemaNames;

		// Token: 0x04001588 RID: 5512
		private readonly XmlNamespaceManager _namespaceManager;

		// Token: 0x04001589 RID: 5513
		private bool _canIncludeImport;

		// Token: 0x0400158A RID: 5514
		private readonly XmlSchema _schema;

		// Token: 0x0400158B RID: 5515
		private XmlSchemaObject _xso;

		// Token: 0x0400158C RID: 5516
		private XmlSchemaElement _element;

		// Token: 0x0400158D RID: 5517
		private XmlSchemaAny _anyElement;

		// Token: 0x0400158E RID: 5518
		private XmlSchemaAttribute _attribute;

		// Token: 0x0400158F RID: 5519
		private XmlSchemaAnyAttribute _anyAttribute;

		// Token: 0x04001590 RID: 5520
		private XmlSchemaComplexType _complexType;

		// Token: 0x04001591 RID: 5521
		private XmlSchemaSimpleType _simpleType;

		// Token: 0x04001592 RID: 5522
		private XmlSchemaComplexContent _complexContent;

		// Token: 0x04001593 RID: 5523
		private XmlSchemaComplexContentExtension _complexContentExtension;

		// Token: 0x04001594 RID: 5524
		private XmlSchemaComplexContentRestriction _complexContentRestriction;

		// Token: 0x04001595 RID: 5525
		private XmlSchemaSimpleContent _simpleContent;

		// Token: 0x04001596 RID: 5526
		private XmlSchemaSimpleContentExtension _simpleContentExtension;

		// Token: 0x04001597 RID: 5527
		private XmlSchemaSimpleContentRestriction _simpleContentRestriction;

		// Token: 0x04001598 RID: 5528
		private XmlSchemaSimpleTypeUnion _simpleTypeUnion;

		// Token: 0x04001599 RID: 5529
		private XmlSchemaSimpleTypeList _simpleTypeList;

		// Token: 0x0400159A RID: 5530
		private XmlSchemaSimpleTypeRestriction _simpleTypeRestriction;

		// Token: 0x0400159B RID: 5531
		private XmlSchemaGroup _group;

		// Token: 0x0400159C RID: 5532
		private XmlSchemaGroupRef _groupRef;

		// Token: 0x0400159D RID: 5533
		private XmlSchemaAll _all;

		// Token: 0x0400159E RID: 5534
		private XmlSchemaChoice _choice;

		// Token: 0x0400159F RID: 5535
		private XmlSchemaSequence _sequence;

		// Token: 0x040015A0 RID: 5536
		private XmlSchemaParticle _particle;

		// Token: 0x040015A1 RID: 5537
		private XmlSchemaAttributeGroup _attributeGroup;

		// Token: 0x040015A2 RID: 5538
		private XmlSchemaAttributeGroupRef _attributeGroupRef;

		// Token: 0x040015A3 RID: 5539
		private XmlSchemaNotation _notation;

		// Token: 0x040015A4 RID: 5540
		private XmlSchemaIdentityConstraint _identityConstraint;

		// Token: 0x040015A5 RID: 5541
		private XmlSchemaXPath _xpath;

		// Token: 0x040015A6 RID: 5542
		private XmlSchemaInclude _include;

		// Token: 0x040015A7 RID: 5543
		private XmlSchemaImport _import;

		// Token: 0x040015A8 RID: 5544
		private XmlSchemaAnnotation _annotation;

		// Token: 0x040015A9 RID: 5545
		private XmlSchemaAppInfo _appInfo;

		// Token: 0x040015AA RID: 5546
		private XmlSchemaDocumentation _documentation;

		// Token: 0x040015AB RID: 5547
		private XmlSchemaFacet _facet;

		// Token: 0x040015AC RID: 5548
		private XmlNode[] _markup;

		// Token: 0x040015AD RID: 5549
		private XmlSchemaRedefine _redefine;

		// Token: 0x040015AE RID: 5550
		private readonly ValidationEventHandler _validationEventHandler;

		// Token: 0x040015AF RID: 5551
		private readonly ArrayList _unhandledAttributes = new ArrayList();

		// Token: 0x040015B0 RID: 5552
		private Dictionary<string, string> _namespaces;

		// Token: 0x020003C7 RID: 967
		private enum State
		{
			// Token: 0x040015B2 RID: 5554
			Root,
			// Token: 0x040015B3 RID: 5555
			Schema,
			// Token: 0x040015B4 RID: 5556
			Annotation,
			// Token: 0x040015B5 RID: 5557
			Include,
			// Token: 0x040015B6 RID: 5558
			Import,
			// Token: 0x040015B7 RID: 5559
			Element,
			// Token: 0x040015B8 RID: 5560
			Attribute,
			// Token: 0x040015B9 RID: 5561
			AttributeGroup,
			// Token: 0x040015BA RID: 5562
			AttributeGroupRef,
			// Token: 0x040015BB RID: 5563
			AnyAttribute,
			// Token: 0x040015BC RID: 5564
			Group,
			// Token: 0x040015BD RID: 5565
			GroupRef,
			// Token: 0x040015BE RID: 5566
			All,
			// Token: 0x040015BF RID: 5567
			Choice,
			// Token: 0x040015C0 RID: 5568
			Sequence,
			// Token: 0x040015C1 RID: 5569
			Any,
			// Token: 0x040015C2 RID: 5570
			Notation,
			// Token: 0x040015C3 RID: 5571
			SimpleType,
			// Token: 0x040015C4 RID: 5572
			ComplexType,
			// Token: 0x040015C5 RID: 5573
			ComplexContent,
			// Token: 0x040015C6 RID: 5574
			ComplexContentRestriction,
			// Token: 0x040015C7 RID: 5575
			ComplexContentExtension,
			// Token: 0x040015C8 RID: 5576
			SimpleContent,
			// Token: 0x040015C9 RID: 5577
			SimpleContentExtension,
			// Token: 0x040015CA RID: 5578
			SimpleContentRestriction,
			// Token: 0x040015CB RID: 5579
			SimpleTypeUnion,
			// Token: 0x040015CC RID: 5580
			SimpleTypeList,
			// Token: 0x040015CD RID: 5581
			SimpleTypeRestriction,
			// Token: 0x040015CE RID: 5582
			Unique,
			// Token: 0x040015CF RID: 5583
			Key,
			// Token: 0x040015D0 RID: 5584
			KeyRef,
			// Token: 0x040015D1 RID: 5585
			Selector,
			// Token: 0x040015D2 RID: 5586
			Field,
			// Token: 0x040015D3 RID: 5587
			MinExclusive,
			// Token: 0x040015D4 RID: 5588
			MinInclusive,
			// Token: 0x040015D5 RID: 5589
			MaxExclusive,
			// Token: 0x040015D6 RID: 5590
			MaxInclusive,
			// Token: 0x040015D7 RID: 5591
			TotalDigits,
			// Token: 0x040015D8 RID: 5592
			FractionDigits,
			// Token: 0x040015D9 RID: 5593
			Length,
			// Token: 0x040015DA RID: 5594
			MinLength,
			// Token: 0x040015DB RID: 5595
			MaxLength,
			// Token: 0x040015DC RID: 5596
			Enumeration,
			// Token: 0x040015DD RID: 5597
			Pattern,
			// Token: 0x040015DE RID: 5598
			WhiteSpace,
			// Token: 0x040015DF RID: 5599
			AppInfo,
			// Token: 0x040015E0 RID: 5600
			Documentation,
			// Token: 0x040015E1 RID: 5601
			Redefine
		}

		// Token: 0x020003C8 RID: 968
		// (Invoke) Token: 0x06002813 RID: 10259
		private delegate void XsdBuildFunction(XsdBuilder builder, string value);

		// Token: 0x020003C9 RID: 969
		// (Invoke) Token: 0x06002815 RID: 10261
		private delegate void XsdInitFunction(XsdBuilder builder, string value);

		// Token: 0x020003CA RID: 970
		// (Invoke) Token: 0x06002817 RID: 10263
		private delegate void XsdEndChildFunction(XsdBuilder builder);

		// Token: 0x020003CB RID: 971
		private sealed class XsdAttributeEntry
		{
			// Token: 0x06002818 RID: 10264 RVA: 0x00137C9A File Offset: 0x0013689A
			public XsdAttributeEntry(SchemaNames.Token a, XsdBuilder.XsdBuildFunction build)
			{
				this.Attribute = a;
				this.BuildFunc = build;
			}

			// Token: 0x040015E2 RID: 5602
			public SchemaNames.Token Attribute;

			// Token: 0x040015E3 RID: 5603
			public XsdBuilder.XsdBuildFunction BuildFunc;
		}

		// Token: 0x020003CC RID: 972
		private sealed class XsdEntry
		{
			// Token: 0x06002819 RID: 10265 RVA: 0x00137CB0 File Offset: 0x001368B0
			public XsdEntry(SchemaNames.Token n, XsdBuilder.State state, XsdBuilder.State[] nextStates, XsdBuilder.XsdAttributeEntry[] attributes, XsdBuilder.XsdInitFunction init, XsdBuilder.XsdEndChildFunction end, bool parseContent)
			{
				this.Name = n;
				this.CurrentState = state;
				this.NextStates = nextStates;
				this.Attributes = attributes;
				this.InitFunc = init;
				this.EndChildFunc = end;
				this.ParseContent = parseContent;
			}

			// Token: 0x040015E4 RID: 5604
			public SchemaNames.Token Name;

			// Token: 0x040015E5 RID: 5605
			public XsdBuilder.State CurrentState;

			// Token: 0x040015E6 RID: 5606
			public XsdBuilder.State[] NextStates;

			// Token: 0x040015E7 RID: 5607
			public XsdBuilder.XsdAttributeEntry[] Attributes;

			// Token: 0x040015E8 RID: 5608
			public XsdBuilder.XsdInitFunction InitFunc;

			// Token: 0x040015E9 RID: 5609
			public XsdBuilder.XsdEndChildFunction EndChildFunc;

			// Token: 0x040015EA RID: 5610
			public bool ParseContent;
		}

		// Token: 0x020003CD RID: 973
		private class BuilderNamespaceManager : XmlNamespaceManager
		{
			// Token: 0x0600281A RID: 10266 RVA: 0x00137CED File Offset: 0x001368ED
			public BuilderNamespaceManager(XmlNamespaceManager nsMgr, XmlReader reader)
			{
				this._nsMgr = nsMgr;
				this._reader = reader;
			}

			// Token: 0x0600281B RID: 10267 RVA: 0x00137D04 File Offset: 0x00136904
			public override string LookupNamespace(string prefix)
			{
				string text = this._nsMgr.LookupNamespace(prefix);
				if (text == null)
				{
					text = this._reader.LookupNamespace(prefix);
				}
				return text;
			}

			// Token: 0x040015EB RID: 5611
			private readonly XmlNamespaceManager _nsMgr;

			// Token: 0x040015EC RID: 5612
			private readonly XmlReader _reader;
		}
	}
}
