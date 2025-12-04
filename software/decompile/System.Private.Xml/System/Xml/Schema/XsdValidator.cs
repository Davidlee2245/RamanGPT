using System;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text;

namespace System.Xml.Schema
{
	// Token: 0x020003D6 RID: 982
	internal sealed class XsdValidator : BaseValidator
	{
		// Token: 0x0600285B RID: 10331 RVA: 0x00139CB5 File Offset: 0x001388B5
		internal XsdValidator(BaseValidator validator) : base(validator)
		{
			this.Init();
		}

		// Token: 0x0600285C RID: 10332 RVA: 0x00139CCB File Offset: 0x001388CB
		internal XsdValidator(XmlValidatingReaderImpl reader, XmlSchemaCollection schemaCollection, IValidationEventHandling eventHandling) : base(reader, schemaCollection, eventHandling)
		{
			this.Init();
		}

		// Token: 0x0600285D RID: 10333 RVA: 0x00139CE4 File Offset: 0x001388E4
		[MemberNotNull("_attPresence")]
		[MemberNotNull("_validationStack")]
		[MemberNotNull("_nsManager")]
		[MemberNotNull("_processContents")]
		[MemberNotNull("_nsXmlNs")]
		[MemberNotNull("_nsXs")]
		[MemberNotNull("_nsXsi")]
		[MemberNotNull("_xsiType")]
		[MemberNotNull("_xsiNil")]
		[MemberNotNull("_xsiSchemaLocation")]
		[MemberNotNull("_xsiNoNamespaceSchemaLocation")]
		[MemberNotNull("_xsdSchema")]
		private void Init()
		{
			this._nsManager = this.reader.NamespaceManager;
			if (this._nsManager == null)
			{
				this._nsManager = new XmlNamespaceManager(base.NameTable);
				this._bManageNamespaces = true;
			}
			this._validationStack = new HWStack(10);
			this.textValue = new StringBuilder();
			this._attPresence = new Hashtable();
			this.schemaInfo = new SchemaInfo();
			this.checkDatatype = false;
			this._processContents = XmlSchemaContentProcessing.Strict;
			this.Push(XmlQualifiedName.Empty);
			this._nsXmlNs = base.NameTable.Add("http://www.w3.org/2000/xmlns/");
			this._nsXs = base.NameTable.Add("http://www.w3.org/2001/XMLSchema");
			this._nsXsi = base.NameTable.Add("http://www.w3.org/2001/XMLSchema-instance");
			this._xsiType = base.NameTable.Add("type");
			this._xsiNil = base.NameTable.Add("nil");
			this._xsiSchemaLocation = base.NameTable.Add("schemaLocation");
			this._xsiNoNamespaceSchemaLocation = base.NameTable.Add("noNamespaceSchemaLocation");
			this._xsdSchema = base.NameTable.Add("schema");
		}

		// Token: 0x0600285E RID: 10334 RVA: 0x00139E1C File Offset: 0x00138A1C
		public override void Validate()
		{
			if (this.IsInlineSchemaStarted)
			{
				this.ProcessInlineSchema();
				return;
			}
			XmlNodeType nodeType = this.reader.NodeType;
			if (nodeType != XmlNodeType.Element)
			{
				if (nodeType - XmlNodeType.Text > 1)
				{
					switch (nodeType)
					{
					case XmlNodeType.Whitespace:
						base.ValidateWhitespace();
						return;
					case XmlNodeType.SignificantWhitespace:
						break;
					case XmlNodeType.EndElement:
						goto IL_5E;
					default:
						return;
					}
				}
				base.ValidateText();
				return;
			}
			this.ValidateElement();
			if (!this.reader.IsEmptyElement)
			{
				return;
			}
			IL_5E:
			this.ValidateEndElement();
		}

		// Token: 0x0600285F RID: 10335 RVA: 0x00139E8D File Offset: 0x00138A8D
		public override void CompleteValidation()
		{
			this.CheckForwardRefs();
		}

		// Token: 0x17000BD5 RID: 3029
		// (get) Token: 0x06002860 RID: 10336 RVA: 0x00139E95 File Offset: 0x00138A95
		private bool IsInlineSchemaStarted
		{
			get
			{
				return this._inlineSchemaParser != null;
			}
		}

		// Token: 0x06002861 RID: 10337 RVA: 0x00139EA0 File Offset: 0x00138AA0
		private void ProcessInlineSchema()
		{
			if (!this._inlineSchemaParser.ParseReaderNode())
			{
				this._inlineSchemaParser.FinishParsing();
				XmlSchema xmlSchema = this._inlineSchemaParser.XmlSchema;
				if (xmlSchema != null && xmlSchema.ErrorCount == 0)
				{
					try
					{
						SchemaInfo schemaInfo = new SchemaInfo();
						schemaInfo.SchemaType = SchemaType.XSD;
						string text = (xmlSchema.TargetNamespace == null) ? string.Empty : xmlSchema.TargetNamespace;
						if (!base.SchemaInfo.TargetNamespaces.ContainsKey(text) && base.SchemaCollection.Add(text, schemaInfo, xmlSchema, true) != null)
						{
							base.SchemaInfo.Add(schemaInfo, base.EventHandler);
						}
					}
					catch (XmlSchemaException ex)
					{
						base.SendValidationEvent(SR.Sch_CannotLoadSchema, new string[]
						{
							base.BaseUri.AbsoluteUri,
							ex.Message
						}, XmlSeverityType.Error);
					}
				}
				this._inlineSchemaParser = null;
			}
		}

