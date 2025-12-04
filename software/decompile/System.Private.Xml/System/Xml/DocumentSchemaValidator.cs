using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Schema;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x02000255 RID: 597
	internal sealed class DocumentSchemaValidator : IXmlNamespaceResolver
	{
		// Token: 0x060019D8 RID: 6616 RVA: 0x000EAFB4 File Offset: 0x000E9BB4
		public DocumentSchemaValidator(XmlDocument ownerDocument, XmlSchemaSet schemas, ValidationEventHandler eventHandler)
		{
			this._schemas = schemas;
			this._eventHandler = eventHandler;
			this._document = ownerDocument;
			this._internalEventHandler = new ValidationEventHandler(this.InternalValidationCallBack);
			this._nameTable = this._document.NameTable;
			this._nsManager = new XmlNamespaceManager(this._nameTable);
			this._nodeValueGetter = new XmlValueGetter(this.GetNodeValue);
			this._psviAugmentation = true;
			this._nsXmlNs = this._nameTable.Add("http://www.w3.org/2000/xmlns/");
			this._nsXsi = this._nameTable.Add("http://www.w3.org/2001/XMLSchema-instance");
			this._xsiType = this._nameTable.Add("type");
			this._xsiNil = this._nameTable.Add("nil");
		}

		// Token: 0x1700080C RID: 2060
		// (set) Token: 0x060019D9 RID: 6617 RVA: 0x000EB081 File Offset: 0x000E9C81
		public bool PsviAugmentation
		{
			set
			{
				this._psviAugmentation = value;
			}
		}

		// Token: 0x060019DA RID: 6618 RVA: 0x000EB08C File Offset: 0x000E9C8C
		public bool Validate(XmlNode nodeToValidate)
		{
			XmlSchemaObject xmlSchemaObject = null;
			XmlSchemaValidationFlags xmlSchemaValidationFlags = XmlSchemaValidationFlags.AllowXmlAttributes;
			this._startNode = nodeToValidate;
			XmlNodeType nodeType = nodeToValidate.NodeType;
			if (nodeType <= XmlNodeType.Attribute)
			{
				if (nodeType != XmlNodeType.Element)
				{
					if (nodeType == XmlNodeType.Attribute)
					{
						if (nodeToValidate.XPNodeType != XPathNodeType.Namespace)
						{
							xmlSchemaObject = nodeToValidate.SchemaInfo.SchemaAttribute;
							if (xmlSchemaObject != null)
							{
								goto IL_10F;
							}
							xmlSchemaObject = this.FindSchemaInfo(nodeToValidate as XmlAttribute);
							if (xmlSchemaObject == null)
							{
								throw new XmlSchemaValidationException(SR.XmlDocument_NoNodeSchemaInfo, null, nodeToValidate);
							}
							goto IL_10F;
						}
					}
				}
				else
				{
					IXmlSchemaInfo schemaInfo = nodeToValidate.SchemaInfo;
					XmlSchemaElement schemaElement = schemaInfo.SchemaElement;
					if (schemaElement != null)
					{
						if (!schemaElement.RefName.IsEmpty)
						{
							xmlSchemaObject = this._schemas.GlobalElements[schemaElement.QualifiedName];
							goto IL_10F;
						}
						xmlSchemaObject = schemaElement;
						goto IL_10F;
					}
					else
					{
						xmlSchemaObject = schemaInfo.SchemaType;
						if (xmlSchemaObject != null)
						{
							goto IL_10F;
						}
						if (nodeToValidate.ParentNode.NodeType == XmlNodeType.Document)
						{
							nodeToValidate = nodeToValidate.ParentNode;
							goto IL_10F;
						}
						xmlSchemaObject = this.FindSchemaInfo(nodeToValidate as XmlElement);
						if (xmlSchemaObject == null)
						{
							throw new XmlSchemaValidationException(SR.XmlDocument_NoNodeSchemaInfo, null, nodeToValidate);
						}
						goto IL_10F;
					}
				}
			}
			else
			{
				if (nodeType == XmlNodeType.Document)
				{
					xmlSchemaValidationFlags |= XmlSchemaValidationFlags.ProcessIdentityConstraints;
					goto IL_10F;
				}
				if (nodeType == XmlNodeType.DocumentFragment)
				{
					goto IL_10F;
				}
			}
			throw new InvalidOperationException(SR.Format(SR.XmlDocument_ValidateInvalidNodeType, null));
			IL_10F:
			this._isValid = true;
			this.CreateValidator(xmlSchemaObject, xmlSchemaValidationFlags);
			if (this._psviAugmentation)
			{
				if (this._schemaInfo == null)
				{
					this._schemaInfo = new XmlSchemaInfo();
				}
				this._attributeSchemaInfo = new XmlSchemaInfo();
			}
			this.ValidateNode(nodeToValidate);
			this._validator.EndValidation();
			return this._isValid;
		}

		// Token: 0x060019DB RID: 6619 RVA: 0x000EB1F8 File Offset: 0x000E9DF8
		public IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope)
		{
			IDictionary<string, string> namespacesInScope = this._nsManager.GetNamespacesInScope(scope);
			if (scope != XmlNamespaceScope.Local)
			{
				XmlNode xmlNode = this._startNode;
				while (xmlNode != null)
				{
					XmlNodeType nodeType = xmlNode.NodeType;
					if (nodeType != XmlNodeType.Element)
					{
						if (nodeType != XmlNodeType.Attribute)
						{
							xmlNode = xmlNode.ParentNode;
						}
						else
						{
							xmlNode = ((XmlAttribute)xmlNode).OwnerElement;
						}
					}
					else
					{
						XmlElement xmlElement = (XmlElement)xmlNode;
						if (xmlElement.HasAttributes)
						{
							XmlAttributeCollection attributes = xmlElement.Attributes;
							for (int i = 0; i < attributes.Count; i++)
							{
								XmlAttribute xmlAttribute = attributes[i];
								if (Ref.Equal(xmlAttribute.NamespaceURI, this._document.strReservedXmlns))
								{
									if (xmlAttribute.Prefix.Length == 0)
									{
										if (!namespacesInScope.ContainsKey(string.Empty))
										{
											namespacesInScope.Add(string.Empty, xmlAttribute.Value);
										}
									}
									else if (!namespacesInScope.ContainsKey(xmlAttribute.LocalName))
									{
										namespacesInScope.Add(xmlAttribute.LocalName, xmlAttribute.Value);
									}
								}
							}
						}
						xmlNode = xmlNode.ParentNode;
					}
				}
			}
			return namespacesInScope;
		}

		// Token: 0x060019DC RID: 6620 RVA: 0x000EB30C File Offset: 0x000E9F0C
		public string LookupNamespace(string prefix)
		{
			string text = this._nsManager.LookupNamespace(prefix);
			if (text == null)
			{
				text = this._startNode.GetNamespaceOfPrefixStrict(prefix);
			}
			return text;
		}

		// Token: 0x060019DD RID: 6621 RVA: 0x000EB338 File Offset: 0x000E9F38
		public string LookupPrefix(string namespaceName)
		{
			string text = this._nsManager.LookupPrefix(namespaceName);
			if (text == null)
			{
				text = this._startNode.GetPrefixOfNamespaceStrict(namespaceName);
			}
			return text;
		}

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x060019DE RID: 6622 RVA: 0x000EB363 File Offset: 0x000E9F63
		private IXmlNamespaceResolver NamespaceResolver
		{
			get
			{
				if (this._startNode == this._document)
				{
					return this._nsManager;
				}
				return this;
			}
		}

		// Token: 0x060019DF RID: 6623 RVA: 0x000EB37C File Offset: 0x000E9F7C
		private void CreateValidator(XmlSchemaObject partialValidationType, XmlSchemaValidationFlags validationFlags)
		{
			this._validator = new XmlSchemaValidator(this._nameTable, this._schemas, this.NamespaceResolver, validationFlags);
			this._validator.SourceUri = XmlConvert.ToUri(this._document.BaseURI);
			this._validator.XmlResolver = null;
			this._validator.ValidationEventHandler += this._internalEventHandler;
			this._validator.ValidationEventSender = this;
			if (partialValidationType != null)
			{
				this._validator.Initialize(partialValidationType);
				return;
			}
			this._validator.Initialize();
		}

		// Token: 0x060019E0 RID: 6624 RVA: 0x000EB408 File Offset: 0x000EA008
		private void ValidateNode(XmlNode node)
		{
			this._currentNode = node;
			switch (this._currentNode.NodeType)
			{
			case XmlNodeType.Element:
				this.ValidateElement();
				return;
			case XmlNodeType.Attribute:
			{
				XmlAttribute xmlAttribute = this._currentNode as XmlAttribute;
				this._validator.ValidateAttribute(xmlAttribute.LocalName, xmlAttribute.NamespaceURI, this._nodeValueGetter, this._attributeSchemaInfo);
				if (this._psviAugmentation)
				{
					xmlAttribute.XmlName = this._document.AddAttrXmlName(xmlAttribute.Prefix, xmlAttribute.LocalName, xmlAttribute.NamespaceURI, this._attributeSchemaInfo);
					return;
				}
				return;
			}
			case XmlNodeType.Text:
				this._validator.ValidateText(this._nodeValueGetter);
				return;
			case XmlNodeType.CDATA:
				this._validator.ValidateText(this._nodeValueGetter);
				return;
			case XmlNodeType.EntityReference:
			case XmlNodeType.DocumentFragment:
				for (XmlNode xmlNode = node.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
				{
					this.ValidateNode(xmlNode);
				}
				return;
			case XmlNodeType.ProcessingInstruction:
			case XmlNodeType.Comment:
				return;
			case XmlNodeType.Document:
			{
				XmlElement documentElement = ((XmlDocument)node).DocumentElement;
				if (documentElement == null)
				{
					throw new InvalidOperationException(SR.Format(SR.Xml_InvalidXmlDocument, SR.Xdom_NoRootEle));
				}
				this.ValidateNode(documentElement);
				return;
			}
			case XmlNodeType.Whitespace:
			case XmlNodeType.SignificantWhitespace:
				this._validator.ValidateWhitespace(this._nodeValueGetter);
				return;
			}
			throw new InvalidOperationException(SR.Format(SR.Xml_UnexpectedNodeType, this._currentNode.NodeType));
		}

		// Token: 0x060019E1 RID: 6625 RVA: 0x000EB578 File Offset: 0x000EA178
		private void ValidateElement()
		{
			this._nsManager.PushScope();
			XmlElement xmlElement = this._currentNode as XmlElement;
			XmlAttributeCollection attributes = xmlElement.Attributes;
			string xsiNil = null;
			string xsiType = null;
			for (int i = 0; i < attributes.Count; i++)
			{
				XmlAttribute xmlAttribute = attributes[i];
				string namespaceURI = xmlAttribute.NamespaceURI;
				string localName = xmlAttribute.LocalName;
				if (Ref.Equal(namespaceURI, this._nsXsi))
				{
					if (Ref.Equal(localName, this._xsiType))
					{
						xsiType = xmlAttribute.Value;
					}
					else if (Ref.Equal(localName, this._xsiNil))
					{
						xsiNil = xmlAttribute.Value;
					}
				}
				else if (Ref.Equal(namespaceURI, this._nsXmlNs))
				{
					this._nsManager.AddNamespace((xmlAttribute.Prefix.Length == 0) ? string.Empty : xmlAttribute.LocalName, xmlAttribute.Value);
				}
			}
			this._validator.ValidateElement(xmlElement.LocalName, xmlElement.NamespaceURI, this._schemaInfo, xsiType, xsiNil, null, null);
			this.ValidateAttributes(xmlElement);
			this._validator.ValidateEndOfAttributes(this._schemaInfo);
			for (XmlNode xmlNode = xmlElement.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
			{
				this.ValidateNode(xmlNode);
			}
			this._currentNode = xmlElement;
			this._validator.ValidateEndElement(this._schemaInfo);
			if (this._psviAugmentation)
			{
				xmlElement.XmlName = this._document.AddXmlName(xmlElement.Prefix, xmlElement.LocalName, xmlElement.NamespaceURI, this._schemaInfo);
				if (this._schemaInfo.IsDefault)
				{
					XmlText newChild = this._document.CreateTextNode(this._schemaInfo.SchemaElement.ElementDecl.DefaultValueRaw);
					xmlElement.AppendChild(newChild);
				}
			}
			this._nsManager.PopScope();
		}

		// Token: 0x060019E2 RID: 6626 RVA: 0x000EB740 File Offset: 0x000EA340
		private void ValidateAttributes(XmlElement elementNode)
		{
			XmlAttributeCollection attributes = elementNode.Attributes;
			for (int i = 0; i < attributes.Count; i++)
			{
				XmlAttribute xmlAttribute = attributes[i];
				this._currentNode = xmlAttribute;
				if (!Ref.Equal(xmlAttribute.NamespaceURI, this._nsXmlNs))
				{
					this._validator.ValidateAttribute(xmlAttribute.LocalName, xmlAttribute.NamespaceURI, this._nodeValueGetter, this._attributeSchemaInfo);
					if (this._psviAugmentation)
					{
						xmlAttribute.XmlName = this._document.AddAttrXmlName(xmlAttribute.Prefix, xmlAttribute.LocalName, xmlAttribute.NamespaceURI, this._attributeSchemaInfo);
					}
				}
			}
			if (this._psviAugmentation)
			{
				if (this._defaultAttributes == null)
				{
					this._defaultAttributes = new ArrayList();
				}
				else
				{
					this._defaultAttributes.Clear();
				}
				this._validator.GetUnspecifiedDefaultAttributes(this._defaultAttributes);
				for (int j = 0; j < this._defaultAttributes.Count; j++)
				{
					XmlSchemaAttribute xmlSchemaAttribute = this._defaultAttributes[j] as XmlSchemaAttribute;
					XmlQualifiedName qualifiedName = xmlSchemaAttribute.QualifiedName;
					XmlAttribute xmlAttribute = this._document.CreateDefaultAttribute(this.GetDefaultPrefix(qualifiedName.Namespace), qualifiedName.Name, qualifiedName.Namespace);
					this.SetDefaultAttributeSchemaInfo(xmlSchemaAttribute);
					xmlAttribute.XmlName = this._document.AddAttrXmlName(xmlAttribute.Prefix, xmlAttribute.LocalName, xmlAttribute.NamespaceURI, this._attributeSchemaInfo);
					xmlAttribute.AppendChild(this._document.CreateTextNode(xmlSchemaAttribute.AttDef.DefaultValueRaw));
					attributes.Append(xmlAttribute);
					XmlUnspecifiedAttribute xmlUnspecifiedAttribute = xmlAttribute as XmlUnspecifiedAttribute;
					if (xmlUnspecifiedAttribute != null)
					{
						xmlUnspecifiedAttribute.SetSpecified(false);
					}
				}
			}
		}

		// Token: 0x060019E3 RID: 6627 RVA: 0x000EB8EC File Offset: 0x000EA4EC
		private void SetDefaultAttributeSchemaInfo(XmlSchemaAttribute schemaAttribute)
		{
			this._attributeSchemaInfo.Clear();
			this._attributeSchemaInfo.IsDefault = true;
			this._attributeSchemaInfo.IsNil = false;
			this._attributeSchemaInfo.SchemaType = schemaAttribute.AttributeSchemaType;
			this._attributeSchemaInfo.SchemaAttribute = schemaAttribute;
			SchemaAttDef attDef = schemaAttribute.AttDef;
			if (attDef.Datatype.Variety == XmlSchemaDatatypeVariety.Union)
			{
				XsdSimpleValue xsdSimpleValue = attDef.DefaultValueTyped as XsdSimpleValue;
				this._attributeSchemaInfo.MemberType = xsdSimpleValue.XmlType;
			}
			this._attributeSchemaInfo.Validity = XmlSchemaValidity.Valid;
		}

		// Token: 0x060019E4 RID: 6628 RVA: 0x000EB978 File Offset: 0x000EA578
		private string GetDefaultPrefix(string attributeNS)
		{
			IDictionary<string, string> namespacesInScope = this.NamespaceResolver.GetNamespacesInScope(XmlNamespaceScope.All);
			string text = null;
			attributeNS = this._nameTable.Add(attributeNS);
			foreach (KeyValuePair<string, string> keyValuePair in namespacesInScope)
			{
				string text2 = this._nameTable.Add(keyValuePair.Value);
				if (text2 == attributeNS)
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

		// Token: 0x060019E5 RID: 6629 RVA: 0x000EBA08 File Offset: 0x000EA608
		private object GetNodeValue()
		{
			return this._currentNode.Value;
		}

		// Token: 0x060019E6 RID: 6630 RVA: 0x000EBA18 File Offset: 0x000EA618
		private XmlSchemaObject FindSchemaInfo(XmlElement elementToValidate)
		{
			this._isPartialTreeValid = true;
			int num = 0;
			XmlNode parentNode = elementToValidate.ParentNode;
			IXmlSchemaInfo schemaInfo;
			do
			{
				schemaInfo = parentNode.SchemaInfo;
				if (schemaInfo.SchemaElement != null || schemaInfo.SchemaType != null)
				{
					break;
				}
				this.CheckNodeSequenceCapacity(num);
				this._nodeSequenceToValidate[num++] = parentNode;
				parentNode = parentNode.ParentNode;
			}
			while (parentNode != null);
			if (parentNode == null)
			{
				num--;
				this._nodeSequenceToValidate[num] = null;
				return this.GetTypeFromAncestors(elementToValidate, null, num);
			}
			this.CheckNodeSequenceCapacity(num);
			this._nodeSequenceToValidate[num++] = parentNode;
			XmlSchemaObject xmlSchemaObject = schemaInfo.SchemaElement;
			if (xmlSchemaObject == null)
			{
				xmlSchemaObject = schemaInfo.SchemaType;
			}
			return this.GetTypeFromAncestors(elementToValidate, xmlSchemaObject, num);
		}

		// Token: 0x060019E7 RID: 6631 RVA: 0x000EBABC File Offset: 0x000EA6BC
		private void CheckNodeSequenceCapacity(int currentIndex)
		{
			if (this._nodeSequenceToValidate == null)
			{
				this._nodeSequenceToValidate = new XmlNode[4];
				return;
			}
			if (currentIndex >= this._nodeSequenceToValidate.Length - 1)
			{
				XmlNode[] array = new XmlNode[this._nodeSequenceToValidate.Length * 2];
				Array.Copy(this._nodeSequenceToValidate, array, this._nodeSequenceToValidate.Length);
				this._nodeSequenceToValidate = array;
			}
		}

		// Token: 0x060019E8 RID: 6632 RVA: 0x000EBB18 File Offset: 0x000EA718
		private XmlSchemaAttribute FindSchemaInfo(XmlAttribute attributeToValidate)
		{
			XmlElement ownerElement = attributeToValidate.OwnerElement;
			XmlSchemaObject schemaObject = this.FindSchemaInfo(ownerElement);
			XmlSchemaComplexType complexType = this.GetComplexType(schemaObject);
			if (complexType == null)
			{
				return null;
			}
			XmlQualifiedName xmlQualifiedName = new XmlQualifiedName(attributeToValidate.LocalName, attributeToValidate.NamespaceURI);
			XmlSchemaAttribute xmlSchemaAttribute = complexType.AttributeUses[xmlQualifiedName] as XmlSchemaAttribute;
			if (xmlSchemaAttribute == null)
			{
				XmlSchemaAnyAttribute attributeWildcard = complexType.AttributeWildcard;
				if (attributeWildcard != null && attributeWildcard.NamespaceList.Allows(xmlQualifiedName))
				{
					xmlSchemaAttribute = (this._schemas.GlobalAttributes[xmlQualifiedName] as XmlSchemaAttribute);
				}
			}
			return xmlSchemaAttribute;
		}

		// Token: 0x060019E9 RID: 6633 RVA: 0x000EBBA0 File Offset: 0x000EA7A0
		private XmlSchemaObject GetTypeFromAncestors(XmlElement elementToValidate, XmlSchemaObject ancestorType, int ancestorsCount)
		{
			this._validator = this.CreateTypeFinderValidator(ancestorType);
			this._schemaInfo = new XmlSchemaInfo();
			int num = ancestorsCount - 1;
			bool flag = this.AncestorTypeHasWildcard(ancestorType);
			for (int i = num; i >= 0; i--)
			{
				XmlNode xmlNode = this._nodeSequenceToValidate[i];
				XmlElement xmlElement = xmlNode as XmlElement;
				this.ValidateSingleElement(xmlElement, false, this._schemaInfo);
				if (!flag)
				{
					xmlElement.XmlName = this._document.AddXmlName(xmlElement.Prefix, xmlElement.LocalName, xmlElement.NamespaceURI, this._schemaInfo);
					flag = this.AncestorTypeHasWildcard(this._schemaInfo.SchemaElement);
				}
				this._validator.ValidateEndOfAttributes(null);
				if (i > 0)
				{
					this.ValidateChildrenTillNextAncestor(xmlNode, this._nodeSequenceToValidate[i - 1]);
				}
				else
				{
					this.ValidateChildrenTillNextAncestor(xmlNode, elementToValidate);
				}
			}
			this.ValidateSingleElement(elementToValidate, false, this._schemaInfo);
			XmlSchemaObject xmlSchemaObject;
			if (this._schemaInfo.SchemaElement != null)
			{
				xmlSchemaObject = this._schemaInfo.SchemaElement;
			}
			else
			{
				xmlSchemaObject = this._schemaInfo.SchemaType;
			}
			if (xmlSchemaObject == null)
			{
				if (this._validator.CurrentProcessContents == XmlSchemaContentProcessing.Skip)
				{
					if (this._isPartialTreeValid)
					{
						return XmlSchemaComplexType.AnyTypeSkip;
					}
				}
				else if (this._validator.CurrentProcessContents == XmlSchemaContentProcessing.Lax)
				{
					return XmlSchemaComplexType.AnyType;
				}
			}
			return xmlSchemaObject;
		}

		// Token: 0x060019EA RID: 6634 RVA: 0x000EBCE0 File Offset: 0x000EA8E0
		private bool AncestorTypeHasWildcard(XmlSchemaObject ancestorType)
		{
			XmlSchemaComplexType complexType = this.GetComplexType(ancestorType);
			return ancestorType != null && complexType.HasWildCard;
		}

		// Token: 0x060019EB RID: 6635 RVA: 0x000EBD00 File Offset: 0x000EA900
		private XmlSchemaComplexType GetComplexType(XmlSchemaObject schemaObject)
		{
			if (schemaObject == null)
			{
				return null;
			}
			XmlSchemaElement xmlSchemaElement = schemaObject as XmlSchemaElement;
			XmlSchemaComplexType result;
			if (xmlSchemaElement != null)
			{
				result = (xmlSchemaElement.ElementSchemaType as XmlSchemaComplexType);
			}
			else
			{
				result = (schemaObject as XmlSchemaComplexType);
			}
			return result;
		}

		// Token: 0x060019EC RID: 6636 RVA: 0x000EBD34 File Offset: 0x000EA934
		private void ValidateSingleElement(XmlElement elementNode, bool skipToEnd, XmlSchemaInfo newSchemaInfo)
		{
			this._nsManager.PushScope();
			XmlAttributeCollection attributes = elementNode.Attributes;
			string xsiNil = null;
			string xsiType = null;
			for (int i = 0; i < attributes.Count; i++)
			{
				XmlAttribute xmlAttribute = attributes[i];
				string namespaceURI = xmlAttribute.NamespaceURI;
				string localName = xmlAttribute.LocalName;
				if (Ref.Equal(namespaceURI, this._nsXsi))
				{
					if (Ref.Equal(localName, this._xsiType))
					{
						xsiType = xmlAttribute.Value;
					}
					else if (Ref.Equal(localName, this._xsiNil))
					{
						xsiNil = xmlAttribute.Value;
					}
				}
				else if (Ref.Equal(namespaceURI, this._nsXmlNs))
				{
					this._nsManager.AddNamespace((xmlAttribute.Prefix.Length == 0) ? string.Empty : xmlAttribute.LocalName, xmlAttribute.Value);
				}
			}
			this._validator.ValidateElement(elementNode.LocalName, elementNode.NamespaceURI, newSchemaInfo, xsiType, xsiNil, null, null);
			if (skipToEnd)
			{
				this._validator.ValidateEndOfAttributes(newSchemaInfo);
				this._validator.SkipToEndElement(newSchemaInfo);
				this._nsManager.PopScope();
			}
		}

		// Token: 0x060019ED RID: 6637 RVA: 0x000EBE4C File Offset: 0x000EAA4C
		private void ValidateChildrenTillNextAncestor(XmlNode parentNode, XmlNode childToStopAt)
		{
			XmlNode xmlNode = parentNode.FirstChild;
			while (xmlNode != null && xmlNode != childToStopAt)
			{
				switch (xmlNode.NodeType)
				{
				case XmlNodeType.Element:
					this.ValidateSingleElement(xmlNode as XmlElement, true, null);
					break;
				case XmlNodeType.Attribute:
				case XmlNodeType.Entity:
				case XmlNodeType.Document:
				case XmlNodeType.DocumentType:
				case XmlNodeType.DocumentFragment:
				case XmlNodeType.Notation:
					goto IL_9C;
				case XmlNodeType.Text:
				case XmlNodeType.CDATA:
					this._validator.ValidateText(xmlNode.Value);
					break;
				case XmlNodeType.EntityReference:
					this.ValidateChildrenTillNextAncestor(xmlNode, childToStopAt);
					break;
				case XmlNodeType.ProcessingInstruction:
				case XmlNodeType.Comment:
					break;
				case XmlNodeType.Whitespace:
				case XmlNodeType.SignificantWhitespace:
					this._validator.ValidateWhitespace(xmlNode.Value);
					break;
				default:
					goto IL_9C;
				}
				xmlNode = xmlNode.NextSibling;
				continue;
				IL_9C:
				throw new InvalidOperationException(SR.Format(SR.Xml_UnexpectedNodeType, this._currentNode.NodeType));
			}
		}

		// Token: 0x060019EE RID: 6638 RVA: 0x000EBF24 File Offset: 0x000EAB24
		private XmlSchemaValidator CreateTypeFinderValidator(XmlSchemaObject partialValidationType)
		{
			XmlSchemaValidator xmlSchemaValidator = new XmlSchemaValidator(this._document.NameTable, this._document.Schemas, this._nsManager, XmlSchemaValidationFlags.None);
			xmlSchemaValidator.ValidationEventHandler += this.TypeFinderCallBack;
			if (partialValidationType != null)
			{
				xmlSchemaValidator.Initialize(partialValidationType);
			}
			else
			{
				xmlSchemaValidator.Initialize();
			}
			return xmlSchemaValidator;
		}

		// Token: 0x060019EF RID: 6639 RVA: 0x000EBF79 File Offset: 0x000EAB79
		private void TypeFinderCallBack(object sender, ValidationEventArgs arg)
		{
			if (arg.Severity == XmlSeverityType.Error)
			{
				this._isPartialTreeValid = false;
			}
		}

		// Token: 0x060019F0 RID: 6640 RVA: 0x000EBF8C File Offset: 0x000EAB8C
		private void InternalValidationCallBack(object sender, ValidationEventArgs arg)
		{
			if (arg.Severity == XmlSeverityType.Error)
			{
				this._isValid = false;
			}
			XmlSchemaValidationException ex = arg.Exception as XmlSchemaValidationException;
			ex.SetSourceObject(this._currentNode);
			if (this._eventHandler != null)
			{
				this._eventHandler(sender, arg);
				return;
			}
			if (arg.Severity == XmlSeverityType.Error)
			{
				throw ex;
			}
		}

		// Token: 0x04000D7C RID: 3452
		private XmlSchemaValidator _validator;

		// Token: 0x04000D7D RID: 3453
		private readonly XmlSchemaSet _schemas;

		// Token: 0x04000D7E RID: 3454
		private readonly XmlNamespaceManager _nsManager;

		// Token: 0x04000D7F RID: 3455
		private readonly XmlNameTable _nameTable;

		// Token: 0x04000D80 RID: 3456
		private ArrayList _defaultAttributes;

		// Token: 0x04000D81 RID: 3457
		private readonly XmlValueGetter _nodeValueGetter;

		// Token: 0x04000D82 RID: 3458
		private XmlSchemaInfo _attributeSchemaInfo;

		// Token: 0x04000D83 RID: 3459
		private XmlSchemaInfo _schemaInfo;

		// Token: 0x04000D84 RID: 3460
		private readonly ValidationEventHandler _eventHandler;

		// Token: 0x04000D85 RID: 3461
		private readonly ValidationEventHandler _internalEventHandler;

		// Token: 0x04000D86 RID: 3462
		private XmlNode _startNode;

		// Token: 0x04000D87 RID: 3463
		private XmlNode _currentNode;

		// Token: 0x04000D88 RID: 3464
		private readonly XmlDocument _document;

		// Token: 0x04000D89 RID: 3465
		private XmlNode[] _nodeSequenceToValidate;

		// Token: 0x04000D8A RID: 3466
		private bool _isPartialTreeValid;

		// Token: 0x04000D8B RID: 3467
		private bool _psviAugmentation;

		// Token: 0x04000D8C RID: 3468
		private bool _isValid;

		// Token: 0x04000D8D RID: 3469
		private readonly string _nsXmlNs;

		// Token: 0x04000D8E RID: 3470
		private readonly string _nsXsi;

		// Token: 0x04000D8F RID: 3471
		private readonly string _xsiType;

		// Token: 0x04000D90 RID: 3472
		private readonly string _xsiNil;
	}
}
