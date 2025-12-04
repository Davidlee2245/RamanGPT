using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x02000269 RID: 617
	internal class XmlNodeReaderNavigator
	{
		// Token: 0x06001B1C RID: 6940 RVA: 0x000F030C File Offset: 0x000EEF0C
		public XmlNodeReaderNavigator(XmlNode node)
		{
			this._curNode = node;
			this._logNode = node;
			XmlNodeType nodeType = this._curNode.NodeType;
			if (nodeType == XmlNodeType.Attribute)
			{
				this._elemNode = null;
				this._attrIndex = -1;
				this._bCreatedOnAttribute = true;
			}
			else
			{
				this._elemNode = node;
				this._attrIndex = -1;
				this._bCreatedOnAttribute = false;
			}
			if (nodeType == XmlNodeType.Document)
			{
				this._doc = (XmlDocument)this._curNode;
			}
			else
			{
				this._doc = node.OwnerDocument;
			}
			this._nameTable = this._doc.NameTable;
			this._nAttrInd = -1;
			this._nDeclarationAttrCount = -1;
			this._nDocTypeAttrCount = -1;
			this._bOnAttrVal = false;
			this._bLogOnAttrVal = false;
		}

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x06001B1D RID: 6941 RVA: 0x000F0420 File Offset: 0x000EF020
		public XmlNodeType NodeType
		{
			get
			{
				XmlNodeType nodeType = this._curNode.NodeType;
				if (this._nAttrInd == -1)
				{
					return nodeType;
				}
				if (this._bOnAttrVal)
				{
					return XmlNodeType.Text;
				}
				return XmlNodeType.Attribute;
			}
		}

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x06001B1E RID: 6942 RVA: 0x000F044F File Offset: 0x000EF04F
		public string NamespaceURI
		{
			get
			{
				return this._curNode.NamespaceURI;
			}
		}

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x06001B1F RID: 6943 RVA: 0x000F045C File Offset: 0x000EF05C
		public string Name
		{
			get
			{
				if (this._nAttrInd != -1)
				{
					if (this._bOnAttrVal)
					{
						return string.Empty;
					}
					if (this._curNode.NodeType == XmlNodeType.XmlDeclaration)
					{
						return this.decNodeAttributes[this._nAttrInd].name;
					}
					return this.docTypeNodeAttributes[this._nAttrInd].name;
				}
				else
				{
					if (this.IsLocalNameEmpty(this._curNode.NodeType))
					{
						return string.Empty;
					}
					return this._curNode.Name;
				}
			}
		}

		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x06001B20 RID: 6944 RVA: 0x000F04E1 File Offset: 0x000EF0E1
		public string LocalName
		{
			get
			{
				if (this._nAttrInd != -1)
				{
					return this.Name;
				}
				if (this.IsLocalNameEmpty(this._curNode.NodeType))
				{
					return string.Empty;
				}
				return this._curNode.LocalName;
			}
		}

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x06001B21 RID: 6945 RVA: 0x000F0517 File Offset: 0x000EF117
		internal bool CreatedOnAttribute
		{
			get
			{
				return this._bCreatedOnAttribute;
			}
		}

		// Token: 0x06001B22 RID: 6946 RVA: 0x000F0520 File Offset: 0x000EF120
		private bool IsLocalNameEmpty(XmlNodeType nt)
		{
			switch (nt)
			{
			case XmlNodeType.None:
			case XmlNodeType.Text:
			case XmlNodeType.CDATA:
			case XmlNodeType.Comment:
			case XmlNodeType.Document:
			case XmlNodeType.DocumentFragment:
			case XmlNodeType.Whitespace:
			case XmlNodeType.SignificantWhitespace:
			case XmlNodeType.EndElement:
			case XmlNodeType.EndEntity:
				return true;
			case XmlNodeType.Element:
			case XmlNodeType.Attribute:
			case XmlNodeType.EntityReference:
			case XmlNodeType.Entity:
			case XmlNodeType.ProcessingInstruction:
			case XmlNodeType.DocumentType:
			case XmlNodeType.Notation:
			case XmlNodeType.XmlDeclaration:
				return false;
			default:
				return true;
			}
		}

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x06001B23 RID: 6947 RVA: 0x000F0582 File Offset: 0x000EF182
		public string Prefix
		{
			get
			{
				return this._curNode.Prefix;
			}
		}

		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x06001B24 RID: 6948 RVA: 0x000F058F File Offset: 0x000EF18F
		public bool HasValue
		{
			get
			{
				return this._nAttrInd != -1 || (this._curNode.Value != null || this._curNode.NodeType == XmlNodeType.DocumentType);
			}
		}

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x06001B25 RID: 6949 RVA: 0x000F05BC File Offset: 0x000EF1BC
		public string Value
		{
			get
			{
				XmlNodeType nodeType = this._curNode.NodeType;
				if (this._nAttrInd != -1)
				{
					if (this._curNode.NodeType == XmlNodeType.XmlDeclaration)
					{
						return this.decNodeAttributes[this._nAttrInd].value;
					}
					return this.docTypeNodeAttributes[this._nAttrInd].value;
				}
				else
				{
					string text;
					if (nodeType == XmlNodeType.DocumentType)
					{
						text = ((XmlDocumentType)this._curNode).InternalSubset;
					}
					else if (nodeType == XmlNodeType.XmlDeclaration)
					{
						StringBuilder stringBuilder = new StringBuilder(string.Empty);
						if (this._nDeclarationAttrCount == -1)
						{
							this.InitDecAttr();
						}
						for (int i = 0; i < this._nDeclarationAttrCount; i++)
						{
							stringBuilder.Append(this.decNodeAttributes[i].name + "=\"" + this.decNodeAttributes[i].value + "\"");
							if (i != this._nDeclarationAttrCount - 1)
							{
								stringBuilder.Append(' ');
							}
						}
						text = stringBuilder.ToString();
					}
					else
					{
						text = this._curNode.Value;
					}
					if (text != null)
					{
						return text;
					}
					return string.Empty;
				}
			}
		}

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x06001B26 RID: 6950 RVA: 0x000F06D6 File Offset: 0x000EF2D6
		public string BaseURI
		{
			get
			{
				return this._curNode.BaseURI;
			}
		}

		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x06001B27 RID: 6951 RVA: 0x000F06E3 File Offset: 0x000EF2E3
		public XmlSpace XmlSpace
		{
			get
			{
				return this._curNode.XmlSpace;
			}
		}

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x06001B28 RID: 6952 RVA: 0x000F06F0 File Offset: 0x000EF2F0
		public string XmlLang
		{
			get
			{
				return this._curNode.XmlLang;
			}
		}

		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x06001B29 RID: 6953 RVA: 0x000F06FD File Offset: 0x000EF2FD
		public bool IsEmptyElement
		{
			get
			{
				return this._curNode.NodeType == XmlNodeType.Element && ((XmlElement)this._curNode).IsEmpty;
			}
		}

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x06001B2A RID: 6954 RVA: 0x000F071F File Offset: 0x000EF31F
		public bool IsDefault
		{
			get
			{
				return this._curNode.NodeType == XmlNodeType.Attribute && !((XmlAttribute)this._curNode).Specified;
			}
		}

		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x06001B2B RID: 6955 RVA: 0x000F0744 File Offset: 0x000EF344
		public IXmlSchemaInfo SchemaInfo
		{
			get
			{
				return this._curNode.SchemaInfo;
			}
		}

		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x06001B2C RID: 6956 RVA: 0x000F0751 File Offset: 0x000EF351
		public XmlNameTable NameTable
		{
			get
			{
				return this._nameTable;
			}
		}

		// Token: 0x1700088A RID: 2186
		// (get) Token: 0x06001B2D RID: 6957 RVA: 0x000F075C File Offset: 0x000EF35C
		public int AttributeCount
		{
			get
			{
				if (this._bCreatedOnAttribute)
				{
					return 0;
				}
				XmlNodeType nodeType = this._curNode.NodeType;
				if (nodeType == XmlNodeType.Element)
				{
					return ((XmlElement)this._curNode).Attributes.Count;
				}
				if (nodeType == XmlNodeType.Attribute || (this._bOnAttrVal && nodeType != XmlNodeType.XmlDeclaration && nodeType != XmlNodeType.DocumentType))
				{
					return this._elemNode.Attributes.Count;
				}
				if (nodeType == XmlNodeType.XmlDeclaration)
				{
					if (this._nDeclarationAttrCount != -1)
					{
						return this._nDeclarationAttrCount;
					}
					this.InitDecAttr();
					return this._nDeclarationAttrCount;
				}
				else
				{
					if (nodeType != XmlNodeType.DocumentType)
					{
						return 0;
					}
					if (this._nDocTypeAttrCount != -1)
					{
						return this._nDocTypeAttrCount;
					}
					this.InitDocTypeAttr();
					return this._nDocTypeAttrCount;
				}
			}
		}

		// Token: 0x06001B2E RID: 6958 RVA: 0x000F0805 File Offset: 0x000EF405
		private void CheckIndexCondition(int attributeIndex)
		{
			if (attributeIndex < 0 || attributeIndex >= this.AttributeCount)
			{
				throw new ArgumentOutOfRangeException("attributeIndex");
			}
		}

		// Token: 0x06001B2F RID: 6959 RVA: 0x000F0820 File Offset: 0x000EF420
		private void InitDecAttr()
		{
			int num = 0;
			string text = this._doc.Version;
			if (text != null && text.Length != 0)
			{
				this.decNodeAttributes[num].name = "version";
				this.decNodeAttributes[num].value = text;
				num++;
			}
			text = this._doc.Encoding;
			if (text != null && text.Length != 0)
			{
				this.decNodeAttributes[num].name = "encoding";
				this.decNodeAttributes[num].value = text;
				num++;
			}
			text = this._doc.Standalone;
			if (text != null && text.Length != 0)
			{
				this.decNodeAttributes[num].name = "standalone";
				this.decNodeAttributes[num].value = text;
				num++;
			}
			this._nDeclarationAttrCount = num;
		}

		// Token: 0x06001B30 RID: 6960 RVA: 0x000F08FF File Offset: 0x000EF4FF
		public string GetDeclarationAttr(XmlDeclaration decl, string name)
		{
			if (name == "version")
			{
				return decl.Version;
			}
			if (name == "encoding")
			{
				return decl.Encoding;
			}
			if (name == "standalone")
			{
				return decl.Standalone;
			}
			return null;
		}

		// Token: 0x06001B31 RID: 6961 RVA: 0x000F093E File Offset: 0x000EF53E
		public string GetDeclarationAttr(int i)
		{
			if (this._nDeclarationAttrCount == -1)
			{
				this.InitDecAttr();
			}
			return this.decNodeAttributes[i].value;
		}

		// Token: 0x06001B32 RID: 6962 RVA: 0x000F0960 File Offset: 0x000EF560
		public int GetDecAttrInd(string name)
		{
			if (this._nDeclarationAttrCount == -1)
			{
				this.InitDecAttr();
			}
			for (int i = 0; i < this._nDeclarationAttrCount; i++)
			{
				if (this.decNodeAttributes[i].name == name)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001B33 RID: 6963 RVA: 0x000F09AC File Offset: 0x000EF5AC
		private void InitDocTypeAttr()
		{
			int num = 0;
			XmlDocumentType documentType = this._doc.DocumentType;
			if (documentType == null)
			{
				this._nDocTypeAttrCount = 0;
				return;
			}
			string text = documentType.PublicId;
			if (text != null)
			{
				this.docTypeNodeAttributes[num].name = "PUBLIC";
				this.docTypeNodeAttributes[num].value = text;
				num++;
			}
			text = documentType.SystemId;
			if (text != null)
			{
				this.docTypeNodeAttributes[num].name = "SYSTEM";
				this.docTypeNodeAttributes[num].value = text;
				num++;
			}
			this._nDocTypeAttrCount = num;
		}

		// Token: 0x06001B34 RID: 6964 RVA: 0x000F0A45 File Offset: 0x000EF645
		public string GetDocumentTypeAttr(XmlDocumentType docType, string name)
		{
			if (name == "PUBLIC")
			{
				return docType.PublicId;
			}
			if (name == "SYSTEM")
			{
				return docType.SystemId;
			}
			return null;
		}

		// Token: 0x06001B35 RID: 6965 RVA: 0x000F0A70 File Offset: 0x000EF670
		public string GetDocumentTypeAttr(int i)
		{
			if (this._nDocTypeAttrCount == -1)
			{
				this.InitDocTypeAttr();
			}
			return this.docTypeNodeAttributes[i].value;
		}

		// Token: 0x06001B36 RID: 6966 RVA: 0x000F0A94 File Offset: 0x000EF694
		public int GetDocTypeAttrInd(string name)
		{
			if (this._nDocTypeAttrCount == -1)
			{
				this.InitDocTypeAttr();
			}
			for (int i = 0; i < this._nDocTypeAttrCount; i++)
			{
				if (this.docTypeNodeAttributes[i].name == name)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001B37 RID: 6967 RVA: 0x000F0AE0 File Offset: 0x000EF6E0
		private string GetAttributeFromElement(XmlElement elem, string name)
		{
			XmlAttribute attributeNode = elem.GetAttributeNode(name);
			if (attributeNode != null)
			{
				return attributeNode.Value;
			}
			return null;
		}

		// Token: 0x06001B38 RID: 6968 RVA: 0x000F0B00 File Offset: 0x000EF700
		public string GetAttribute(string name)
		{
			if (this._bCreatedOnAttribute)
			{
				return null;
			}
			XmlNodeType nodeType = this._curNode.NodeType;
			if (nodeType <= XmlNodeType.Attribute)
			{
				if (nodeType == XmlNodeType.Element)
				{
					return this.GetAttributeFromElement((XmlElement)this._curNode, name);
				}
				if (nodeType == XmlNodeType.Attribute)
				{
					return this.GetAttributeFromElement((XmlElement)this._elemNode, name);
				}
			}
			else
			{
				if (nodeType == XmlNodeType.DocumentType)
				{
					return this.GetDocumentTypeAttr((XmlDocumentType)this._curNode, name);
				}
				if (nodeType == XmlNodeType.XmlDeclaration)
				{
					return this.GetDeclarationAttr((XmlDeclaration)this._curNode, name);
				}
			}
			return null;
		}

		// Token: 0x06001B39 RID: 6969 RVA: 0x000F0B94 File Offset: 0x000EF794
		private string GetAttributeFromElement(XmlElement elem, string name, string ns)
		{
			XmlAttribute attributeNode = elem.GetAttributeNode(name, ns);
			if (attributeNode != null)
			{
				return attributeNode.Value;
			}
			return null;
		}

		// Token: 0x06001B3A RID: 6970 RVA: 0x000F0BB8 File Offset: 0x000EF7B8
		public string GetAttribute(string name, string ns)
		{
			if (this._bCreatedOnAttribute)
			{
				return null;
			}
			XmlNodeType nodeType = this._curNode.NodeType;
			if (nodeType <= XmlNodeType.Attribute)
			{
				if (nodeType == XmlNodeType.Element)
				{
					return this.GetAttributeFromElement((XmlElement)this._curNode, name, ns);
				}
				if (nodeType == XmlNodeType.Attribute)
				{
					return this.GetAttributeFromElement((XmlElement)this._elemNode, name, ns);
				}
			}
			else
			{
				if (nodeType == XmlNodeType.DocumentType)
				{
					return (ns.Length == 0) ? this.GetDocumentTypeAttr((XmlDocumentType)this._curNode, name) : null;
				}
				if (nodeType == XmlNodeType.XmlDeclaration)
				{
					return (ns.Length == 0) ? this.GetDeclarationAttr((XmlDeclaration)this._curNode, name) : null;
				}
			}
			return null;
		}

		// Token: 0x06001B3B RID: 6971 RVA: 0x000F0C64 File Offset: 0x000EF864
		public string GetAttribute(int attributeIndex)
		{
			if (this._bCreatedOnAttribute)
			{
				return null;
			}
			XmlNodeType nodeType = this._curNode.NodeType;
			if (nodeType <= XmlNodeType.Attribute)
			{
				if (nodeType == XmlNodeType.Element)
				{
					this.CheckIndexCondition(attributeIndex);
					return ((XmlElement)this._curNode).Attributes[attributeIndex].Value;
				}
				if (nodeType == XmlNodeType.Attribute)
				{
					this.CheckIndexCondition(attributeIndex);
					return ((XmlElement)this._elemNode).Attributes[attributeIndex].Value;
				}
			}
			else
			{
				if (nodeType == XmlNodeType.DocumentType)
				{
					this.CheckIndexCondition(attributeIndex);
					return this.GetDocumentTypeAttr(attributeIndex);
				}
				if (nodeType == XmlNodeType.XmlDeclaration)
				{
					this.CheckIndexCondition(attributeIndex);
					return this.GetDeclarationAttr(attributeIndex);
				}
			}
			throw new ArgumentOutOfRangeException("attributeIndex");
		}

		// Token: 0x06001B3C RID: 6972 RVA: 0x000F0D0F File Offset: 0x000EF90F
		public void LogMove(int level)
		{
			this._logNode = this._curNode;
			this._nLogLevel = level;
			this._nLogAttrInd = this._nAttrInd;
			this._logAttrIndex = this._attrIndex;
			this._bLogOnAttrVal = this._bOnAttrVal;
		}

		// Token: 0x06001B3D RID: 6973 RVA: 0x000F0D48 File Offset: 0x000EF948
		public void RollBackMove(ref int level)
		{
			this._curNode = this._logNode;
			level = this._nLogLevel;
			this._nAttrInd = this._nLogAttrInd;
			this._attrIndex = this._logAttrIndex;
			this._bOnAttrVal = this._bLogOnAttrVal;
		}

		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x06001B3E RID: 6974 RVA: 0x000F0D84 File Offset: 0x000EF984
		private bool IsOnDeclOrDocType
		{
			get
			{
				XmlNodeType nodeType = this._curNode.NodeType;
				return nodeType == XmlNodeType.XmlDeclaration || nodeType == XmlNodeType.DocumentType;
			}
		}

		// Token: 0x06001B3F RID: 6975 RVA: 0x000F0DAC File Offset: 0x000EF9AC
		public void ResetToAttribute(ref int level)
		{
			if (this._bCreatedOnAttribute)
			{
				return;
			}
			if (this._bOnAttrVal)
			{
				if (this.IsOnDeclOrDocType)
				{
					level -= 2;
				}
				else
				{
					while (this._curNode.NodeType != XmlNodeType.Attribute && (this._curNode = this._curNode.ParentNode) != null)
					{
						level--;
					}
				}
				this._bOnAttrVal = false;
			}
		}

		// Token: 0x06001B40 RID: 6976 RVA: 0x000F0E0C File Offset: 0x000EFA0C
		public void ResetMove(ref int level, ref XmlNodeType nt)
		{
			this.LogMove(level);
			if (this._bCreatedOnAttribute)
			{
				return;
			}
			if (this._nAttrInd != -1)
			{
				if (this._bOnAttrVal)
				{
					level--;
					this._bOnAttrVal = false;
				}
				this._nLogAttrInd = this._nAttrInd;
				level--;
				this._nAttrInd = -1;
				nt = this._curNode.NodeType;
				return;
			}
			if (this._bOnAttrVal && this._curNode.NodeType != XmlNodeType.Attribute)
			{
				this.ResetToAttribute(ref level);
			}
			if (this._curNode.NodeType == XmlNodeType.Attribute)
			{
				this._curNode = ((XmlAttribute)this._curNode).OwnerElement;
				this._attrIndex = -1;
				level--;
				nt = XmlNodeType.Element;
			}
			if (this._curNode.NodeType == XmlNodeType.Element)
			{
				this._elemNode = this._curNode;
			}
		}

		// Token: 0x06001B41 RID: 6977 RVA: 0x000F0EDA File Offset: 0x000EFADA
		public bool MoveToAttribute(string name)
		{
			return this.MoveToAttribute(name, string.Empty);
		}

		// Token: 0x06001B42 RID: 6978 RVA: 0x000F0EE8 File Offset: 0x000EFAE8
		private bool MoveToAttributeFromElement(XmlElement elem, string name, string ns)
		{
			XmlAttribute attributeNode;
			if (ns.Length == 0)
			{
				attributeNode = elem.GetAttributeNode(name);
			}
			else
			{
				attributeNode = elem.GetAttributeNode(name, ns);
			}
			if (attributeNode != null)
			{
				this._bOnAttrVal = false;
				this._elemNode = elem;
				this._curNode = attributeNode;
				this._attrIndex = elem.Attributes.FindNodeOffsetNS(attributeNode);
				if (this._attrIndex != -1)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001B43 RID: 6979 RVA: 0x000F0F48 File Offset: 0x000EFB48
		public bool MoveToAttribute(string name, string namespaceURI)
		{
			if (this._bCreatedOnAttribute)
			{
				return false;
			}
			XmlNodeType nodeType = this._curNode.NodeType;
			if (nodeType == XmlNodeType.Element)
			{
				return this.MoveToAttributeFromElement((XmlElement)this._curNode, name, namespaceURI);
			}
			if (nodeType == XmlNodeType.Attribute)
			{
				return this.MoveToAttributeFromElement((XmlElement)this._elemNode, name, namespaceURI);
			}
			if (nodeType == XmlNodeType.XmlDeclaration && namespaceURI.Length == 0)
			{
				if ((this._nAttrInd = this.GetDecAttrInd(name)) != -1)
				{
					this._bOnAttrVal = false;
					return true;
				}
			}
			else if (nodeType == XmlNodeType.DocumentType && namespaceURI.Length == 0 && (this._nAttrInd = this.GetDocTypeAttrInd(name)) != -1)
			{
				this._bOnAttrVal = false;
				return true;
			}
			return false;
		}

		// Token: 0x06001B44 RID: 6980 RVA: 0x000F0FF0 File Offset: 0x000EFBF0
		public void MoveToAttribute(int attributeIndex)
		{
			if (this._bCreatedOnAttribute)
			{
				return;
			}
			XmlNodeType nodeType = this._curNode.NodeType;
			if (nodeType <= XmlNodeType.Attribute)
			{
				if (nodeType != XmlNodeType.Element)
				{
					if (nodeType != XmlNodeType.Attribute)
					{
						return;
					}
					this.CheckIndexCondition(attributeIndex);
					XmlAttribute xmlAttribute = ((XmlElement)this._elemNode).Attributes[attributeIndex];
					if (xmlAttribute != null)
					{
						this._curNode = xmlAttribute;
						this._attrIndex = attributeIndex;
						return;
					}
				}
				else
				{
					this.CheckIndexCondition(attributeIndex);
					XmlAttribute xmlAttribute = ((XmlElement)this._curNode).Attributes[attributeIndex];
					if (xmlAttribute != null)
					{
						this._elemNode = this._curNode;
						this._curNode = xmlAttribute;
						this._attrIndex = attributeIndex;
						return;
					}
				}
			}
			else
			{
				if (nodeType != XmlNodeType.DocumentType && nodeType != XmlNodeType.XmlDeclaration)
				{
					return;
				}
				this.CheckIndexCondition(attributeIndex);
				this._nAttrInd = attributeIndex;
			}
		}

		// Token: 0x06001B45 RID: 6981 RVA: 0x000F10A8 File Offset: 0x000EFCA8
		public bool MoveToNextAttribute(ref int level)
		{
			if (this._bCreatedOnAttribute)
			{
				return false;
			}
			XmlNodeType nodeType = this._curNode.NodeType;
			if (nodeType != XmlNodeType.Attribute)
			{
				if (nodeType == XmlNodeType.Element)
				{
					if (this._curNode.Attributes.Count > 0)
					{
						level++;
						this._elemNode = this._curNode;
						this._curNode = this._curNode.Attributes[0];
						this._attrIndex = 0;
						return true;
					}
				}
				else if (nodeType == XmlNodeType.XmlDeclaration)
				{
					if (this._nDeclarationAttrCount == -1)
					{
						this.InitDecAttr();
					}
					this._nAttrInd++;
					if (this._nAttrInd < this._nDeclarationAttrCount)
					{
						if (this._nAttrInd == 0)
						{
							level++;
						}
						this._bOnAttrVal = false;
						return true;
					}
					this._nAttrInd--;
				}
				else if (nodeType == XmlNodeType.DocumentType)
				{
					if (this._nDocTypeAttrCount == -1)
					{
						this.InitDocTypeAttr();
					}
					this._nAttrInd++;
					if (this._nAttrInd < this._nDocTypeAttrCount)
					{
						if (this._nAttrInd == 0)
						{
							level++;
						}
						this._bOnAttrVal = false;
						return true;
					}
					this._nAttrInd--;
				}
				return false;
			}
			if (this._attrIndex >= this._elemNode.Attributes.Count - 1)
			{
				return false;
			}
			XmlAttributeCollection attributes = this._elemNode.Attributes;
			int num = this._attrIndex + 1;
			this._attrIndex = num;
			this._curNode = attributes[num];
			return true;
		}

		// Token: 0x06001B46 RID: 6982 RVA: 0x000F1210 File Offset: 0x000EFE10
		public bool MoveToParent()
		{
			XmlNode parentNode = this._curNode.ParentNode;
			if (parentNode != null)
			{
				this._curNode = parentNode;
				if (!this._bOnAttrVal)
				{
					this._attrIndex = 0;
				}
				return true;
			}
			return false;
		}

		// Token: 0x06001B47 RID: 6983 RVA: 0x000F1248 File Offset: 0x000EFE48
		public bool MoveToFirstChild()
		{
			XmlNode firstChild = this._curNode.FirstChild;
			if (firstChild != null)
			{
				this._curNode = firstChild;
				if (!this._bOnAttrVal)
				{
					this._attrIndex = -1;
				}
				return true;
			}
			return false;
		}

		// Token: 0x06001B48 RID: 6984 RVA: 0x000F1280 File Offset: 0x000EFE80
		private bool MoveToNextSibling(XmlNode node)
		{
			XmlNode nextSibling = node.NextSibling;
			if (nextSibling != null)
			{
				this._curNode = nextSibling;
				if (!this._bOnAttrVal)
				{
					this._attrIndex = -1;
				}
				return true;
			}
			return false;
		}

		// Token: 0x06001B49 RID: 6985 RVA: 0x000F12B0 File Offset: 0x000EFEB0
		public bool MoveToNext()
		{
			if (this._curNode.NodeType != XmlNodeType.Attribute)
			{
				return this.MoveToNextSibling(this._curNode);
			}
			return this.MoveToNextSibling(this._elemNode);
		}

		// Token: 0x06001B4A RID: 6986 RVA: 0x000F12DC File Offset: 0x000EFEDC
		public bool MoveToElement()
		{
			if (this._bCreatedOnAttribute)
			{
				return false;
			}
			XmlNodeType nodeType = this._curNode.NodeType;
			if (nodeType != XmlNodeType.Attribute)
			{
				if (nodeType == XmlNodeType.DocumentType || nodeType == XmlNodeType.XmlDeclaration)
				{
					if (this._nAttrInd != -1)
					{
						this._nAttrInd = -1;
						return true;
					}
				}
			}
			else if (this._elemNode != null)
			{
				this._curNode = this._elemNode;
				this._attrIndex = -1;
				return true;
			}
			return false;
		}

		// Token: 0x06001B4B RID: 6987 RVA: 0x000F1340 File Offset: 0x000EFF40
		public string LookupNamespace(string prefix)
		{
			if (this._bCreatedOnAttribute)
			{
				return null;
			}
			if (prefix == "xmlns")
			{
				return this._nameTable.Add("http://www.w3.org/2000/xmlns/");
			}
			if (prefix == "xml")
			{
				return this._nameTable.Add("http://www.w3.org/XML/1998/namespace");
			}
			if (prefix == null)
			{
				prefix = string.Empty;
			}
			string name;
			if (prefix.Length == 0)
			{
				name = "xmlns";
			}
			else
			{
				name = "xmlns:" + prefix;
			}
			for (XmlNode xmlNode = this._curNode; xmlNode != null; xmlNode = xmlNode.ParentNode)
			{
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					XmlElement xmlElement = (XmlElement)xmlNode;
					if (xmlElement.HasAttributes)
					{
						XmlAttribute attributeNode = xmlElement.GetAttributeNode(name);
						if (attributeNode != null)
						{
							return attributeNode.Value;
						}
					}
				}
				else if (xmlNode.NodeType == XmlNodeType.Attribute)
				{
					xmlNode = ((XmlAttribute)xmlNode).OwnerElement;
					continue;
				}
			}
			if (prefix.Length == 0)
			{
				return string.Empty;
			}
			return null;
		}

		// Token: 0x06001B4C RID: 6988 RVA: 0x000F141C File Offset: 0x000F001C
		internal string DefaultLookupNamespace(string prefix)
		{
			if (!this._bCreatedOnAttribute)
			{
				if (prefix == "xmlns")
				{
					return this._nameTable.Add("http://www.w3.org/2000/xmlns/");
				}
				if (prefix == "xml")
				{
					return this._nameTable.Add("http://www.w3.org/XML/1998/namespace");
				}
				if (prefix == string.Empty)
				{
					return this._nameTable.Add(string.Empty);
				}
			}
			return null;
		}

		// Token: 0x06001B4D RID: 6989 RVA: 0x000F148C File Offset: 0x000F008C
		internal string LookupPrefix(string namespaceName)
		{
			if (this._bCreatedOnAttribute || namespaceName == null)
			{
				return null;
			}
			if (namespaceName == "http://www.w3.org/2000/xmlns/")
			{
				return this._nameTable.Add("xmlns");
			}
			if (namespaceName == "http://www.w3.org/XML/1998/namespace")
			{
				return this._nameTable.Add("xml");
			}
			if (namespaceName.Length == 0)
			{
				return string.Empty;
			}
			for (XmlNode xmlNode = this._curNode; xmlNode != null; xmlNode = xmlNode.ParentNode)
			{
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					XmlElement xmlElement = (XmlElement)xmlNode;
					if (xmlElement.HasAttributes)
					{
						XmlAttributeCollection attributes = xmlElement.Attributes;
						for (int i = 0; i < attributes.Count; i++)
						{
							XmlAttribute xmlAttribute = attributes[i];
							if (xmlAttribute.Value == namespaceName)
							{
								if (xmlAttribute.Prefix.Length == 0 && xmlAttribute.LocalName == "xmlns")
								{
									if (this.LookupNamespace(string.Empty) == namespaceName)
									{
										return string.Empty;
									}
								}
								else if (xmlAttribute.Prefix == "xmlns")
								{
									string localName = xmlAttribute.LocalName;
									if (this.LookupNamespace(localName) == namespaceName)
									{
										return this._nameTable.Add(localName);
									}
								}
							}
						}
					}
				}
				else if (xmlNode.NodeType == XmlNodeType.Attribute)
				{
					xmlNode = ((XmlAttribute)xmlNode).OwnerElement;
					continue;
				}
			}
			return null;
		}

		// Token: 0x06001B4E RID: 6990 RVA: 0x000F15EC File Offset: 0x000F01EC
		internal IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			if (this._bCreatedOnAttribute)
			{
				return dictionary;
			}
			for (XmlNode xmlNode = this._curNode; xmlNode != null; xmlNode = xmlNode.ParentNode)
			{
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					XmlElement xmlElement = (XmlElement)xmlNode;
					if (xmlElement.HasAttributes)
					{
						XmlAttributeCollection attributes = xmlElement.Attributes;
						for (int i = 0; i < attributes.Count; i++)
						{
							XmlAttribute xmlAttribute = attributes[i];
							if (xmlAttribute.LocalName == "xmlns" && xmlAttribute.Prefix.Length == 0)
							{
								if (!dictionary.ContainsKey(string.Empty))
								{
									dictionary.Add(this._nameTable.Add(string.Empty), this._nameTable.Add(xmlAttribute.Value));
								}
							}
							else if (xmlAttribute.Prefix == "xmlns")
							{
								string localName = xmlAttribute.LocalName;
								if (!dictionary.ContainsKey(localName))
								{
									dictionary.Add(this._nameTable.Add(localName), this._nameTable.Add(xmlAttribute.Value));
								}
							}
						}
					}
					if (scope == XmlNamespaceScope.Local)
					{
						break;
					}
				}
				else if (xmlNode.NodeType == XmlNodeType.Attribute)
				{
					xmlNode = ((XmlAttribute)xmlNode).OwnerElement;
					continue;
				}
			}
			if (scope != XmlNamespaceScope.Local)
			{
				if (dictionary.ContainsKey(string.Empty) && dictionary[string.Empty] == string.Empty)
				{
					dictionary.Remove(string.Empty);
				}
				if (scope == XmlNamespaceScope.All)
				{
					dictionary.Add(this._nameTable.Add("xml"), this._nameTable.Add("http://www.w3.org/XML/1998/namespace"));
				}
			}
			return dictionary;
		}

		// Token: 0x06001B4F RID: 6991 RVA: 0x000F178C File Offset: 0x000F038C
		public bool ReadAttributeValue(ref int level, ref bool bResolveEntity, ref XmlNodeType nt)
		{
			if (this._nAttrInd == -1)
			{
				if (this._curNode.NodeType == XmlNodeType.Attribute)
				{
					XmlNode firstChild = this._curNode.FirstChild;
					if (firstChild != null)
					{
						this._curNode = firstChild;
						nt = this._curNode.NodeType;
						level++;
						this._bOnAttrVal = true;
						return true;
					}
				}
				else if (this._bOnAttrVal)
				{
					if (this._curNode.NodeType == XmlNodeType.EntityReference & bResolveEntity)
					{
						this._curNode = this._curNode.FirstChild;
						nt = this._curNode.NodeType;
						level++;
						bResolveEntity = false;
						return true;
					}
					XmlNode nextSibling = this._curNode.NextSibling;
					if (nextSibling == null)
					{
						XmlNode parentNode = this._curNode.ParentNode;
						if (parentNode != null && parentNode.NodeType == XmlNodeType.EntityReference)
						{
							this._curNode = parentNode;
							nt = XmlNodeType.EndEntity;
							level--;
							return true;
						}
					}
					if (nextSibling != null)
					{
						this._curNode = nextSibling;
						nt = this._curNode.NodeType;
						return true;
					}
					return false;
				}
				return false;
			}
			if (!this._bOnAttrVal)
			{
				this._bOnAttrVal = true;
				level++;
				nt = XmlNodeType.Text;
				return true;
			}
			return false;
		}

		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x06001B50 RID: 6992 RVA: 0x000F18A0 File Offset: 0x000F04A0
		public XmlDocument Document
		{
			get
			{
				return this._doc;
			}
		}

		// Token: 0x04000DCB RID: 3531
		private XmlNode _curNode;

		// Token: 0x04000DCC RID: 3532
		private XmlNode _elemNode;

		// Token: 0x04000DCD RID: 3533
		private XmlNode _logNode;

		// Token: 0x04000DCE RID: 3534
		private int _attrIndex;

		// Token: 0x04000DCF RID: 3535
		private int _logAttrIndex;

		// Token: 0x04000DD0 RID: 3536
		private readonly XmlNameTable _nameTable;

		// Token: 0x04000DD1 RID: 3537
		private readonly XmlDocument _doc;

		// Token: 0x04000DD2 RID: 3538
		private int _nAttrInd;

		// Token: 0x04000DD3 RID: 3539
		private int _nDeclarationAttrCount;

		// Token: 0x04000DD4 RID: 3540
		private int _nDocTypeAttrCount;

		// Token: 0x04000DD5 RID: 3541
		private int _nLogLevel;

		// Token: 0x04000DD6 RID: 3542
		private int _nLogAttrInd;

		// Token: 0x04000DD7 RID: 3543
		private bool _bLogOnAttrVal;

		// Token: 0x04000DD8 RID: 3544
		private readonly bool _bCreatedOnAttribute;

		// Token: 0x04000DD9 RID: 3545
		internal XmlNodeReaderNavigator.VirtualAttribute[] decNodeAttributes = new XmlNodeReaderNavigator.VirtualAttribute[]
		{
			new XmlNodeReaderNavigator.VirtualAttribute(null, null),
			new XmlNodeReaderNavigator.VirtualAttribute(null, null),
			new XmlNodeReaderNavigator.VirtualAttribute(null, null)
		};

		// Token: 0x04000DDA RID: 3546
		internal XmlNodeReaderNavigator.VirtualAttribute[] docTypeNodeAttributes = new XmlNodeReaderNavigator.VirtualAttribute[]
		{
			new XmlNodeReaderNavigator.VirtualAttribute(null, null),
			new XmlNodeReaderNavigator.VirtualAttribute(null, null)
		};

		// Token: 0x04000DDB RID: 3547
		private bool _bOnAttrVal;

		// Token: 0x0200026A RID: 618
		internal struct VirtualAttribute
		{
			// Token: 0x06001B51 RID: 6993 RVA: 0x000F18A8 File Offset: 0x000F04A8
			internal VirtualAttribute(string name, string value)
			{
				this.name = name;
				this.value = value;
			}

			// Token: 0x04000DDC RID: 3548
			internal string name;

			// Token: 0x04000DDD RID: 3549
			internal string value;
		}
	}
}