		// Token: 0x06002862 RID: 10338 RVA: 0x00139F88 File Offset: 0x00138B88
		private void ValidateElement()
		{
			this.elementName.Init(this.reader.LocalName, this.reader.NamespaceURI);
			object particle = this.ValidateChildElement();
			if (this.IsXSDRoot(this.elementName.Name, this.elementName.Namespace) && this.reader.Depth > 0)
			{
				this._inlineSchemaParser = new Parser(SchemaType.XSD, base.NameTable, base.SchemaNames, base.EventHandler);
				this._inlineSchemaParser.StartParsing(this.reader, null);
				this.ProcessInlineSchema();
				return;
			}
			this.ProcessElement(particle);
		}

		// Token: 0x06002863 RID: 10339 RVA: 0x0013A028 File Offset: 0x00138C28
		private object ValidateChildElement()
		{
			object obj = null;
			int num = 0;
			if (this.context.NeedValidateChildren)
			{
				if (this.context.IsNill)
				{
					base.SendValidationEvent(SR.Sch_ContentInNill, this.elementName.ToString());
					return null;
				}
				obj = this.context.ElementDecl.ContentValidator.ValidateElement(this.elementName, this.context, out num);
				if (obj == null)
				{
					this._processContents = (this.context.ProcessContents = XmlSchemaContentProcessing.Skip);
					if (num == -2)
					{
						base.SendValidationEvent(SR.Sch_AllElement, this.elementName.ToString());
					}
					XmlSchemaValidator.ElementValidationError(this.elementName, this.context, base.EventHandler, this.reader, this.reader.BaseURI, base.PositionInfo.LineNumber, base.PositionInfo.LinePosition, null);
				}
			}
			return obj;
		}

		// Token: 0x06002864 RID: 10340 RVA: 0x0013A108 File Offset: 0x00138D08
		private void ProcessElement(object particle)
		{
			SchemaElementDecl schemaElementDecl = this.FastGetElementDecl(particle);
			this.Push(this.elementName);
			if (this._bManageNamespaces)
			{
				this._nsManager.PushScope();
			}
			XmlQualifiedName xmlQualifiedName;
			string text;
			this.ProcessXsiAttributes(out xmlQualifiedName, out text);
			if (this._processContents != XmlSchemaContentProcessing.Skip)
			{
				if (schemaElementDecl == null || !xmlQualifiedName.IsEmpty || text != null)
				{
					schemaElementDecl = this.ThoroughGetElementDecl(schemaElementDecl, xmlQualifiedName, text);
				}
				if (schemaElementDecl == null)
				{
					if (this.HasSchema && this._processContents == XmlSchemaContentProcessing.Strict)
					{
						base.SendValidationEvent(SR.Sch_UndeclaredElement, XmlSchemaValidator.QNameString(this.context.LocalName, this.context.Namespace));
					}
					else
					{
						base.SendValidationEvent(SR.Sch_NoElementSchemaFound, XmlSchemaValidator.QNameString(this.context.LocalName, this.context.Namespace), XmlSeverityType.Warning);
					}
				}
			}
			this.context.ElementDecl = schemaElementDecl;
			this.ValidateStartElementIdentityConstraints();
			this.ValidateStartElement();
			if (this.context.ElementDecl != null)
			{
				this.ValidateEndStartElement();
				this.context.NeedValidateChildren = (this._processContents != XmlSchemaContentProcessing.Skip);
				this.context.ElementDecl.ContentValidator.InitValidation(this.context);
			}
		}

