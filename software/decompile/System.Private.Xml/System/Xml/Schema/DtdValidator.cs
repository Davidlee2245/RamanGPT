using System;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace System.Xml.Schema
{
	// Token: 0x0200031D RID: 797
	internal sealed class DtdValidator : BaseValidator
	{
		// Token: 0x06001FEE RID: 8174 RVA: 0x0010E5D9 File Offset: 0x0010D1D9
		internal DtdValidator(XmlValidatingReaderImpl reader, IValidationEventHandling eventHandling, bool processIdentityConstraints) : base(reader, null, eventHandling)
		{
			this._processIdentityConstraints = processIdentityConstraints;
			this.Init();
		}

		// Token: 0x06001FEF RID: 8175 RVA: 0x0010E5FC File Offset: 0x0010D1FC
		[MemberNotNull("_name")]
		[MemberNotNull("_validationStack")]
		[MemberNotNull("_attPresence")]
		private void Init()
		{
			this._validationStack = new HWStack(10);
			this.textValue = new StringBuilder();
			this._name = XmlQualifiedName.Empty;
			this._attPresence = new Hashtable();
			this.schemaInfo = new SchemaInfo();
			this.checkDatatype = false;
			this.Push(this._name);
		}

		// Token: 0x06001FF0 RID: 8176 RVA: 0x0010E658 File Offset: 0x0010D258
		public override void Validate()
		{
			if (this.schemaInfo.SchemaType == SchemaType.DTD)
			{
				switch (this.reader.NodeType)
				{
				case XmlNodeType.Element:
					this.ValidateElement();
					if (!this.reader.IsEmptyElement)
					{
						return;
					}
					break;
				case XmlNodeType.Attribute:
				case XmlNodeType.Entity:
				case XmlNodeType.Document:
				case XmlNodeType.DocumentType:
				case XmlNodeType.DocumentFragment:
				case XmlNodeType.Notation:
					return;
				case XmlNodeType.Text:
				case XmlNodeType.CDATA:
					base.ValidateText();
					return;
				case XmlNodeType.EntityReference:
					if (!this.GenEntity(new XmlQualifiedName(this.reader.LocalName, this.reader.Prefix)))
					{
						base.ValidateText();
						return;
					}
					return;
				case XmlNodeType.ProcessingInstruction:
				case XmlNodeType.Comment:
					this.ValidatePIComment();
					return;
				case XmlNodeType.Whitespace:
				case XmlNodeType.SignificantWhitespace:
					if (this.MeetsStandAloneConstraint())
					{
						base.ValidateWhitespace();
						return;
					}
					return;
				case XmlNodeType.EndElement:
					break;
				default:
					return;
				}
				this.ValidateEndElement();
				return;
			}
			if (this.reader.Depth == 0 && this.reader.NodeType == XmlNodeType.Element)
			{
				base.SendValidationEvent(SR.Xml_NoDTDPresent, this._name.ToString(), XmlSeverityType.Warning);
			}
		}

		// Token: 0x06001FF1 RID: 8177 RVA: 0x0010E760 File Offset: 0x0010D360
		private bool MeetsStandAloneConstraint()
		{
			if (this.reader.StandAlone && this.context.ElementDecl != null && this.context.ElementDecl.IsDeclaredInExternal && this.context.ElementDecl.ContentValidator.ContentType == XmlSchemaContentType.ElementOnly)
			{
				base.SendValidationEvent(SR.Sch_StandAlone);
				return false;
			}
			return true;
		}

		// Token: 0x06001FF2 RID: 8178 RVA: 0x0010E7BF File Offset: 0x0010D3BF
		private void ValidatePIComment()
		{
			if (this.context.NeedValidateChildren && this.context.ElementDecl.ContentValidator == ContentValidator.Empty)
			{
				base.SendValidationEvent(SR.Sch_InvalidPIComment);
			}
		}

		// Token: 0x06001FF3 RID: 8179 RVA: 0x0010E7F0 File Offset: 0x0010D3F0
		private void ValidateElement()
		{
			this.elementName.Init(this.reader.LocalName, this.reader.Prefix);
			if (this.reader.Depth == 0 && !this.schemaInfo.DocTypeName.IsEmpty && !this.schemaInfo.DocTypeName.Equals(this.elementName))
			{
				base.SendValidationEvent(SR.Sch_RootMatchDocType);
			}
			else
			{
				this.ValidateChildElement();
			}
			this.ProcessElement();
		}

		// Token: 0x06001FF4 RID: 8180 RVA: 0x0010E870 File Offset: 0x0010D470
		private void ValidateChildElement()
		{
			if (this.context.NeedValidateChildren)
			{
				int num = 0;
				this.context.ElementDecl.ContentValidator.ValidateElement(this.elementName, this.context, out num);
				if (num < 0)
				{
					XmlSchemaValidator.ElementValidationError(this.elementName, this.context, base.EventHandler, this.reader, this.reader.BaseURI, base.PositionInfo.LineNumber, base.PositionInfo.LinePosition, null);
				}
			}
		}

		// Token: 0x06001FF5 RID: 8181 RVA: 0x0010E8F4 File Offset: 0x0010D4F4
		private void ValidateStartElement()
		{
			if (this.context.ElementDecl != null)
			{
				base.Reader.SchemaTypeObject = this.context.ElementDecl.SchemaType;
				if (base.Reader.IsEmptyElement && this.context.ElementDecl.DefaultValueTyped != null)
				{
					base.Reader.TypedValueObject = this.context.ElementDecl.DefaultValueTyped;
					this.context.IsNill = true;
				}
				if (this.context.ElementDecl.HasRequiredAttribute)
				{
					this._attPresence.Clear();
				}
			}
			if (base.Reader.MoveToFirstAttribute())
			{
				do
				{
					try
					{
						this.reader.SchemaTypeObject = null;
						SchemaAttDef attDef = this.context.ElementDecl.GetAttDef(new XmlQualifiedName(this.reader.LocalName, this.reader.Prefix));
						if (attDef != null)
						{
							if (this.context.ElementDecl != null && this.context.ElementDecl.HasRequiredAttribute)
							{
								this._attPresence.Add(attDef.Name, attDef);
							}
							base.Reader.SchemaTypeObject = attDef.SchemaType;
							if (attDef.Datatype != null && !this.reader.IsDefault)
							{
								this.CheckValue(base.Reader.Value, attDef);
							}
						}
						else
						{
							base.SendValidationEvent(SR.Sch_UndeclaredAttribute, this.reader.Name);
						}
					}
					catch (XmlSchemaException ex)
					{
						ex.SetSource(base.Reader.BaseURI, base.PositionInfo.LineNumber, base.PositionInfo.LinePosition);
						base.SendValidationEvent(ex);
					}
				}
				while (base.Reader.MoveToNextAttribute());
				base.Reader.MoveToElement();
			}
		}

		// Token: 0x06001FF6 RID: 8182 RVA: 0x0010EAB8 File Offset: 0x0010D6B8
		private void ValidateEndStartElement()
		{
			if (this.context.ElementDecl.HasRequiredAttribute)
			{
				try
				{
					this.context.ElementDecl.CheckAttributes(this._attPresence, base.Reader.StandAlone);
				}
				catch (XmlSchemaException ex)
				{
					ex.SetSource(base.Reader.BaseURI, base.PositionInfo.LineNumber, base.PositionInfo.LinePosition);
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

		// Token: 0x06001FF7 RID: 8183 RVA: 0x0010EB74 File Offset: 0x0010D774
		private void ProcessElement()
		{
			SchemaElementDecl elementDecl = this.schemaInfo.GetElementDecl(this.elementName);
			this.Push(this.elementName);
			if (elementDecl != null)
			{
				this.context.ElementDecl = elementDecl;
				this.ValidateStartElement();
				this.ValidateEndStartElement();
				this.context.NeedValidateChildren = true;
				elementDecl.ContentValidator.InitValidation(this.context);
				return;
			}
			base.SendValidationEvent(SR.Sch_UndeclaredElement, XmlSchemaValidator.QNameString(this.context.LocalName, this.context.Namespace));
			this.context.ElementDecl = null;
		}

		// Token: 0x06001FF8 RID: 8184 RVA: 0x0010EC0A File Offset: 0x0010D80A
		public override void CompleteValidation()
		{
			if (this.schemaInfo.SchemaType == SchemaType.DTD)
			{
				do
				{
					this.ValidateEndElement();
				}
				while (this.Pop());
				this.CheckForwardRefs();
			}
		}

		// Token: 0x06001FF9 RID: 8185 RVA: 0x0010EC30 File Offset: 0x0010D830
		private void ValidateEndElement()
		{
			if (this.context.ElementDecl != null)
			{
				if (this.context.NeedValidateChildren && !this.context.ElementDecl.ContentValidator.CompleteValidation(this.context))
				{
					XmlSchemaValidator.CompleteValidationError(this.context, base.EventHandler, this.reader, this.reader.BaseURI, base.PositionInfo.LineNumber, base.PositionInfo.LinePosition, null);
				}
				if (this.checkDatatype)
				{
					string value = (!this.hasSibling) ? this.textString : this.textValue.ToString();
					this.CheckValue(value, null);
					this.checkDatatype = false;
					this.textValue.Length = 0;
					this.textString = string.Empty;
				}
			}
			this.Pop();
		}

		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x06001FFA RID: 8186 RVA: 0x0010ED01 File Offset: 0x0010D901
		public override bool PreserveWhitespace
		{
			get
			{
				return this.context.ElementDecl != null && this.context.ElementDecl.ContentValidator.PreserveWhitespace;
			}
		}

		// Token: 0x06001FFB RID: 8187 RVA: 0x0010ED28 File Offset: 0x0010D928
		private void ProcessTokenizedType(XmlTokenizedType ttype, string name)
		{
			switch (ttype)
			{
			case XmlTokenizedType.ID:
				if (this._processIdentityConstraints)
				{
					if (this.FindId(name) != null)
					{
						base.SendValidationEvent(SR.Sch_DupId, name);
						return;
					}
					this.AddID(name, this.context.LocalName);
					return;
				}
				break;
			case XmlTokenizedType.IDREF:
				if (this._processIdentityConstraints && this.FindId(name) == null)
				{
					this._idRefListHead = new IdRefNode(this._idRefListHead, name, base.PositionInfo.LineNumber, base.PositionInfo.LinePosition);
					return;
				}
				break;
			case XmlTokenizedType.IDREFS:
				break;
			case XmlTokenizedType.ENTITY:
				BaseValidator.ProcessEntity(this.schemaInfo, name, this, base.EventHandler, base.Reader.BaseURI, base.PositionInfo.LineNumber, base.PositionInfo.LinePosition);
				break;
			default:
				return;
			}
		}

		// Token: 0x06001FFC RID: 8188 RVA: 0x0010EDF4 File Offset: 0x0010D9F4
		private void CheckValue(string value, SchemaAttDef attdef)
		{
			try
			{
				this.reader.TypedValueObject = null;
				bool flag = attdef != null;
				XmlSchemaDatatype xmlSchemaDatatype = flag ? attdef.Datatype : this.context.ElementDecl.Datatype;
				if (xmlSchemaDatatype != null)
				{
					if (xmlSchemaDatatype.TokenizedType != XmlTokenizedType.CDATA)
					{
						value = value.Trim();
					}
					object obj = xmlSchemaDatatype.ParseValue(value, base.NameTable, DtdValidator.s_namespaceManager);
					this.reader.TypedValueObject = obj;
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
					if (schemaDeclBase.Values != null && !schemaDeclBase.CheckEnumeration(obj))
					{
						if (xmlSchemaDatatype.TokenizedType == XmlTokenizedType.NOTATION)
						{
							base.SendValidationEvent(SR.Sch_NotationValue, obj.ToString());
						}
						else
						{
							base.SendValidationEvent(SR.Sch_EnumerationValue, obj.ToString());
						}
					}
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

		// Token: 0x06001FFD RID: 8189 RVA: 0x0010EFC4 File Offset: 0x0010DBC4
		internal void AddID(string name, object node)
		{
			if (this._IDs == null)
			{
				this._IDs = new Hashtable();
			}
			this._IDs.Add(name, node);
		}

		// Token: 0x06001FFE RID: 8190 RVA: 0x0010EFE6 File Offset: 0x0010DBE6
		public override object FindId(string name)
		{
			if (this._IDs != null)
			{
				return this._IDs[name];
			}
			return null;
		}

		// Token: 0x06001FFF RID: 8191 RVA: 0x0010F000 File Offset: 0x0010DC00
		private bool GenEntity(XmlQualifiedName qname)
		{
			string name = qname.Name;
			if (name[0] == '#')
			{
				return false;
			}
			if (SchemaEntity.IsPredefinedEntity(name))
			{
				return false;
			}
			SchemaEntity entity = this.GetEntity(qname, false);
			if (entity == null)
			{
				throw new XmlException(SR.Xml_UndeclaredEntity, name);
			}
			if (!entity.NData.IsEmpty)
			{
				throw new XmlException(SR.Xml_UnparsedEntityRef, name);
			}
			if (this.reader.StandAlone && entity.DeclaredInExternal)
			{
				base.SendValidationEvent(SR.Sch_StandAlone);
			}
			return true;
		}

		// Token: 0x06002000 RID: 8192 RVA: 0x0010F080 File Offset: 0x0010DC80
		private SchemaEntity GetEntity(XmlQualifiedName qname, bool fParameterEntity)
		{
			SchemaEntity result;
			if (fParameterEntity)
			{
				if (this.schemaInfo.ParameterEntities.TryGetValue(qname, out result))
				{
					return result;
				}
			}
			else if (this.schemaInfo.GeneralEntities.TryGetValue(qname, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x06002001 RID: 8193 RVA: 0x0010F0C0 File Offset: 0x0010DCC0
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

		// Token: 0x06002002 RID: 8194 RVA: 0x0010F12C File Offset: 0x0010DD2C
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
			this.context.NeedValidateChildren = false;
		}

		// Token: 0x06002003 RID: 8195 RVA: 0x0010F1B9 File Offset: 0x0010DDB9
		private bool Pop()
		{
			if (this._validationStack.Length > 1)
			{
				this._validationStack.Pop();
				this.context = (ValidationState)this._validationStack.Peek();
				return true;
			}
			return false;
		}

		// Token: 0x06002004 RID: 8196 RVA: 0x0010F1F0 File Offset: 0x0010DDF0
		public static void SetDefaultTypedValue(SchemaAttDef attdef, IDtdParserAdapter readerAdapter)
		{
			try
			{
				string text = attdef.DefaultValueExpanded;
				XmlSchemaDatatype datatype = attdef.Datatype;
				if (datatype != null)
				{
					if (datatype.TokenizedType != XmlTokenizedType.CDATA)
					{
						text = text.Trim();
					}
					attdef.DefaultValueTyped = datatype.ParseValue(text, readerAdapter.NameTable, readerAdapter.NamespaceResolver);
				}
			}
			catch (Exception)
			{
				IValidationEventHandling validationEventHandling = ((IDtdParserAdapterWithValidation)readerAdapter).ValidationEventHandling;
				if (validationEventHandling != null)
				{
					XmlSchemaException exception = new XmlSchemaException(SR.Sch_AttributeDefaultDataType, attdef.Name.ToString());
					validationEventHandling.SendEvent(exception, XmlSeverityType.Error);
				}
			}
		}

		// Token: 0x06002005 RID: 8197 RVA: 0x0010F27C File Offset: 0x0010DE7C
		public static void CheckDefaultValue(SchemaAttDef attdef, SchemaInfo sinfo, IValidationEventHandling eventHandling, string baseUriStr)
		{
			try
			{
				if (baseUriStr == null)
				{
					baseUriStr = string.Empty;
				}
				XmlSchemaDatatype datatype = attdef.Datatype;
				if (datatype != null)
				{
					object defaultValueTyped = attdef.DefaultValueTyped;
					XmlTokenizedType tokenizedType = datatype.TokenizedType;
					if (tokenizedType == XmlTokenizedType.ENTITY)
					{
						if (datatype.Variety == XmlSchemaDatatypeVariety.List)
						{
							string[] array = (string[])defaultValueTyped;
							for (int i = 0; i < array.Length; i++)
							{
								BaseValidator.ProcessEntity(sinfo, array[i], eventHandling, baseUriStr, attdef.ValueLineNumber, attdef.ValueLinePosition);
							}
						}
						else
						{
							BaseValidator.ProcessEntity(sinfo, (string)defaultValueTyped, eventHandling, baseUriStr, attdef.ValueLineNumber, attdef.ValueLinePosition);
						}
					}
					else if (tokenizedType == XmlTokenizedType.ENUMERATION && !attdef.CheckEnumeration(defaultValueTyped) && eventHandling != null)
					{
						XmlSchemaException exception = new XmlSchemaException(SR.Sch_EnumerationValue, defaultValueTyped.ToString(), baseUriStr, attdef.ValueLineNumber, attdef.ValueLinePosition);
						eventHandling.SendEvent(exception, XmlSeverityType.Error);
					}
				}
			}
			catch (Exception)
			{
				if (eventHandling != null)
				{
					XmlSchemaException exception2 = new XmlSchemaException(SR.Sch_AttributeDefaultDataType, attdef.Name.ToString());
					eventHandling.SendEvent(exception2, XmlSeverityType.Error);
				}
			}
		}

		// Token: 0x040010E9 RID: 4329
		private static readonly DtdValidator.NamespaceManager s_namespaceManager = new DtdValidator.NamespaceManager();

		// Token: 0x040010EA RID: 4330
		private HWStack _validationStack;

		// Token: 0x040010EB RID: 4331
		private Hashtable _attPresence;

		// Token: 0x040010EC RID: 4332
		private XmlQualifiedName _name = XmlQualifiedName.Empty;

		// Token: 0x040010ED RID: 4333
		private Hashtable _IDs;

		// Token: 0x040010EE RID: 4334
		private IdRefNode _idRefListHead;

		// Token: 0x040010EF RID: 4335
		private readonly bool _processIdentityConstraints;

		// Token: 0x0200031E RID: 798
		private class NamespaceManager : XmlNamespaceManager
		{
			// Token: 0x06002007 RID: 8199 RVA: 0x00071083 File Offset: 0x0006FC83
			public override string LookupNamespace(string prefix)
			{
				return prefix;
			}
		}
	}
}
