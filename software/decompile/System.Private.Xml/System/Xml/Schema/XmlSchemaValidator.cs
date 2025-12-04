using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;

namespace System.Xml.Schema
{
	// Token: 0x020003B4 RID: 948
	[NullableContext(1)]
	[Nullable(0)]
	public sealed class XmlSchemaValidator
	{
		// Token: 0x060025C0 RID: 9664 RVA: 0x0012A2E0 File Offset: 0x00128EE0
		public XmlSchemaValidator(XmlNameTable nameTable, XmlSchemaSet schemas, IXmlNamespaceResolver namespaceResolver, XmlSchemaValidationFlags validationFlags)
		{
			if (nameTable == null)
			{
				throw new ArgumentNullException("nameTable");
			}
			if (schemas == null)
			{
				throw new ArgumentNullException("schemas");
			}
			if (namespaceResolver == null)
			{
				throw new ArgumentNullException("namespaceResolver");
			}
			this._nameTable = nameTable;
			this._nsResolver = namespaceResolver;
			this._validationFlags = validationFlags;
			if ((validationFlags & XmlSchemaValidationFlags.ProcessInlineSchema) != XmlSchemaValidationFlags.None || (validationFlags & XmlSchemaValidationFlags.ProcessSchemaLocation) != XmlSchemaValidationFlags.None)
			{
				this._schemaSet = new XmlSchemaSet(nameTable);
				this._schemaSet.ValidationEventHandler += schemas.GetEventHandler();
				this._schemaSet.CompilationSettings = schemas.CompilationSettings;
				this._schemaSet.XmlResolver = schemas.GetResolver();
				this._schemaSet.Add(schemas);
				this._validatedNamespaces = new Hashtable();
			}
			else
			{
				this._schemaSet = schemas;
			}
			this.Init();
		}

		// Token: 0x060025C1 RID: 9665 RVA: 0x0012A3C0 File Offset: 0x00128FC0
		[MemberNotNull("_nsXmlNs")]
		[MemberNotNull("_attPresence")]
		[MemberNotNull("_positionInfo")]
		[MemberNotNull("_dummyPositionInfo")]
		[MemberNotNull("_validationEventSender")]
		[MemberNotNull("_currentState")]
		[MemberNotNull("_textValue")]
		[MemberNotNull("_context")]
		[MemberNotNull("_contextQName")]
		[MemberNotNull("_nsXs")]
		[MemberNotNull("_nsXsi")]
		[MemberNotNull("_validationStack")]
		[MemberNotNull("_nsXml")]
		[MemberNotNull("_xsiTypeString")]
		[MemberNotNull("_xsiNilString")]
		[MemberNotNull("_xsiSchemaLocationString")]
		[MemberNotNull("_xsiNoNamespaceSchemaLocationString")]
		[MemberNotNull("_compiledSchemaInfo")]
		private void Init()
		{
			this._validationStack = new HWStack(10);
			this._attPresence = new Hashtable();
			this.Push(XmlQualifiedName.Empty);
			this._dummyPositionInfo = new PositionInfo();
			this._positionInfo = this._dummyPositionInfo;
			this._validationEventSender = this;
			this._currentState = ValidatorState.None;
			this._textValue = new StringBuilder(100);
			this._xmlResolver = null;
			this._contextQName = new XmlQualifiedName();
			this.Reset();
			this.RecompileSchemaSet();
			this._nsXs = this._nameTable.Add("http://www.w3.org/2001/XMLSchema");
			this._nsXsi = this._nameTable.Add("http://www.w3.org/2001/XMLSchema-instance");
			this._nsXmlNs = this._nameTable.Add("http://www.w3.org/2000/xmlns/");
			this._nsXml = this._nameTable.Add("http://www.w3.org/XML/1998/namespace");
			this._xsiTypeString = this._nameTable.Add("type");
			this._xsiNilString = this._nameTable.Add("nil");
			this._xsiSchemaLocationString = this._nameTable.Add("schemaLocation");
			this._xsiNoNamespaceSchemaLocationString = this._nameTable.Add("noNamespaceSchemaLocation");
		}

		// Token: 0x060025C2 RID: 9666 RVA: 0x0012A4F0 File Offset: 0x001290F0
		private void Reset()
		{
			this._isRoot = true;
			this._rootHasSchema = true;
			while (this._validationStack.Length > 1)
			{
				this._validationStack.Pop();
			}
			this._startIDConstraint = -1;
			this._partialValidationType = null;
			if (this._IDs != null)
			{
				this._IDs.Clear();
			}
			if (this.ProcessSchemaHints)
			{
				this._validatedNamespaces.Clear();
			}
		}

		// Token: 0x17000BAC RID: 2988
		// (set) Token: 0x060025C3 RID: 9667 RVA: 0x0012A55B File Offset: 0x0012915B
		[Nullable(2)]
		public XmlResolver XmlResolver
		{
			[NullableContext(2)]
			set
			{
				this._xmlResolver = value;
			}
		}

		// Token: 0x17000BAD RID: 2989
		// (get) Token: 0x060025C4 RID: 9668 RVA: 0x0012A564 File Offset: 0x00129164
		// (set) Token: 0x060025C5 RID: 9669 RVA: 0x0012A56C File Offset: 0x0012916C
		public IXmlLineInfo LineInfoProvider
		{
			get
			{
				return this._positionInfo;
			}
			[param: AllowNull]
			set
			{
				if (value == null)
				{
					this._positionInfo = this._dummyPositionInfo;
					return;
				}
				this._positionInfo = value;
			}
		}

		// Token: 0x17000BAE RID: 2990
		// (get) Token: 0x060025C6 RID: 9670 RVA: 0x0012A585 File Offset: 0x00129185
		// (set) Token: 0x060025C7 RID: 9671 RVA: 0x0012A58D File Offset: 0x0012918D
		[Nullable(2)]
		public Uri SourceUri
		{
			[NullableContext(2)]
			get
			{
				return this._sourceUri;
			}
			[NullableContext(2)]
			[param: DisallowNull]
			set
			{
				this._sourceUri = value;
				this._sourceUriString = this._sourceUri.ToString();
			}
		}

		// Token: 0x17000BAF RID: 2991
		// (get) Token: 0x060025C8 RID: 9672 RVA: 0x0012A5A7 File Offset: 0x001291A7
		// (set) Token: 0x060025C9 RID: 9673 RVA: 0x0012A5AF File Offset: 0x001291AF
		public object ValidationEventSender
		{
			get
			{
				return this._validationEventSender;
			}
			set
			{
				this._validationEventSender = value;
			}
		}

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x060025CA RID: 9674 RVA: 0x0012A5B8 File Offset: 0x001291B8
		// (remove) Token: 0x060025CB RID: 9675 RVA: 0x0012A5D1 File Offset: 0x001291D1
		[Nullable(2)]
		public event ValidationEventHandler ValidationEventHandler
		{
			[NullableContext(2)]
			add
			{
				this._eventHandler = (ValidationEventHandler)Delegate.Combine(this._eventHandler, value);
			}
			[NullableContext(2)]
			remove
			{
				this._eventHandler = (ValidationEventHandler)Delegate.Remove(this._eventHandler, value);
			}
		}

		// Token: 0x060025CC RID: 9676 RVA: 0x0012A5EC File Offset: 0x001291EC
		public void AddSchema(XmlSchema schema)
		{
			if (schema == null)
			{
				throw new ArgumentNullException("schema");
			}
			if ((this._validationFlags & XmlSchemaValidationFlags.ProcessInlineSchema) == XmlSchemaValidationFlags.None)
			{
				return;
			}
			string text = schema.TargetNamespace;
			if (text == null)
			{
				text = string.Empty;
			}
			Hashtable schemaLocations = this._schemaSet.SchemaLocations;
			DictionaryEntry[] array = new DictionaryEntry[schemaLocations.Count];
			schemaLocations.CopyTo(array, 0);
			if (this._validatedNamespaces[text] != null && this._schemaSet.FindSchemaByNSAndUrl(schema.BaseUri, text, array) == null)
			{
				this.SendValidationEvent(SR.Sch_ComponentAlreadySeenForNS, text, XmlSeverityType.Error);
			}
			if (schema.ErrorCount == 0)
			{
				try
				{
					this._schemaSet.Add(schema);
					this.RecompileSchemaSet();
				}
				catch (XmlSchemaException ex)
				{
					this.SendValidationEvent(SR.Sch_CannotLoadSchema, new string[]
					{
						schema.BaseUri.ToString(),
						ex.Message
					}, ex);
				}
				for (int i = 0; i < schema.ImportedSchemas.Count; i++)
				{
					XmlSchema xmlSchema = (XmlSchema)schema.ImportedSchemas[i];
					text = xmlSchema.TargetNamespace;
					if (text == null)
					{
						text = string.Empty;
					}
					if (this._validatedNamespaces[text] != null && this._schemaSet.FindSchemaByNSAndUrl(xmlSchema.BaseUri, text, array) == null)
					{
						this.SendValidationEvent(SR.Sch_ComponentAlreadySeenForNS, text, XmlSeverityType.Error);
						this._schemaSet.RemoveRecursive(schema);
						return;
					}
				}
			}
		}

		// Token: 0x060025CD RID: 9677 RVA: 0x0012A74C File Offset: 0x0012934C
		public void Initialize()
		{
			if (this._currentState != ValidatorState.None && this._currentState != ValidatorState.Finish)
			{
				string sch_InvalidStateTransition = SR.Sch_InvalidStateTransition;
				object[] args = new string[]
				{
					XmlSchemaValidator.s_methodNames[(int)this._currentState],
					XmlSchemaValidator.s_methodNames[1]
				};
				throw new InvalidOperationException(SR.Format(sch_InvalidStateTransition, args));
			}
			this._currentState = ValidatorState.Start;
			this.Reset();
		}

		// Token: 0x060025CE RID: 9678 RVA: 0x0012A7AC File Offset: 0x001293AC
		public void Initialize(XmlSchemaObject partialValidationType)
		{
			if (this._currentState != ValidatorState.None && this._currentState != ValidatorState.Finish)
			{
				string sch_InvalidStateTransition = SR.Sch_InvalidStateTransition;
				object[] args = new string[]
				{
					XmlSchemaValidator.s_methodNames[(int)this._currentState],
					XmlSchemaValidator.s_methodNames[1]
				};
				throw new InvalidOperationException(SR.Format(sch_InvalidStateTransition, args));
			}
			if (partialValidationType == null)
			{
				throw new ArgumentNullException("partialValidationType");
			}
			if (!(partialValidationType is XmlSchemaElement) && !(partialValidationType is XmlSchemaAttribute) && !(partialValidationType is XmlSchemaType))
			{
				throw new ArgumentException(SR.Sch_InvalidPartialValidationType);
			}
			this._currentState = ValidatorState.Start;
			this.Reset();
			this._partialValidationType = partialValidationType;
		}

		// Token: 0x060025CF RID: 9679 RVA: 0x0012A841 File Offset: 0x00129441
		public void ValidateElement(string localName, string namespaceUri, [Nullable(2)] XmlSchemaInfo schemaInfo)
		{
			this.ValidateElement(localName, namespaceUri, schemaInfo, null, null, null, null);
		}

		// Token: 0x060025D0 RID: 9680 RVA: 0x0012A850 File Offset: 0x00129450
		[NullableContext(2)]
		public void ValidateElement([Nullable(1)] string localName, [Nullable(1)] string namespaceUri, XmlSchemaInfo schemaInfo, string xsiType, string xsiNil, string xsiSchemaLocation, string xsiNoNamespaceSchemaLocation)
		{
			if (localName == null)
			{
				throw new ArgumentNullException("localName");
			}
			if (namespaceUri == null)
			{
				throw new ArgumentNullException("namespaceUri");
			}
			this.CheckStateTransition(ValidatorState.Element, XmlSchemaValidator.s_methodNames[4]);
			this.ClearPSVI();
			this._contextQName.Init(localName, namespaceUri);
			XmlQualifiedName contextQName = this._contextQName;
			bool flag;
			object particle = this.ValidateElementContext(contextQName, out flag);
			SchemaElementDecl schemaElementDecl = this.FastGetElementDecl(contextQName, particle);
			this.Push(contextQName);
			if (flag)
			{
				this._context.Validity = XmlSchemaValidity.Invalid;
			}
			if ((this._validationFlags & XmlSchemaValidationFlags.ProcessSchemaLocation) != XmlSchemaValidationFlags.None && this._xmlResolver != null)
			{
				this.ProcessSchemaLocations(xsiSchemaLocation, xsiNoNamespaceSchemaLocation);
			}
			if (this._processContents != XmlSchemaContentProcessing.Skip)
			{
				if (schemaElementDecl == null && this._partialValidationType == null)
				{
					schemaElementDecl = this._compiledSchemaInfo.GetElementDecl(contextQName);
				}
				bool declFound = schemaElementDecl != null;
				if (xsiType != null || xsiNil != null)
				{
					schemaElementDecl = this.CheckXsiTypeAndNil(schemaElementDecl, xsiType, xsiNil, ref declFound);
				}
				if (schemaElementDecl == null)
				{
					this.ThrowDeclNotFoundWarningOrError(declFound);
				}
			}
			this._context.ElementDecl = schemaElementDecl;
			XmlSchemaElement schemaElement = null;
			XmlSchemaType schemaType = null;
			if (schemaElementDecl != null)
			{
				this.CheckElementProperties();
				this._attPresence.Clear();
				this._context.NeedValidateChildren = (this._processContents != XmlSchemaContentProcessing.Skip);
				this.ValidateStartElementIdentityConstraints();
				schemaElementDecl.ContentValidator.InitValidation(this._context);
				schemaType = schemaElementDecl.SchemaType;
				schemaElement = this.GetSchemaElement();
			}
			if (schemaInfo != null)
			{
				schemaInfo.SchemaType = schemaType;
				schemaInfo.SchemaElement = schemaElement;
				schemaInfo.IsNil = this._context.IsNill;
				schemaInfo.Validity = this._context.Validity;
			}
			if (this.ProcessSchemaHints && this._validatedNamespaces[namespaceUri] == null)
			{
				this._validatedNamespaces.Add(namespaceUri, namespaceUri);
			}
			if (this._isRoot)
			{
				this._isRoot = false;
			}
		}