		// Token: 0x06002865 RID: 10341 RVA: 0x0013A228 File Offset: 0x00138E28
		private void ProcessXsiAttributes(out XmlQualifiedName xsiType, out string xsiNil)
		{
			string[] array = null;
			string text = null;
			xsiType = XmlQualifiedName.Empty;
			xsiNil = null;
			if (this.reader.Depth == 0)
			{
				this.LoadSchema(string.Empty, null);
				foreach (string uri in this._nsManager.GetNamespacesInScope(XmlNamespaceScope.ExcludeXml).Values)
				{
					this.LoadSchema(uri, null);
				}
			}
			if (this.reader.MoveToFirstAttribute())
			{
				do
				{
					string namespaceURI = this.reader.NamespaceURI;
					string localName = this.reader.LocalName;
					if (Ref.Equal(namespaceURI, this._nsXmlNs))
					{
						this.LoadSchema(this.reader.Value, null);
						if (this._bManageNamespaces)
						{
							this._nsManager.AddNamespace((this.reader.Prefix.Length == 0) ? string.Empty : this.reader.LocalName, this.reader.Value);
						}
					}
					else if (Ref.Equal(namespaceURI, this._nsXsi))
					{
						if (Ref.Equal(localName, this._xsiSchemaLocation))
						{
							array = (string[])XsdValidator.s_dtStringArray.ParseValue(this.reader.Value, base.NameTable, this._nsManager);
						}
						else if (Ref.Equal(localName, this._xsiNoNamespaceSchemaLocation))
						{
							text = this.reader.Value;
						}
						else if (Ref.Equal(localName, this._xsiType))
						{
							xsiType = (XmlQualifiedName)XsdValidator.s_dtQName.ParseValue(this.reader.Value, base.NameTable, this._nsManager);
						}
						else if (Ref.Equal(localName, this._xsiNil))
						{
							xsiNil = this.reader.Value;
						}
					}
				}
				while (this.reader.MoveToNextAttribute());
				this.reader.MoveToElement();
			}
			if (text != null)
			{
				this.LoadSchema(string.Empty, text);
			}
			if (array != null)
			{
				for (int i = 0; i < array.Length - 1; i += 2)
				{
					this.LoadSchema(array[i], array[i + 1]);
				}
			}
		}

		// Token: 0x06002866 RID: 10342 RVA: 0x0013A44C File Offset: 0x0013904C
		private void ValidateEndElement()
		{
			if (this._bManageNamespaces)
			{
				this._nsManager.PopScope();
			}
			if (this.context.ElementDecl != null)
			{
				if (!this.context.IsNill)
				{
					if (this.context.NeedValidateChildren && !this.context.ElementDecl.ContentValidator.CompleteValidation(this.context))
					{
						XmlSchemaValidator.CompleteValidationError(this.context, base.EventHandler, this.reader, this.reader.BaseURI, base.PositionInfo.LineNumber, base.PositionInfo.LinePosition, null);
					}
					if (this.checkDatatype && !this.context.IsNill)
					{
						string text = (!this.hasSibling) ? this.textString : this.textValue.ToString();
						if (text.Length != 0 || this.context.ElementDecl.DefaultValueTyped == null)
						{
							this.CheckValue(text, null);
							this.checkDatatype = false;
						}
					}
				}
				if (this.HasIdentityConstraints)
				{
					this.EndElementIdentityConstraints();
				}
			}
			this.Pop();
		}

		// Token: 0x06002867 RID: 10343 RVA: 0x0013A560 File Offset: 0x00139160
		private SchemaElementDecl FastGetElementDecl(object particle)
		{
			SchemaElementDecl result = null;
			if (particle != null)
			{
				XmlSchemaElement xmlSchemaElement = particle as XmlSchemaElement;
				if (xmlSchemaElement != null)
				{
					result = xmlSchemaElement.ElementDecl;
				}
				else
				{
					XmlSchemaAny xmlSchemaAny = (XmlSchemaAny)particle;
					this._processContents = xmlSchemaAny.ProcessContentsCorrect;
				}
			}
			return result;
		}

		// Token: 0x06002868 RID: 10344 RVA: 0x0013A59C File Offset: 0x0013919C
		private SchemaElementDecl ThoroughGetElementDecl(SchemaElementDecl elementDecl, XmlQualifiedName xsiType, string xsiNil)
		{
			if (elementDecl == null)
			{
				elementDecl = this.schemaInfo.GetElementDecl(this.elementName);
			}
			if (elementDecl != null)
			{
				if (xsiType.IsEmpty)
				{
					if (elementDecl.IsAbstract)
					{
						base.SendValidationEvent(SR.Sch_AbstractElement, XmlSchemaValidator.QNameString(this.context.LocalName, this.context.Namespace));
						elementDecl = null;
					}
				}
				else if (xsiNil != null && xsiNil.Equals("true"))
				{
					base.SendValidationEvent(SR.Sch_XsiNilAndType);
				}
				else
				{
					SchemaElementDecl elementDecl2;
					if (!this.schemaInfo.ElementDeclsByType.TryGetValue(xsiType, out elementDecl2) && xsiType.Namespace == this._nsXs)
					{
						XmlSchemaSimpleType simpleTypeFromXsdType = DatatypeImplementation.GetSimpleTypeFromXsdType(new XmlQualifiedName(xsiType.Name, this._nsXs));
						if (simpleTypeFromXsdType != null)
						{
							elementDecl2 = simpleTypeFromXsdType.ElementDecl;
						}
					}
					if (elementDecl2 == null)
					{
						base.SendValidationEvent(SR.Sch_XsiTypeNotFound, xsiType.ToString());
						elementDecl = null;
					}
					else if (!XmlSchemaType.IsDerivedFrom(elementDecl2.SchemaType, elementDecl.SchemaType, elementDecl.Block))
					{
						base.SendValidationEvent(SR.Sch_XsiTypeBlockedEx, new string[]
						{
							xsiType.ToString(),
							XmlSchemaValidator.QNameString(this.context.LocalName, this.context.Namespace)
						});
						elementDecl = null;
					}
					else
					{
						elementDecl = elementDecl2;
					}
				}
				if (elementDecl != null && elementDecl.IsNillable)
				{
					if (xsiNil != null)
					{
						this.context.IsNill = XmlConvert.ToBoolean(xsiNil);
						if (this.context.IsNill && elementDecl.DefaultValueTyped != null)
						{
							base.SendValidationEvent(SR.Sch_XsiNilAndFixed);
						}
					}
				}
				else if (xsiNil != null)
				{
					base.SendValidationEvent(SR.Sch_InvalidXsiNill);
				}
			}
			return elementDecl;
		}

