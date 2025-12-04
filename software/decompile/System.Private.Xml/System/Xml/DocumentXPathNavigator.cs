using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Xml.Schema;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x02000240 RID: 576
	internal sealed class DocumentXPathNavigator : XPathNavigator, IHasXmlNode
	{
		// Token: 0x0600182A RID: 6186 RVA: 0x000E51A3 File Offset: 0x000E3DA3
		public DocumentXPathNavigator(XmlDocument document, XmlNode node)
		{
			this._document = document;
			this.ResetPosition(node);
		}

		// Token: 0x0600182B RID: 6187 RVA: 0x000E51B9 File Offset: 0x000E3DB9
		public DocumentXPathNavigator(DocumentXPathNavigator other)
		{
			this._document = other._document;
			this._source = other._source;
			this._attributeIndex = other._attributeIndex;
			this._namespaceParent = other._namespaceParent;
		}

		// Token: 0x0600182C RID: 6188 RVA: 0x000E51F1 File Offset: 0x000E3DF1
		public override XPathNavigator Clone()
		{
			return new DocumentXPathNavigator(this);
		}

		// Token: 0x0600182D RID: 6189 RVA: 0x000E51FC File Offset: 0x000E3DFC
		public override void SetValue(string value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			XmlNode source = this._source;
			switch (source.NodeType)
			{
			case XmlNodeType.Element:
			case XmlNodeType.ProcessingInstruction:
			case XmlNodeType.Comment:
				break;
			case XmlNodeType.Attribute:
				if (!((XmlAttribute)source).IsNamespace)
				{
					source.InnerText = value;
					return;
				}
				goto IL_B3;
			case XmlNodeType.Text:
			case XmlNodeType.CDATA:
			case XmlNodeType.Whitespace:
			case XmlNodeType.SignificantWhitespace:
			{
				this.CalibrateText();
				source = this._source;
				XmlNode xmlNode = this.TextEnd(source);
				if (source != xmlNode)
				{
					if (source.IsReadOnly)
					{
						throw new InvalidOperationException(SR.Xdom_Node_Modify_ReadOnly);
					}
					DocumentXPathNavigator.DeleteToFollowingSibling(source.NextSibling, xmlNode);
				}
				break;
			}
			case XmlNodeType.EntityReference:
			case XmlNodeType.Entity:
			case XmlNodeType.Document:
			case XmlNodeType.DocumentType:
			case XmlNodeType.DocumentFragment:
			case XmlNodeType.Notation:
				goto IL_B3;
			default:
				goto IL_B3;
			}
			source.InnerText = value;
			return;
			IL_B3:
			throw new InvalidOperationException(SR.Xpn_BadPosition);
		}

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x0600182E RID: 6190 RVA: 0x000E52C6 File Offset: 0x000E3EC6
		public override XmlNameTable NameTable
		{
			get
			{
				return this._document.NameTable;
			}
		}

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x0600182F RID: 6191 RVA: 0x000E52D3 File Offset: 0x000E3ED3
		public override XPathNodeType NodeType
		{
			get
			{
				this.CalibrateText();
				return this._source.XPNodeType;
			}
		}

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x06001830 RID: 6192 RVA: 0x000E52E6 File Offset: 0x000E3EE6
		public override string LocalName
		{
			get
			{
				return this._source.XPLocalName;
			}
		}

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x06001831 RID: 6193 RVA: 0x000E52F4 File Offset: 0x000E3EF4
		public override string NamespaceURI
		{
			get
			{
				XmlAttribute xmlAttribute = this._source as XmlAttribute;
				if (xmlAttribute != null && xmlAttribute.IsNamespace)
				{
					return string.Empty;
				}
				return this._source.NamespaceURI;
			}
		}

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x06001832 RID: 6194 RVA: 0x000E532C File Offset: 0x000E3F2C
		public override string Name
		{
			get
			{
				XmlNodeType nodeType = this._source.NodeType;
				if (nodeType != XmlNodeType.Element)
				{
					if (nodeType != XmlNodeType.Attribute)
					{
						if (nodeType != XmlNodeType.ProcessingInstruction)
						{
							return string.Empty;
						}
					}
					else
					{
						if (!((XmlAttribute)this._source).IsNamespace)
						{
							return this._source.Name;
						}
						string localName = this._source.LocalName;
						if (Ref.Equal(localName, this._document.strXmlns))
						{
							return string.Empty;
						}
						return localName;
					}
				}
				return this._source.Name;
			}
		}

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x06001833 RID: 6195 RVA: 0x000E53A8 File Offset: 0x000E3FA8
		public override string Prefix
		{
			get
			{
				XmlAttribute xmlAttribute = this._source as XmlAttribute;
				if (xmlAttribute != null && xmlAttribute.IsNamespace)
				{
					return string.Empty;
				}
				return this._source.Prefix;
			}
		}

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x06001834 RID: 6196 RVA: 0x000E53E0 File Offset: 0x000E3FE0
		public override string Value
		{
			get
			{
				XmlNodeType nodeType = this._source.NodeType;
				if (nodeType != XmlNodeType.Element)
				{
					if (nodeType - XmlNodeType.Text > 1)
					{
						switch (nodeType)
						{
						case XmlNodeType.Document:
							return this.ValueDocument;
						case XmlNodeType.DocumentFragment:
							goto IL_39;
						case XmlNodeType.Whitespace:
						case XmlNodeType.SignificantWhitespace:
							goto IL_4C;
						}
						return this._source.Value;
					}
					IL_4C:
					return this.ValueText;
				}
				IL_39:
				return this._source.InnerText;
			}
		}

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x06001835 RID: 6197 RVA: 0x000E544C File Offset: 0x000E404C
		private string ValueDocument
		{
			get
			{
				XmlElement documentElement = this._document.DocumentElement;
				if (documentElement != null)
				{
					return documentElement.InnerText;
				}
				return string.Empty;
			}
		}

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x06001836 RID: 6198 RVA: 0x000E5474 File Offset: 0x000E4074
		private string ValueText
		{
			get
			{
				this.CalibrateText();
				string text = this._source.Value;
				XmlNode xmlNode = this.NextSibling(this._source);
				if (xmlNode != null && xmlNode.IsText)
				{
					StringBuilder stringBuilder = new StringBuilder(text);
					do
					{
						stringBuilder.Append(xmlNode.Value);
						xmlNode = this.NextSibling(xmlNode);
					}
					while (xmlNode != null && xmlNode.IsText);
					text = stringBuilder.ToString();
				}
				return text;
			}
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x06001837 RID: 6199 RVA: 0x000E54DA File Offset: 0x000E40DA
		public override string BaseURI
		{
			get
			{
				return this._source.BaseURI;
			}
		}

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x06001838 RID: 6200 RVA: 0x000E54E8 File Offset: 0x000E40E8
		public override bool IsEmptyElement
		{
			get
			{
				XmlElement xmlElement = this._source as XmlElement;
				return xmlElement != null && xmlElement.IsEmpty;
			}
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x06001839 RID: 6201 RVA: 0x000E550C File Offset: 0x000E410C
		public override string XmlLang
		{
			get
			{
				return this._source.XmlLang;
			}
		}

		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x0600183A RID: 6202 RVA: 0x000E5519 File Offset: 0x000E4119
		public override object UnderlyingObject
		{
			get
			{
				this.CalibrateText();
				return this._source;
			}
		}

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x0600183B RID: 6203 RVA: 0x000E5528 File Offset: 0x000E4128
		public override bool HasAttributes
		{
			get
			{
				XmlElement xmlElement = this._source as XmlElement;
				if (xmlElement != null && xmlElement.HasAttributes)
				{
					XmlAttributeCollection attributes = xmlElement.Attributes;
					for (int i = 0; i < attributes.Count; i++)
					{
						XmlAttribute xmlAttribute = attributes[i];
						if (!xmlAttribute.IsNamespace)
						{
							return true;
						}
					}
				}
				return false;
			}
		}

		// Token: 0x0600183C RID: 6204 RVA: 0x000E5577 File Offset: 0x000E4177
		public override string GetAttribute(string localName, string namespaceURI)
		{
			return this._source.GetXPAttribute(localName, namespaceURI);
		}

		// Token: 0x0600183D RID: 6205 RVA: 0x000E5588 File Offset: 0x000E4188
		public override bool MoveToAttribute(string localName, string namespaceURI)
		{
			XmlElement xmlElement = this._source as XmlElement;
			if (xmlElement != null && xmlElement.HasAttributes)
			{
				XmlAttributeCollection attributes = xmlElement.Attributes;
				int i = 0;
				while (i < attributes.Count)
				{
					XmlAttribute xmlAttribute = attributes[i];
					if (xmlAttribute.LocalName == localName && xmlAttribute.NamespaceURI == namespaceURI)
					{
						if (!xmlAttribute.IsNamespace)
						{
							this._source = xmlAttribute;
							this._attributeIndex = i;
							return true;
						}
						return false;
					}
					else
					{
						i++;
					}
				}
			}
			return false;
		}

		// Token: 0x0600183E RID: 6206 RVA: 0x000E5604 File Offset: 0x000E4204
		public override bool MoveToFirstAttribute()
		{
			XmlElement xmlElement = this._source as XmlElement;
			if (xmlElement != null && xmlElement.HasAttributes)
			{
				XmlAttributeCollection attributes = xmlElement.Attributes;
				for (int i = 0; i < attributes.Count; i++)
				{
					XmlAttribute xmlAttribute = attributes[i];
					if (!xmlAttribute.IsNamespace)
					{
						this._source = xmlAttribute;
						this._attributeIndex = i;
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600183F RID: 6207 RVA: 0x000E5664 File Offset: 0x000E4264
		public override bool MoveToNextAttribute()
		{
			XmlAttribute xmlAttribute = this._source as XmlAttribute;
			if (xmlAttribute == null || xmlAttribute.IsNamespace)
			{
				return false;
			}
			XmlAttributeCollection xmlAttributeCollection;
			if (!DocumentXPathNavigator.CheckAttributePosition(xmlAttribute, out xmlAttributeCollection, this._attributeIndex) && !DocumentXPathNavigator.ResetAttributePosition(xmlAttribute, xmlAttributeCollection, out this._attributeIndex))
			{
				return false;
			}
			for (int i = this._attributeIndex + 1; i < xmlAttributeCollection.Count; i++)
			{
				xmlAttribute = xmlAttributeCollection[i];
				if (!xmlAttribute.IsNamespace)
				{
					this._source = xmlAttribute;
					this._attributeIndex = i;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001840 RID: 6208 RVA: 0x000E56E4 File Offset: 0x000E42E4
		public override string GetNamespace(string name)
		{
			XmlNode xmlNode = this._source;
			while (xmlNode != null && xmlNode.NodeType != XmlNodeType.Element)
			{
				XmlAttribute xmlAttribute = xmlNode as XmlAttribute;
				if (xmlAttribute != null)
				{
					xmlNode = xmlAttribute.OwnerElement;
				}
				else
				{
					xmlNode = xmlNode.ParentNode;
				}
			}
			XmlElement xmlElement = xmlNode as XmlElement;
			if (xmlElement != null)
			{
				string localName;
				if (name != null && name.Length != 0)
				{
					localName = name;
				}
				else
				{
					localName = this._document.strXmlns;
				}
				string strReservedXmlns = this._document.strReservedXmlns;
				XmlAttribute attributeNode;
				for (;;)
				{
					attributeNode = xmlElement.GetAttributeNode(localName, strReservedXmlns);
					if (attributeNode != null)
					{
						break;
					}
					xmlElement = (xmlElement.ParentNode as XmlElement);
					if (xmlElement == null)
					{
						goto IL_87;
					}
				}
				return attributeNode.Value;
			}
			IL_87:
			if (name == this._document.strXml)
			{
				return this._document.strReservedXml;
			}
			if (name == this._document.strXmlns)
			{
				return this._document.strReservedXmlns;
			}
			return string.Empty;
		}

		// Token: 0x06001841 RID: 6209 RVA: 0x000E57BC File Offset: 0x000E43BC
		public override bool MoveToNamespace(string name)
		{
			if (name == this._document.strXmlns)
			{
				return false;
			}
			XmlElement xmlElement = this._source as XmlElement;
			if (xmlElement != null)
			{
				string localName;
				if (name != null && name.Length != 0)
				{
					localName = name;
				}
				else
				{
					localName = this._document.strXmlns;
				}
				string strReservedXmlns = this._document.strReservedXmlns;
				XmlAttribute attributeNode;
				for (;;)
				{
					attributeNode = xmlElement.GetAttributeNode(localName, strReservedXmlns);
					if (attributeNode != null)
					{
						break;
					}
					xmlElement = (xmlElement.ParentNode as XmlElement);
					if (xmlElement == null)
					{
						goto Block_6;
					}
				}
				this._namespaceParent = (XmlElement)this._source;
				this._source = attributeNode;
				return true;
				Block_6:
				if (name == this._document.strXml)
				{
					this._namespaceParent = (XmlElement)this._source;
					this._source = this._document.NamespaceXml;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001842 RID: 6210 RVA: 0x000E5884 File Offset: 0x000E4484
		public override bool MoveToFirstNamespace(XPathNamespaceScope scope)
		{
			XmlElement xmlElement = this._source as XmlElement;
			if (xmlElement == null)
			{
				return false;
			}
			int maxValue = int.MaxValue;
			switch (scope)
			{
			case XPathNamespaceScope.All:
			{
				XmlAttributeCollection attributes = xmlElement.Attributes;
				if (!DocumentXPathNavigator.MoveToFirstNamespaceGlobal(ref attributes, ref maxValue))
				{
					this._source = this._document.NamespaceXml;
				}
				else
				{
					this._source = attributes[maxValue];
					this._attributeIndex = maxValue;
				}
				this._namespaceParent = xmlElement;
				break;
			}
			case XPathNamespaceScope.ExcludeXml:
			{
				XmlAttributeCollection attributes = xmlElement.Attributes;
				if (!DocumentXPathNavigator.MoveToFirstNamespaceGlobal(ref attributes, ref maxValue))
				{
					return false;
				}
				XmlAttribute xmlAttribute = attributes[maxValue];
				while (Ref.Equal(xmlAttribute.LocalName, this._document.strXml))
				{
					if (!DocumentXPathNavigator.MoveToNextNamespaceGlobal(ref attributes, ref maxValue))
					{
						return false;
					}
					xmlAttribute = attributes[maxValue];
				}
				this._source = xmlAttribute;
				this._attributeIndex = maxValue;
				this._namespaceParent = xmlElement;
				break;
			}
			case XPathNamespaceScope.Local:
			{
				if (!xmlElement.HasAttributes)
				{
					return false;
				}
				XmlAttributeCollection attributes = xmlElement.Attributes;
				if (!DocumentXPathNavigator.MoveToFirstNamespaceLocal(attributes, ref maxValue))
				{
					return false;
				}
				this._source = attributes[maxValue];
				this._attributeIndex = maxValue;
				this._namespaceParent = xmlElement;
				break;
			}
			default:
				return false;
			}
			return true;
		}

		// Token: 0x06001843 RID: 6211 RVA: 0x000E59A4 File Offset: 0x000E45A4
		private static bool MoveToFirstNamespaceLocal(XmlAttributeCollection attributes, ref int index)
		{
			for (int i = attributes.Count - 1; i >= 0; i--)
			{
				XmlAttribute xmlAttribute = attributes[i];
				if (xmlAttribute.IsNamespace)
				{
					index = i;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001844 RID: 6212 RVA: 0x000E59DC File Offset: 0x000E45DC
		private static bool MoveToFirstNamespaceGlobal(ref XmlAttributeCollection attributes, ref int index)
		{
			if (DocumentXPathNavigator.MoveToFirstNamespaceLocal(attributes, ref index))
			{
				return true;
			}
			for (XmlElement xmlElement = attributes.parent.ParentNode as XmlElement; xmlElement != null; xmlElement = (xmlElement.ParentNode as XmlElement))
			{
				if (xmlElement.HasAttributes)
				{
					attributes = xmlElement.Attributes;
					if (DocumentXPathNavigator.MoveToFirstNamespaceLocal(attributes, ref index))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06001845 RID: 6213 RVA: 0x000E5A38 File Offset: 0x000E4638
		public override bool MoveToNextNamespace(XPathNamespaceScope scope)
		{
			XmlAttribute xmlAttribute = this._source as XmlAttribute;
			if (xmlAttribute == null || !xmlAttribute.IsNamespace)
			{
				return false;
			}
			int attributeIndex = this._attributeIndex;
			XmlAttributeCollection xmlAttributeCollection;
			if (!DocumentXPathNavigator.CheckAttributePosition(xmlAttribute, out xmlAttributeCollection, attributeIndex) && !DocumentXPathNavigator.ResetAttributePosition(xmlAttribute, xmlAttributeCollection, out attributeIndex))
			{
				return false;
			}
			switch (scope)
			{
			case XPathNamespaceScope.All:
				while (DocumentXPathNavigator.MoveToNextNamespaceGlobal(ref xmlAttributeCollection, ref attributeIndex))
				{
					xmlAttribute = xmlAttributeCollection[attributeIndex];
					if (!this.PathHasDuplicateNamespace(xmlAttribute.OwnerElement, this._namespaceParent, xmlAttribute.LocalName))
					{
						this._source = xmlAttribute;
						this._attributeIndex = attributeIndex;
						return true;
					}
				}
				if (this.PathHasDuplicateNamespace(null, this._namespaceParent, this._document.strXml))
				{
					return false;
				}
				this._source = this._document.NamespaceXml;
				return true;
			case XPathNamespaceScope.ExcludeXml:
				while (DocumentXPathNavigator.MoveToNextNamespaceGlobal(ref xmlAttributeCollection, ref attributeIndex))
				{
					xmlAttribute = xmlAttributeCollection[attributeIndex];
					string localName = xmlAttribute.LocalName;
					if (!this.PathHasDuplicateNamespace(xmlAttribute.OwnerElement, this._namespaceParent, localName) && !Ref.Equal(localName, this._document.strXml))
					{
						this._source = xmlAttribute;
						this._attributeIndex = attributeIndex;
						return true;
					}
				}
				return false;
			case XPathNamespaceScope.Local:
				if (xmlAttribute.OwnerElement != this._namespaceParent)
				{
					return false;
				}
				if (!DocumentXPathNavigator.MoveToNextNamespaceLocal(xmlAttributeCollection, ref attributeIndex))
				{
					return false;
				}
				this._source = xmlAttributeCollection[attributeIndex];
				this._attributeIndex = attributeIndex;
				break;
			default:
				return false;
			}
			return true;
		}

		// Token: 0x06001846 RID: 6214 RVA: 0x000E5B8C File Offset: 0x000E478C
		private static bool MoveToNextNamespaceLocal(XmlAttributeCollection attributes, ref int index)
		{
			for (int i = index - 1; i >= 0; i--)
			{
				XmlAttribute xmlAttribute = attributes[i];
				if (xmlAttribute.IsNamespace)
				{
					index = i;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001847 RID: 6215 RVA: 0x000E5BC0 File Offset: 0x000E47C0
		private static bool MoveToNextNamespaceGlobal(ref XmlAttributeCollection attributes, ref int index)
		{
			if (DocumentXPathNavigator.MoveToNextNamespaceLocal(attributes, ref index))
			{
				return true;
			}
			for (XmlElement xmlElement = attributes.parent.ParentNode as XmlElement; xmlElement != null; xmlElement = (xmlElement.ParentNode as XmlElement))
			{
				if (xmlElement.HasAttributes)
				{
					attributes = xmlElement.Attributes;
					if (DocumentXPathNavigator.MoveToFirstNamespaceLocal(attributes, ref index))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06001848 RID: 6216 RVA: 0x000E5C1C File Offset: 0x000E481C
		private bool PathHasDuplicateNamespace(XmlElement top, XmlElement bottom, string localName)
		{
			XmlElement xmlElement = bottom;
			string strReservedXmlns = this._document.strReservedXmlns;
			while (xmlElement != null && xmlElement != top)
			{
				XmlAttribute attributeNode = xmlElement.GetAttributeNode(localName, strReservedXmlns);
				if (attributeNode != null)
				{
					return true;
				}
				xmlElement = (xmlElement.ParentNode as XmlElement);
			}
			return false;
		}

		// Token: 0x06001849 RID: 6217 RVA: 0x000E5C5C File Offset: 0x000E485C
		public override string LookupNamespace(string prefix)
		{
			string text = base.LookupNamespace(prefix);
			if (text != null)
			{
				text = this.NameTable.Add(text);
			}
			return text;
		}

		// Token: 0x0600184A RID: 6218 RVA: 0x000E5C84 File Offset: 0x000E4884
		public override bool MoveToNext()
		{
			XmlNode xmlNode = this.NextSibling(this._source);
			if (xmlNode == null)
			{
				return false;
			}
			if (xmlNode.IsText && this._source.IsText)
			{
				xmlNode = this.NextSibling(this.TextEnd(xmlNode));
				if (xmlNode == null)
				{
					return false;
				}
			}
			XmlNode parent = this.ParentNode(xmlNode);
			while (!DocumentXPathNavigator.IsValidChild(parent, xmlNode))
			{
				xmlNode = this.NextSibling(xmlNode);
				if (xmlNode == null)
				{
					return false;
				}
			}
			this._source = xmlNode;
			return true;
		}

		// Token: 0x0600184B RID: 6219 RVA: 0x000E5CF4 File Offset: 0x000E48F4
		public override bool MoveToPrevious()
		{
			XmlNode xmlNode = this.PreviousSibling(this._source);
			if (xmlNode == null)
			{
				return false;
			}
			if (xmlNode.IsText)
			{
				if (this._source.IsText)
				{
					xmlNode = this.PreviousSibling(this.TextStart(xmlNode));
					if (xmlNode == null)
					{
						return false;
					}
				}
				else
				{
					xmlNode = this.TextStart(xmlNode);
				}
			}
			XmlNode parent = this.ParentNode(xmlNode);
			while (!DocumentXPathNavigator.IsValidChild(parent, xmlNode))
			{
				xmlNode = this.PreviousSibling(xmlNode);
				if (xmlNode == null)
				{
					return false;
				}
			}
			this._source = xmlNode;
			return true;
		}

		// Token: 0x0600184C RID: 6220 RVA: 0x000E5D6C File Offset: 0x000E496C
		public override bool MoveToFirst()
		{
			if (this._source.NodeType == XmlNodeType.Attribute)
			{
				return false;
			}
			XmlNode xmlNode = this.ParentNode(this._source);
			if (xmlNode == null)
			{
				return false;
			}
			XmlNode xmlNode2 = this.FirstChild(xmlNode);
			while (!DocumentXPathNavigator.IsValidChild(xmlNode, xmlNode2))
			{
				xmlNode2 = this.NextSibling(xmlNode2);
				if (xmlNode2 == null)
				{
					return false;
				}
			}
			this._source = xmlNode2;
			return true;
		}

		// Token: 0x0600184D RID: 6221 RVA: 0x000E5DC4 File Offset: 0x000E49C4
		public override bool MoveToFirstChild()
		{
			XmlNodeType nodeType = this._source.NodeType;
			XmlNode xmlNode;
			if (nodeType != XmlNodeType.Element)
			{
				if (nodeType != XmlNodeType.Document && nodeType != XmlNodeType.DocumentFragment)
				{
					return false;
				}
				xmlNode = this.FirstChild(this._source);
				if (xmlNode == null)
				{
					return false;
				}
				while (!DocumentXPathNavigator.IsValidChild(this._source, xmlNode))
				{
					xmlNode = this.NextSibling(xmlNode);
					if (xmlNode == null)
					{
						return false;
					}
				}
			}
			else
			{
				xmlNode = this.FirstChild(this._source);
				if (xmlNode == null)
				{
					return false;
				}
			}
			this._source = xmlNode;
			return true;
		}

		// Token: 0x0600184E RID: 6222 RVA: 0x000E5E38 File Offset: 0x000E4A38
		public override bool MoveToParent()
		{
			XmlNode xmlNode = this.ParentNode(this._source);
			if (xmlNode != null)
			{
				this._source = xmlNode;
				return true;
			}
			XmlAttribute xmlAttribute = this._source as XmlAttribute;
			if (xmlAttribute != null)
			{
				xmlNode = (xmlAttribute.IsNamespace ? this._namespaceParent : xmlAttribute.OwnerElement);
				if (xmlNode != null)
				{
					this._source = xmlNode;
					this._namespaceParent = null;
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600184F RID: 6223 RVA: 0x000E5E98 File Offset: 0x000E4A98
		public override void MoveToRoot()
		{
			for (;;)
			{
				XmlNode xmlNode = this._source.ParentNode;
				if (xmlNode == null)
				{
					XmlAttribute xmlAttribute = this._source as XmlAttribute;
					if (xmlAttribute == null)
					{
						break;
					}
					xmlNode = (xmlAttribute.IsNamespace ? this._namespaceParent : xmlAttribute.OwnerElement);
					if (xmlNode == null)
					{
						break;
					}
				}
				this._source = xmlNode;
			}
			this._namespaceParent = null;
		}

		// Token: 0x06001850 RID: 6224 RVA: 0x000E5EF0 File Offset: 0x000E4AF0
		public override bool MoveTo(XPathNavigator other)
		{
			DocumentXPathNavigator documentXPathNavigator = other as DocumentXPathNavigator;
			if (documentXPathNavigator != null && this._document == documentXPathNavigator._document)
			{
				this._source = documentXPathNavigator._source;
				this._attributeIndex = documentXPathNavigator._attributeIndex;
				this._namespaceParent = documentXPathNavigator._namespaceParent;
				return true;
			}
			return false;
		}

		// Token: 0x06001851 RID: 6225 RVA: 0x000E5F3C File Offset: 0x000E4B3C
		public override bool MoveToId(string id)
		{
			XmlElement elementById = this._document.GetElementById(id);
			if (elementById != null)
			{
				this._source = elementById;
				this._namespaceParent = null;
				return true;
			}
			return false;
		}

		// Token: 0x06001852 RID: 6226 RVA: 0x000E5F6C File Offset: 0x000E4B6C
		public override bool MoveToChild(string localName, string namespaceUri)
		{
			if (this._source.NodeType == XmlNodeType.Attribute)
			{
				return false;
			}
			XmlNode xmlNode = this.FirstChild(this._source);
			if (xmlNode != null)
			{
				while (xmlNode.NodeType != XmlNodeType.Element || !(xmlNode.LocalName == localName) || !(xmlNode.NamespaceURI == namespaceUri))
				{
					xmlNode = this.NextSibling(xmlNode);
					if (xmlNode == null)
					{
						return false;
					}
				}
				this._source = xmlNode;
				return true;
			}
			return false;
		}

		// Token: 0x06001853 RID: 6227 RVA: 0x000E5FD4 File Offset: 0x000E4BD4
		public override bool MoveToChild(XPathNodeType type)
		{
			if (this._source.NodeType == XmlNodeType.Attribute)
			{
				return false;
			}
			XmlNode xmlNode = this.FirstChild(this._source);
			if (xmlNode != null)
			{
				int contentKindMask = XPathNavigator.GetContentKindMask(type);
				if (contentKindMask == 0)
				{
					return false;
				}
				while ((1 << (int)xmlNode.XPNodeType & contentKindMask) == 0)
				{
					xmlNode = this.NextSibling(xmlNode);
					if (xmlNode == null)
					{
						return false;
					}
				}
				this._source = xmlNode;
				return true;
			}
			return false;
		}

		// Token: 0x06001854 RID: 6228 RVA: 0x000E6034 File Offset: 0x000E4C34
		public override bool MoveToFollowing(string localName, string namespaceUri, XPathNavigator end)
		{
			XmlNode xmlNode = null;
			DocumentXPathNavigator documentXPathNavigator = end as DocumentXPathNavigator;
			if (documentXPathNavigator != null)
			{
				if (this._document != documentXPathNavigator._document)
				{
					return false;
				}
				XmlNodeType nodeType = documentXPathNavigator._source.NodeType;
				if (nodeType == XmlNodeType.Attribute)
				{
					documentXPathNavigator = (DocumentXPathNavigator)documentXPathNavigator.Clone();
					if (!documentXPathNavigator.MoveToNonDescendant())
					{
						return false;
					}
				}
				xmlNode = documentXPathNavigator._source;
			}
			XmlNode xmlNode2 = this._source;
			if (xmlNode2.NodeType == XmlNodeType.Attribute)
			{
				xmlNode2 = ((XmlAttribute)xmlNode2).OwnerElement;
				if (xmlNode2 == null)
				{
					return false;
				}
			}
			for (;;)
			{
				XmlNode firstChild = xmlNode2.FirstChild;
				if (firstChild != null)
				{
					xmlNode2 = firstChild;
				}
				else
				{
					XmlNode nextSibling;
					for (;;)
					{
						nextSibling = xmlNode2.NextSibling;
						if (nextSibling != null)
						{
							break;
						}
						XmlNode parentNode = xmlNode2.ParentNode;
						if (parentNode == null)
						{
							return false;
						}
						xmlNode2 = parentNode;
					}
					xmlNode2 = nextSibling;
				}
				if (xmlNode2 == xmlNode)
				{
					return false;
				}
				if (xmlNode2.NodeType == XmlNodeType.Element && !(xmlNode2.LocalName != localName) && !(xmlNode2.NamespaceURI != namespaceUri))
				{
					goto Block_13;
				}
			}
			return false;
			Block_13:
			this._source = xmlNode2;
			return true;
		}

		// Token: 0x06001855 RID: 6229 RVA: 0x000E6114 File Offset: 0x000E4D14
		public override bool MoveToFollowing(XPathNodeType type, XPathNavigator end)
		{
			XmlNode xmlNode = null;
			DocumentXPathNavigator documentXPathNavigator = end as DocumentXPathNavigator;
			if (documentXPathNavigator != null)
			{
				if (this._document != documentXPathNavigator._document)
				{
					return false;
				}
				XmlNodeType nodeType = documentXPathNavigator._source.NodeType;
				if (nodeType == XmlNodeType.Attribute)
				{
					documentXPathNavigator = (DocumentXPathNavigator)documentXPathNavigator.Clone();
					if (!documentXPathNavigator.MoveToNonDescendant())
					{
						return false;
					}
				}
				xmlNode = documentXPathNavigator._source;
			}
			int contentKindMask = XPathNavigator.GetContentKindMask(type);
			if (contentKindMask == 0)
			{
				return false;
			}
			XmlNode xmlNode2 = this._source;
			XmlNodeType nodeType2 = xmlNode2.NodeType;
			if (nodeType2 != XmlNodeType.Attribute)
			{
				if (nodeType2 - XmlNodeType.Text <= 1 || nodeType2 - XmlNodeType.Whitespace <= 1)
				{
					xmlNode2 = this.TextEnd(xmlNode2);
				}
			}
			else
			{
				xmlNode2 = ((XmlAttribute)xmlNode2).OwnerElement;
				if (xmlNode2 == null)
				{
					return false;
				}
			}
			for (;;)
			{
				XmlNode firstChild = xmlNode2.FirstChild;
				if (firstChild != null)
				{
					xmlNode2 = firstChild;
				}
				else
				{
					XmlNode nextSibling;
					for (;;)
					{
						nextSibling = xmlNode2.NextSibling;
						if (nextSibling != null)
						{
							break;
						}
						XmlNode parentNode = xmlNode2.ParentNode;
						if (parentNode == null)
						{
							return false;
						}
						xmlNode2 = parentNode;
					}
					xmlNode2 = nextSibling;
				}
				if (xmlNode2 == xmlNode)
				{
					return false;
				}
				if ((1 << (int)xmlNode2.XPNodeType & contentKindMask) != 0)
				{
					goto Block_14;
				}
			}
			return false;
			Block_14:
			this._source = xmlNode2;
			return true;
		}

		// Token: 0x06001856 RID: 6230 RVA: 0x000E6208 File Offset: 0x000E4E08
		public override bool MoveToNext(string localName, string namespaceUri)
		{
			XmlNode xmlNode = this.NextSibling(this._source);
			if (xmlNode == null)
			{
				return false;
			}
			while (xmlNode.NodeType != XmlNodeType.Element || !(xmlNode.LocalName == localName) || !(xmlNode.NamespaceURI == namespaceUri))
			{
				xmlNode = this.NextSibling(xmlNode);
				if (xmlNode == null)
				{
					return false;
				}
			}
			this._source = xmlNode;
			return true;
		}

		// Token: 0x06001857 RID: 6231 RVA: 0x000E6264 File Offset: 0x000E4E64
		public override bool MoveToNext(XPathNodeType type)
		{
			XmlNode xmlNode = this.NextSibling(this._source);
			if (xmlNode == null)
			{
				return false;
			}
			if (xmlNode.IsText && this._source.IsText)
			{
				xmlNode = this.NextSibling(this.TextEnd(xmlNode));
				if (xmlNode == null)
				{
					return false;
				}
			}
			int contentKindMask = XPathNavigator.GetContentKindMask(type);
			if (contentKindMask == 0)
			{
				return false;
			}
			while ((1 << (int)xmlNode.XPNodeType & contentKindMask) == 0)
			{
				xmlNode = this.NextSibling(xmlNode);
				if (xmlNode == null)
				{
					return false;
				}
			}
			this._source = xmlNode;
			return true;
		}

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x06001858 RID: 6232 RVA: 0x000E62DC File Offset: 0x000E4EDC
		public override bool HasChildren
		{
			get
			{
				XmlNodeType nodeType = this._source.NodeType;
				if (nodeType == XmlNodeType.Element)
				{
					return this.FirstChild(this._source) != null;
				}
				if (nodeType != XmlNodeType.Document && nodeType != XmlNodeType.DocumentFragment)
				{
					return false;
				}
				XmlNode xmlNode = this.FirstChild(this._source);
				if (xmlNode == null)
				{
					return false;
				}
				while (!DocumentXPathNavigator.IsValidChild(this._source, xmlNode))
				{
					xmlNode = this.NextSibling(xmlNode);
					if (xmlNode == null)
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x06001859 RID: 6233 RVA: 0x000E634C File Offset: 0x000E4F4C
		public override bool IsSamePosition(XPathNavigator other)
		{
			DocumentXPathNavigator documentXPathNavigator = other as DocumentXPathNavigator;
			if (documentXPathNavigator != null)
			{
				this.CalibrateText();
				documentXPathNavigator.CalibrateText();
				return this._source == documentXPathNavigator._source && this._namespaceParent == documentXPathNavigator._namespaceParent;
			}
			return false;
		}

		// Token: 0x0600185A RID: 6234 RVA: 0x000E6390 File Offset: 0x000E4F90
		public override bool IsDescendant(XPathNavigator other)
		{
			DocumentXPathNavigator documentXPathNavigator = other as DocumentXPathNavigator;
			return documentXPathNavigator != null && DocumentXPathNavigator.IsDescendant(this._source, documentXPathNavigator._source);
		}

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x0600185B RID: 6235 RVA: 0x000E63BA File Offset: 0x000E4FBA
		public override IXmlSchemaInfo SchemaInfo
		{
			get
			{
				return this._source.SchemaInfo;
			}
		}

		// Token: 0x0600185C RID: 6236 RVA: 0x000E63C8 File Offset: 0x000E4FC8
		public override bool CheckValidity(XmlSchemaSet schemas, ValidationEventHandler validationEventHandler)
		{
			XmlDocument xmlDocument;
			if (this._source.NodeType == XmlNodeType.Document)
			{
				xmlDocument = (XmlDocument)this._source;
			}
			else
			{
				xmlDocument = this._source.OwnerDocument;
				if (schemas != null)
				{
					throw new ArgumentException(SR.Format(SR.XPathDocument_SchemaSetNotAllowed, null));
				}
			}
			if (schemas == null && xmlDocument != null)
			{
				schemas = xmlDocument.Schemas;
			}
			if (schemas == null || schemas.Count == 0)
			{
				throw new InvalidOperationException(SR.XmlDocument_NoSchemaInfo);
			}
			return new DocumentSchemaValidator(xmlDocument, schemas, validationEventHandler)
			{
				PsviAugmentation = false
			}.Validate(this._source);
		}

		// Token: 0x0600185D RID: 6237 RVA: 0x000E6454 File Offset: 0x000E5054
		private static XmlNode OwnerNode(XmlNode node)
		{
			XmlNode parentNode = node.ParentNode;
			if (parentNode != null)
			{
				return parentNode;
			}
			XmlAttribute xmlAttribute = node as XmlAttribute;
			if (xmlAttribute != null)
			{
				return xmlAttribute.OwnerElement;
			}
			return null;
		}

		// Token: 0x0600185E RID: 6238 RVA: 0x000E6480 File Offset: 0x000E5080
		private static int GetDepth(XmlNode node)
		{
			int num = 0;
			for (XmlNode node2 = DocumentXPathNavigator.OwnerNode(node); node2 != null; node2 = DocumentXPathNavigator.OwnerNode(node2))
			{
				num++;
			}
			return num;
		}

		// Token: 0x0600185F RID: 6239 RVA: 0x000E64A8 File Offset: 0x000E50A8
		private XmlNodeOrder Compare(XmlNode node1, XmlNode node2)
		{
			if (node1.XPNodeType == XPathNodeType.Attribute)
			{
				if (node2.XPNodeType == XPathNodeType.Attribute)
				{
					XmlElement ownerElement = ((XmlAttribute)node1).OwnerElement;
					if (ownerElement.HasAttributes)
					{
						XmlAttributeCollection attributes = ownerElement.Attributes;
						for (int i = 0; i < attributes.Count; i++)
						{
							XmlAttribute xmlAttribute = attributes[i];
							if (xmlAttribute == node1)
							{
								return XmlNodeOrder.Before;
							}
							if (xmlAttribute == node2)
							{
								return XmlNodeOrder.After;
							}
						}
					}
					return XmlNodeOrder.Unknown;
				}
				return XmlNodeOrder.Before;
			}
			else
			{
				if (node2.XPNodeType == XPathNodeType.Attribute)
				{
					return XmlNodeOrder.After;
				}
				XmlNode nextSibling = node1.NextSibling;
				while (nextSibling != null && nextSibling != node2)
				{
					nextSibling = nextSibling.NextSibling;
				}
				if (nextSibling == null)
				{
					return XmlNodeOrder.After;
				}
				return XmlNodeOrder.Before;
			}
		}

		// Token: 0x06001860 RID: 6240 RVA: 0x000E6538 File Offset: 0x000E5138
		public override XmlNodeOrder ComparePosition(XPathNavigator other)
		{
			DocumentXPathNavigator documentXPathNavigator = other as DocumentXPathNavigator;
			if (documentXPathNavigator == null)
			{
				return XmlNodeOrder.Unknown;
			}
			this.CalibrateText();
			documentXPathNavigator.CalibrateText();
			if (this._source == documentXPathNavigator._source && this._namespaceParent == documentXPathNavigator._namespaceParent)
			{
				return XmlNodeOrder.Same;
			}
			if (this._namespaceParent != null || documentXPathNavigator._namespaceParent != null)
			{
				return base.ComparePosition(other);
			}
			XmlNode xmlNode = this._source;
			XmlNode xmlNode2 = documentXPathNavigator._source;
			XmlNode xmlNode3 = DocumentXPathNavigator.OwnerNode(xmlNode);
			XmlNode xmlNode4 = DocumentXPathNavigator.OwnerNode(xmlNode2);
			if (xmlNode3 != xmlNode4)
			{
				int num = DocumentXPathNavigator.GetDepth(xmlNode);
				int num2 = DocumentXPathNavigator.GetDepth(xmlNode2);
				if (num2 > num)
				{
					while (xmlNode2 != null && num2 > num)
					{
						xmlNode2 = DocumentXPathNavigator.OwnerNode(xmlNode2);
						num2--;
					}
					if (xmlNode == xmlNode2)
					{
						return XmlNodeOrder.Before;
					}
					xmlNode4 = DocumentXPathNavigator.OwnerNode(xmlNode2);
				}
				else if (num > num2)
				{
					while (xmlNode != null && num > num2)
					{
						xmlNode = DocumentXPathNavigator.OwnerNode(xmlNode);
						num--;
					}
					if (xmlNode == xmlNode2)
					{
						return XmlNodeOrder.After;
					}
					xmlNode3 = DocumentXPathNavigator.OwnerNode(xmlNode);
				}
				while (xmlNode3 != null && xmlNode4 != null)
				{
					if (xmlNode3 == xmlNode4)
					{
						return this.Compare(xmlNode, xmlNode2);
					}
					xmlNode = xmlNode3;
					xmlNode2 = xmlNode4;
					xmlNode3 = DocumentXPathNavigator.OwnerNode(xmlNode);
					xmlNode4 = DocumentXPathNavigator.OwnerNode(xmlNode2);
				}
				return XmlNodeOrder.Unknown;
			}
			if (xmlNode3 == null)
			{
				return XmlNodeOrder.Unknown;
			}
			return this.Compare(xmlNode, xmlNode2);
		}

		// Token: 0x06001861 RID: 6241 RVA: 0x000E6658 File Offset: 0x000E5258
		XmlNode IHasXmlNode.GetNode()
		{
			return this._source;
		}

		// Token: 0x06001862 RID: 6242 RVA: 0x000E6660 File Offset: 0x000E5260
		public override XPathNodeIterator SelectDescendants(string localName, string namespaceURI, bool matchSelf)
		{
			string text = this._document.NameTable.Get(namespaceURI);
			if (text == null || this._source.NodeType == XmlNodeType.Attribute)
			{
				return new DocumentXPathNodeIterator_Empty(this);
			}
			string text2 = this._document.NameTable.Get(localName);
			if (text2 == null)
			{
				return new DocumentXPathNodeIterator_Empty(this);
			}
			if (text2.Length == 0)
			{
				if (matchSelf)
				{
					return new DocumentXPathNodeIterator_ElemChildren_AndSelf_NoLocalName(this, text);
				}
				return new DocumentXPathNodeIterator_ElemChildren_NoLocalName(this, text);
			}
			else
			{
				if (matchSelf)
				{
					return new DocumentXPathNodeIterator_ElemChildren_AndSelf(this, text2, text);
				}
				return new DocumentXPathNodeIterator_ElemChildren(this, text2, text);
			}
		}

		// Token: 0x06001863 RID: 6243 RVA: 0x000E66E4 File Offset: 0x000E52E4
		public override XPathNodeIterator SelectDescendants(XPathNodeType nt, bool includeSelf)
		{
			if (nt != XPathNodeType.Element)
			{
				return base.SelectDescendants(nt, includeSelf);
			}
			XmlNodeType nodeType = this._source.NodeType;
			if (nodeType != XmlNodeType.Document && nodeType != XmlNodeType.Element)
			{
				return new DocumentXPathNodeIterator_Empty(this);
			}
			if (includeSelf)
			{
				return new DocumentXPathNodeIterator_AllElemChildren_AndSelf(this);
			}
			return new DocumentXPathNodeIterator_AllElemChildren(this);
		}

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x06001864 RID: 6244 RVA: 0x0007108E File Offset: 0x0006FC8E
		public override bool CanEdit
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001865 RID: 6245 RVA: 0x000E672C File Offset: 0x000E532C
		public override XmlWriter PrependChild()
		{
			XmlNodeType nodeType = this._source.NodeType;
			if (nodeType != XmlNodeType.Element && nodeType != XmlNodeType.Document && nodeType != XmlNodeType.DocumentFragment)
			{
				throw new InvalidOperationException(SR.Xpn_BadPosition);
			}
			DocumentXmlWriter documentXmlWriter = new DocumentXmlWriter(DocumentXmlWriterType.PrependChild, this._source, this._document);
			documentXmlWriter.NamespaceManager = DocumentXPathNavigator.GetNamespaceManager(this._source, this._document);
			return new XmlWellFormedWriter(documentXmlWriter, documentXmlWriter.Settings);
		}

		// Token: 0x06001866 RID: 6246 RVA: 0x000E6794 File Offset: 0x000E5394
		public override XmlWriter AppendChild()
		{
			XmlNodeType nodeType = this._source.NodeType;
			if (nodeType != XmlNodeType.Element && nodeType != XmlNodeType.Document && nodeType != XmlNodeType.DocumentFragment)
			{
				throw new InvalidOperationException(SR.Xpn_BadPosition);
			}
			DocumentXmlWriter documentXmlWriter = new DocumentXmlWriter(DocumentXmlWriterType.AppendChild, this._source, this._document);
			documentXmlWriter.NamespaceManager = DocumentXPathNavigator.GetNamespaceManager(this._source, this._document);
			return new XmlWellFormedWriter(documentXmlWriter, documentXmlWriter.Settings);
		}

		// Token: 0x06001867 RID: 6247 RVA: 0x000E67FC File Offset: 0x000E53FC
		public override XmlWriter InsertAfter()
		{
			XmlNode xmlNode = this._source;
			switch (xmlNode.NodeType)
			{
			case XmlNodeType.Attribute:
			case XmlNodeType.Document:
			case XmlNodeType.DocumentFragment:
				throw new InvalidOperationException(SR.Xpn_BadPosition);
			case XmlNodeType.Text:
			case XmlNodeType.CDATA:
			case XmlNodeType.Whitespace:
			case XmlNodeType.SignificantWhitespace:
				xmlNode = this.TextEnd(xmlNode);
				break;
			}
			DocumentXmlWriter documentXmlWriter = new DocumentXmlWriter(DocumentXmlWriterType.InsertSiblingAfter, xmlNode, this._document);
			documentXmlWriter.NamespaceManager = DocumentXPathNavigator.GetNamespaceManager(xmlNode.ParentNode, this._document);
			return new XmlWellFormedWriter(documentXmlWriter, documentXmlWriter.Settings);
		}

		// Token: 0x06001868 RID: 6248 RVA: 0x000E689C File Offset: 0x000E549C
		public override XmlWriter InsertBefore()
		{
			switch (this._source.NodeType)
			{
			case XmlNodeType.Attribute:
			case XmlNodeType.Document:
			case XmlNodeType.DocumentFragment:
				throw new InvalidOperationException(SR.Xpn_BadPosition);
			case XmlNodeType.Text:
			case XmlNodeType.CDATA:
			case XmlNodeType.Whitespace:
			case XmlNodeType.SignificantWhitespace:
				this.CalibrateText();
				break;
			}
			DocumentXmlWriter documentXmlWriter = new DocumentXmlWriter(DocumentXmlWriterType.InsertSiblingBefore, this._source, this._document);
			documentXmlWriter.NamespaceManager = DocumentXPathNavigator.GetNamespaceManager(this._source.ParentNode, this._document);
			return new XmlWellFormedWriter(documentXmlWriter, documentXmlWriter.Settings);
		}

		// Token: 0x06001869 RID: 6249 RVA: 0x000E6940 File Offset: 0x000E5540
		public override XmlWriter CreateAttributes()
		{
			if (this._source.NodeType != XmlNodeType.Element)
			{
				throw new InvalidOperationException(SR.Xpn_BadPosition);
			}
			DocumentXmlWriter documentXmlWriter = new DocumentXmlWriter(DocumentXmlWriterType.AppendAttribute, this._source, this._document);
			documentXmlWriter.NamespaceManager = DocumentXPathNavigator.GetNamespaceManager(this._source, this._document);
			return new XmlWellFormedWriter(documentXmlWriter, documentXmlWriter.Settings);
		}

		// Token: 0x0600186A RID: 6250 RVA: 0x000E699C File Offset: 0x000E559C
		public override XmlWriter ReplaceRange(XPathNavigator lastSiblingToReplace)
		{
			DocumentXPathNavigator documentXPathNavigator = lastSiblingToReplace as DocumentXPathNavigator;
			if (documentXPathNavigator != null)
			{
				this.CalibrateText();
				documentXPathNavigator.CalibrateText();
				XmlNode source = this._source;
				XmlNode xmlNode = documentXPathNavigator._source;
				if (source == xmlNode)
				{
					switch (source.NodeType)
					{
					case XmlNodeType.Attribute:
					case XmlNodeType.Document:
					case XmlNodeType.DocumentFragment:
						throw new InvalidOperationException(SR.Xpn_BadPosition);
					case XmlNodeType.Text:
					case XmlNodeType.CDATA:
					case XmlNodeType.Whitespace:
					case XmlNodeType.SignificantWhitespace:
						xmlNode = documentXPathNavigator.TextEnd(xmlNode);
						break;
					}
				}
				else
				{
					if (xmlNode.IsText)
					{
						xmlNode = documentXPathNavigator.TextEnd(xmlNode);
					}
					if (!DocumentXPathNavigator.IsFollowingSibling(source, xmlNode))
					{
						throw new InvalidOperationException(SR.Xpn_BadPosition);
					}
				}
				DocumentXmlWriter documentXmlWriter = new DocumentXmlWriter(DocumentXmlWriterType.ReplaceToFollowingSibling, source, this._document);
				documentXmlWriter.NamespaceManager = DocumentXPathNavigator.GetNamespaceManager(source.ParentNode, this._document);
				documentXmlWriter.Navigator = this;
				documentXmlWriter.EndNode = xmlNode;
				return new XmlWellFormedWriter(documentXmlWriter, documentXmlWriter.Settings);
			}
			if (lastSiblingToReplace == null)
			{
				throw new ArgumentNullException("lastSiblingToReplace");
			}
			throw new NotSupportedException();
		}

		// Token: 0x0600186B RID: 6251 RVA: 0x000E6AA4 File Offset: 0x000E56A4
		public override void DeleteRange(XPathNavigator lastSiblingToDelete)
		{
			DocumentXPathNavigator documentXPathNavigator = lastSiblingToDelete as DocumentXPathNavigator;
			if (documentXPathNavigator != null)
			{
				this.CalibrateText();
				documentXPathNavigator.CalibrateText();
				XmlNode source = this._source;
				XmlNode xmlNode = documentXPathNavigator._source;
				if (source == xmlNode)
				{
					XmlNode xmlNode2;
					switch (source.NodeType)
					{
					case XmlNodeType.Element:
					case XmlNodeType.ProcessingInstruction:
					case XmlNodeType.Comment:
						break;
					case XmlNodeType.Attribute:
					{
						XmlAttribute xmlAttribute = (XmlAttribute)source;
						if (xmlAttribute.IsNamespace)
						{
							goto IL_DE;
						}
						xmlNode2 = DocumentXPathNavigator.OwnerNode(xmlAttribute);
						DocumentXPathNavigator.DeleteAttribute(xmlAttribute, this._attributeIndex);
						if (xmlNode2 != null)
						{
							this.ResetPosition(xmlNode2);
							return;
						}
						return;
					}
					case XmlNodeType.Text:
					case XmlNodeType.CDATA:
					case XmlNodeType.Whitespace:
					case XmlNodeType.SignificantWhitespace:
						xmlNode = documentXPathNavigator.TextEnd(xmlNode);
						break;
					case XmlNodeType.EntityReference:
					case XmlNodeType.Entity:
					case XmlNodeType.Document:
					case XmlNodeType.DocumentType:
					case XmlNodeType.DocumentFragment:
					case XmlNodeType.Notation:
						goto IL_DE;
					default:
						goto IL_DE;
					}
					xmlNode2 = DocumentXPathNavigator.OwnerNode(source);
					DocumentXPathNavigator.DeleteToFollowingSibling(source, xmlNode);
					if (xmlNode2 != null)
					{
						this.ResetPosition(xmlNode2);
						return;
					}
					return;
					IL_DE:
					throw new InvalidOperationException(SR.Xpn_BadPosition);
				}
				if (xmlNode.IsText)
				{
					xmlNode = documentXPathNavigator.TextEnd(xmlNode);
				}
				if (!DocumentXPathNavigator.IsFollowingSibling(source, xmlNode))
				{
					throw new InvalidOperationException(SR.Xpn_BadPosition);
				}
				XmlNode xmlNode3 = DocumentXPathNavigator.OwnerNode(source);
				DocumentXPathNavigator.DeleteToFollowingSibling(source, xmlNode);
				if (xmlNode3 != null)
				{
					this.ResetPosition(xmlNode3);
				}
				return;
			}
			if (lastSiblingToDelete == null)
			{
				throw new ArgumentNullException("lastSiblingToDelete");
			}
			throw new NotSupportedException();
		}

		// Token: 0x0600186C RID: 6252 RVA: 0x000E6BDC File Offset: 0x000E57DC
		public override void DeleteSelf()
		{
			XmlNode source = this._source;
			XmlNode end = source;
			XmlNode xmlNode;
			switch (source.NodeType)
			{
			case XmlNodeType.Element:
			case XmlNodeType.ProcessingInstruction:
			case XmlNodeType.Comment:
				break;
			case XmlNodeType.Attribute:
			{
				XmlAttribute xmlAttribute = (XmlAttribute)source;
				if (xmlAttribute.IsNamespace)
				{
					goto IL_AF;
				}
				xmlNode = DocumentXPathNavigator.OwnerNode(xmlAttribute);
				DocumentXPathNavigator.DeleteAttribute(xmlAttribute, this._attributeIndex);
				if (xmlNode != null)
				{
					this.ResetPosition(xmlNode);
					return;
				}
				return;
			}
			case XmlNodeType.Text:
			case XmlNodeType.CDATA:
			case XmlNodeType.Whitespace:
			case XmlNodeType.SignificantWhitespace:
				this.CalibrateText();
				source = this._source;
				end = this.TextEnd(source);
				break;
			case XmlNodeType.EntityReference:
			case XmlNodeType.Entity:
			case XmlNodeType.Document:
			case XmlNodeType.DocumentType:
			case XmlNodeType.DocumentFragment:
			case XmlNodeType.Notation:
				goto IL_AF;
			default:
				goto IL_AF;
			}
			xmlNode = DocumentXPathNavigator.OwnerNode(source);
			DocumentXPathNavigator.DeleteToFollowingSibling(source, end);
			if (xmlNode != null)
			{
				this.ResetPosition(xmlNode);
				return;
			}
			return;
			IL_AF:
			throw new InvalidOperationException(SR.Xpn_BadPosition);
		}

		// Token: 0x0600186D RID: 6253 RVA: 0x000E6CA4 File Offset: 0x000E58A4
		private static void DeleteAttribute(XmlAttribute attribute, int index)
		{
			XmlAttributeCollection xmlAttributeCollection;
			if (!DocumentXPathNavigator.CheckAttributePosition(attribute, out xmlAttributeCollection, index) && !DocumentXPathNavigator.ResetAttributePosition(attribute, xmlAttributeCollection, out index))
			{
				throw new InvalidOperationException(SR.Xpn_MissingParent);
			}
			if (attribute.IsReadOnly)
			{
				throw new InvalidOperationException(SR.Xdom_Node_Modify_ReadOnly);
			}
			xmlAttributeCollection.RemoveAt(index);
		}

		// Token: 0x0600186E RID: 6254 RVA: 0x000E6CF0 File Offset: 0x000E58F0
		internal static void DeleteToFollowingSibling(XmlNode node, XmlNode end)
		{
			XmlNode parentNode = node.ParentNode;
			if (parentNode == null)
			{
				throw new InvalidOperationException(SR.Xpn_MissingParent);
			}
			if (node.IsReadOnly || end.IsReadOnly)
			{
				throw new InvalidOperationException(SR.Xdom_Node_Modify_ReadOnly);
			}
			while (node != end)
			{
				XmlNode oldChild = node;
				node = node.NextSibling;
				parentNode.RemoveChild(oldChild);
			}
			parentNode.RemoveChild(node);
		}

		// Token: 0x0600186F RID: 6255 RVA: 0x000E6D4C File Offset: 0x000E594C
		private static XmlNamespaceManager GetNamespaceManager(XmlNode node, XmlDocument document)
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(document.NameTable);
			List<XmlElement> list = new List<XmlElement>();
			while (node != null)
			{
				XmlElement xmlElement = node as XmlElement;
				if (xmlElement != null && xmlElement.HasAttributes)
				{
					list.Add(xmlElement);
				}
				node = node.ParentNode;
			}
			for (int i = list.Count - 1; i >= 0; i--)
			{
				xmlNamespaceManager.PushScope();
				XmlAttributeCollection attributes = list[i].Attributes;
				for (int j = 0; j < attributes.Count; j++)
				{
					XmlAttribute xmlAttribute = attributes[j];
					if (xmlAttribute.IsNamespace)
					{
						string prefix = (xmlAttribute.Prefix.Length == 0) ? string.Empty : xmlAttribute.LocalName;
						xmlNamespaceManager.AddNamespace(prefix, xmlAttribute.Value);
					}
				}
			}
			return xmlNamespaceManager;
		}

		// Token: 0x06001870 RID: 6256 RVA: 0x000E6E10 File Offset: 0x000E5A10
		[MemberNotNull("_source")]
		internal void ResetPosition(XmlNode node)
		{
			this._source = node;
			XmlAttribute xmlAttribute = node as XmlAttribute;
			if (xmlAttribute != null)
			{
				XmlElement ownerElement = xmlAttribute.OwnerElement;
				if (ownerElement != null)
				{
					DocumentXPathNavigator.ResetAttributePosition(xmlAttribute, ownerElement.Attributes, out this._attributeIndex);
					if (xmlAttribute.IsNamespace)
					{
						this._namespaceParent = ownerElement;
					}
				}
			}
		}

		// Token: 0x06001871 RID: 6257 RVA: 0x000E6E5C File Offset: 0x000E5A5C
		private static bool ResetAttributePosition(XmlAttribute attribute, [NotNullWhen(true)] XmlAttributeCollection attributes, out int index)
		{
			if (attributes != null)
			{
				for (int i = 0; i < attributes.Count; i++)
				{
					if (attribute == attributes[i])
					{
						index = i;
						return true;
					}
				}
			}
			index = 0;
			return false;
		}

		// Token: 0x06001872 RID: 6258 RVA: 0x000E6E90 File Offset: 0x000E5A90
		private static bool CheckAttributePosition(XmlAttribute attribute, [NotNullWhen(true)] out XmlAttributeCollection attributes, int index)
		{
			XmlElement ownerElement = attribute.OwnerElement;
			if (ownerElement != null)
			{
				attributes = ownerElement.Attributes;
				if (index >= 0 && index < attributes.Count && attribute == attributes[index])
				{
					return true;
				}
			}
			else
			{
				attributes = null;
			}
			return false;
		}

		// Token: 0x06001873 RID: 6259 RVA: 0x000E6ED0 File Offset: 0x000E5AD0
		private void CalibrateText()
		{
			for (XmlNode node = this.PreviousText(this._source); node != null; node = this.PreviousText(node))
			{
				this.ResetPosition(node);
			}
		}

		// Token: 0x06001874 RID: 6260 RVA: 0x000E6F00 File Offset: 0x000E5B00
		private XmlNode ParentNode(XmlNode node)
		{
			XmlNode parentNode = node.ParentNode;
			if (!this._document.HasEntityReferences)
			{
				return parentNode;
			}
			return this.ParentNodeTail(parentNode);
		}

		// Token: 0x06001875 RID: 6261 RVA: 0x000E6F2A File Offset: 0x000E5B2A
		private XmlNode ParentNodeTail(XmlNode parent)
		{
			while (parent != null && parent.NodeType == XmlNodeType.EntityReference)
			{
				parent = parent.ParentNode;
			}
			return parent;
		}

		// Token: 0x06001876 RID: 6262 RVA: 0x000E6F44 File Offset: 0x000E5B44
		private XmlNode FirstChild(XmlNode node)
		{
			XmlNode firstChild = node.FirstChild;
			if (!this._document.HasEntityReferences)
			{
				return firstChild;
			}
			return this.FirstChildTail(firstChild);
		}

		// Token: 0x06001877 RID: 6263 RVA: 0x000E6F6E File Offset: 0x000E5B6E
		private XmlNode FirstChildTail(XmlNode child)
		{
			while (child != null && child.NodeType == XmlNodeType.EntityReference)
			{
				child = child.FirstChild;
			}
			return child;
		}

		// Token: 0x06001878 RID: 6264 RVA: 0x000E6F88 File Offset: 0x000E5B88
		private XmlNode NextSibling(XmlNode node)
		{
			XmlNode nextSibling = node.NextSibling;
			if (!this._document.HasEntityReferences)
			{
				return nextSibling;
			}
			return this.NextSiblingTail(node, nextSibling);
		}

		// Token: 0x06001879 RID: 6265 RVA: 0x000E6FB4 File Offset: 0x000E5BB4
		private XmlNode NextSiblingTail(XmlNode node, XmlNode sibling)
		{
			XmlNode xmlNode = node;
			while (sibling == null)
			{
				xmlNode = xmlNode.ParentNode;
				if (xmlNode == null || xmlNode.NodeType != XmlNodeType.EntityReference)
				{
					return null;
				}
				sibling = xmlNode.NextSibling;
			}
			while (sibling != null && sibling.NodeType == XmlNodeType.EntityReference)
			{
				sibling = sibling.FirstChild;
			}
			return sibling;
		}

		// Token: 0x0600187A RID: 6266 RVA: 0x000E6FFC File Offset: 0x000E5BFC
		private XmlNode PreviousSibling(XmlNode node)
		{
			XmlNode previousSibling = node.PreviousSibling;
			if (!this._document.HasEntityReferences)
			{
				return previousSibling;
			}
			return this.PreviousSiblingTail(node, previousSibling);
		}

		// Token: 0x0600187B RID: 6267 RVA: 0x000E7028 File Offset: 0x000E5C28
		private XmlNode PreviousSiblingTail(XmlNode node, XmlNode sibling)
		{
			XmlNode xmlNode = node;
			while (sibling == null)
			{
				xmlNode = xmlNode.ParentNode;
				if (xmlNode == null || xmlNode.NodeType != XmlNodeType.EntityReference)
				{
					return null;
				}
				sibling = xmlNode.PreviousSibling;
			}
			while (sibling != null && sibling.NodeType == XmlNodeType.EntityReference)
			{
				sibling = sibling.LastChild;
			}
			return sibling;
		}

		// Token: 0x0600187C RID: 6268 RVA: 0x000E7070 File Offset: 0x000E5C70
		private XmlNode PreviousText(XmlNode node)
		{
			XmlNode previousText = node.PreviousText;
			if (!this._document.HasEntityReferences)
			{
				return previousText;
			}
			return this.PreviousTextTail(node, previousText);
		}

		// Token: 0x0600187D RID: 6269 RVA: 0x000E709C File Offset: 0x000E5C9C
		private XmlNode PreviousTextTail(XmlNode node, XmlNode text)
		{
			if (text != null)
			{
				return text;
			}
			if (!node.IsText)
			{
				return null;
			}
			XmlNode xmlNode = node.PreviousSibling;
			XmlNode xmlNode2 = node;
			while (xmlNode == null)
			{
				xmlNode2 = xmlNode2.ParentNode;
				if (xmlNode2 == null || xmlNode2.NodeType != XmlNodeType.EntityReference)
				{
					return null;
				}
				xmlNode = xmlNode2.PreviousSibling;
			}
			while (xmlNode != null)
			{
				XmlNodeType nodeType = xmlNode.NodeType;
				if (nodeType - XmlNodeType.Text > 1)
				{
					if (nodeType == XmlNodeType.EntityReference)
					{
						xmlNode = xmlNode.LastChild;
						continue;
					}
					if (nodeType - XmlNodeType.Whitespace > 1)
					{
						return null;
					}
				}
				return xmlNode;
			}
			return null;
		}

		// Token: 0x0600187E RID: 6270 RVA: 0x000E7110 File Offset: 0x000E5D10
		internal static bool IsFollowingSibling(XmlNode left, [NotNullWhen(true)] XmlNode right)
		{
			XmlNode xmlNode = left;
			do
			{
				xmlNode = xmlNode.NextSibling;
				if (xmlNode == null)
				{
					return false;
				}
			}
			while (xmlNode != right);
			return true;
		}

		// Token: 0x0600187F RID: 6271 RVA: 0x000E7130 File Offset: 0x000E5D30
		private static bool IsDescendant(XmlNode top, XmlNode bottom)
		{
			do
			{
				XmlNode xmlNode = bottom.ParentNode;
				if (xmlNode == null)
				{
					XmlAttribute xmlAttribute = bottom as XmlAttribute;
					if (xmlAttribute == null)
					{
						return false;
					}
					xmlNode = xmlAttribute.OwnerElement;
					if (xmlNode == null)
					{
						return false;
					}
				}
				bottom = xmlNode;
			}
			while (top != bottom);
			return true;
		}

		// Token: 0x06001880 RID: 6272 RVA: 0x000E7168 File Offset: 0x000E5D68
		private static bool IsValidChild(XmlNode parent, XmlNode child)
		{
			XmlNodeType nodeType = parent.NodeType;
			if (nodeType != XmlNodeType.Element)
			{
				if (nodeType != XmlNodeType.Document)
				{
					if (nodeType == XmlNodeType.DocumentFragment)
					{
						XmlNodeType nodeType2 = child.NodeType;
						switch (nodeType2)
						{
						case XmlNodeType.Element:
						case XmlNodeType.Text:
						case XmlNodeType.CDATA:
						case XmlNodeType.ProcessingInstruction:
						case XmlNodeType.Comment:
							break;
						case XmlNodeType.Attribute:
						case XmlNodeType.EntityReference:
						case XmlNodeType.Entity:
							return false;
						default:
							if (nodeType2 - XmlNodeType.Whitespace > 1)
							{
								return false;
							}
							break;
						}
						return true;
					}
				}
				else
				{
					XmlNodeType nodeType3 = child.NodeType;
					if (nodeType3 == XmlNodeType.Element || nodeType3 - XmlNodeType.ProcessingInstruction <= 1)
					{
						return true;
					}
				}
				return false;
			}
			return true;
		}

		// Token: 0x06001881 RID: 6273 RVA: 0x000E71DC File Offset: 0x000E5DDC
		private XmlNode TextStart(XmlNode node)
		{
			XmlNode xmlNode = node;
			XmlNode result;
			do
			{
				result = xmlNode;
				xmlNode = this.PreviousSibling(xmlNode);
			}
			while (xmlNode != null && xmlNode.IsText);
			return result;
		}

		// Token: 0x06001882 RID: 6274 RVA: 0x000E7204 File Offset: 0x000E5E04
		private XmlNode TextEnd(XmlNode node)
		{
			XmlNode xmlNode = node;
			XmlNode result;
			do
			{
				result = xmlNode;
				xmlNode = this.NextSibling(xmlNode);
			}
			while (xmlNode != null && xmlNode.IsText);
			return result;
		}

		// Token: 0x04000D2C RID: 3372
		private readonly XmlDocument _document;

		// Token: 0x04000D2D RID: 3373
		private XmlNode _source;

		// Token: 0x04000D2E RID: 3374
		private int _attributeIndex;

		// Token: 0x04000D2F RID: 3375
		private XmlElement _namespaceParent;
	}
}
