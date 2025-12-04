using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x02000261 RID: 609
	internal class XmlLoader
	{
		// Token: 0x06001A7C RID: 6780 RVA: 0x000ED274 File Offset: 0x000EBE74
		internal void Load(XmlDocument doc, XmlReader reader, bool preserveWhitespace)
		{
			this._doc = doc;
			if (reader.GetType() == typeof(XmlTextReader))
			{
				this._reader = ((XmlTextReader)reader).Impl;
			}
			else
			{
				this._reader = reader;
			}
			this._preserveWhitespace = preserveWhitespace;
			if (doc == null)
			{
				throw new ArgumentException(SR.Xdom_Load_NoDocument);
			}
			if (reader == null)
			{
				throw new ArgumentException(SR.Xdom_Load_NoReader);
			}
			doc.SetBaseURI(reader.BaseURI);
			if (reader.Settings != null && reader.Settings.ValidationType == ValidationType.Schema)
			{
				doc.Schemas = reader.Settings.Schemas;
			}
			if (this._reader.ReadState != ReadState.Interactive && !this._reader.Read())
			{
				return;
			}
			this.LoadDocSequence(doc);
		}

		// Token: 0x06001A7D RID: 6781 RVA: 0x000ED334 File Offset: 0x000EBF34
		private void LoadDocSequence(XmlDocument parentDoc)
		{
			XmlNode newChild;
			while ((newChild = this.LoadNode(true)) != null)
			{
				parentDoc.AppendChildForLoad(newChild, parentDoc);
				if (!this._reader.Read())
				{
					return;
				}
			}
		}

		// Token: 0x06001A7E RID: 6782 RVA: 0x000ED368 File Offset: 0x000EBF68
		internal XmlNode ReadCurrentNode(XmlDocument doc, XmlReader reader)
		{
			this._doc = doc;
			this._reader = reader;
			this._preserveWhitespace = true;
			if (doc == null)
			{
				throw new ArgumentException(SR.Xdom_Load_NoDocument);
			}
			if (reader == null)
			{
				throw new ArgumentException(SR.Xdom_Load_NoReader);
			}
			if (reader.ReadState == ReadState.Initial)
			{
				reader.Read();
			}
			if (reader.ReadState == ReadState.Interactive)
			{
				XmlNode xmlNode = this.LoadNode(true);
				if (xmlNode.NodeType != XmlNodeType.Attribute)
				{
					reader.Read();
				}
				return xmlNode;
			}
			return null;
		}

		// Token: 0x06001A7F RID: 6783 RVA: 0x000ED3DC File Offset: 0x000EBFDC
		private XmlNode LoadNode(bool skipOverWhitespace)
		{
			XmlReader reader = this._reader;
			XmlNode xmlNode = null;
			for (;;)
			{
				XmlNode xmlNode2;
				switch (reader.NodeType)
				{
				case XmlNodeType.Element:
				{
					bool isEmptyElement = reader.IsEmptyElement;
					XmlElement xmlElement = this._doc.CreateElement(reader.Prefix, reader.LocalName, reader.NamespaceURI);
					xmlElement.IsEmpty = isEmptyElement;
					if (reader.MoveToFirstAttribute())
					{
						XmlAttributeCollection attributes = xmlElement.Attributes;
						do
						{
							XmlAttribute node = this.LoadAttributeNode();
							attributes.Append(node);
						}
						while (reader.MoveToNextAttribute());
						reader.MoveToElement();
					}
					if (!isEmptyElement)
					{
						if (xmlNode != null)
						{
							xmlNode.AppendChildForLoad(xmlElement, this._doc);
						}
						xmlNode = xmlElement;
						goto IL_25B;
					}
					IXmlSchemaInfo schemaInfo = reader.SchemaInfo;
					if (schemaInfo != null)
					{
						xmlElement.XmlName = this._doc.AddXmlName(xmlElement.Prefix, xmlElement.LocalName, xmlElement.NamespaceURI, schemaInfo);
					}
					xmlNode2 = xmlElement;
					goto IL_244;
				}
				case XmlNodeType.Attribute:
					xmlNode2 = this.LoadAttributeNode();
					goto IL_244;
				case XmlNodeType.Text:
					xmlNode2 = this._doc.CreateTextNode(reader.Value);
					goto IL_244;
				case XmlNodeType.CDATA:
					xmlNode2 = this._doc.CreateCDataSection(reader.Value);
					goto IL_244;
				case XmlNodeType.EntityReference:
					xmlNode2 = this.LoadEntityReferenceNode(false);
					goto IL_244;
				case XmlNodeType.ProcessingInstruction:
					xmlNode2 = this._doc.CreateProcessingInstruction(reader.Name, reader.Value);
					goto IL_244;
				case XmlNodeType.Comment:
					xmlNode2 = this._doc.CreateComment(reader.Value);
					goto IL_244;
				case XmlNodeType.DocumentType:
					xmlNode2 = this.LoadDocumentTypeNode();
					goto IL_244;
				case XmlNodeType.Whitespace:
					if (this._preserveWhitespace)
					{
						xmlNode2 = this._doc.CreateWhitespace(reader.Value);
						goto IL_244;
					}
					if (xmlNode == null && !skipOverWhitespace)
					{
						goto Block_13;
					}
					goto IL_25B;
				case XmlNodeType.SignificantWhitespace:
					xmlNode2 = this._doc.CreateSignificantWhitespace(reader.Value);
					goto IL_244;
				case XmlNodeType.EndElement:
				{
					if (xmlNode == null)
					{
						goto Block_7;
					}
					IXmlSchemaInfo schemaInfo = reader.SchemaInfo;
					if (schemaInfo != null)
					{
						XmlElement xmlElement = xmlNode as XmlElement;
						if (xmlElement != null)
						{
							xmlElement.XmlName = this._doc.AddXmlName(xmlElement.Prefix, xmlElement.LocalName, xmlElement.NamespaceURI, schemaInfo);
						}
					}
					if (xmlNode.ParentNode == null)
					{
						return xmlNode;
					}
					xmlNode = xmlNode.ParentNode;
					goto IL_25B;
				}
				case XmlNodeType.EndEntity:
					goto IL_178;
				case XmlNodeType.XmlDeclaration:
					xmlNode2 = this.LoadDeclarationNode();
					goto IL_244;
				}
				break;
				IL_25B:
				if (!reader.Read())
				{
					goto Block_15;
				}
				continue;
				IL_244:
				if (xmlNode != null)
				{
					xmlNode.AppendChildForLoad(xmlNode2, this._doc);
					goto IL_25B;
				}
				return xmlNode2;
			}
			goto IL_238;
			Block_7:
			return null;
			IL_178:
			return null;
			Block_13:
			return null;
			IL_238:
			throw XmlLoader.UnexpectedNodeType(reader.NodeType);
			Block_15:
			if (xmlNode != null)
			{
				while (xmlNode.ParentNode != null)
				{
					xmlNode = xmlNode.ParentNode;
				}
			}
			return xmlNode;
		}

		// Token: 0x06001A80 RID: 6784 RVA: 0x000ED664 File Offset: 0x000EC264
		private XmlAttribute LoadAttributeNode()
		{
			XmlReader reader = this._reader;
			if (reader.IsDefault)
			{
				return this.LoadDefaultAttribute();
			}
			XmlAttribute xmlAttribute = this._doc.CreateAttribute(reader.Prefix, reader.LocalName, reader.NamespaceURI);
			IXmlSchemaInfo schemaInfo = reader.SchemaInfo;
			if (schemaInfo != null)
			{
				xmlAttribute.XmlName = this._doc.AddAttrXmlName(xmlAttribute.Prefix, xmlAttribute.LocalName, xmlAttribute.NamespaceURI, schemaInfo);
			}
			while (reader.ReadAttributeValue())
			{
				XmlNodeType nodeType = reader.NodeType;
				XmlNode xmlNode;
				if (nodeType != XmlNodeType.Text)
				{
					if (nodeType != XmlNodeType.EntityReference)
					{
						throw XmlLoader.UnexpectedNodeType(reader.NodeType);
					}
					xmlNode = this._doc.CreateEntityReference(reader.LocalName);
					if (reader.CanResolveEntity)
					{
						reader.ResolveEntity();
						this.LoadAttributeValue(xmlNode, false);
						if (xmlNode.FirstChild == null)
						{
							xmlNode.AppendChildForLoad(this._doc.CreateTextNode(string.Empty), this._doc);
						}
					}
				}
				else
				{
					xmlNode = this._doc.CreateTextNode(reader.Value);
				}
				xmlAttribute.AppendChildForLoad(xmlNode, this._doc);
			}
			return xmlAttribute;
		}

		// Token: 0x06001A81 RID: 6785 RVA: 0x000ED778 File Offset: 0x000EC378
		private XmlAttribute LoadDefaultAttribute()
		{
			XmlReader reader = this._reader;
			XmlAttribute xmlAttribute = this._doc.CreateDefaultAttribute(reader.Prefix, reader.LocalName, reader.NamespaceURI);
			IXmlSchemaInfo schemaInfo = reader.SchemaInfo;
			if (schemaInfo != null)
			{
				xmlAttribute.XmlName = this._doc.AddAttrXmlName(xmlAttribute.Prefix, xmlAttribute.LocalName, xmlAttribute.NamespaceURI, schemaInfo);
			}
			this.LoadAttributeValue(xmlAttribute, false);
			XmlUnspecifiedAttribute xmlUnspecifiedAttribute = xmlAttribute as XmlUnspecifiedAttribute;
			if (xmlUnspecifiedAttribute != null)
			{
				xmlUnspecifiedAttribute.SetSpecified(false);
			}
			return xmlAttribute;
		}

		// Token: 0x06001A82 RID: 6786 RVA: 0x000ED7F4 File Offset: 0x000EC3F4
		private void LoadAttributeValue(XmlNode parent, bool direct)
		{
			XmlReader reader = this._reader;
			while (reader.ReadAttributeValue())
			{
				XmlNodeType nodeType = reader.NodeType;
				XmlNode xmlNode;
				if (nodeType != XmlNodeType.Text)
				{
					if (nodeType != XmlNodeType.EntityReference)
					{
						if (nodeType != XmlNodeType.EndEntity)
						{
							throw XmlLoader.UnexpectedNodeType(reader.NodeType);
						}
						return;
					}
					else
					{
						xmlNode = (direct ? new XmlEntityReference(this._reader.LocalName, this._doc) : this._doc.CreateEntityReference(this._reader.LocalName));
						if (reader.CanResolveEntity)
						{
							reader.ResolveEntity();
							this.LoadAttributeValue(xmlNode, direct);
							if (xmlNode.FirstChild == null)
							{
								xmlNode.AppendChildForLoad(direct ? new XmlText(string.Empty) : this._doc.CreateTextNode(string.Empty), this._doc);
							}
						}
					}
				}
				else
				{
					xmlNode = (direct ? new XmlText(reader.Value, this._doc) : this._doc.CreateTextNode(reader.Value));
				}
				parent.AppendChildForLoad(xmlNode, this._doc);
			}
		}

		// Token: 0x06001A83 RID: 6787 RVA: 0x000ED8F8 File Offset: 0x000EC4F8
		private XmlEntityReference LoadEntityReferenceNode(bool direct)
		{
			XmlEntityReference xmlEntityReference = direct ? new XmlEntityReference(this._reader.Name, this._doc) : this._doc.CreateEntityReference(this._reader.Name);
			if (this._reader.CanResolveEntity)
			{
				this._reader.ResolveEntity();
				while (this._reader.Read() && this._reader.NodeType != XmlNodeType.EndEntity)
				{
					XmlNode xmlNode = direct ? this.LoadNodeDirect() : this.LoadNode(false);
					if (xmlNode != null)
					{
						xmlEntityReference.AppendChildForLoad(xmlNode, this._doc);
					}
				}
				if (xmlEntityReference.LastChild == null)
				{
					xmlEntityReference.AppendChildForLoad(this._doc.CreateTextNode(string.Empty), this._doc);
				}
			}
			return xmlEntityReference;
		}

		// Token: 0x06001A84 RID: 6788 RVA: 0x000ED9B8 File Offset: 0x000EC5B8
		private XmlDeclaration LoadDeclarationNode()
		{
			string text = null;
			string encoding = null;
			string standalone = null;
			while (this._reader.MoveToNextAttribute())
			{
				string name = this._reader.Name;
				if (!(name == "version"))
				{
					if (!(name == "encoding"))
					{
						if (name == "standalone")
						{
							standalone = this._reader.Value;
						}
					}
					else
					{
						encoding = this._reader.Value;
					}
				}
				else
				{
					text = this._reader.Value;
				}
			}
			if (text == null)
			{
				XmlLoader.ParseXmlDeclarationValue(this._reader.Value, out text, out encoding, out standalone);
			}
			return this._doc.CreateXmlDeclaration(text, encoding, standalone);
		}

		// Token: 0x06001A85 RID: 6789 RVA: 0x000EDA60 File Offset: 0x000EC660
		private XmlDocumentType LoadDocumentTypeNode()
		{
			string publicId = null;
			string systemId = null;
			string value = this._reader.Value;
			string localName = this._reader.LocalName;
			while (this._reader.MoveToNextAttribute())
			{
				string name = this._reader.Name;
				if (!(name == "PUBLIC"))
				{
					if (name == "SYSTEM")
					{
						systemId = this._reader.Value;
					}
				}
				else
				{
					publicId = this._reader.Value;
				}
			}
			XmlDocumentType xmlDocumentType = this._doc.CreateDocumentType(localName, publicId, systemId, value);
			IDtdInfo dtdInfo = this._reader.DtdInfo;
			if (dtdInfo != null)
			{
				this.LoadDocumentType(dtdInfo, xmlDocumentType);
			}
			else
			{
				this.ParseDocumentType(xmlDocumentType);
			}
			return xmlDocumentType;
		}

		// Token: 0x06001A86 RID: 6790 RVA: 0x000EDB18 File Offset: 0x000EC718
		private XmlNode LoadNodeDirect()
		{
			XmlReader reader = this._reader;
			XmlNode xmlNode = null;
			for (;;)
			{
				XmlNode xmlNode2;
				switch (reader.NodeType)
				{
				case XmlNodeType.Element:
				{
					bool isEmptyElement = this._reader.IsEmptyElement;
					XmlElement xmlElement = new XmlElement(this._reader.Prefix, this._reader.LocalName, this._reader.NamespaceURI, this._doc);
					xmlElement.IsEmpty = isEmptyElement;
					if (this._reader.MoveToFirstAttribute())
					{
						XmlAttributeCollection attributes = xmlElement.Attributes;
						do
						{
							XmlAttribute node = this.LoadAttributeNodeDirect();
							attributes.Append(node);
						}
						while (reader.MoveToNextAttribute());
					}
					if (!isEmptyElement)
					{
						xmlNode.AppendChildForLoad(xmlElement, this._doc);
						xmlNode = xmlElement;
						goto IL_1FC;
					}
					xmlNode2 = xmlElement;
					goto IL_1E7;
				}
				case XmlNodeType.Attribute:
					xmlNode2 = this.LoadAttributeNodeDirect();
					goto IL_1E7;
				case XmlNodeType.Text:
					xmlNode2 = new XmlText(this._reader.Value, this._doc);
					goto IL_1E7;
				case XmlNodeType.CDATA:
					xmlNode2 = new XmlCDataSection(this._reader.Value, this._doc);
					goto IL_1E7;
				case XmlNodeType.EntityReference:
					xmlNode2 = this.LoadEntityReferenceNode(true);
					goto IL_1E7;
				case XmlNodeType.ProcessingInstruction:
					xmlNode2 = new XmlProcessingInstruction(this._reader.Name, this._reader.Value, this._doc);
					goto IL_1E7;
				case XmlNodeType.Comment:
					xmlNode2 = new XmlComment(this._reader.Value, this._doc);
					goto IL_1E7;
				case XmlNodeType.Whitespace:
					if (this._preserveWhitespace)
					{
						xmlNode2 = new XmlWhitespace(this._reader.Value, this._doc);
						goto IL_1E7;
					}
					goto IL_1FC;
				case XmlNodeType.SignificantWhitespace:
					xmlNode2 = new XmlSignificantWhitespace(this._reader.Value, this._doc);
					goto IL_1E7;
				case XmlNodeType.EndElement:
					if (xmlNode.ParentNode == null)
					{
						return xmlNode;
					}
					xmlNode = xmlNode.ParentNode;
					goto IL_1FC;
				case XmlNodeType.EndEntity:
					goto IL_1FC;
				}
				break;
				IL_1FC:
				if (!reader.Read())
				{
					goto Block_7;
				}
				continue;
				IL_1E7:
				if (xmlNode != null)
				{
					xmlNode.AppendChildForLoad(xmlNode2, this._doc);
					goto IL_1FC;
				}
				return xmlNode2;
			}
			throw XmlLoader.UnexpectedNodeType(this._reader.NodeType);
			Block_7:
			return null;
		}

		// Token: 0x06001A87 RID: 6791 RVA: 0x000EDD30 File Offset: 0x000EC930
		private XmlAttribute LoadAttributeNodeDirect()
		{
			XmlReader reader = this._reader;
			if (reader.IsDefault)
			{
				XmlUnspecifiedAttribute xmlUnspecifiedAttribute = new XmlUnspecifiedAttribute(reader.Prefix, reader.LocalName, reader.NamespaceURI, this._doc);
				this.LoadAttributeValue(xmlUnspecifiedAttribute, true);
				xmlUnspecifiedAttribute.SetSpecified(false);
				return xmlUnspecifiedAttribute;
			}
			XmlAttribute xmlAttribute = new XmlAttribute(reader.Prefix, reader.LocalName, reader.NamespaceURI, this._doc);
			this.LoadAttributeValue(xmlAttribute, true);
			return xmlAttribute;
		}

		// Token: 0x06001A88 RID: 6792 RVA: 0x000EDDA4 File Offset: 0x000EC9A4
		internal void ParseDocumentType(XmlDocumentType dtNode)
		{
			XmlDocument ownerDocument = dtNode.OwnerDocument;
			if (ownerDocument.HasSetResolver)
			{
				this.ParseDocumentType(dtNode, true, ownerDocument.GetResolver());
				return;
			}
			this.ParseDocumentType(dtNode, false, null);
		}

		// Token: 0x06001A89 RID: 6793 RVA: 0x000EDDD8 File Offset: 0x000EC9D8
		private void ParseDocumentType(XmlDocumentType dtNode, bool bUseResolver, XmlResolver resolver)
		{
			this._doc = dtNode.OwnerDocument;
			XmlParserContext context = new XmlParserContext(null, new XmlNamespaceManager(this._doc.NameTable), null, null, null, null, this._doc.BaseURI, string.Empty, XmlSpace.None);
			XmlTextReaderImpl xmlTextReaderImpl = new XmlTextReaderImpl("", XmlNodeType.Element, context);
			xmlTextReaderImpl.Namespaces = dtNode.ParseWithNamespaces;
			if (bUseResolver)
			{
				xmlTextReaderImpl.XmlResolver = resolver;
			}
			IDtdParser dtdParser = DtdParser.Create();
			XmlTextReaderImpl.DtdParserProxy adapter = new XmlTextReaderImpl.DtdParserProxy(xmlTextReaderImpl);
			IDtdInfo dtdInfo = dtdParser.ParseFreeFloatingDtd(this._doc.BaseURI, dtNode.Name, dtNode.PublicId, dtNode.SystemId, dtNode.InternalSubset, adapter);
			this.LoadDocumentType(dtdInfo, dtNode);
		}

		// Token: 0x06001A8A RID: 6794 RVA: 0x000EDE84 File Offset: 0x000ECA84
		private void LoadDocumentType(IDtdInfo dtdInfo, XmlDocumentType dtNode)
		{
			SchemaInfo schemaInfo = dtdInfo as SchemaInfo;
			if (schemaInfo == null)
			{
				throw new XmlException(SR.Xml_InternalError, string.Empty);
			}
			dtNode.DtdSchemaInfo = schemaInfo;
			if (schemaInfo != null)
			{
				this._doc.DtdSchemaInfo = schemaInfo;
				if (schemaInfo.Notations != null)
				{
					foreach (SchemaNotation schemaNotation in schemaInfo.Notations.Values)
					{
						dtNode.Notations.SetNamedItem(new XmlNotation(schemaNotation.Name.Name, schemaNotation.Pubid, schemaNotation.SystemLiteral, this._doc));
					}
				}
				if (schemaInfo.GeneralEntities != null)
				{
					foreach (SchemaEntity schemaEntity in schemaInfo.GeneralEntities.Values)
					{
						XmlEntity xmlEntity = new XmlEntity(schemaEntity.Name.Name, schemaEntity.Text, schemaEntity.Pubid, schemaEntity.Url, schemaEntity.NData.IsEmpty ? null : schemaEntity.NData.Name, this._doc);
						xmlEntity.SetBaseURI(schemaEntity.DeclaredURI);
						dtNode.Entities.SetNamedItem(xmlEntity);
					}
				}
				if (schemaInfo.ParameterEntities != null)
				{
					foreach (SchemaEntity schemaEntity2 in schemaInfo.ParameterEntities.Values)
					{
						XmlEntity xmlEntity2 = new XmlEntity(schemaEntity2.Name.Name, schemaEntity2.Text, schemaEntity2.Pubid, schemaEntity2.Url, schemaEntity2.NData.IsEmpty ? null : schemaEntity2.NData.Name, this._doc);
						xmlEntity2.SetBaseURI(schemaEntity2.DeclaredURI);
						dtNode.Entities.SetNamedItem(xmlEntity2);
					}
				}
				this._doc.Entities = dtNode.Entities;
				foreach (KeyValuePair<XmlQualifiedName, SchemaElementDecl> keyValuePair in schemaInfo.ElementDecls)
				{
					SchemaElementDecl value = keyValuePair.Value;
					if (value.AttDefs != null)
					{
						foreach (KeyValuePair<XmlQualifiedName, SchemaAttDef> keyValuePair2 in value.AttDefs)
						{
							SchemaAttDef value2 = keyValuePair2.Value;
							if (value2.Datatype.TokenizedType == XmlTokenizedType.ID)
							{
								this._doc.AddIdInfo(this._doc.AddXmlName(value.Prefix, value.Name.Name, string.Empty, null), this._doc.AddAttrXmlName(value2.Prefix, value2.Name.Name, string.Empty, null));
								break;
							}
						}
					}
				}
			}
		}

		// Token: 0x06001A8B RID: 6795 RVA: 0x000EE1BC File Offset: 0x000ECDBC
		private XmlParserContext GetContext(XmlNode node)
		{
			string text = null;
			XmlSpace xmlSpace = XmlSpace.None;
			XmlDocumentType documentType = this._doc.DocumentType;
			string baseURI = this._doc.BaseURI;
			HashSet<string> hashSet = new HashSet<string>();
			XmlNameTable nameTable = this._doc.NameTable;
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(nameTable);
			bool flag = false;
			while (node != null && node != this._doc)
			{
				XmlElement xmlElement = node as XmlElement;
				if (xmlElement != null && xmlElement.HasAttributes)
				{
					xmlNamespaceManager.PushScope();
					foreach (object obj in xmlElement.Attributes)
					{
						XmlAttribute xmlAttribute = (XmlAttribute)obj;
						if (xmlAttribute.Prefix == this._doc.strXmlns && !hashSet.Contains(xmlAttribute.LocalName))
						{
							hashSet.Add(xmlAttribute.LocalName);
							xmlNamespaceManager.AddNamespace(xmlAttribute.LocalName, xmlAttribute.Value);
						}
						else if (!flag && xmlAttribute.Prefix.Length == 0 && xmlAttribute.LocalName == this._doc.strXmlns)
						{
							xmlNamespaceManager.AddNamespace(string.Empty, xmlAttribute.Value);
							flag = true;
						}
						else if (xmlSpace == XmlSpace.None && xmlAttribute.Prefix == this._doc.strXml && xmlAttribute.LocalName == this._doc.strSpace)
						{
							if (xmlAttribute.Value == "default")
							{
								xmlSpace = XmlSpace.Default;
							}
							else if (xmlAttribute.Value == "preserve")
							{
								xmlSpace = XmlSpace.Preserve;
							}
						}
						else if (text == null && xmlAttribute.Prefix == this._doc.strXml && xmlAttribute.LocalName == this._doc.strLang)
						{
							text = xmlAttribute.Value;
						}
					}
				}
				node = node.ParentNode;
			}
			return new XmlParserContext(nameTable, xmlNamespaceManager, (documentType == null) ? null : documentType.Name, (documentType == null) ? null : documentType.PublicId, (documentType == null) ? null : documentType.SystemId, (documentType == null) ? null : documentType.InternalSubset, baseURI, text, xmlSpace);
		}

		// Token: 0x06001A8C RID: 6796 RVA: 0x000EE418 File Offset: 0x000ED018
		internal XmlNamespaceManager ParsePartialContent(XmlNode parentNode, string innerxmltext, XmlNodeType nt)
		{
			this._doc = parentNode.OwnerDocument;
			XmlParserContext context = this.GetContext(parentNode);
			this._reader = this.CreateInnerXmlReader(innerxmltext, nt, context, this._doc);
			try
			{
				this._preserveWhitespace = true;
				bool isLoading = this._doc.IsLoading;
				this._doc.IsLoading = true;
				if (nt == XmlNodeType.Entity)
				{
					while (this._reader.Read())
					{
						XmlNode newChild;
						if ((newChild = this.LoadNodeDirect()) == null)
						{
							break;
						}
						parentNode.AppendChildForLoad(newChild, this._doc);
					}
				}
				else
				{
					XmlNode newChild2;
					while (this._reader.Read() && (newChild2 = this.LoadNode(true)) != null)
					{
						parentNode.AppendChildForLoad(newChild2, this._doc);
					}
				}
				this._doc.IsLoading = isLoading;
			}
			finally
			{
				this._reader.Close();
			}
			return context.NamespaceManager;
		}

		// Token: 0x06001A8D RID: 6797 RVA: 0x000EE4F8 File Offset: 0x000ED0F8
		internal void LoadInnerXmlElement(XmlElement node, string innerxmltext)
		{
			XmlNamespaceManager mgr = this.ParsePartialContent(node, innerxmltext, XmlNodeType.Element);
			if (node.ChildNodes.Count > 0)
			{
				this.RemoveDuplicateNamespace(node, mgr, false);
			}
		}

		// Token: 0x06001A8E RID: 6798 RVA: 0x000EE526 File Offset: 0x000ED126
		internal void LoadInnerXmlAttribute(XmlAttribute node, string innerxmltext)
		{
			this.ParsePartialContent(node, innerxmltext, XmlNodeType.Attribute);
		}

		// Token: 0x06001A8F RID: 6799 RVA: 0x000EE534 File Offset: 0x000ED134
		private void RemoveDuplicateNamespace(XmlElement elem, XmlNamespaceManager mgr, bool fCheckElemAttrs)
		{
			mgr.PushScope();
			XmlAttributeCollection attributes = elem.Attributes;
			int count = attributes.Count;
			if (fCheckElemAttrs && count > 0)
			{
				for (int i = count - 1; i >= 0; i--)
				{
					XmlAttribute xmlAttribute = attributes[i];
					if (xmlAttribute.Prefix == this._doc.strXmlns)
					{
						string text = mgr.LookupNamespace(xmlAttribute.LocalName);
						if (text != null)
						{
							if (xmlAttribute.Value == text)
							{
								elem.Attributes.RemoveNodeAt(i);
							}
						}
						else
						{
							mgr.AddNamespace(xmlAttribute.LocalName, xmlAttribute.Value);
						}
					}
					else if (xmlAttribute.Prefix.Length == 0 && xmlAttribute.LocalName == this._doc.strXmlns)
					{
						string defaultNamespace = mgr.DefaultNamespace;
						if (defaultNamespace != null)
						{
							if (xmlAttribute.Value == defaultNamespace)
							{
								elem.Attributes.RemoveNodeAt(i);
							}
						}
						else
						{
							mgr.AddNamespace(xmlAttribute.LocalName, xmlAttribute.Value);
						}
					}
				}
			}
			for (XmlNode xmlNode = elem.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
			{
				XmlElement xmlElement = xmlNode as XmlElement;
				if (xmlElement != null)
				{
					this.RemoveDuplicateNamespace(xmlElement, mgr, true);
				}
			}
			mgr.PopScope();
		}

		// Token: 0x06001A90 RID: 6800 RVA: 0x000EE679 File Offset: 0x000ED279
		private string EntitizeName(string name)
		{
			return "&" + name + ";";
		}

		// Token: 0x06001A91 RID: 6801 RVA: 0x000EE68B File Offset: 0x000ED28B
		internal void ExpandEntity(XmlEntity ent)
		{
			this.ParsePartialContent(ent, this.EntitizeName(ent.Name), XmlNodeType.Entity);
		}

		// Token: 0x06001A92 RID: 6802 RVA: 0x000EE6A4 File Offset: 0x000ED2A4
		internal void ExpandEntityReference(XmlEntityReference eref)
		{
			this._doc = eref.OwnerDocument;
			bool isLoading = this._doc.IsLoading;
			this._doc.IsLoading = true;
			string name = eref.Name;
			if (name == "lt")
			{
				eref.AppendChildForLoad(this._doc.CreateTextNode("<"), this._doc);
				this._doc.IsLoading = isLoading;
				return;
			}
			if (name == "gt")
			{
				eref.AppendChildForLoad(this._doc.CreateTextNode(">"), this._doc);
				this._doc.IsLoading = isLoading;
				return;
			}
			if (name == "amp")
			{
				eref.AppendChildForLoad(this._doc.CreateTextNode("&"), this._doc);
				this._doc.IsLoading = isLoading;
				return;
			}
			if (name == "apos")
			{
				eref.AppendChildForLoad(this._doc.CreateTextNode("'"), this._doc);
				this._doc.IsLoading = isLoading;
				return;
			}
			if (!(name == "quot"))
			{
				XmlNamedNodeMap entities = this._doc.Entities;
				foreach (object obj in entities)
				{
					XmlEntity xmlEntity = (XmlEntity)obj;
					if (Ref.Equal(xmlEntity.Name, eref.Name))
					{
						this.ParsePartialContent(eref, this.EntitizeName(eref.Name), XmlNodeType.EntityReference);
						return;
					}
				}
				if (!this._doc.ActualLoadingStatus)
				{
					eref.AppendChildForLoad(this._doc.CreateTextNode(""), this._doc);
					this._doc.IsLoading = isLoading;
					return;
				}
				this._doc.IsLoading = isLoading;
				throw new XmlException(SR.Xml_UndeclaredParEntity, eref.Name);
			}
			eref.AppendChildForLoad(this._doc.CreateTextNode("\""), this._doc);
			this._doc.IsLoading = isLoading;
		}

		// Token: 0x06001A93 RID: 6803 RVA: 0x000EE8CC File Offset: 0x000ED4CC
		private XmlReader CreateInnerXmlReader(string xmlFragment, XmlNodeType nt, XmlParserContext context, XmlDocument doc)
		{
			XmlNodeType xmlNodeType = nt;
			if (xmlNodeType == XmlNodeType.Entity || xmlNodeType == XmlNodeType.EntityReference)
			{
				xmlNodeType = XmlNodeType.Element;
			}
			XmlTextReaderImpl xmlTextReaderImpl = new XmlTextReaderImpl(xmlFragment, xmlNodeType, context);
			xmlTextReaderImpl.XmlValidatingReaderCompatibilityMode = true;
			if (doc.HasSetResolver)
			{
				xmlTextReaderImpl.XmlResolver = doc.GetResolver();
			}
			if (!doc.ActualLoadingStatus)
			{
				xmlTextReaderImpl.DisableUndeclaredEntityCheck = true;
			}
			XmlDocumentType documentType = doc.DocumentType;
			if (documentType != null)
			{
				xmlTextReaderImpl.Namespaces = documentType.ParseWithNamespaces;
				if (documentType.DtdSchemaInfo != null)
				{
					xmlTextReaderImpl.SetDtdInfo(documentType.DtdSchemaInfo);
				}
				else
				{
					IDtdParser dtdParser = DtdParser.Create();
					XmlTextReaderImpl.DtdParserProxy adapter = new XmlTextReaderImpl.DtdParserProxy(xmlTextReaderImpl);
					IDtdInfo dtdInfo = dtdParser.ParseFreeFloatingDtd(context.BaseURI, context.DocTypeName, context.PublicId, context.SystemId, context.InternalSubset, adapter);
					documentType.DtdSchemaInfo = (dtdInfo as SchemaInfo);
					xmlTextReaderImpl.SetDtdInfo(dtdInfo);
				}
			}
			if (nt == XmlNodeType.Entity || nt == XmlNodeType.EntityReference)
			{
				xmlTextReaderImpl.Read();
				xmlTextReaderImpl.ResolveEntity();
			}
			return xmlTextReaderImpl;
		}

		// Token: 0x06001A94 RID: 6804 RVA: 0x000EE9AC File Offset: 0x000ED5AC
		internal static void ParseXmlDeclarationValue(string strValue, out string version, out string encoding, out string standalone)
		{
			version = null;
			encoding = null;
			standalone = null;
			XmlTextReaderImpl xmlTextReaderImpl = new XmlTextReaderImpl(strValue, null);
			try
			{
				xmlTextReaderImpl.Read();
				if (xmlTextReaderImpl.MoveToAttribute("version"))
				{
					version = xmlTextReaderImpl.Value;
				}
				if (xmlTextReaderImpl.MoveToAttribute("encoding"))
				{
					encoding = xmlTextReaderImpl.Value;
				}
				if (xmlTextReaderImpl.MoveToAttribute("standalone"))
				{
					standalone = xmlTextReaderImpl.Value;
				}
			}
			finally
			{
				xmlTextReaderImpl.Close();
			}
		}

		// Token: 0x06001A95 RID: 6805 RVA: 0x000EEA2C File Offset: 0x000ED62C
		internal static Exception UnexpectedNodeType(XmlNodeType nodetype)
		{
			return new InvalidOperationException(SR.Format(CultureInfo.InvariantCulture, SR.Xml_UnexpectedNodeType, nodetype.ToString()));
		}

		// Token: 0x04000DB5 RID: 3509
		private XmlDocument _doc;

		// Token: 0x04000DB6 RID: 3510
		private XmlReader _reader;

		// Token: 0x04000DB7 RID: 3511
		private bool _preserveWhitespace;
	}
}