		// Token: 0x06002869 RID: 10345 RVA: 0x0013A734 File Offset: 0x00139334
		private void ValidateStartElement()
		{
			if (this.context.ElementDecl != null)
			{
				if (this.context.ElementDecl.IsAbstract)
				{
					base.SendValidationEvent(SR.Sch_AbstractElement, XmlSchemaValidator.QNameString(this.context.LocalName, this.context.Namespace));
				}
				this.reader.SchemaTypeObject = this.context.ElementDecl.SchemaType;
				if (this.reader.IsEmptyElement && !this.context.IsNill && this.context.ElementDecl.DefaultValueTyped != null)
				{
					this.reader.TypedValueObject = this.UnWrapUnion(this.context.ElementDecl.DefaultValueTyped);
					this.context.IsNill = true;
				}
				else
				{
					this.reader.TypedValueObject = null;
				}
				if (this.context.ElementDecl.HasRequiredAttribute || this.HasIdentityConstraints)
				{
					this._attPresence.Clear();
				}
			}
			if (this.reader.MoveToFirstAttribute())
			{
				do
				{
					if (this.reader.NamespaceURI != this._nsXmlNs && this.reader.NamespaceURI != this._nsXsi)
					{
						try
						{
							this.reader.SchemaTypeObject = null;
							XmlQualifiedName xmlQualifiedName = new XmlQualifiedName(this.reader.LocalName, this.reader.NamespaceURI);
							bool flag = this._processContents == XmlSchemaContentProcessing.Skip;
							SchemaAttDef attributeXsd = this.schemaInfo.GetAttributeXsd(this.context.ElementDecl, xmlQualifiedName, ref flag);
							if (attributeXsd != null)
							{
								if (this.context.ElementDecl != null && (this.context.ElementDecl.HasRequiredAttribute || this._startIDConstraint != -1))
								{
									this._attPresence.Add(attributeXsd.Name, attributeXsd);
								}
								this.reader.SchemaTypeObject = attributeXsd.SchemaType;
								if (attributeXsd.Datatype != null)
								{
									this.CheckValue(this.reader.Value, attributeXsd);
								}
								if (this.HasIdentityConstraints)
								{
									this.AttributeIdentityConstraints(this.reader.LocalName, this.reader.NamespaceURI, this.reader.TypedValueObject, this.reader.Value, attributeXsd);
								}
							}
							else if (!flag)
							{
								if (this.context.ElementDecl == null && this._processContents == XmlSchemaContentProcessing.Strict && xmlQualifiedName.Namespace.Length != 0 && this.schemaInfo.Contains(xmlQualifiedName.Namespace))
								{
									base.SendValidationEvent(SR.Sch_UndeclaredAttribute, xmlQualifiedName.ToString());
								}
								else
								{
									base.SendValidationEvent(SR.Sch_NoAttributeSchemaFound, xmlQualifiedName.ToString(), XmlSeverityType.Warning);
								}
							}
						}
						catch (XmlSchemaException ex)
						{
							ex.SetSource(this.reader.BaseURI, base.PositionInfo.LineNumber, base.PositionInfo.LinePosition);
							base.SendValidationEvent(ex);
						}
					}
				}
				while (this.reader.MoveToNextAttribute());
				this.reader.MoveToElement();
			}
		}