		// Token: 0x060025D1 RID: 9681 RVA: 0x0012A9F9 File Offset: 0x001295F9
		[return: Nullable(2)]
		public object ValidateAttribute(string localName, string namespaceUri, string attributeValue, [Nullable(2)] XmlSchemaInfo schemaInfo)
		{
			if (attributeValue == null)
			{
				throw new ArgumentNullException("attributeValue");
			}
			return this.ValidateAttribute(localName, namespaceUri, null, attributeValue, schemaInfo);
		}

		// Token: 0x060025D2 RID: 9682 RVA: 0x0012AA15 File Offset: 0x00129615
		[return: Nullable(2)]
		public object ValidateAttribute(string localName, string namespaceUri, XmlValueGetter attributeValue, [Nullable(2)] XmlSchemaInfo schemaInfo)
		{
			if (attributeValue == null)
			{
				throw new ArgumentNullException("attributeValue");
			}
			return this.ValidateAttribute(localName, namespaceUri, attributeValue, null, schemaInfo);
		}

		// Token: 0x060025D3 RID: 9683 RVA: 0x0012AA34 File Offset: 0x00129634
		private object ValidateAttribute(string localName, string namespaceUri, XmlValueGetter attributeValueGetter, string attributeStringValue, XmlSchemaInfo schemaInfo)
		{
			if (localName == null)
			{
				throw new ArgumentNullException("localName");
			}
			if (namespaceUri == null)
			{
				throw new ArgumentNullException("namespaceUri");
			}
			ValidatorState validatorState = (this._validationStack.Length > 1) ? ValidatorState.Attribute : ValidatorState.TopLevelAttribute;
			this.CheckStateTransition(validatorState, XmlSchemaValidator.s_methodNames[(int)validatorState]);
			object obj = null;
			this._attrValid = true;
			XmlSchemaValidity validity = XmlSchemaValidity.NotKnown;
			XmlSchemaAttribute xmlSchemaAttribute = null;
			XmlSchemaSimpleType memberType = null;
			namespaceUri = this._nameTable.Add(namespaceUri);
			if (Ref.Equal(namespaceUri, this._nsXmlNs))
			{
				return null;
			}
			SchemaAttDef schemaAttDef = null;
			SchemaElementDecl elementDecl = this._context.ElementDecl;
			XmlQualifiedName xmlQualifiedName = new XmlQualifiedName(localName, namespaceUri);
			if (this._attPresence[xmlQualifiedName] != null)
			{
				this.SendValidationEvent(SR.Sch_DuplicateAttribute, xmlQualifiedName.ToString());
				if (schemaInfo != null)
				{
					schemaInfo.Clear();
				}
				return null;
			}
			if (!Ref.Equal(namespaceUri, this._nsXsi))
			{
				XmlSchemaObject xmlSchemaObject = (this._currentState == ValidatorState.TopLevelAttribute) ? this._partialValidationType : null;
				AttributeMatchState attributeMatchState;
				schemaAttDef = this._compiledSchemaInfo.GetAttributeXsd(elementDecl, xmlQualifiedName, xmlSchemaObject, out attributeMatchState);
				switch (attributeMatchState)
				{
				case AttributeMatchState.AttributeFound:
					break;
				case AttributeMatchState.AnyIdAttributeFound:
				{
					if (this._wildID != null)
					{
						this.SendValidationEvent(SR.Sch_MoreThanOneWildId, string.Empty);
						goto IL_3FF;
					}
					this._wildID = schemaAttDef;
					XmlSchemaComplexType xmlSchemaComplexType = elementDecl.SchemaType as XmlSchemaComplexType;
					if (xmlSchemaComplexType.ContainsIdAttribute(false))
					{
						this.SendValidationEvent(SR.Sch_AttrUseAndWildId, string.Empty);
						goto IL_3FF;
					}
					break;
				}
				case AttributeMatchState.UndeclaredElementAndAttribute:
					if ((schemaAttDef = this.CheckIsXmlAttribute(xmlQualifiedName)) == null)
					{
						if (elementDecl == null && this._processContents == XmlSchemaContentProcessing.Strict && xmlQualifiedName.Namespace.Length != 0 && this._compiledSchemaInfo.Contains(xmlQualifiedName.Namespace))
						{
							this._attrValid = false;
							this.SendValidationEvent(SR.Sch_UndeclaredAttribute, xmlQualifiedName.ToString());
							goto IL_3FF;
						}
						if (this._processContents != XmlSchemaContentProcessing.Skip)
						{
							this.SendValidationEvent(SR.Sch_NoAttributeSchemaFound, xmlQualifiedName.ToString(), XmlSeverityType.Warning);
							goto IL_3FF;
						}
						goto IL_3FF;
					}
					break;
				case AttributeMatchState.UndeclaredAttribute:
					if ((schemaAttDef = this.CheckIsXmlAttribute(xmlQualifiedName)) == null)
					{
						this._attrValid = false;
						this.SendValidationEvent(SR.Sch_UndeclaredAttribute, xmlQualifiedName.ToString());
						goto IL_3FF;
					}
					break;
				case AttributeMatchState.AnyAttributeLax:
					this.SendValidationEvent(SR.Sch_NoAttributeSchemaFound, xmlQualifiedName.ToString(), XmlSeverityType.Warning);
					goto IL_3FF;
				case AttributeMatchState.AnyAttributeSkip:
					goto IL_3FF;
				case AttributeMatchState.ProhibitedAnyAttribute:
					if ((schemaAttDef = this.CheckIsXmlAttribute(xmlQualifiedName)) == null)
					{
						this._attrValid = false;
						this.SendValidationEvent(SR.Sch_ProhibitedAttribute, xmlQualifiedName.ToString());
						goto IL_3FF;
					}
					break;
				case AttributeMatchState.ProhibitedAttribute:
					this._attrValid = false;
					this.SendValidationEvent(SR.Sch_ProhibitedAttribute, xmlQualifiedName.ToString());
					goto IL_3FF;
				case AttributeMatchState.AttributeNameMismatch:
					this._attrValid = false;
					this.SendValidationEvent(SR.Sch_SchemaAttributeNameMismatch, new string[]
					{
						xmlQualifiedName.ToString(),
						((XmlSchemaAttribute)xmlSchemaObject).QualifiedName.ToString()
					});
					goto IL_3FF;
				case AttributeMatchState.ValidateAttributeInvalidCall:
					this._currentState = ValidatorState.Start;
					this._attrValid = false;
					this.SendValidationEvent(SR.Sch_ValidateAttributeInvalidCall, string.Empty);
					goto IL_3FF;
				default:
					goto IL_3FF;
				}
				xmlSchemaAttribute = schemaAttDef.SchemaAttribute;
				if (elementDecl != null)
				{
					this._attPresence.Add(xmlQualifiedName, schemaAttDef);
				}
				object obj2;
				if (attributeValueGetter != null)
				{
					obj2 = attributeValueGetter();
				}
				else
				{
					obj2 = attributeStringValue;
				}
				obj = this.CheckAttributeValue(obj2, schemaAttDef);
				XmlSchemaDatatype datatype = schemaAttDef.Datatype;
				if (datatype.Variety == XmlSchemaDatatypeVariety.Union && obj != null)
				{
					XsdSimpleValue xsdSimpleValue = obj as XsdSimpleValue;
					memberType = xsdSimpleValue.XmlType;
					datatype = xsdSimpleValue.XmlType.Datatype;
					obj = xsdSimpleValue.TypedValue;
				}
				this.CheckTokenizedTypes(datatype, obj, true);
				if (this.HasIdentityConstraints)
				{
					this.AttributeIdentityConstraints(xmlQualifiedName.Name, xmlQualifiedName.Namespace, obj, obj2.ToString(), datatype);
				}
			}
			else
			{
				localName = this._nameTable.Add(localName);
				if (Ref.Equal(localName, this._xsiTypeString) || Ref.Equal(localName, this._xsiNilString) || Ref.Equal(localName, this._xsiSchemaLocationString) || Ref.Equal(localName, this._xsiNoNamespaceSchemaLocationString))
				{
					this._attPresence.Add(xmlQualifiedName, SchemaAttDef.Empty);
				}
				else
				{
					this._attrValid = false;
					this.SendValidationEvent(SR.Sch_NotXsiAttribute, xmlQualifiedName.ToString());
				}
			}
			IL_3FF:
			if (!this._attrValid)
			{
				validity = XmlSchemaValidity.Invalid;
			}
			else if (schemaAttDef != null)
			{
				validity = XmlSchemaValidity.Valid;
			}
			if (schemaInfo != null)
			{
				schemaInfo.SchemaAttribute = xmlSchemaAttribute;
				schemaInfo.SchemaType = ((xmlSchemaAttribute == null) ? null : xmlSchemaAttribute.AttributeSchemaType);
				schemaInfo.MemberType = memberType;
				schemaInfo.IsDefault = false;
				schemaInfo.Validity = validity;
			}
			if (this.ProcessSchemaHints && this._validatedNamespaces[namespaceUri] == null)
			{
				this._validatedNamespaces.Add(namespaceUri, namespaceUri);
			}
			return obj;
		}

		// Token: 0x060025D4 RID: 9684 RVA: 0x0012AEAE File Offset: 0x00129AAE
		public void GetUnspecifiedDefaultAttributes(ArrayList defaultAttributes)
		{
			if (defaultAttributes == null)
			{
				throw new ArgumentNullException("defaultAttributes");
			}
			this.CheckStateTransition(ValidatorState.Attribute, "GetUnspecifiedDefaultAttributes");
			this.GetUnspecifiedDefaultAttributes(defaultAttributes, false);
		}

		// Token: 0x060025D5 RID: 9685 RVA: 0x0012AED4 File Offset: 0x00129AD4
		[NullableContext(2)]
		public void ValidateEndOfAttributes(XmlSchemaInfo schemaInfo)
		{
			this.CheckStateTransition(ValidatorState.EndOfAttributes, XmlSchemaValidator.s_methodNames[6]);
			SchemaElementDecl elementDecl = this._context.ElementDecl;
			if (elementDecl != null && elementDecl.HasRequiredAttribute)
			{
				this._context.CheckRequiredAttribute = false;
				this.CheckRequiredAttributes(elementDecl);
			}
			if (schemaInfo != null)
			{
				schemaInfo.Validity = this._context.Validity;
			}
		}

		// Token: 0x060025D6 RID: 9686 RVA: 0x0012AF2D File Offset: 0x00129B2D
		public void ValidateText(string elementValue)
		{
			if (elementValue == null)
			{
				throw new ArgumentNullException("elementValue");
			}
			this.ValidateText(elementValue, null);
		}

		// Token: 0x060025D7 RID: 9687 RVA: 0x0012AF45 File Offset: 0x00129B45
		public void ValidateText(XmlValueGetter elementValue)
		{
			if (elementValue == null)
			{
				throw new ArgumentNullException("elementValue");
			}
			this.ValidateText(null, elementValue);
		}