		// Token: 0x0600286A RID: 10346 RVA: 0x0013AA30 File Offset: 0x00139630
		private void ValidateEndStartElement()
		{
			if (this.context.ElementDecl.HasDefaultAttribute)
			{
				for (int i = 0; i < this.context.ElementDecl.DefaultAttDefs.Count; i++)
				{
					SchemaAttDef schemaAttDef = (SchemaAttDef)this.context.ElementDecl.DefaultAttDefs[i];
					this.reader.AddDefaultAttribute(schemaAttDef);
					if (this.HasIdentityConstraints && !this._attPresence.Contains(schemaAttDef.Name))
					{
						this.AttributeIdentityConstraints(schemaAttDef.Name.Name, schemaAttDef.Name.Namespace, this.UnWrapUnion(schemaAttDef.DefaultValueTyped), schemaAttDef.DefaultValueRaw, schemaAttDef);
					}
				}
			}
			if (this.context.ElementDecl.HasRequiredAttribute)
			{
				try
				{
					this.context.ElementDecl.CheckAttributes(this._attPresence, this.reader.StandAlone);
				}
				catch (XmlSchemaException ex)
				{
					ex.SetSource(this.reader.BaseURI, base.PositionInfo.LineNumber, base.PositionInfo.LinePosition);
					base.SendValidationEvent(ex);
				}
			}
			if (this.context.ElementDecl.Datatype != null)
			{
				this.checkDatatype = true;
				this.hasSibling = false;
				this.textString = string.Empty;
				this.textValue.Length = 0;
			}
		}

		// Token: 0x0600286B RID: 10347 RVA: 0x0013AB98 File Offset: 0x00139798
		private void LoadSchemaFromLocation(string uri, string url)
		{
			XmlReader xmlReader = null;
			try
			{
				Uri uri2 = base.XmlResolver.ResolveUri(base.BaseUri, url);
				Stream input = (Stream)base.XmlResolver.GetEntity(uri2, null, null);
				xmlReader = new XmlTextReader(uri2.ToString(), input, base.NameTable);
				Parser parser = new Parser(SchemaType.XSD, base.NameTable, base.SchemaNames, base.EventHandler);
				parser.XmlResolver = base.XmlResolver;
				SchemaType schemaType = parser.Parse(xmlReader, uri);
				SchemaInfo schemaInfo = new SchemaInfo();
				schemaInfo.SchemaType = schemaType;
				if (schemaType == SchemaType.XSD)
				{
					if (base.SchemaCollection.EventHandler == null)
					{
						base.SchemaCollection.EventHandler = base.EventHandler;
					}
					base.SchemaCollection.Add(uri, schemaInfo, parser.XmlSchema, true);
				}
				base.SchemaInfo.Add(schemaInfo, base.EventHandler);
				while (xmlReader.Read())
				{
				}
			}
			catch (XmlSchemaException ex)
			{
				base.SendValidationEvent(SR.Sch_CannotLoadSchema, new string[]
				{
					uri,
					ex.Message
				}, XmlSeverityType.Error);
			}
			catch (Exception ex2)
			{
				base.SendValidationEvent(SR.Sch_CannotLoadSchema, new string[]
				{
					uri,
					ex2.Message
				}, XmlSeverityType.Warning);
			}
			finally
			{
				if (xmlReader != null)
				{
					xmlReader.Close();
				}
			}
		}

		// Token: 0x0600286C RID: 10348 RVA: 0x0013AD1C File Offset: 0x0013991C
		private void LoadSchema(string uri, string url)
		{
			if (base.XmlResolver == null)
			{
				return;
			}
			if (base.SchemaInfo.TargetNamespaces.ContainsKey(uri) && this._nsManager.LookupPrefix(uri) != null)
			{
				return;
			}
			SchemaInfo schemaInfo = null;
			if (base.SchemaCollection != null)
			{
				schemaInfo = base.SchemaCollection.GetSchemaInfo(uri);
			}
			if (schemaInfo == null)
			{
				if (url != null)
				{
					this.LoadSchemaFromLocation(uri, url);
				}
				return;
			}
			if (schemaInfo.SchemaType != SchemaType.XSD)
			{
				throw new XmlException(SR.Xml_MultipleValidaitonTypes, string.Empty, base.PositionInfo.LineNumber, base.PositionInfo.LinePosition);
			}
			base.SchemaInfo.Add(schemaInfo, base.EventHandler);
		}

		// Token: 0x17000BD6 RID: 3030
		// (get) Token: 0x0600286D RID: 10349 RVA: 0x00122FF1 File Offset: 0x00121BF1
		private bool HasSchema
		{
			get
			{
				return this.schemaInfo.SchemaType > SchemaType.None;
			}
		}

		// Token: 0x17000BD7 RID: 3031
		// (get) Token: 0x0600286E RID: 10350 RVA: 0x0010ED01 File Offset: 0x0010D901
		public override bool PreserveWhitespace
		{
			get
			{
				return this.context.ElementDecl != null && this.context.ElementDecl.ContentValidator.PreserveWhitespace;
			}
		}

		// Token: 0x0600286F RID: 10351 RVA: 0x0013ADBC File Offset: 0x001399BC
		private void ProcessTokenizedType(XmlTokenizedType ttype, string name)
		{
			switch (ttype)
			{
			case XmlTokenizedType.ID:
				if (this.FindId(name) != null)
				{
					base.SendValidationEvent(SR.Sch_DupId, name);
					return;
				}
				this.AddID(name, this.context.LocalName);
				return;
			case XmlTokenizedType.IDREF:
				if (this.FindId(name) == null)
				{
					this._idRefListHead = new IdRefNode(this._idRefListHead, name, base.PositionInfo.LineNumber, base.PositionInfo.LinePosition);
					return;
				}
				break;
			case XmlTokenizedType.IDREFS:
				break;
			case XmlTokenizedType.ENTITY:
				BaseValidator.ProcessEntity(this.schemaInfo, name, this, base.EventHandler, this.reader.BaseURI, base.PositionInfo.LineNumber, base.PositionInfo.LinePosition);
				break;
			default:
				return;
			}
		}

		// Token: 0x06002870 RID: 10352 RVA: 0x0013AE74 File Offset: 0x00139A74
		private void CheckValue(string value, SchemaAttDef attdef)
		{
			try
			{
				this.reader.TypedValueObject = null;
				bool flag = attdef != null;
				XmlSchemaDatatype xmlSchemaDatatype = flag ? attdef.Datatype : this.context.ElementDecl.Datatype;
				if (xmlSchemaDatatype != null)
				{
					object obj = xmlSchemaDatatype.ParseValue(value, base.NameTable, this._nsManager, true);
					XmlTokenizedType tokenizedType = xmlSchemaDatatype.TokenizedType;
					if (tokenizedType == XmlTokenizedType.ENTITY || tokenizedType == XmlTokenizedType.ID || tokenizedType == XmlTokenizedType.IDREF)
					{
						if (xmlSchemaDatatype.Variety == XmlSchemaDatatypeVariety.List)
						{
							string[] array = (string[])obj;
							for (int i = 0; i < array.Length; i++)
							{
								this.ProcessTokenizedType(xmlSchemaDatatype.TokenizedType, array[i]);
							}
						}
						else
						{
							this.ProcessTokenizedType(xmlSchemaDatatype.TokenizedType, (string)obj);
						}
					}
					SchemaDeclBase schemaDeclBase = flag ? attdef : this.context.ElementDecl;
					if (!schemaDeclBase.CheckValue(obj))
					{
						if (flag)
						{
							base.SendValidationEvent(SR.Sch_FixedAttributeValue, attdef.Name.ToString());
						}
						else
						{
							base.SendValidationEvent(SR.Sch_FixedElementValue, XmlSchemaValidator.QNameString(this.context.LocalName, this.context.Namespace));
						}
					}
					if (xmlSchemaDatatype.Variety == XmlSchemaDatatypeVariety.Union)
					{
						obj = this.UnWrapUnion(obj);
					}
					this.reader.TypedValueObject = obj;
				}
			}
			catch (XmlSchemaException)
			{
				if (attdef != null)
				{
					base.SendValidationEvent(SR.Sch_AttributeValueDataType, attdef.Name.ToString());
				}
				else
				{
					base.SendValidationEvent(SR.Sch_ElementValueDataType, XmlSchemaValidator.QNameString(this.context.LocalName, this.context.Namespace));
				}
			}
		}

		// Token: 0x06002871 RID: 10353 RVA: 0x0013B004 File Offset: 0x00139C04
		internal void AddID(string name, object node)
		{
			if (this._IDs == null)
			{
				this._IDs = new Hashtable();
			}
			this._IDs.Add(name, node);
		}

		// Token: 0x06002872 RID: 10354 RVA: 0x0013B026 File Offset: 0x00139C26
		public override object FindId(string name)
		{
			if (this._IDs != null)
			{
				return this._IDs[name];
			}
			return null;
		}

		// Token: 0x06002873 RID: 10355 RVA: 0x0013B03E File Offset: 0x00139C3E
		public bool IsXSDRoot(string localName, string ns)
		{
			return Ref.Equal(ns, this._nsXs) && Ref.Equal(localName, this._xsdSchema);
		}

		// Token: 0x06002874 RID: 10356 RVA: 0x0013B05C File Offset: 0x00139C5C
		private void Push(XmlQualifiedName elementName)
		{
			this.context = (ValidationState)this._validationStack.Push();
			if (this.context == null)
			{
				this.context = new ValidationState();
				this._validationStack.AddToTop(this.context);
			}
			this.context.LocalName = elementName.Name;
			this.context.Namespace = elementName.Namespace;
			this.context.HasMatched = false;
			this.context.IsNill = false;
			this.context.ProcessContents = this._processContents;
			this.context.NeedValidateChildren = false;
			this.context.Constr = null;
		}

		// Token: 0x06002875 RID: 10357 RVA: 0x0013B108 File Offset: 0x00139D08
		private void Pop()
		{
			if (this._validationStack.Length > 1)
			{
				this._validationStack.Pop();
				if (this._startIDConstraint == this._validationStack.Length)
				{
					this._startIDConstraint = -1;
				}
				this.context = (ValidationState)this._validationStack.Peek();
				this._processContents = this.context.ProcessContents;
			}
		}