		// Token: 0x060025D8 RID: 9688 RVA: 0x0012AF60 File Offset: 0x00129B60
		private void ValidateText(string elementStringValue, XmlValueGetter elementValueGetter)
		{
			ValidatorState validatorState = (this._validationStack.Length > 1) ? ValidatorState.Text : ValidatorState.TopLevelTextOrWS;
			this.CheckStateTransition(validatorState, XmlSchemaValidator.s_methodNames[(int)validatorState]);
			if (this._context.NeedValidateChildren)
			{
				if (this._context.IsNill)
				{
					this.SendValidationEvent(SR.Sch_ContentInNill, XmlSchemaValidator.QNameString(this._context.LocalName, this._context.Namespace));
					return;
				}
				switch (this._context.ElementDecl.ContentValidator.ContentType)
				{
				case XmlSchemaContentType.TextOnly:
					if (elementValueGetter != null)
					{
						this.SaveTextValue(elementValueGetter());
						return;
					}
					this.SaveTextValue(elementStringValue);
					return;
				case XmlSchemaContentType.Empty:
					this.SendValidationEvent(SR.Sch_InvalidTextInEmpty, string.Empty);
					return;
				case XmlSchemaContentType.ElementOnly:
				{
					string str = (elementValueGetter != null) ? elementValueGetter().ToString() : elementStringValue;
					if (!this._xmlCharType.IsOnlyWhitespace(str))
					{
						ArrayList arrayList = this._context.ElementDecl.ContentValidator.ExpectedParticles(this._context, false, this._schemaSet);
						if (arrayList == null || arrayList.Count == 0)
						{
							this.SendValidationEvent(SR.Sch_InvalidTextInElement, XmlSchemaValidator.BuildElementName(this._context.LocalName, this._context.Namespace));
							return;
						}
						this.SendValidationEvent(SR.Sch_InvalidTextInElementExpecting, new string[]
						{
							XmlSchemaValidator.BuildElementName(this._context.LocalName, this._context.Namespace),
							XmlSchemaValidator.PrintExpectedElements(arrayList, true)
						});
						return;
					}
					break;
				}
				case XmlSchemaContentType.Mixed:
					if (this._context.ElementDecl.DefaultValueTyped != null)
					{
						if (elementValueGetter != null)
						{
							this.SaveTextValue(elementValueGetter());
							return;
						}
						this.SaveTextValue(elementStringValue);
					}
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x060025D9 RID: 9689 RVA: 0x0012B103 File Offset: 0x00129D03
		public void ValidateWhitespace(string elementValue)
		{
			if (elementValue == null)
			{
				throw new ArgumentNullException("elementValue");
			}
			this.ValidateWhitespace(elementValue, null);
		}

		// Token: 0x060025DA RID: 9690 RVA: 0x0012B11B File Offset: 0x00129D1B
		public void ValidateWhitespace(XmlValueGetter elementValue)
		{
			if (elementValue == null)
			{
				throw new ArgumentNullException("elementValue");
			}
			this.ValidateWhitespace(null, elementValue);
		}

		// Token: 0x060025DB RID: 9691 RVA: 0x0012B134 File Offset: 0x00129D34
		private void ValidateWhitespace(string elementStringValue, XmlValueGetter elementValueGetter)
		{
			ValidatorState validatorState = (this._validationStack.Length > 1) ? ValidatorState.Whitespace : ValidatorState.TopLevelTextOrWS;
			this.CheckStateTransition(validatorState, XmlSchemaValidator.s_methodNames[(int)validatorState]);
			if (this._context.NeedValidateChildren)
			{
				if (this._context.IsNill)
				{
					this.SendValidationEvent(SR.Sch_ContentInNill, XmlSchemaValidator.QNameString(this._context.LocalName, this._context.Namespace));
				}
				switch (this._context.ElementDecl.ContentValidator.ContentType)
				{
				case XmlSchemaContentType.TextOnly:
					if (elementValueGetter != null)
					{
						this.SaveTextValue(elementValueGetter());
						return;
					}
					this.SaveTextValue(elementStringValue);
					return;
				case XmlSchemaContentType.Empty:
					this.SendValidationEvent(SR.Sch_InvalidWhitespaceInEmpty, string.Empty);
					return;
				case XmlSchemaContentType.ElementOnly:
					break;
				case XmlSchemaContentType.Mixed:
					if (this._context.ElementDecl.DefaultValueTyped != null)
					{
						if (elementValueGetter != null)
						{
							this.SaveTextValue(elementValueGetter());
							return;
						}
						this.SaveTextValue(elementStringValue);
					}
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x060025DC RID: 9692 RVA: 0x0012B224 File Offset: 0x00129E24
		[NullableContext(2)]
		public object ValidateEndElement(XmlSchemaInfo schemaInfo)
		{
			return this.InternalValidateEndElement(schemaInfo, null);
		}

		// Token: 0x060025DD RID: 9693 RVA: 0x0012B22E File Offset: 0x00129E2E
		[NullableContext(2)]
		public object ValidateEndElement(XmlSchemaInfo schemaInfo, [Nullable(1)] object typedValue)
		{
			if (typedValue == null)
			{
				throw new ArgumentNullException("typedValue");
			}
			if (this._textValue.Length > 0)
			{
				throw new InvalidOperationException(SR.Sch_InvalidEndElementCall);
			}
			return this.InternalValidateEndElement(schemaInfo, typedValue);
		}

		// Token: 0x060025DE RID: 9694 RVA: 0x0012B260 File Offset: 0x00129E60
		[NullableContext(2)]
		public void SkipToEndElement(XmlSchemaInfo schemaInfo)
		{
			if (this._validationStack.Length <= 1)
			{
				throw new InvalidOperationException(SR.Format(SR.Sch_InvalidEndElementMultiple, XmlSchemaValidator.s_methodNames[10]));
			}
			this.CheckStateTransition(ValidatorState.SkipToEndElement, XmlSchemaValidator.s_methodNames[10]);
			if (schemaInfo != null)
			{
				SchemaElementDecl elementDecl = this._context.ElementDecl;
				if (elementDecl != null)
				{
					schemaInfo.SchemaType = elementDecl.SchemaType;
					schemaInfo.SchemaElement = this.GetSchemaElement();
				}
				else
				{
					schemaInfo.SchemaType = null;
					schemaInfo.SchemaElement = null;
				}
				schemaInfo.MemberType = null;
				schemaInfo.IsNil = this._context.IsNill;
				schemaInfo.IsDefault = this._context.IsDefault;
				schemaInfo.Validity = this._context.Validity;
			}
			this._context.ValidationSkipped = true;
			this._currentState = ValidatorState.SkipToEndElement;
			this.Pop();
		}

		// Token: 0x060025DF RID: 9695 RVA: 0x0012B331 File Offset: 0x00129F31
		public void EndValidation()
		{
			if (this._validationStack.Length > 1)
			{
				throw new InvalidOperationException(SR.Sch_InvalidEndValidation);
			}
			this.CheckStateTransition(ValidatorState.Finish, XmlSchemaValidator.s_methodNames[11]);
			this.CheckForwardRefs();
		}

		// Token: 0x060025E0 RID: 9696 RVA: 0x0012B364 File Offset: 0x00129F64
		public XmlSchemaParticle[] GetExpectedParticles()
		{
			if (this._currentState != ValidatorState.Start && this._currentState != ValidatorState.TopLevelTextOrWS)
			{
				if (this._context.ElementDecl != null)
				{
					ArrayList arrayList = this._context.ElementDecl.ContentValidator.ExpectedParticles(this._context, false, this._schemaSet);
					if (arrayList != null)
					{
						return arrayList.ToArray(typeof(XmlSchemaParticle)) as XmlSchemaParticle[];
					}
				}
				return XmlSchemaValidator.s_emptyParticleArray;
			}
			if (this._partialValidationType == null)
			{
				ICollection values = this._schemaSet.GlobalElements.Values;
				ArrayList arrayList2 = new ArrayList(values.Count);
				foreach (object obj in values)
				{
					XmlSchemaElement p = (XmlSchemaElement)obj;
					ContentValidator.AddParticleToExpected(p, this._schemaSet, arrayList2, true);
				}
				return arrayList2.ToArray(typeof(XmlSchemaParticle)) as XmlSchemaParticle[];
			}
			XmlSchemaElement xmlSchemaElement = this._partialValidationType as XmlSchemaElement;
			if (xmlSchemaElement != null)
			{
				return new XmlSchemaParticle[]
				{
					xmlSchemaElement
				};
			}
			return XmlSchemaValidator.s_emptyParticleArray;
		}

		// Token: 0x060025E1 RID: 9697 RVA: 0x0012B488 File Offset: 0x0012A088
		public XmlSchemaAttribute[] GetExpectedAttributes()
		{
			if (this._currentState == ValidatorState.Element || this._currentState == ValidatorState.Attribute)
			{
				SchemaElementDecl elementDecl = this._context.ElementDecl;
				ArrayList arrayList = new ArrayList();
				if (elementDecl != null)
				{
					foreach (SchemaAttDef schemaAttDef in elementDecl.AttDefs.Values)
					{
						if (this._attPresence[schemaAttDef.Name] == null)
						{
							arrayList.Add(schemaAttDef.SchemaAttribute);
						}
					}
				}
				if (this._nsResolver.LookupPrefix(this._nsXsi) != null)
				{
					this.AddXsiAttributes(arrayList);
				}
				return arrayList.ToArray(typeof(XmlSchemaAttribute)) as XmlSchemaAttribute[];
			}
			if (this._currentState == ValidatorState.Start && this._partialValidationType != null)
			{
				XmlSchemaAttribute xmlSchemaAttribute = this._partialValidationType as XmlSchemaAttribute;
				if (xmlSchemaAttribute != null)
				{
					return new XmlSchemaAttribute[]
					{
						xmlSchemaAttribute
					};
				}
			}
			return XmlSchemaValidator.s_emptyAttributeArray;
		}

		// Token: 0x060025E2 RID: 9698 RVA: 0x0012B588 File Offset: 0x0012A188
		internal void GetUnspecifiedDefaultAttributes(ArrayList defaultAttributes, bool createNodeData)
		{
			this._currentState = ValidatorState.Attribute;
			SchemaElementDecl elementDecl = this._context.ElementDecl;
			if (elementDecl != null && elementDecl.HasDefaultAttribute)
			{
				for (int i = 0; i < elementDecl.DefaultAttDefs.Count; i++)
				{
					SchemaAttDef schemaAttDef = (SchemaAttDef)elementDecl.DefaultAttDefs[i];
					if (!this._attPresence.Contains(schemaAttDef.Name) && schemaAttDef.DefaultValueTyped != null)
					{
						string text = this._nameTable.Add(schemaAttDef.Name.Namespace);
						string text2 = string.Empty;
						if (text.Length > 0)
						{
							text2 = this.GetDefaultAttributePrefix(text);
							if (text2 == null || text2.Length == 0)
							{
								this.SendValidationEvent(SR.Sch_DefaultAttributeNotApplied, new string[]
								{
									schemaAttDef.Name.ToString(),
									XmlSchemaValidator.QNameString(this._context.LocalName, this._context.Namespace)
								});
								goto IL_242;
							}
						}
						XmlSchemaDatatype datatype = schemaAttDef.Datatype;
						if (createNodeData)
						{
							ValidatingReaderNodeData validatingReaderNodeData = new ValidatingReaderNodeData();
							validatingReaderNodeData.LocalName = this._nameTable.Add(schemaAttDef.Name.Name);
							validatingReaderNodeData.Namespace = text;
							validatingReaderNodeData.Prefix = this._nameTable.Add(text2);
							validatingReaderNodeData.NodeType = XmlNodeType.Attribute;
							AttributePSVIInfo attributePSVIInfo = new AttributePSVIInfo();
							XmlSchemaInfo attributeSchemaInfo = attributePSVIInfo.attributeSchemaInfo;
							if (schemaAttDef.Datatype.Variety == XmlSchemaDatatypeVariety.Union)
							{
								XsdSimpleValue xsdSimpleValue = schemaAttDef.DefaultValueTyped as XsdSimpleValue;
								attributeSchemaInfo.MemberType = xsdSimpleValue.XmlType;
								datatype = xsdSimpleValue.XmlType.Datatype;
								attributePSVIInfo.typedAttributeValue = xsdSimpleValue.TypedValue;
							}
							else
							{
								attributePSVIInfo.typedAttributeValue = schemaAttDef.DefaultValueTyped;
							}
							attributeSchemaInfo.IsDefault = true;
							attributeSchemaInfo.Validity = XmlSchemaValidity.Valid;
							attributeSchemaInfo.SchemaType = schemaAttDef.SchemaType;
							attributeSchemaInfo.SchemaAttribute = schemaAttDef.SchemaAttribute;
							validatingReaderNodeData.RawValue = attributeSchemaInfo.XmlType.ValueConverter.ToString(attributePSVIInfo.typedAttributeValue);
							validatingReaderNodeData.AttInfo = attributePSVIInfo;
							defaultAttributes.Add(validatingReaderNodeData);
						}
						else
						{
							defaultAttributes.Add(schemaAttDef.SchemaAttribute);
						}
						this.CheckTokenizedTypes(datatype, schemaAttDef.DefaultValueTyped, true);
						if (this.HasIdentityConstraints)
						{
							this.AttributeIdentityConstraints(schemaAttDef.Name.Name, schemaAttDef.Name.Namespace, schemaAttDef.DefaultValueTyped, schemaAttDef.DefaultValueRaw, datatype);
						}
					}
					IL_242:;
				}
			}
		}

		// Token: 0x17000BB0 RID: 2992
		// (get) Token: 0x060025E3 RID: 9699 RVA: 0x0012B7EC File Offset: 0x0012A3EC
		internal XmlSchemaSet SchemaSet
		{
			get
			{
				return this._schemaSet;
			}
		}

		// Token: 0x17000BB1 RID: 2993
		// (get) Token: 0x060025E4 RID: 9700 RVA: 0x0012B7F4 File Offset: 0x0012A3F4
		internal XmlSchemaValidationFlags ValidationFlags
		{
			get
			{
				return this._validationFlags;
			}
		}

		// Token: 0x17000BB2 RID: 2994
		// (get) Token: 0x060025E5 RID: 9701 RVA: 0x0012B7FC File Offset: 0x0012A3FC
		internal XmlSchemaContentType CurrentContentType
		{
			get
			{
				if (this._context.ElementDecl == null)
				{
					return XmlSchemaContentType.Empty;
				}
				return this._context.ElementDecl.ContentValidator.ContentType;
			}
		}

		// Token: 0x17000BB3 RID: 2995
		// (get) Token: 0x060025E6 RID: 9702 RVA: 0x0012B822 File Offset: 0x0012A422
		internal XmlSchemaContentProcessing CurrentProcessContents
		{
			get
			{
				return this._processContents;
			}
		}

		// Token: 0x060025E7 RID: 9703 RVA: 0x0012B82A File Offset: 0x0012A42A
		internal void SetDtdSchemaInfo(IDtdInfo dtdSchemaInfo)
		{
			this._dtdSchemaInfo = dtdSchemaInfo;
			this._checkEntity = true;
		}

		// Token: 0x17000BB4 RID: 2996
		// (get) Token: 0x060025E8 RID: 9704 RVA: 0x0012B83A File Offset: 0x0012A43A
		private bool StrictlyAssessed
		{
			get
			{
				return (this._processContents == XmlSchemaContentProcessing.Strict || this._processContents == XmlSchemaContentProcessing.Lax) && this._context.ElementDecl != null && !this._context.ValidationSkipped;
			}
		}

		// Token: 0x17000BB5 RID: 2997
		// (get) Token: 0x060025E9 RID: 9705 RVA: 0x0012B86B File Offset: 0x0012A46B
		private bool HasSchema
		{
			get
			{
				if (this._isRoot)
				{
					this._isRoot = false;
					if (!this._compiledSchemaInfo.Contains(this._context.Namespace))
					{
						this._rootHasSchema = false;
					}
				}
				return this._rootHasSchema;
			}
		}

		// Token: 0x060025EA RID: 9706 RVA: 0x0012B8A1 File Offset: 0x0012A4A1
		internal string GetConcatenatedValue()
		{
			return this._textValue.ToString();
		}

		// Token: 0x060025EB RID: 9707 RVA: 0x0012B8B0 File Offset: 0x0012A4B0
		private object InternalValidateEndElement(XmlSchemaInfo schemaInfo, object typedValue)
		{
			if (this._validationStack.Length <= 1)
			{
				throw new InvalidOperationException(SR.Format(SR.Sch_InvalidEndElementMultiple, XmlSchemaValidator.s_methodNames[9]));
			}
			this.CheckStateTransition(ValidatorState.EndElement, XmlSchemaValidator.s_methodNames[9]);
			SchemaElementDecl elementDecl = this._context.ElementDecl;
			XmlSchemaSimpleType xmlSchemaSimpleType = null;
			XmlSchemaType schemaType = null;
			XmlSchemaElement schemaElement = null;
			string text = string.Empty;
			if (elementDecl != null)
			{
				if (this._context.CheckRequiredAttribute && elementDecl.HasRequiredAttribute)
				{
					this.CheckRequiredAttributes(elementDecl);
				}
				if (!this._context.IsNill && this._context.NeedValidateChildren)
				{
					switch (elementDecl.ContentValidator.ContentType)
					{
					case XmlSchemaContentType.TextOnly:
						if (typedValue == null)
						{
							text = this._textValue.ToString();
							typedValue = this.ValidateAtomicValue(text, out xmlSchemaSimpleType);
						}
						else
						{
							typedValue = this.ValidateAtomicValue(typedValue, out xmlSchemaSimpleType);
						}
						break;
					case XmlSchemaContentType.ElementOnly:
						if (typedValue != null)
						{
							throw new InvalidOperationException(SR.Sch_InvalidEndElementCallTyped);
						}
						break;
					case XmlSchemaContentType.Mixed:
						if (elementDecl.DefaultValueTyped != null && typedValue == null)
						{
							text = this._textValue.ToString();
							typedValue = this.CheckMixedValueConstraint(text);
						}
						break;
					}
					if (!elementDecl.ContentValidator.CompleteValidation(this._context))
					{
						XmlSchemaValidator.CompleteValidationError(this._context, this._eventHandler, this._nsResolver, this._sourceUriString, this._positionInfo.LineNumber, this._positionInfo.LinePosition, this._schemaSet);
						this._context.Validity = XmlSchemaValidity.Invalid;
					}
				}
				if (this.HasIdentityConstraints)
				{
					XmlSchemaType xmlSchemaType = (xmlSchemaSimpleType == null) ? elementDecl.SchemaType : xmlSchemaSimpleType;
					this.EndElementIdentityConstraints(typedValue, text, xmlSchemaType.Datatype);
				}
				schemaType = elementDecl.SchemaType;
				schemaElement = this.GetSchemaElement();
			}
			if (schemaInfo != null)
			{
				schemaInfo.SchemaType = schemaType;
				schemaInfo.SchemaElement = schemaElement;
				schemaInfo.MemberType = xmlSchemaSimpleType;
				schemaInfo.IsNil = this._context.IsNill;
				schemaInfo.IsDefault = this._context.IsDefault;
				if (this._context.Validity == XmlSchemaValidity.NotKnown && this.StrictlyAssessed)
				{
					this._context.Validity = XmlSchemaValidity.Valid;
				}
				schemaInfo.Validity = this._context.Validity;
			}
			this.Pop();
			return typedValue;
		}

		// Token: 0x060025EC RID: 9708 RVA: 0x0012BAD0 File Offset: 0x0012A6D0
		private void ProcessSchemaLocations(string xsiSchemaLocation, string xsiNoNamespaceSchemaLocation)
		{
			bool flag = false;
			if (xsiNoNamespaceSchemaLocation != null)
			{
				flag = true;
				this.LoadSchema(string.Empty, xsiNoNamespaceSchemaLocation);
			}
			if (xsiSchemaLocation != null)
			{
				object obj;
				Exception ex = XmlSchemaValidator.s_dtStringArray.TryParseValue(xsiSchemaLocation, this._nameTable, this._nsResolver, out obj);
				if (ex != null)
				{
					this.SendValidationEvent(SR.Sch_InvalidValueDetailedAttribute, new string[]
					{
						"schemaLocation",
						xsiSchemaLocation,
						XmlSchemaValidator.s_dtStringArray.TypeCodeString,
						ex.Message
					}, ex);
					return;
				}
				string[] array = (string[])obj;
				flag = true;
				try
				{
					for (int i = 0; i < array.Length - 1; i += 2)
					{
						this.LoadSchema(array[i], array[i + 1]);
					}
				}
				catch (XmlSchemaException e)
				{
					this.SendValidationEvent(e);
				}
			}
			if (flag)
			{
				this.RecompileSchemaSet();
			}
		}

		// Token: 0x060025ED RID: 9709 RVA: 0x0012BB9C File Offset: 0x0012A79C
		private object ValidateElementContext(XmlQualifiedName elementName, out bool invalidElementInContext)
		{
			object obj = null;
			int num = 0;
			invalidElementInContext = false;
			if (this._context.NeedValidateChildren)
			{
				if (this._context.IsNill)
				{
					this.SendValidationEvent(SR.Sch_ContentInNill, XmlSchemaValidator.QNameString(this._context.LocalName, this._context.Namespace));
					return null;
				}
				ContentValidator contentValidator = this._context.ElementDecl.ContentValidator;
				if (contentValidator.ContentType == XmlSchemaContentType.Mixed && this._context.ElementDecl.Presence == SchemaDeclBase.Use.Fixed)
				{
					this.SendValidationEvent(SR.Sch_ElementInMixedWithFixed, XmlSchemaValidator.QNameString(this._context.LocalName, this._context.Namespace));
					return null;
				}
				XmlQualifiedName xmlQualifiedName = elementName;
				bool flag = false;
				for (;;)
				{
					obj = this._context.ElementDecl.ContentValidator.ValidateElement(xmlQualifiedName, this._context, out num);
					if (obj != null)
					{
						goto IL_115;
					}
					if (num == -2)
					{
						break;
					}
					flag = true;
					XmlSchemaElement substitutionGroupHead = this.GetSubstitutionGroupHead(xmlQualifiedName);
					if (substitutionGroupHead == null)
					{
						goto IL_115;
					}
					xmlQualifiedName = substitutionGroupHead.QualifiedName;
				}
				this.SendValidationEvent(SR.Sch_AllElement, elementName.ToString());
				invalidElementInContext = true;
				this._processContents = (this._context.ProcessContents = XmlSchemaContentProcessing.Skip);
				return null;
				IL_115:
				if (flag)
				{
					XmlSchemaElement xmlSchemaElement = obj as XmlSchemaElement;
					if (xmlSchemaElement == null)
					{
						obj = null;
					}
					else if (xmlSchemaElement.RefName.IsEmpty)
					{
						this.SendValidationEvent(SR.Sch_InvalidElementSubstitution, XmlSchemaValidator.BuildElementName(elementName), XmlSchemaValidator.BuildElementName(xmlSchemaElement.QualifiedName));
						invalidElementInContext = true;
						this._processContents = (this._context.ProcessContents = XmlSchemaContentProcessing.Skip);
					}
					else
					{
						obj = this._compiledSchemaInfo.GetElement(elementName);
						this._context.NeedValidateChildren = true;
					}
				}
				if (obj == null)
				{
					XmlSchemaValidator.ElementValidationError(elementName, this._context, this._eventHandler, this._nsResolver, this._sourceUriString, this._positionInfo.LineNumber, this._positionInfo.LinePosition, this._schemaSet);
					invalidElementInContext = true;
					this._processContents = (this._context.ProcessContents = XmlSchemaContentProcessing.Skip);
				}
			}
			return obj;
		}

		// Token: 0x060025EE RID: 9710 RVA: 0x0012BD8C File Offset: 0x0012A98C
		private XmlSchemaElement GetSubstitutionGroupHead(XmlQualifiedName member)
		{
			XmlSchemaElement element = this._compiledSchemaInfo.GetElement(member);
			if (element != null)
			{
				XmlQualifiedName substitutionGroup = element.SubstitutionGroup;
				if (!substitutionGroup.IsEmpty)
				{
					XmlSchemaElement element2 = this._compiledSchemaInfo.GetElement(substitutionGroup);
					if (element2 != null)
					{
						if ((element2.BlockResolved & XmlSchemaDerivationMethod.Substitution) != XmlSchemaDerivationMethod.Empty)
						{
							this.SendValidationEvent(SR.Sch_SubstitutionNotAllowed, new string[]
							{
								member.ToString(),
								substitutionGroup.ToString()
							});
							return null;
						}
						if (!XmlSchemaType.IsDerivedFrom(element.ElementSchemaType, element2.ElementSchemaType, element2.BlockResolved))
						{
							this.SendValidationEvent(SR.Sch_SubstitutionBlocked, new string[]
							{
								member.ToString(),
								substitutionGroup.ToString()
							});
							return null;
						}
						return element2;
					}
				}
			}
			return null;
		}

		// Token: 0x060025EF RID: 9711 RVA: 0x0012BE3C File Offset: 0x0012AA3C
		private object ValidateAtomicValue(string stringValue, out XmlSchemaSimpleType memberType)
		{
			object obj = null;
			memberType = null;
			if (!this._context.IsNill)
			{
				SchemaElementDecl elementDecl = this._context.ElementDecl;
				if (stringValue.Length == 0 && elementDecl.DefaultValueTyped != null)
				{
					SchemaElementDecl elementDeclBeforeXsi = this._context.ElementDeclBeforeXsi;
					if (elementDeclBeforeXsi != null && elementDeclBeforeXsi != elementDecl)
					{
						Exception ex = elementDecl.Datatype.TryParseValue(elementDecl.DefaultValueRaw, this._nameTable, this._nsResolver, out obj);
						if (ex != null)
						{
							this.SendValidationEvent(SR.Sch_InvalidElementDefaultValue, new string[]
							{
								elementDecl.DefaultValueRaw,
								XmlSchemaValidator.QNameString(this._context.LocalName, this._context.Namespace)
							});
						}
						else
						{
							this._context.IsDefault = true;
						}
					}
					else
					{
						this._context.IsDefault = true;
						obj = elementDecl.DefaultValueTyped;
					}
				}
				else
				{
					obj = this.CheckElementValue(stringValue);
				}
				XsdSimpleValue xsdSimpleValue = obj as XsdSimpleValue;
				XmlSchemaDatatype datatype = elementDecl.Datatype;
				if (xsdSimpleValue != null)
				{
					memberType = xsdSimpleValue.XmlType;
					obj = xsdSimpleValue.TypedValue;
					datatype = memberType.Datatype;
				}
				this.CheckTokenizedTypes(datatype, obj, false);
			}
			return obj;
		}

		// Token: 0x060025F0 RID: 9712 RVA: 0x0012BF54 File Offset: 0x0012AB54
		private object ValidateAtomicValue(object parsedValue, out XmlSchemaSimpleType memberType)
		{
			object obj = null;
			memberType = null;
			if (!this._context.IsNill)
			{
				SchemaElementDecl elementDecl = this._context.ElementDecl;
				SchemaDeclBase schemaDeclBase = elementDecl;
				XmlSchemaDatatype datatype = elementDecl.Datatype;
				Exception ex = datatype.TryParseValue(parsedValue, this._nameTable, this._nsResolver, out obj);
				if (ex != null)
				{
					string text = parsedValue as string;
					if (text == null)
					{
						text = XmlSchemaDatatype.ConcatenatedToString(parsedValue);
					}
					this.SendValidationEvent(SR.Sch_ElementValueDataTypeDetailed, new string[]
					{
						XmlSchemaValidator.QNameString(this._context.LocalName, this._context.Namespace),
						text,
						this.GetTypeName(schemaDeclBase),
						ex.Message
					}, ex);
					return null;
				}
				if (!schemaDeclBase.CheckValue(obj))
				{
					this.SendValidationEvent(SR.Sch_FixedElementValue, XmlSchemaValidator.QNameString(this._context.LocalName, this._context.Namespace));
				}
				if (datatype.Variety == XmlSchemaDatatypeVariety.Union)
				{
					XsdSimpleValue xsdSimpleValue = obj as XsdSimpleValue;
					memberType = xsdSimpleValue.XmlType;
					obj = xsdSimpleValue.TypedValue;
					datatype = memberType.Datatype;
				}
				this.CheckTokenizedTypes(datatype, obj, false);
			}
			return obj;
		}

		// Token: 0x060025F1 RID: 9713 RVA: 0x0012C06C File Offset: 0x0012AC6C
		private string GetTypeName(SchemaDeclBase decl)
		{
			string text = decl.SchemaType.QualifiedName.ToString();
			if (text.Length == 0)
			{
				text = decl.Datatype.TypeCodeString;
			}
			return text;
		}

		// Token: 0x060025F2 RID: 9714 RVA: 0x0012C0A0 File Offset: 0x0012ACA0
		private void SaveTextValue(object value)
		{
			string value2 = value.ToString();
			this._textValue.Append(value2);
		}

		// Token: 0x060025F3 RID: 9715 RVA: 0x0012C0C4 File Offset: 0x0012ACC4
		[MemberNotNull("_context")]
		private void Push(XmlQualifiedName elementName)
		{
			this._context = (ValidationState)this._validationStack.Push();
			if (this._context == null)
			{
				this._context = new ValidationState();
				this._validationStack.AddToTop(this._context);
			}
			this._context.LocalName = elementName.Name;
			this._context.Namespace = elementName.Namespace;
			this._context.HasMatched = false;
			this._context.IsNill = false;
			this._context.IsDefault = false;
			this._context.CheckRequiredAttribute = true;
			this._context.ValidationSkipped = false;
			this._context.Validity = XmlSchemaValidity.NotKnown;
			this._context.NeedValidateChildren = false;
			this._context.ProcessContents = this._processContents;
			this._context.ElementDeclBeforeXsi = null;
			this._context.Constr = null;
		}

		// Token: 0x060025F4 RID: 9716 RVA: 0x0012C1AC File Offset: 0x0012ADAC
		private void Pop()
		{
			ValidationState validationState = (ValidationState)this._validationStack.Pop();
			if (this._startIDConstraint == this._validationStack.Length)
			{
				this._startIDConstraint = -1;
			}
			this._context = (ValidationState)this._validationStack.Peek();
			if (validationState.Validity == XmlSchemaValidity.Invalid)
			{
				this._context.Validity = XmlSchemaValidity.Invalid;
			}
			if (validationState.ValidationSkipped)
			{
				this._context.ValidationSkipped = true;
			}
			this._processContents = this._context.ProcessContents;
		}

		// Token: 0x060025F5 RID: 9717 RVA: 0x0012C234 File Offset: 0x0012AE34
		private void AddXsiAttributes(ArrayList attList)
		{
			XmlSchemaValidator.BuildXsiAttributes();
			if (this._attPresence[XmlSchemaValidator.s_xsiTypeSO.QualifiedName] == null)
			{
				attList.Add(XmlSchemaValidator.s_xsiTypeSO);
			}
			if (this._attPresence[XmlSchemaValidator.s_xsiNilSO.QualifiedName] == null)
			{
				attList.Add(XmlSchemaValidator.s_xsiNilSO);
			}
			if (this._attPresence[XmlSchemaValidator.s_xsiSLSO.QualifiedName] == null)
			{
				attList.Add(XmlSchemaValidator.s_xsiSLSO);
			}
			if (this._attPresence[XmlSchemaValidator.s_xsiNoNsSLSO.QualifiedName] == null)
			{
				attList.Add(XmlSchemaValidator.s_xsiNoNsSLSO);
			}
		}

		// Token: 0x060025F6 RID: 9718 RVA: 0x0012C2D4 File Offset: 0x0012AED4
		private SchemaElementDecl FastGetElementDecl(XmlQualifiedName elementName, object particle)
		{
			SchemaElementDecl schemaElementDecl = null;
			if (particle != null)
			{
				XmlSchemaElement xmlSchemaElement = particle as XmlSchemaElement;
				if (xmlSchemaElement != null)
				{
					schemaElementDecl = xmlSchemaElement.ElementDecl;
				}
				else
				{
					XmlSchemaAny xmlSchemaAny = (XmlSchemaAny)particle;
					this._processContents = xmlSchemaAny.ProcessContentsCorrect;
				}
			}
			if (schemaElementDecl == null && this._processContents != XmlSchemaContentProcessing.Skip)
			{
				if (this._isRoot && this._partialValidationType != null)
				{
					if (this._partialValidationType is XmlSchemaElement)
					{
						XmlSchemaElement xmlSchemaElement2 = (XmlSchemaElement)this._partialValidationType;
						if (elementName.Equals(xmlSchemaElement2.QualifiedName))
						{
							schemaElementDecl = xmlSchemaElement2.ElementDecl;
						}
						else
						{
							this.SendValidationEvent(SR.Sch_SchemaElementNameMismatch, elementName.ToString(), xmlSchemaElement2.QualifiedName.ToString());
						}
					}
					else if (this._partialValidationType is XmlSchemaType)
					{
						XmlSchemaType xmlSchemaType = (XmlSchemaType)this._partialValidationType;
						schemaElementDecl = xmlSchemaType.ElementDecl;
					}
					else
					{
						this.SendValidationEvent(SR.Sch_ValidateElementInvalidCall, string.Empty);
					}
				}
				else
				{
					schemaElementDecl = this._compiledSchemaInfo.GetElementDecl(elementName);
				}
			}
			return schemaElementDecl;
		}

		// Token: 0x060025F7 RID: 9719 RVA: 0x0012C3C8 File Offset: 0x0012AFC8
		private SchemaElementDecl CheckXsiTypeAndNil(SchemaElementDecl elementDecl, string xsiType, string xsiNil, ref bool declFound)
		{
			XmlQualifiedName xmlQualifiedName = XmlQualifiedName.Empty;
			if (xsiType != null)
			{
				object obj = null;
				Exception ex = XmlSchemaValidator.s_dtQName.TryParseValue(xsiType, this._nameTable, this._nsResolver, out obj);
				if (ex != null)
				{
					this.SendValidationEvent(SR.Sch_InvalidValueDetailedAttribute, new string[]
					{
						"type",
						xsiType,
						XmlSchemaValidator.s_dtQName.TypeCodeString,
						ex.Message
					}, ex);
				}
				else
				{
					xmlQualifiedName = (obj as XmlQualifiedName);
				}
			}
			if (elementDecl != null)
			{
				if (elementDecl.IsNillable)
				{
					if (xsiNil != null)
					{
						this._context.IsNill = XmlConvert.ToBoolean(xsiNil);
						if (this._context.IsNill && elementDecl.Presence == SchemaDeclBase.Use.Fixed)
						{
							this.SendValidationEvent(SR.Sch_XsiNilAndFixed);
						}
					}
				}
				else if (xsiNil != null)
				{
					this.SendValidationEvent(SR.Sch_InvalidXsiNill);
				}
			}
			if (xmlQualifiedName.IsEmpty)
			{
				if (elementDecl != null && elementDecl.IsAbstract)
				{
					this.SendValidationEvent(SR.Sch_AbstractElement, XmlSchemaValidator.QNameString(this._context.LocalName, this._context.Namespace));
					elementDecl = null;
				}
			}
			else
			{
				SchemaElementDecl schemaElementDecl = this._compiledSchemaInfo.GetTypeDecl(xmlQualifiedName);
				XmlSeverityType severity = XmlSeverityType.Warning;
				if (this.HasSchema && this._processContents == XmlSchemaContentProcessing.Strict)
				{
					severity = XmlSeverityType.Error;
				}
				if (schemaElementDecl == null && xmlQualifiedName.Namespace == this._nsXs)
				{
					XmlSchemaType xmlSchemaType = DatatypeImplementation.GetSimpleTypeFromXsdType(xmlQualifiedName);
					if (xmlSchemaType == null)
					{
						xmlSchemaType = XmlSchemaType.GetBuiltInComplexType(xmlQualifiedName);
					}
					if (xmlSchemaType != null)
					{
						schemaElementDecl = xmlSchemaType.ElementDecl;
					}
				}
				if (schemaElementDecl == null)
				{
					this.SendValidationEvent(SR.Sch_XsiTypeNotFound, xmlQualifiedName.ToString(), severity);
					elementDecl = null;
				}
				else
				{
					declFound = true;
					if (schemaElementDecl.IsAbstract)
					{
						this.SendValidationEvent(SR.Sch_XsiTypeAbstract, xmlQualifiedName.ToString(), severity);
						elementDecl = null;
					}
					else if (elementDecl != null && !XmlSchemaType.IsDerivedFrom(schemaElementDecl.SchemaType, elementDecl.SchemaType, elementDecl.Block))
					{
						this.SendValidationEvent(SR.Sch_XsiTypeBlockedEx, new string[]
						{
							xmlQualifiedName.ToString(),
							XmlSchemaValidator.QNameString(this._context.LocalName, this._context.Namespace)
						});
						elementDecl = null;
					}
					else
					{
						if (elementDecl != null)
						{
							schemaElementDecl = schemaElementDecl.Clone();
							schemaElementDecl.Constraints = elementDecl.Constraints;
							schemaElementDecl.DefaultValueRaw = elementDecl.DefaultValueRaw;
							schemaElementDecl.DefaultValueTyped = elementDecl.DefaultValueTyped;
							schemaElementDecl.Block = elementDecl.Block;
						}
						this._context.ElementDeclBeforeXsi = elementDecl;
						elementDecl = schemaElementDecl;
					}
				}
			}
			return elementDecl;
		}

		// Token: 0x060025F8 RID: 9720 RVA: 0x0012C614 File Offset: 0x0012B214
		private void ThrowDeclNotFoundWarningOrError(bool declFound)
		{
			if (declFound)
			{
				this._processContents = (this._context.ProcessContents = XmlSchemaContentProcessing.Skip);
				this._context.NeedValidateChildren = false;
				return;
			}
			if (this.HasSchema && this._processContents == XmlSchemaContentProcessing.Strict)
			{
				this._processContents = (this._context.ProcessContents = XmlSchemaContentProcessing.Skip);
				this._context.NeedValidateChildren = false;
				this.SendValidationEvent(SR.Sch_UndeclaredElement, XmlSchemaValidator.QNameString(this._context.LocalName, this._context.Namespace));
				return;
			}
			this.SendValidationEvent(SR.Sch_NoElementSchemaFound, XmlSchemaValidator.QNameString(this._context.LocalName, this._context.Namespace), XmlSeverityType.Warning);
		}

		// Token: 0x060025F9 RID: 9721 RVA: 0x0012C6C6 File Offset: 0x0012B2C6
		private void CheckElementProperties()
		{
			if (this._context.ElementDecl.IsAbstract)
			{
				this.SendValidationEvent(SR.Sch_AbstractElement, XmlSchemaValidator.QNameString(this._context.LocalName, this._context.Namespace));
			}
		}

		// Token: 0x060025FA RID: 9722 RVA: 0x0012C700 File Offset: 0x0012B300
		private void ValidateStartElementIdentityConstraints()
		{
			if (this.ProcessIdentityConstraints && this._context.ElementDecl.Constraints != null)
			{
				this.AddIdentityConstraints();
			}
			if (this.HasIdentityConstraints)
			{
				this.ElementIdentityConstraints();
			}
		}

		// Token: 0x060025FB RID: 9723 RVA: 0x0012C730 File Offset: 0x0012B330
		private SchemaAttDef CheckIsXmlAttribute(XmlQualifiedName attQName)
		{
			SchemaAttDef result = null;
			if (Ref.Equal(attQName.Namespace, this._nsXml) && (this._validationFlags & XmlSchemaValidationFlags.AllowXmlAttributes) != XmlSchemaValidationFlags.None)
			{
				if (!this._compiledSchemaInfo.Contains(this._nsXml))
				{
					this.AddXmlNamespaceSchema();
				}
				this._compiledSchemaInfo.AttributeDecls.TryGetValue(attQName, out result);
			}
			return result;
		}

		// Token: 0x060025FC RID: 9724 RVA: 0x0012C78C File Offset: 0x0012B38C
		private void AddXmlNamespaceSchema()
		{
			XmlSchemaSet xmlSchemaSet = new XmlSchemaSet();
			xmlSchemaSet.Add(Preprocessor.GetBuildInSchema());
			xmlSchemaSet.Compile();
			this._schemaSet.Add(xmlSchemaSet);
			this.RecompileSchemaSet();
		}

		// Token: 0x060025FD RID: 9725 RVA: 0x0012C7C4 File Offset: 0x0012B3C4
		internal object CheckMixedValueConstraint(string elementValue)
		{
			SchemaElementDecl elementDecl = this._context.ElementDecl;
			if (this._context.IsNill)
			{
				return null;
			}
			if (elementValue.Length == 0)
			{
				this._context.IsDefault = true;
				return elementDecl.DefaultValueTyped;
			}
			SchemaDeclBase schemaDeclBase = elementDecl;
			if (schemaDeclBase.Presence == SchemaDeclBase.Use.Fixed && !elementValue.Equals(elementDecl.DefaultValueRaw))
			{
				this.SendValidationEvent(SR.Sch_FixedElementValue, elementDecl.Name.ToString());
			}
			return elementValue;
		}

		// Token: 0x060025FE RID: 9726 RVA: 0x0012C838 File Offset: 0x0012B438
		private void LoadSchema(string uri, string url)
		{
			XmlReader xmlReader = null;
			try
			{
				Uri uri2 = this._xmlResolver.ResolveUri(this._sourceUri, url);
				Stream input = (Stream)this._xmlResolver.GetEntity(uri2, null, null);
				XmlReaderSettings readerSettings = this._schemaSet.ReaderSettings;
				readerSettings.CloseInput = true;
				readerSettings.XmlResolver = this._xmlResolver;
				xmlReader = XmlReader.Create(input, readerSettings, uri2.ToString());
				this._schemaSet.Add(uri, xmlReader, this._validatedNamespaces);
				while (xmlReader.Read())
				{
				}
			}
			catch (XmlSchemaException ex)
			{
				this.SendValidationEvent(SR.Sch_CannotLoadSchema, new string[]
				{
					uri,
					ex.Message
				}, ex);
			}
			catch (Exception ex2)
			{
				this.SendValidationEvent(SR.Sch_CannotLoadSchema, new string[]
				{
					uri,
					ex2.Message
				}, ex2, XmlSeverityType.Warning);
			}
			finally
			{
				if (xmlReader != null)
				{
					xmlReader.Close();
				}
			}
		}

		// Token: 0x060025FF RID: 9727 RVA: 0x0012C938 File Offset: 0x0012B538
		[MemberNotNull("_compiledSchemaInfo")]
		internal void RecompileSchemaSet()
		{
			if (!this._schemaSet.IsCompiled)
			{
				try
				{
					this._schemaSet.Compile();
				}
				catch (XmlSchemaException e)
				{
					this.SendValidationEvent(e);
				}
			}
			this._compiledSchemaInfo = this._schemaSet.CompiledInfo;
		}

		// Token: 0x06002600 RID: 9728 RVA: 0x0012C98C File Offset: 0x0012B58C
		private void ProcessTokenizedType(XmlTokenizedType ttype, string name, bool attrValue)
		{
			switch (ttype)
			{
			case XmlTokenizedType.ID:
				if (this.ProcessIdentityConstraints)
				{
					if (this.FindId(name) != null)
					{
						if (attrValue)
						{
							this._attrValid = false;
						}
						this.SendValidationEvent(SR.Sch_DupId, name);
						return;
					}
					if (this._IDs == null)
					{
						this._IDs = new Hashtable();
					}
					this._IDs.Add(name, this._context.LocalName);
					return;
				}
				break;
			case XmlTokenizedType.IDREF:
				if (this.ProcessIdentityConstraints && this.FindId(name) == null)
				{
					this._idRefListHead = new IdRefNode(this._idRefListHead, name, this._positionInfo.LineNumber, this._positionInfo.LinePosition);
					return;
				}
				break;
			case XmlTokenizedType.IDREFS:
				break;
			case XmlTokenizedType.ENTITY:
				this.ProcessEntity(name);
				break;
			default:
				return;
			}
		}

		// Token: 0x06002601 RID: 9729 RVA: 0x0012CA4C File Offset: 0x0012B64C
		private object CheckAttributeValue(object value, SchemaAttDef attdef)
		{
			object obj = null;
			XmlSchemaDatatype datatype = attdef.Datatype;
			string text = value as string;
			Exception ex;
			if (text != null)
			{
				ex = datatype.TryParseValue(text, this._nameTable, this._nsResolver, out obj);
				if (ex != null)
				{
					goto IL_78;
				}
			}
			else
			{
				ex = datatype.TryParseValue(value, this._nameTable, this._nsResolver, out obj);
				if (ex != null)
				{
					goto IL_78;
				}
			}
			if (!attdef.CheckValue(obj))
			{
				this._attrValid = false;
				this.SendValidationEvent(SR.Sch_FixedAttributeValue, attdef.Name.ToString());
			}
			return obj;
			IL_78:
			this._attrValid = false;
			if (text == null)
			{
				text = XmlSchemaDatatype.ConcatenatedToString(value);
			}
			this.SendValidationEvent(SR.Sch_AttributeValueDataTypeDetailed, new string[]
			{
				attdef.Name.ToString(),
				text,
				this.GetTypeName(attdef),
				ex.Message
			}, ex);
			return null;
		}

		// Token: 0x06002602 RID: 9730 RVA: 0x0012CB1C File Offset: 0x0012B71C
		private object CheckElementValue(string stringValue)
		{
			object obj = null;
			SchemaDeclBase elementDecl = this._context.ElementDecl;
			XmlSchemaDatatype datatype = elementDecl.Datatype;
			Exception ex = datatype.TryParseValue(stringValue, this._nameTable, this._nsResolver, out obj);
			if (ex != null)
			{
				this.SendValidationEvent(SR.Sch_ElementValueDataTypeDetailed, new string[]
				{
					XmlSchemaValidator.QNameString(this._context.LocalName, this._context.Namespace),
					stringValue,
					this.GetTypeName(elementDecl),
					ex.Message
				}, ex);
				return null;
			}
			if (!elementDecl.CheckValue(obj))
			{
				this.SendValidationEvent(SR.Sch_FixedElementValue, XmlSchemaValidator.QNameString(this._context.LocalName, this._context.Namespace));
			}
			return obj;
		}

		// Token: 0x06002603 RID: 9731 RVA: 0x0012CBD0 File Offset: 0x0012B7D0
		private void CheckTokenizedTypes(XmlSchemaDatatype dtype, object typedValue, bool attrValue)
		{
			if (typedValue == null)
			{
				return;
			}
			XmlTokenizedType tokenizedType = dtype.TokenizedType;
			if (tokenizedType == XmlTokenizedType.ENTITY || tokenizedType == XmlTokenizedType.ID || tokenizedType == XmlTokenizedType.IDREF)
			{
				if (dtype.Variety == XmlSchemaDatatypeVariety.List)
				{
					string[] array = (string[])typedValue;
					for (int i = 0; i < array.Length; i++)
					{
						this.ProcessTokenizedType(dtype.TokenizedType, array[i], attrValue);
					}
					return;
				}
				this.ProcessTokenizedType(dtype.TokenizedType, (string)typedValue, attrValue);
			}
		}

		// Token: 0x06002604 RID: 9732 RVA: 0x0012CC36 File Offset: 0x0012B836
		private object FindId(string name)
		{
			if (this._IDs != null)
			{
				return this._IDs[name];
			}
			return null;
		}

		// Token: 0x06002605 RID: 9733 RVA: 0x0012CC50 File Offset: 0x0012B850
		private void CheckForwardRefs()
		{
			IdRefNode next;
			for (IdRefNode idRefNode = this._idRefListHead; idRefNode != null; idRefNode = next)
			{
				if (this.FindId(idRefNode.Id) == null)
				{
					this.SendValidationEvent(new XmlSchemaValidationException(SR.Sch_UndeclaredId, idRefNode.Id, this._sourceUriString, idRefNode.LineNo, idRefNode.LinePos), XmlSeverityType.Error);
				}
				next = idRefNode.Next;
				idRefNode.Next = null;
			}
			this._idRefListHead = null;
		}

		// Token: 0x17000BB6 RID: 2998
		// (get) Token: 0x06002606 RID: 9734 RVA: 0x0012CCB7 File Offset: 0x0012B8B7
		private bool HasIdentityConstraints
		{
			get
			{
				return this.ProcessIdentityConstraints && this._startIDConstraint != -1;
			}
		}

		// Token: 0x17000BB7 RID: 2999
		// (get) Token: 0x06002607 RID: 9735 RVA: 0x0012CCCF File Offset: 0x0012B8CF
		internal bool ProcessIdentityConstraints
		{
			get
			{
				return (this._validationFlags & XmlSchemaValidationFlags.ProcessIdentityConstraints) > XmlSchemaValidationFlags.None;
			}
		}

		// Token: 0x17000BB8 RID: 3000
		// (get) Token: 0x06002608 RID: 9736 RVA: 0x0012CCDC File Offset: 0x0012B8DC
		internal bool ReportValidationWarnings
		{
			get
			{
				return (this._validationFlags & XmlSchemaValidationFlags.ReportValidationWarnings) > XmlSchemaValidationFlags.None;
			}
		}

		// Token: 0x17000BB9 RID: 3001
		// (get) Token: 0x06002609 RID: 9737 RVA: 0x0012CCE9 File Offset: 0x0012B8E9
		internal bool ProcessSchemaHints
		{
			get
			{
				return (this._validationFlags & XmlSchemaValidationFlags.ProcessInlineSchema) != XmlSchemaValidationFlags.None || (this._validationFlags & XmlSchemaValidationFlags.ProcessSchemaLocation) > XmlSchemaValidationFlags.None;
			}
		}

		// Token: 0x0600260A RID: 9738 RVA: 0x0012CD04 File Offset: 0x0012B904
		private void CheckStateTransition(ValidatorState toState, string methodName)
		{
			if (XmlSchemaValidator.ValidStates[(int)this._currentState, (int)toState])
			{
				this._currentState = toState;
				return;
			}
			object[] args;
			if (this._currentState == ValidatorState.None)
			{
				string sch_InvalidStartTransition = SR.Sch_InvalidStartTransition;
				args = new string[]
				{
					methodName,
					XmlSchemaValidator.s_methodNames[1]
				};
				throw new InvalidOperationException(SR.Format(sch_InvalidStartTransition, args));
			}
			string sch_InvalidStateTransition = SR.Sch_InvalidStateTransition;
			args = new string[]
			{
				XmlSchemaValidator.s_methodNames[(int)this._currentState],
				methodName
			};
			throw new InvalidOperationException(SR.Format(sch_InvalidStateTransition, args));
		}

		// Token: 0x0600260B RID: 9739 RVA: 0x0012CD84 File Offset: 0x0012B984
		private void ClearPSVI()
		{
			if (this._textValue != null)
			{
				this._textValue.Length = 0;
			}
			this._attPresence.Clear();
			this._wildID = null;
		}

		// Token: 0x0600260C RID: 9740 RVA: 0x0012CDAC File Offset: 0x0012B9AC
		private void CheckRequiredAttributes(SchemaElementDecl currentElementDecl)
		{
			Dictionary<XmlQualifiedName, SchemaAttDef> attDefs = currentElementDecl.AttDefs;
			foreach (SchemaAttDef schemaAttDef in attDefs.Values)
			{
				if (this._attPresence[schemaAttDef.Name] == null && (schemaAttDef.Presence == SchemaDeclBase.Use.Required || schemaAttDef.Presence == SchemaDeclBase.Use.RequiredFixed))
				{
					this.SendValidationEvent(SR.Sch_MissRequiredAttribute, schemaAttDef.Name.ToString());
				}
			}
		}

		// Token: 0x0600260D RID: 9741 RVA: 0x0012CE3C File Offset: 0x0012BA3C
		private XmlSchemaElement GetSchemaElement()
		{
			SchemaElementDecl elementDeclBeforeXsi = this._context.ElementDeclBeforeXsi;
			SchemaElementDecl elementDecl = this._context.ElementDecl;
			if (elementDeclBeforeXsi != null && elementDeclBeforeXsi.SchemaElement != null)
			{
				XmlSchemaElement xmlSchemaElement = (XmlSchemaElement)elementDeclBeforeXsi.SchemaElement.Clone(null);
				xmlSchemaElement.SchemaTypeName = XmlQualifiedName.Empty;
				xmlSchemaElement.SchemaType = elementDecl.SchemaType;
				xmlSchemaElement.SetElementType(elementDecl.SchemaType);
				xmlSchemaElement.ElementDecl = elementDecl;
				return xmlSchemaElement;
			}
			return elementDecl.SchemaElement;
		}

		// Token: 0x0600260E RID: 9742 RVA: 0x0012CEB0 File Offset: 0x0012BAB0
		internal string GetDefaultAttributePrefix(string attributeNS)
		{
			IDictionary<string, string> namespacesInScope = this._nsResolver.GetNamespacesInScope(XmlNamespaceScope.All);
			string text = null;
			foreach (KeyValuePair<string, string> keyValuePair in namespacesInScope)
			{
				string strA = this._nameTable.Add(keyValuePair.Value);
				if (Ref.Equal(strA, attributeNS))
				{
					text = keyValuePair.Key;
					if (text.Length != 0)
					{
						return text;
					}
				}
			}
			return text;
		}

		// Token: 0x0600260F RID: 9743 RVA: 0x0012CF38 File Offset: 0x0012BB38
		private void AddIdentityConstraints()
		{
			SchemaElementDecl elementDecl = this._context.ElementDecl;
			this._context.Constr = new ConstraintStruct[elementDecl.Constraints.Length];
			int num = 0;
			for (int i = 0; i < elementDecl.Constraints.Length; i++)
			{
				this._context.Constr[num++] = new ConstraintStruct(elementDecl.Constraints[i]);
			}
			for (int j = 0; j < this._context.Constr.Length; j++)
			{
				if (this._context.Constr[j].constraint.Role == CompiledIdentityConstraint.ConstraintRole.Keyref)
				{
					bool flag = false;
					for (int k = this._validationStack.Length - 1; k >= ((this._startIDConstraint >= 0) ? this._startIDConstraint : (this._validationStack.Length - 1)); k--)
					{
						if (((ValidationState)this._validationStack[k]).Constr != null)
						{
							ConstraintStruct[] constr = ((ValidationState)this._validationStack[k]).Constr;
							for (int l = 0; l < constr.Length; l++)
							{
								if (constr[l].constraint.name == this._context.Constr[j].constraint.refer)
								{
									flag = true;
									if (constr[l].keyrefTable == null)
									{
										constr[l].keyrefTable = new Hashtable();
									}
									this._context.Constr[j].qualifiedTable = constr[l].keyrefTable;
									break;
								}
							}
							if (flag)
							{
								break;
							}
						}
					}
					if (!flag)
					{
						this.SendValidationEvent(SR.Sch_RefNotInScope, XmlSchemaValidator.QNameString(this._context.LocalName, this._context.Namespace));
					}
				}
			}
			if (this._startIDConstraint == -1)
			{
				this._startIDConstraint = this._validationStack.Length - 1;
			}
		}

		// Token: 0x06002610 RID: 9744 RVA: 0x0012D114 File Offset: 0x0012BD14
		private void ElementIdentityConstraints()
		{
			SchemaElementDecl elementDecl = this._context.ElementDecl;
			string localName = this._context.LocalName;
			string @namespace = this._context.Namespace;
			for (int i = this._startIDConstraint; i < this._validationStack.Length; i++)
			{
				if (((ValidationState)this._validationStack[i]).Constr != null)
				{
					ConstraintStruct[] constr = ((ValidationState)this._validationStack[i]).Constr;
					for (int j = 0; j < constr.Length; j++)
					{
						if (constr[j].axisSelector.MoveToStartElement(localName, @namespace))
						{
							constr[j].axisSelector.PushKS(this._positionInfo.LineNumber, this._positionInfo.LinePosition);
						}
						for (int k = 0; k < constr[j].axisFields.Count; k++)
						{
							LocatedActiveAxis locatedActiveAxis = (LocatedActiveAxis)constr[j].axisFields[k];
							if (locatedActiveAxis.MoveToStartElement(localName, @namespace) && elementDecl != null)
							{
								if (elementDecl.Datatype == null || elementDecl.ContentValidator.ContentType == XmlSchemaContentType.Mixed)
								{
									this.SendValidationEvent(SR.Sch_FieldSimpleTypeExpected, localName);
								}
								else
								{
									locatedActiveAxis.isMatched = true;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06002611 RID: 9745 RVA: 0x0012D25C File Offset: 0x0012BE5C
		private void AttributeIdentityConstraints(string name, string ns, object obj, string sobj, XmlSchemaDatatype datatype)
		{
			for (int i = this._startIDConstraint; i < this._validationStack.Length; i++)
			{
				if (((ValidationState)this._validationStack[i]).Constr != null)
				{
					ConstraintStruct[] constr = ((ValidationState)this._validationStack[i]).Constr;
					for (int j = 0; j < constr.Length; j++)
					{
						for (int k = 0; k < constr[j].axisFields.Count; k++)
						{
							LocatedActiveAxis locatedActiveAxis = (LocatedActiveAxis)constr[j].axisFields[k];
							if (locatedActiveAxis.MoveToAttribute(name, ns))
							{
								if (locatedActiveAxis.Ks[locatedActiveAxis.Column] != null)
								{
									this.SendValidationEvent(SR.Sch_FieldSingleValueExpected, name);
								}
								else
								{
									locatedActiveAxis.Ks[locatedActiveAxis.Column] = new TypedObject(obj, sobj, datatype);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06002612 RID: 9746 RVA: 0x0012D348 File Offset: 0x0012BF48
		private void EndElementIdentityConstraints(object typedValue, string stringValue, XmlSchemaDatatype datatype)
		{
			string localName = this._context.LocalName;
			string @namespace = this._context.Namespace;
			for (int i = this._validationStack.Length - 1; i >= this._startIDConstraint; i--)
			{
				if (((ValidationState)this._validationStack[i]).Constr != null)
				{
					ConstraintStruct[] constr = ((ValidationState)this._validationStack[i]).Constr;
					for (int j = 0; j < constr.Length; j++)
					{
						for (int k = 0; k < constr[j].axisFields.Count; k++)
						{
							LocatedActiveAxis locatedActiveAxis = (LocatedActiveAxis)constr[j].axisFields[k];
							if (locatedActiveAxis.isMatched)
							{
								locatedActiveAxis.isMatched = false;
								if (locatedActiveAxis.Ks[locatedActiveAxis.Column] != null)
								{
									this.SendValidationEvent(SR.Sch_FieldSingleValueExpected, localName);
								}
								else if (LocalAppContextSwitches.IgnoreEmptyKeySequences)
								{
									if (typedValue != null && stringValue.Length != 0)
									{
										locatedActiveAxis.Ks[locatedActiveAxis.Column] = new TypedObject(typedValue, stringValue, datatype);
									}
								}
								else if (typedValue != null)
								{
									locatedActiveAxis.Ks[locatedActiveAxis.Column] = new TypedObject(typedValue, stringValue, datatype);
								}
							}
							locatedActiveAxis.EndElement(localName, @namespace);
						}
						if (constr[j].axisSelector.EndElement(localName, @namespace))
						{
							KeySequence keySequence = constr[j].axisSelector.PopKS();
							switch (constr[j].constraint.Role)
							{
							case CompiledIdentityConstraint.ConstraintRole.Unique:
								if (keySequence.IsQualified())
								{
									if (constr[j].qualifiedTable.Contains(keySequence))
									{
										this.SendValidationEvent(new XmlSchemaValidationException(SR.Sch_DuplicateKey, new string[]
										{
											keySequence.ToString(),
											constr[j].constraint.name.ToString()
										}, this._sourceUriString, keySequence.PosLine, keySequence.PosCol));
									}
									else
									{
										constr[j].qualifiedTable.Add(keySequence, keySequence);
									}
								}
								break;
							case CompiledIdentityConstraint.ConstraintRole.Key:
								if (!keySequence.IsQualified())
								{
									this.SendValidationEvent(new XmlSchemaValidationException(SR.Sch_MissingKey, constr[j].constraint.name.ToString(), this._sourceUriString, keySequence.PosLine, keySequence.PosCol));
								}
								else if (constr[j].qualifiedTable.Contains(keySequence))
								{
									this.SendValidationEvent(new XmlSchemaValidationException(SR.Sch_DuplicateKey, new string[]
									{
										keySequence.ToString(),
										constr[j].constraint.name.ToString()
									}, this._sourceUriString, keySequence.PosLine, keySequence.PosCol));
								}
								else
								{
									constr[j].qualifiedTable.Add(keySequence, keySequence);
								}
								break;
							case CompiledIdentityConstraint.ConstraintRole.Keyref:
								if (constr[j].qualifiedTable != null && keySequence.IsQualified() && !constr[j].qualifiedTable.Contains(keySequence))
								{
									constr[j].qualifiedTable.Add(keySequence, keySequence);
								}
								break;
							}
						}
					}
				}
			}
			ConstraintStruct[] constr2 = ((ValidationState)this._validationStack[this._validationStack.Length - 1]).Constr;
			if (constr2 != null)
			{
				for (int l = 0; l < constr2.Length; l++)
				{
					if (constr2[l].constraint.Role != CompiledIdentityConstraint.ConstraintRole.Keyref && constr2[l].keyrefTable != null)
					{
						foreach (object obj in constr2[l].keyrefTable.Keys)
						{
							KeySequence keySequence2 = (KeySequence)obj;
							if (!constr2[l].qualifiedTable.Contains(keySequence2))
							{
								this.SendValidationEvent(new XmlSchemaValidationException(SR.Sch_UnresolvedKeyref, new string[]
								{
									keySequence2.ToString(),
									constr2[l].constraint.name.ToString()
								}, this._sourceUriString, keySequence2.PosLine, keySequence2.PosCol));
							}
						}
					}
				}
			}
		}

		// Token: 0x06002613 RID: 9747 RVA: 0x0012D784 File Offset: 0x0012C384
		private static void BuildXsiAttributes()
		{
			if (XmlSchemaValidator.s_xsiTypeSO == null)
			{
				XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
				xmlSchemaAttribute.Name = "type";
				xmlSchemaAttribute.SetQualifiedName(new XmlQualifiedName("type", "http://www.w3.org/2001/XMLSchema-instance"));
				xmlSchemaAttribute.SetAttributeType(XmlSchemaType.GetBuiltInSimpleType(XmlTypeCode.QName));
				Interlocked.CompareExchange<XmlSchemaAttribute>(ref XmlSchemaValidator.s_xsiTypeSO, xmlSchemaAttribute, null);
			}
			if (XmlSchemaValidator.s_xsiNilSO == null)
			{
				XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
				xmlSchemaAttribute2.Name = "nil";
				xmlSchemaAttribute2.SetQualifiedName(new XmlQualifiedName("nil", "http://www.w3.org/2001/XMLSchema-instance"));
				xmlSchemaAttribute2.SetAttributeType(XmlSchemaType.GetBuiltInSimpleType(XmlTypeCode.Boolean));
				Interlocked.CompareExchange<XmlSchemaAttribute>(ref XmlSchemaValidator.s_xsiNilSO, xmlSchemaAttribute2, null);
			}
			if (XmlSchemaValidator.s_xsiSLSO == null)
			{
				XmlSchemaSimpleType builtInSimpleType = XmlSchemaType.GetBuiltInSimpleType(XmlTypeCode.String);
				XmlSchemaAttribute xmlSchemaAttribute3 = new XmlSchemaAttribute();
				xmlSchemaAttribute3.Name = "schemaLocation";
				xmlSchemaAttribute3.SetQualifiedName(new XmlQualifiedName("schemaLocation", "http://www.w3.org/2001/XMLSchema-instance"));
				xmlSchemaAttribute3.SetAttributeType(builtInSimpleType);
				Interlocked.CompareExchange<XmlSchemaAttribute>(ref XmlSchemaValidator.s_xsiSLSO, xmlSchemaAttribute3, null);
			}
			if (XmlSchemaValidator.s_xsiNoNsSLSO == null)
			{
				XmlSchemaSimpleType builtInSimpleType2 = XmlSchemaType.GetBuiltInSimpleType(XmlTypeCode.String);
				XmlSchemaAttribute xmlSchemaAttribute4 = new XmlSchemaAttribute();
				xmlSchemaAttribute4.Name = "noNamespaceSchemaLocation";
				xmlSchemaAttribute4.SetQualifiedName(new XmlQualifiedName("noNamespaceSchemaLocation", "http://www.w3.org/2001/XMLSchema-instance"));
				xmlSchemaAttribute4.SetAttributeType(builtInSimpleType2);
				Interlocked.CompareExchange<XmlSchemaAttribute>(ref XmlSchemaValidator.s_xsiNoNsSLSO, xmlSchemaAttribute4, null);
			}
		}

		// Token: 0x06002614 RID: 9748 RVA: 0x0012D8B8 File Offset: 0x0012C4B8
		internal static void ElementValidationError(XmlQualifiedName name, ValidationState context, ValidationEventHandler eventHandler, object sender, string sourceUri, int lineNo, int linePos, XmlSchemaSet schemaSet)
		{
			if (context.ElementDecl != null)
			{
				ContentValidator contentValidator = context.ElementDecl.ContentValidator;
				XmlSchemaContentType contentType = contentValidator.ContentType;
				if (contentType == XmlSchemaContentType.ElementOnly || (contentType == XmlSchemaContentType.Mixed && contentValidator != ContentValidator.Mixed && contentValidator != ContentValidator.Any))
				{
					bool flag = schemaSet != null;
					ArrayList arrayList;
					if (flag)
					{
						arrayList = contentValidator.ExpectedParticles(context, false, schemaSet);
					}
					else
					{
						arrayList = contentValidator.ExpectedElements(context, false);
					}
					if (arrayList == null || arrayList.Count == 0)
					{
						if (context.TooComplex)
						{
							XmlSchemaValidator.SendValidationEvent(eventHandler, sender, new XmlSchemaValidationException(SR.Sch_InvalidElementContentComplex, new string[]
							{
								XmlSchemaValidator.BuildElementName(context.LocalName, context.Namespace),
								XmlSchemaValidator.BuildElementName(name),
								SR.Sch_ComplexContentModel
							}, sourceUri, lineNo, linePos), XmlSeverityType.Error);
							return;
						}
						XmlSchemaValidator.SendValidationEvent(eventHandler, sender, new XmlSchemaValidationException(SR.Sch_InvalidElementContent, new string[]
						{
							XmlSchemaValidator.BuildElementName(context.LocalName, context.Namespace),
							XmlSchemaValidator.BuildElementName(name)
						}, sourceUri, lineNo, linePos), XmlSeverityType.Error);
						return;
					}
					else
					{
						if (context.TooComplex)
						{
							XmlSchemaValidator.SendValidationEvent(eventHandler, sender, new XmlSchemaValidationException(SR.Sch_InvalidElementContentExpectingComplex, new string[]
							{
								XmlSchemaValidator.BuildElementName(context.LocalName, context.Namespace),
								XmlSchemaValidator.BuildElementName(name),
								XmlSchemaValidator.PrintExpectedElements(arrayList, flag),
								SR.Sch_ComplexContentModel
							}, sourceUri, lineNo, linePos), XmlSeverityType.Error);
							return;
						}
						XmlSchemaValidator.SendValidationEvent(eventHandler, sender, new XmlSchemaValidationException(SR.Sch_InvalidElementContentExpecting, new string[]
						{
							XmlSchemaValidator.BuildElementName(context.LocalName, context.Namespace),
							XmlSchemaValidator.BuildElementName(name),
							XmlSchemaValidator.PrintExpectedElements(arrayList, flag)
						}, sourceUri, lineNo, linePos), XmlSeverityType.Error);
						return;
					}
				}
				else
				{
					if (contentType == XmlSchemaContentType.Empty)
					{
						XmlSchemaValidator.SendValidationEvent(eventHandler, sender, new XmlSchemaValidationException(SR.Sch_InvalidElementInEmptyEx, new string[]
						{
							XmlSchemaValidator.QNameString(context.LocalName, context.Namespace),
							name.ToString()
						}, sourceUri, lineNo, linePos), XmlSeverityType.Error);
						return;
					}
					if (!contentValidator.IsOpen)
					{
						XmlSchemaValidator.SendValidationEvent(eventHandler, sender, new XmlSchemaValidationException(SR.Sch_InvalidElementInTextOnlyEx, new string[]
						{
							XmlSchemaValidator.QNameString(context.LocalName, context.Namespace),
							name.ToString()
						}, sourceUri, lineNo, linePos), XmlSeverityType.Error);
					}
				}
			}
		}

		// Token: 0x06002615 RID: 9749 RVA: 0x0012DADC File Offset: 0x0012C6DC
		internal static void CompleteValidationError(ValidationState context, ValidationEventHandler eventHandler, object sender, string sourceUri, int lineNo, int linePos, XmlSchemaSet schemaSet)
		{
			ArrayList arrayList = null;
			bool flag = schemaSet != null;
			if (context.ElementDecl != null)
			{
				if (flag)
				{
					arrayList = context.ElementDecl.ContentValidator.ExpectedParticles(context, true, schemaSet);
				}
				else
				{
					arrayList = context.ElementDecl.ContentValidator.ExpectedElements(context, true);
				}
			}
			if (arrayList == null || arrayList.Count == 0)
			{
				if (context.TooComplex)
				{
					XmlSchemaValidator.SendValidationEvent(eventHandler, sender, new XmlSchemaValidationException(SR.Sch_IncompleteContentComplex, new string[]
					{
						XmlSchemaValidator.BuildElementName(context.LocalName, context.Namespace),
						SR.Sch_ComplexContentModel
					}, sourceUri, lineNo, linePos), XmlSeverityType.Error);
				}
				XmlSchemaValidator.SendValidationEvent(eventHandler, sender, new XmlSchemaValidationException(SR.Sch_IncompleteContent, XmlSchemaValidator.BuildElementName(context.LocalName, context.Namespace), sourceUri, lineNo, linePos), XmlSeverityType.Error);
				return;
			}
			if (context.TooComplex)
			{
				XmlSchemaValidator.SendValidationEvent(eventHandler, sender, new XmlSchemaValidationException(SR.Sch_IncompleteContentExpectingComplex, new string[]
				{
					XmlSchemaValidator.BuildElementName(context.LocalName, context.Namespace),
					XmlSchemaValidator.PrintExpectedElements(arrayList, flag),
					SR.Sch_ComplexContentModel
				}, sourceUri, lineNo, linePos), XmlSeverityType.Error);
				return;
			}
			XmlSchemaValidator.SendValidationEvent(eventHandler, sender, new XmlSchemaValidationException(SR.Sch_IncompleteContentExpecting, new string[]
			{
				XmlSchemaValidator.BuildElementName(context.LocalName, context.Namespace),
				XmlSchemaValidator.PrintExpectedElements(arrayList, flag)
			}, sourceUri, lineNo, linePos), XmlSeverityType.Error);
		}

		// Token: 0x06002616 RID: 9750 RVA: 0x0012DC24 File Offset: 0x0012C824
		internal static string PrintExpectedElements(ArrayList expected, bool getParticles)
		{
			if (getParticles)
			{
				string sch_ContinuationString = SR.Sch_ContinuationString;
				object[] args = new string[]
				{
					" "
				};
				string value = SR.Format(sch_ContinuationString, args);
				XmlSchemaParticle xmlSchemaParticle = null;
				ArrayList arrayList = new ArrayList();
				StringBuilder stringBuilder = new StringBuilder();
				if (expected.Count == 1)
				{
					xmlSchemaParticle = (expected[0] as XmlSchemaParticle);
				}
				else
				{
					for (int i = 1; i < expected.Count; i++)
					{
						XmlSchemaParticle xmlSchemaParticle2 = expected[i - 1] as XmlSchemaParticle;
						xmlSchemaParticle = (expected[i] as XmlSchemaParticle);
						XmlQualifiedName qualifiedName = xmlSchemaParticle2.GetQualifiedName();
						if (qualifiedName.Namespace != xmlSchemaParticle.GetQualifiedName().Namespace)
						{
							arrayList.Add(qualifiedName);
							XmlSchemaValidator.PrintNamesWithNS(arrayList, stringBuilder);
							arrayList.Clear();
							stringBuilder.Append(value);
						}
						else
						{
							arrayList.Add(qualifiedName);
						}
					}
				}
				arrayList.Add(xmlSchemaParticle.GetQualifiedName());
				XmlSchemaValidator.PrintNamesWithNS(arrayList, stringBuilder);
				return stringBuilder.ToString();
			}
			return XmlSchemaValidator.PrintNames(expected);
		}

		// Token: 0x06002617 RID: 9751 RVA: 0x0012DD24 File Offset: 0x0012C924
		private static string PrintNames(ArrayList expected)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append('\'');
			stringBuilder.Append(expected[0].ToString());
			for (int i = 1; i < expected.Count; i++)
			{
				stringBuilder.Append(' ');
				stringBuilder.Append(expected[i].ToString());
			}
			stringBuilder.Append('\'');
			return stringBuilder.ToString();
		}

		// Token: 0x06002618 RID: 9752 RVA: 0x0012DD90 File Offset: 0x0012C990
		private static void PrintNamesWithNS(ArrayList expected, StringBuilder builder)
		{
			XmlQualifiedName xmlQualifiedName = expected[0] as XmlQualifiedName;
			if (expected.Count == 1)
			{
				if (xmlQualifiedName.Name == "*")
				{
					XmlSchemaValidator.EnumerateAny(builder, xmlQualifiedName.Namespace);
					return;
				}
				if (xmlQualifiedName.Namespace.Length != 0)
				{
					builder.Append(SR.Format(SR.Sch_ElementNameAndNamespace, xmlQualifiedName.Name, xmlQualifiedName.Namespace));
					return;
				}
				builder.Append(SR.Format(SR.Sch_ElementName, xmlQualifiedName.Name));
				return;
			}
			else
			{
				bool flag = false;
				bool flag2 = true;
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < expected.Count; i++)
				{
					xmlQualifiedName = (expected[i] as XmlQualifiedName);
					if (xmlQualifiedName.Name == "*")
					{
						flag = true;
					}
					else
					{
						if (flag2)
						{
							flag2 = false;
						}
						else
						{
							stringBuilder.Append(", ");
						}
						stringBuilder.Append(xmlQualifiedName.Name);
					}
				}
				if (flag)
				{
					stringBuilder.Append(", ");
					stringBuilder.Append(SR.Sch_AnyElement);
					return;
				}
				if (xmlQualifiedName.Namespace.Length != 0)
				{
					builder.Append(SR.Format(SR.Sch_ElementNameAndNamespace, stringBuilder, xmlQualifiedName.Namespace));
					return;
				}
				builder.Append(SR.Format(SR.Sch_ElementName, stringBuilder));
				return;
			}
		}

		// Token: 0x06002619 RID: 9753 RVA: 0x0012DECC File Offset: 0x0012CACC
		private static void EnumerateAny(StringBuilder builder, string namespaces)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (namespaces == "##any" || namespaces == "##other")
			{
				stringBuilder.Append(namespaces);
			}
			else
			{
				string[] array = XmlConvert.SplitString(namespaces);
				stringBuilder.Append(array[0]);
				for (int i = 1; i < array.Length; i++)
				{
					stringBuilder.Append(", ");
					stringBuilder.Append(array[i]);
				}
			}
			builder.Append(SR.Format(SR.Sch_AnyElementNS, stringBuilder));
		}

		// Token: 0x0600261A RID: 9754 RVA: 0x0012DF4A File Offset: 0x0012CB4A
		internal static string QNameString(string localName, string ns)
		{
			if (ns.Length == 0)
			{
				return localName;
			}
			return ns + ":" + localName;
		}

		// Token: 0x0600261B RID: 9755 RVA: 0x0012DF62 File Offset: 0x0012CB62
		internal static string BuildElementName(XmlQualifiedName qname)
		{
			return XmlSchemaValidator.BuildElementName(qname.Name, qname.Namespace);
		}

		// Token: 0x0600261C RID: 9756 RVA: 0x0012DF75 File Offset: 0x0012CB75
		internal static string BuildElementName(string localName, string ns)
		{
			if (ns.Length != 0)
			{
				return SR.Format(SR.Sch_ElementNameAndNamespace, localName, ns);
			}
			return SR.Format(SR.Sch_ElementName, localName);
		}

		// Token: 0x0600261D RID: 9757 RVA: 0x0012DF98 File Offset: 0x0012CB98
		private void ProcessEntity(string name)
		{
			if (!this._checkEntity)
			{
				return;
			}
			IDtdEntityInfo dtdEntityInfo = null;
			if (this._dtdSchemaInfo != null)
			{
				dtdEntityInfo = this._dtdSchemaInfo.LookupEntity(name);
			}
			if (dtdEntityInfo == null)
			{
				this.SendValidationEvent(SR.Sch_UndeclaredEntity, name);
				return;
			}
			if (dtdEntityInfo.IsUnparsedEntity)
			{
				this.SendValidationEvent(SR.Sch_UnparsedEntityRef, name);
			}
		}

		// Token: 0x0600261E RID: 9758 RVA: 0x0012DFE9 File Offset: 0x0012CBE9
		private void SendValidationEvent(string code)
		{
			this.SendValidationEvent(code, string.Empty);
		}

		// Token: 0x0600261F RID: 9759 RVA: 0x0012DFF7 File Offset: 0x0012CBF7
		private void SendValidationEvent(string code, string[] args)
		{
			this.SendValidationEvent(new XmlSchemaValidationException(code, args, this._sourceUriString, this._positionInfo.LineNumber, this._positionInfo.LinePosition));
		}

		// Token: 0x06002620 RID: 9760 RVA: 0x0012E022 File Offset: 0x0012CC22
		private void SendValidationEvent(string code, string arg)
		{
			this.SendValidationEvent(new XmlSchemaValidationException(code, arg, this._sourceUriString, this._positionInfo.LineNumber, this._positionInfo.LinePosition));
		}

		// Token: 0x06002621 RID: 9761 RVA: 0x0012E04D File Offset: 0x0012CC4D
		private void SendValidationEvent(string code, string arg1, string arg2)
		{
			this.SendValidationEvent(new XmlSchemaValidationException(code, new string[]
			{
				arg1,
				arg2
			}, this._sourceUriString, this._positionInfo.LineNumber, this._positionInfo.LinePosition));
		}

		// Token: 0x06002622 RID: 9762 RVA: 0x0012E085 File Offset: 0x0012CC85
		private void SendValidationEvent(string code, string[] args, Exception innerException, XmlSeverityType severity)
		{
			if (severity != XmlSeverityType.Warning || this.ReportValidationWarnings)
			{
				this.SendValidationEvent(new XmlSchemaValidationException(code, args, innerException, this._sourceUriString, this._positionInfo.LineNumber, this._positionInfo.LinePosition), severity);
			}
		}

		// Token: 0x06002623 RID: 9763 RVA: 0x0012E0C0 File Offset: 0x0012CCC0
		private void SendValidationEvent(string code, string[] args, Exception innerException)
		{
			this.SendValidationEvent(new XmlSchemaValidationException(code, args, innerException, this._sourceUriString, this._positionInfo.LineNumber, this._positionInfo.LinePosition), XmlSeverityType.Error);
		}

		// Token: 0x06002624 RID: 9764 RVA: 0x0012E0ED File Offset: 0x0012CCED
		private void SendValidationEvent(XmlSchemaValidationException e)
		{
			this.SendValidationEvent(e, XmlSeverityType.Error);
		}

		// Token: 0x06002625 RID: 9765 RVA: 0x0012E0F7 File Offset: 0x0012CCF7
		private void SendValidationEvent(XmlSchemaException e)
		{
			this.SendValidationEvent(new XmlSchemaValidationException(e.GetRes, e.Args, e.SourceUri, e.LineNumber, e.LinePosition), XmlSeverityType.Error);
		}

		// Token: 0x06002626 RID: 9766 RVA: 0x0012E123 File Offset: 0x0012CD23
		private void SendValidationEvent(string code, string msg, XmlSeverityType severity)
		{
			if (severity != XmlSeverityType.Warning || this.ReportValidationWarnings)
			{
				this.SendValidationEvent(new XmlSchemaValidationException(code, msg, this._sourceUriString, this._positionInfo.LineNumber, this._positionInfo.LinePosition), severity);
			}
		}

		// Token: 0x06002627 RID: 9767 RVA: 0x0012E15C File Offset: 0x0012CD5C
		private void SendValidationEvent(XmlSchemaValidationException e, XmlSeverityType severity)
		{
			bool flag = false;
			if (severity == XmlSeverityType.Error)
			{
				flag = true;
				this._context.Validity = XmlSchemaValidity.Invalid;
			}
			if (!flag)
			{
				if (this.ReportValidationWarnings && this._eventHandler != null)
				{
					this._eventHandler(this._validationEventSender, new ValidationEventArgs(e, severity));
				}
				return;
			}
			if (this._eventHandler != null)
			{
				this._eventHandler(this._validationEventSender, new ValidationEventArgs(e, severity));
				return;
			}
			throw e;
		}

		// Token: 0x06002628 RID: 9768 RVA: 0x0012E1CA File Offset: 0x0012CDCA
		internal static void SendValidationEvent(ValidationEventHandler eventHandler, object sender, XmlSchemaValidationException e, XmlSeverityType severity)
		{
			if (eventHandler != null)
			{
				eventHandler(sender, new ValidationEventArgs(e, severity));
				return;
			}
			if (severity == XmlSeverityType.Error)
			{
				throw e;
			}
		}

		// Token: 0x0400148F RID: 5263
		private readonly XmlSchemaSet _schemaSet;

		// Token: 0x04001490 RID: 5264
		private readonly XmlSchemaValidationFlags _validationFlags;

		// Token: 0x04001491 RID: 5265
		private int _startIDConstraint = -1;

		// Token: 0x04001492 RID: 5266
		private bool _isRoot;

		// Token: 0x04001493 RID: 5267
		private bool _rootHasSchema;

		// Token: 0x04001494 RID: 5268
		private bool _attrValid;

		// Token: 0x04001495 RID: 5269
		private bool _checkEntity;

		// Token: 0x04001496 RID: 5270
		private SchemaInfo _compiledSchemaInfo;

		// Token: 0x04001497 RID: 5271
		private IDtdInfo _dtdSchemaInfo;

		// Token: 0x04001498 RID: 5272
		private readonly Hashtable _validatedNamespaces;

		// Token: 0x04001499 RID: 5273
		private HWStack _validationStack;

		// Token: 0x0400149A RID: 5274
		private ValidationState _context;

		// Token: 0x0400149B RID: 5275
		private ValidatorState _currentState;

		// Token: 0x0400149C RID: 5276
		private Hashtable _attPresence;

		// Token: 0x0400149D RID: 5277
		private SchemaAttDef _wildID;

		// Token: 0x0400149E RID: 5278
		private Hashtable _IDs;

		// Token: 0x0400149F RID: 5279
		private IdRefNode _idRefListHead;

		// Token: 0x040014A0 RID: 5280
		private XmlQualifiedName _contextQName;

		// Token: 0x040014A1 RID: 5281
		private string _nsXs;

		// Token: 0x040014A2 RID: 5282
		private string _nsXsi;

		// Token: 0x040014A3 RID: 5283
		private string _nsXmlNs;

		// Token: 0x040014A4 RID: 5284
		private string _nsXml;

		// Token: 0x040014A5 RID: 5285
		private XmlSchemaObject _partialValidationType;

		// Token: 0x040014A6 RID: 5286
		private StringBuilder _textValue;

		// Token: 0x040014A7 RID: 5287
		private ValidationEventHandler _eventHandler;

		// Token: 0x040014A8 RID: 5288
		private object _validationEventSender;

		// Token: 0x040014A9 RID: 5289
		private readonly XmlNameTable _nameTable;

		// Token: 0x040014AA RID: 5290
		private IXmlLineInfo _positionInfo;

		// Token: 0x040014AB RID: 5291
		private IXmlLineInfo _dummyPositionInfo;

		// Token: 0x040014AC RID: 5292
		private XmlResolver _xmlResolver;

		// Token: 0x040014AD RID: 5293
		private Uri _sourceUri;

		// Token: 0x040014AE RID: 5294
		private string _sourceUriString;

		// Token: 0x040014AF RID: 5295
		private readonly IXmlNamespaceResolver _nsResolver;

		// Token: 0x040014B0 RID: 5296
		private XmlSchemaContentProcessing _processContents = XmlSchemaContentProcessing.Strict;

		// Token: 0x040014B1 RID: 5297
		private static XmlSchemaAttribute s_xsiTypeSO;

		// Token: 0x040014B2 RID: 5298
		private static XmlSchemaAttribute s_xsiNilSO;

		// Token: 0x040014B3 RID: 5299
		private static XmlSchemaAttribute s_xsiSLSO;

		// Token: 0x040014B4 RID: 5300
		private static XmlSchemaAttribute s_xsiNoNsSLSO;

		// Token: 0x040014B5 RID: 5301
		private string _xsiTypeString;

		// Token: 0x040014B6 RID: 5302
		private string _xsiNilString;

		// Token: 0x040014B7 RID: 5303
		private string _xsiSchemaLocationString;

		// Token: 0x040014B8 RID: 5304
		private string _xsiNoNamespaceSchemaLocationString;

		// Token: 0x040014B9 RID: 5305
		private static readonly XmlSchemaDatatype s_dtQName = XmlSchemaDatatype.FromXmlTokenizedTypeXsd(XmlTokenizedType.QName);

		// Token: 0x040014BA RID: 5306
		private static readonly XmlSchemaDatatype s_dtCDATA = XmlSchemaDatatype.FromXmlTokenizedType(XmlTokenizedType.CDATA);

		// Token: 0x040014BB RID: 5307
		private static readonly XmlSchemaDatatype s_dtStringArray = XmlSchemaValidator.s_dtCDATA.DeriveByList(null);

		// Token: 0x040014BC RID: 5308
		private static readonly XmlSchemaParticle[] s_emptyParticleArray = Array.Empty<XmlSchemaParticle>();

		// Token: 0x040014BD RID: 5309
		private static readonly XmlSchemaAttribute[] s_emptyAttributeArray = Array.Empty<XmlSchemaAttribute>();

		// Token: 0x040014BE RID: 5310
		private XmlCharType _xmlCharType = XmlCharType.Instance;

		// Token: 0x040014BF RID: 5311
		internal static bool[,] ValidStates = new bool[,]
		{
			{
				true,
				true,
				false,
				false,
				false,
				false,
				false,
				false,
				false,
				false,
				false,
				false
			},
			{
				false,
				true,
				true,
				true,
				true,
				false,
				false,
				false,
				false,
				false,
				false,
				true
			},
			{
				false,
				false,
				false,
				false,
				false,
				false,
				false,
				false,
				false,
				false,
				false,
				true
			},
			{
				false,
				false,
				false,
				true,
				true,
				false,
				false,
				false,
				false,
				false,
				false,
				true
			},
			{
				false,
				false,
				false,
				true,
				false,
				true,
				true,
				false,
				false,
				true,
				true,
				false
			},
			{
				false,
				false,
				false,
				false,
				false,
				true,
				true,
				false,
				false,
				true,
				true,
				false
			},
			{
				false,
				false,
				false,
				false,
				true,
				false,
				false,
				true,
				true,
				true,
				true,
				false
			},
			{
				false,
				false,
				false,
				false,
				true,
				false,
				false,
				true,
				true,
				true,
				true,
				false
			},
			{
				false,
				false,
				false,
				false,
				true,
				false,
				false,
				true,
				true,
				true,
				true,
				false
			},
			{
				false,
				false,
				false,
				true,
				true,
				false,
				false,
				true,
				true,
				true,
				true,
				true
			},
			{
				false,
				false,
				false,
				true,
				true,
				false,
				false,
				true,
				true,
				true,
				true,
				true
			},
			{
				false,
				true,
				false,
				false,
				false,
				false,
				false,
				false,
				false,
				false,
				false,
				false
			}
		};

		// Token: 0x040014C0 RID: 5312
		private static readonly string[] s_methodNames = new string[]
		{
			"None",
			"Initialize",
			"top-level ValidateAttribute",
			"top-level ValidateText or ValidateWhitespace",
			"ValidateElement",
			"ValidateAttribute",
			"ValidateEndOfAttributes",
			"ValidateText",
			"ValidateWhitespace",
			"ValidateEndElement",
			"SkipToEndElement",
			"EndValidation"
		};
	}
}