		// Token: 0x06002876 RID: 10358 RVA: 0x0013B170 File Offset: 0x00139D70
		private void CheckForwardRefs()
		{
			IdRefNode next;
			for (IdRefNode idRefNode = this._idRefListHead; idRefNode != null; idRefNode = next)
			{
				if (this.FindId(idRefNode.Id) == null)
				{
					base.SendValidationEvent(new XmlSchemaException(SR.Sch_UndeclaredId, idRefNode.Id, this.reader.BaseURI, idRefNode.LineNo, idRefNode.LinePos));
				}
				next = idRefNode.Next;
				idRefNode.Next = null;
			}
			this._idRefListHead = null;
		}

		// Token: 0x06002877 RID: 10359 RVA: 0x0013B1DB File Offset: 0x00139DDB
		private void ValidateStartElementIdentityConstraints()
		{
			if (this.context.ElementDecl != null)
			{
				if (this.context.ElementDecl.Constraints != null)
				{
					this.AddIdentityConstraints();
				}
				if (this.HasIdentityConstraints)
				{
					this.ElementIdentityConstraints();
				}
			}
		}

		// Token: 0x17000BD8 RID: 3032
		// (get) Token: 0x06002878 RID: 10360 RVA: 0x0013B210 File Offset: 0x00139E10
		private bool HasIdentityConstraints
		{
			get
			{
				return this._startIDConstraint != -1;
			}
		}

		// Token: 0x06002879 RID: 10361 RVA: 0x0013B220 File Offset: 0x00139E20
		private void AddIdentityConstraints()
		{
			this.context.Constr = new ConstraintStruct[this.context.ElementDecl.Constraints.Length];
			int num = 0;
			for (int i = 0; i < this.context.ElementDecl.Constraints.Length; i++)
			{
				this.context.Constr[num++] = new ConstraintStruct(this.context.ElementDecl.Constraints[i]);
			}
			for (int j = 0; j < this.context.Constr.Length; j++)
			{
				if (this.context.Constr[j].constraint.Role == CompiledIdentityConstraint.ConstraintRole.Keyref)
				{
					bool flag = false;
					for (int k = this._validationStack.Length - 1; k >= ((this._startIDConstraint >= 0) ? this._startIDConstraint : (this._validationStack.Length - 1)); k--)
					{
						if (((ValidationState)this._validationStack[k]).Constr != null)
						{
							ConstraintStruct[] constr = ((ValidationState)this._validationStack[k]).Constr;
							for (int l = 0; l < constr.Length; l++)
							{
								if (constr[l].constraint.name == this.context.Constr[j].constraint.refer)
								{
									flag = true;
									if (constr[l].keyrefTable == null)
									{
										constr[l].keyrefTable = new Hashtable();
									}
									this.context.Constr[j].qualifiedTable = constr[l].keyrefTable;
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
						base.SendValidationEvent(SR.Sch_RefNotInScope, XmlSchemaValidator.QNameString(this.context.LocalName, this.context.Namespace));
					}
				}
			}
			if (this._startIDConstraint == -1)
			{
				this._startIDConstraint = this._validationStack.Length - 1;
			}
		}

		// Token: 0x0600287A RID: 10362 RVA: 0x0013B40C File Offset: 0x0013A00C
		private void ElementIdentityConstraints()
		{
			for (int i = this._startIDConstraint; i < this._validationStack.Length; i++)
			{
				if (((ValidationState)this._validationStack[i]).Constr != null)
				{
					ConstraintStruct[] constr = ((ValidationState)this._validationStack[i]).Constr;
					for (int j = 0; j < constr.Length; j++)
					{
						if (constr[j].axisSelector.MoveToStartElement(this.reader.LocalName, this.reader.NamespaceURI))
						{
							constr[j].axisSelector.PushKS(base.PositionInfo.LineNumber, base.PositionInfo.LinePosition);
						}
						for (int k = 0; k < constr[j].axisFields.Count; k++)
						{
							LocatedActiveAxis locatedActiveAxis = (LocatedActiveAxis)constr[j].axisFields[k];
							if (locatedActiveAxis.MoveToStartElement(this.reader.LocalName, this.reader.NamespaceURI) && this.context.ElementDecl != null)
							{
								if (this.context.ElementDecl.Datatype == null)
								{
									base.SendValidationEvent(SR.Sch_FieldSimpleTypeExpected, this.reader.LocalName);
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

		// Token: 0x0600287B RID: 10363 RVA: 0x0013B558 File Offset: 0x0013A158
		private void AttributeIdentityConstraints(string name, string ns, object obj, string sobj, SchemaAttDef attdef)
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
									base.SendValidationEvent(SR.Sch_FieldSingleValueExpected, name);
								}
								else if (attdef != null && attdef.Datatype != null)
								{
									locatedActiveAxis.Ks[locatedActiveAxis.Column] = new TypedObject(obj, sobj, attdef.Datatype);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600287C RID: 10364 RVA: 0x0013B65C File Offset: 0x0013A25C
		private object UnWrapUnion(object typedValue)
		{
			XsdSimpleValue xsdSimpleValue = typedValue as XsdSimpleValue;
			if (xsdSimpleValue != null)
			{
				typedValue = xsdSimpleValue.TypedValue;
			}
			return typedValue;
		}

		// Token: 0x0600287D RID: 10365 RVA: 0x0013B67C File Offset: 0x0013A27C
		private void EndElementIdentityConstraints()
		{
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
									base.SendValidationEvent(SR.Sch_FieldSingleValueExpected, this.reader.LocalName);
								}
								else
								{
									string text = (!this.hasSibling) ? this.textString : this.textValue.ToString();
									if (this.reader.TypedValueObject != null && text.Length != 0)
									{
										locatedActiveAxis.Ks[locatedActiveAxis.Column] = new TypedObject(this.reader.TypedValueObject, text, this.context.ElementDecl.Datatype);
									}
								}
							}
							locatedActiveAxis.EndElement(this.reader.LocalName, this.reader.NamespaceURI);
						}
						if (constr[j].axisSelector.EndElement(this.reader.LocalName, this.reader.NamespaceURI))
						{
							KeySequence keySequence = constr[j].axisSelector.PopKS();
							switch (constr[j].constraint.Role)
							{
							case CompiledIdentityConstraint.ConstraintRole.Unique:
								if (keySequence.IsQualified())
								{
									if (constr[j].qualifiedTable.Contains(keySequence))
									{
										base.SendValidationEvent(new XmlSchemaException(SR.Sch_DuplicateKey, new string[]
										{
											keySequence.ToString(),
											constr[j].constraint.name.ToString()
										}, this.reader.BaseURI, keySequence.PosLine, keySequence.PosCol));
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
									base.SendValidationEvent(new XmlSchemaException(SR.Sch_MissingKey, constr[j].constraint.name.ToString(), this.reader.BaseURI, keySequence.PosLine, keySequence.PosCol));
								}
								else if (constr[j].qualifiedTable.Contains(keySequence))
								{
									base.SendValidationEvent(new XmlSchemaException(SR.Sch_DuplicateKey, new string[]
									{
										keySequence.ToString(),
										constr[j].constraint.name.ToString()
									}, this.reader.BaseURI, keySequence.PosLine, keySequence.PosCol));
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
								base.SendValidationEvent(new XmlSchemaException(SR.Sch_UnresolvedKeyref, new string[]
								{
									keySequence2.ToString(),
									constr2[l].constraint.name.ToString()
								}, this.reader.BaseURI, keySequence2.PosLine, keySequence2.PosCol));
							}
						}
					}
				}
			}
		}

		// Token: 0x04001645 RID: 5701
		private int _startIDConstraint = -1;

		// Token: 0x04001646 RID: 5702
		private HWStack _validationStack;

		// Token: 0x04001647 RID: 5703
		private Hashtable _attPresence;

		// Token: 0x04001648 RID: 5704
		private XmlNamespaceManager _nsManager;

		// Token: 0x04001649 RID: 5705
		private bool _bManageNamespaces;

		// Token: 0x0400164A RID: 5706
		private Hashtable _IDs;

		// Token: 0x0400164B RID: 5707
		private IdRefNode _idRefListHead;

		// Token: 0x0400164C RID: 5708
		private Parser _inlineSchemaParser;

		// Token: 0x0400164D RID: 5709
		private XmlSchemaContentProcessing _processContents;

		// Token: 0x0400164E RID: 5710
		private static readonly XmlSchemaDatatype s_dtCDATA = XmlSchemaDatatype.FromXmlTokenizedType(XmlTokenizedType.CDATA);

		// Token: 0x0400164F RID: 5711
		private static readonly XmlSchemaDatatype s_dtQName = XmlSchemaDatatype.FromXmlTokenizedTypeXsd(XmlTokenizedType.QName);

		// Token: 0x04001650 RID: 5712
		private static readonly XmlSchemaDatatype s_dtStringArray = XsdValidator.s_dtCDATA.DeriveByList(null);

		// Token: 0x04001651 RID: 5713
		private string _nsXmlNs;

		// Token: 0x04001652 RID: 5714
		private string _nsXs;

		// Token: 0x04001653 RID: 5715
		private string _nsXsi;

		// Token: 0x04001654 RID: 5716
		private string _xsiType;

		// Token: 0x04001655 RID: 5717
		private string _xsiNil;

		// Token: 0x04001656 RID: 5718
		private string _xsiSchemaLocation;

		// Token: 0x04001657 RID: 5719
		private string _xsiNoNamespaceSchemaLocation;

		// Token: 0x04001658 RID: 5720
		private string _xsdSchema;
	}
}
