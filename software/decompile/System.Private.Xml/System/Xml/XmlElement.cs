using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Xml.Schema;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x02000257 RID: 599
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlElement : XmlLinkedNode
	{
		// Token: 0x060019F6 RID: 6646 RVA: 0x000EC044 File Offset: 0x000EAC44
		internal XmlElement(XmlName name, bool empty, XmlDocument doc) : base(doc)
		{
			this.parentNode = null;
			if (!doc.IsLoading)
			{
				XmlDocument.CheckName(name.Prefix);
				XmlDocument.CheckName(name.LocalName);
			}
			if (name.LocalName.Length == 0)
			{
				throw new ArgumentException(SR.Xdom_Empty_LocalName);
			}
			this._name = name;
			if (empty)
			{
				this._lastChild = this;
			}
		}

		// Token: 0x060019F7 RID: 6647 RVA: 0x000EC0A6 File Offset: 0x000EACA6
		protected internal XmlElement(string prefix, string localName, [Nullable(2)] string namespaceURI, XmlDocument doc) : this(doc.AddXmlName(prefix, localName, namespaceURI, null), true, doc)
		{
		}

		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x060019F8 RID: 6648 RVA: 0x000EC0BC File Offset: 0x000EACBC
		// (set) Token: 0x060019F9 RID: 6649 RVA: 0x000EC0C4 File Offset: 0x000EACC4
		internal XmlName XmlName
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

		// Token: 0x060019FA RID: 6650 RVA: 0x000EC0D0 File Offset: 0x000EACD0
		public override XmlNode CloneNode(bool deep)
		{
			XmlDocument ownerDocument = this.OwnerDocument;
			bool isLoading = ownerDocument.IsLoading;
			ownerDocument.IsLoading = true;
			XmlElement xmlElement = ownerDocument.CreateElement(this.Prefix, this.LocalName, this.NamespaceURI);
			ownerDocument.IsLoading = isLoading;
			if (xmlElement.IsEmpty != this.IsEmpty)
			{
				xmlElement.IsEmpty = this.IsEmpty;
			}
			if (this.HasAttributes)
			{
				foreach (object obj in this.Attributes)
				{
					XmlAttribute xmlAttribute = (XmlAttribute)obj;
					XmlAttribute xmlAttribute2 = (XmlAttribute)xmlAttribute.CloneNode(true);
					XmlUnspecifiedAttribute xmlUnspecifiedAttribute = xmlAttribute2 as XmlUnspecifiedAttribute;
					if (xmlUnspecifiedAttribute != null && !xmlAttribute.Specified)
					{
						xmlUnspecifiedAttribute.SetSpecified(false);
					}
					xmlElement.Attributes.InternalAppendAttribute(xmlAttribute2);
				}
			}
			if (deep)
			{
				xmlElement.CopyChildren(ownerDocument, this, deep);
			}
			return xmlElement;
		}

		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x060019FB RID: 6651 RVA: 0x000EC1C8 File Offset: 0x000EADC8
		public override string Name
		{
			get
			{
				return this._name.Name;
			}
		}

		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x060019FC RID: 6652 RVA: 0x000EC1D5 File Offset: 0x000EADD5
		public override string LocalName
		{
			get
			{
				return this._name.LocalName;
			}
		}

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x060019FD RID: 6653 RVA: 0x000EC1E2 File Offset: 0x000EADE2
		public override string NamespaceURI
		{
			get
			{
				return this._name.NamespaceURI;
			}
		}

		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x060019FE RID: 6654 RVA: 0x000EC1EF File Offset: 0x000EADEF
		// (set) Token: 0x060019FF RID: 6655 RVA: 0x000EC1FC File Offset: 0x000EADFC
		public override string Prefix
		{
			get
			{
				return this._name.Prefix;
			}
			set
			{
				this._name = this._name.OwnerDocument.AddXmlName(value, this.LocalName, this.NamespaceURI, this.SchemaInfo);
			}
		}

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x06001A00 RID: 6656 RVA: 0x0007108E File Offset: 0x0006FC8E
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.Element;
			}
		}

		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x06001A01 RID: 6657 RVA: 0x000EC227 File Offset: 0x000EAE27
		[Nullable(2)]
		public override XmlNode ParentNode
		{
			[NullableContext(2)]
			get
			{
				return this.parentNode;
			}
		}

		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x06001A02 RID: 6658 RVA: 0x000EC22F File Offset: 0x000EAE2F
		public override XmlDocument OwnerDocument
		{
			get
			{
				return this._name.OwnerDocument;
			}
		}

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x06001A03 RID: 6659 RVA: 0x0007108E File Offset: 0x0006FC8E
		internal override bool IsContainer
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001A04 RID: 6660 RVA: 0x000EC23C File Offset: 0x000EAE3C
		internal override XmlNode AppendChildForLoad(XmlNode newChild, XmlDocument doc)
		{
			XmlNodeChangedEventArgs insertEventArgsForLoad = doc.GetInsertEventArgsForLoad(newChild, this);
			if (insertEventArgsForLoad != null)
			{
				doc.BeforeEvent(insertEventArgsForLoad);
			}
			XmlLinkedNode xmlLinkedNode = (XmlLinkedNode)newChild;
			if (this._lastChild == null || this._lastChild == this)
			{
				xmlLinkedNode.next = xmlLinkedNode;
				this._lastChild = xmlLinkedNode;
				xmlLinkedNode.SetParentForLoad(this);
			}
			else
			{
				XmlLinkedNode lastChild = this._lastChild;
				xmlLinkedNode.next = lastChild.next;
				lastChild.next = xmlLinkedNode;
				this._lastChild = xmlLinkedNode;
				if (lastChild.IsText && xmlLinkedNode.IsText)
				{
					XmlNode.NestTextNodes(lastChild, xmlLinkedNode);
				}
				else
				{
					xmlLinkedNode.SetParentForLoad(this);
				}
			}
			if (insertEventArgsForLoad != null)
			{
				doc.AfterEvent(insertEventArgsForLoad);
			}
			return xmlLinkedNode;
		}

		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x06001A05 RID: 6661 RVA: 0x000EC2D7 File Offset: 0x000EAED7
		// (set) Token: 0x06001A06 RID: 6662 RVA: 0x000EC2E2 File Offset: 0x000EAEE2
		public bool IsEmpty
		{
			get
			{
				return this._lastChild == this;
			}
			set
			{
				if (value)
				{
					if (this._lastChild != this)
					{
						this.RemoveAllChildren();
						this._lastChild = this;
						return;
					}
				}
				else if (this._lastChild == this)
				{
					this._lastChild = null;
				}
			}
		}

		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x06001A07 RID: 6663 RVA: 0x000EC30E File Offset: 0x000EAF0E
		// (set) Token: 0x06001A08 RID: 6664 RVA: 0x000EC321 File Offset: 0x000EAF21
		[Nullable(2)]
		internal override XmlLinkedNode LastNode
		{
			get
			{
				if (this._lastChild != this)
				{
					return this._lastChild;
				}
				return null;
			}
			set
			{
				this._lastChild = value;
			}
		}

		// Token: 0x06001A09 RID: 6665 RVA: 0x000EC32C File Offset: 0x000EAF2C
		internal override bool IsValidChildType(XmlNodeType type)
		{
			switch (type)
			{
			case XmlNodeType.Element:
			case XmlNodeType.Text:
			case XmlNodeType.CDATA:
			case XmlNodeType.EntityReference:
			case XmlNodeType.ProcessingInstruction:
			case XmlNodeType.Comment:
			case XmlNodeType.Whitespace:
			case XmlNodeType.SignificantWhitespace:
				return true;
			}
			return false;
		}

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x06001A0A RID: 6666 RVA: 0x000EC380 File Offset: 0x000EAF80
		public override XmlAttributeCollection Attributes
		{
			get
			{
				if (this._attributes == null)
				{
					object objLock = this.OwnerDocument.objLock;
					lock (objLock)
					{
						if (this._attributes == null)
						{
							this._attributes = new XmlAttributeCollection(this);
						}
					}
				}
				return this._attributes;
			}
		}

		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x06001A0B RID: 6667 RVA: 0x000EC3E4 File Offset: 0x000EAFE4
		public virtual bool HasAttributes
		{
			get
			{
				return this._attributes != null && this._attributes.Count > 0;
			}
		}

		// Token: 0x06001A0C RID: 6668 RVA: 0x000EC400 File Offset: 0x000EB000
		public virtual string GetAttribute(string name)
		{
			XmlAttribute attributeNode = this.GetAttributeNode(name);
			if (attributeNode != null)
			{
				return attributeNode.Value;
			}
			return string.Empty;
		}

		// Token: 0x06001A0D RID: 6669 RVA: 0x000EC424 File Offset: 0x000EB024
		public virtual void SetAttribute(string name, [Nullable(2)] string value)
		{
			XmlAttribute xmlAttribute = this.GetAttributeNode(name);
			if (xmlAttribute == null)
			{
				xmlAttribute = this.OwnerDocument.CreateAttribute(name);
				xmlAttribute.Value = value;
				this.Attributes.InternalAppendAttribute(xmlAttribute);
				return;
			}
			xmlAttribute.Value = value;
		}

		// Token: 0x06001A0E RID: 6670 RVA: 0x000EC465 File Offset: 0x000EB065
		public virtual void RemoveAttribute(string name)
		{
			if (this.HasAttributes)
			{
				this.Attributes.RemoveNamedItem(name);
			}
		}

		// Token: 0x06001A0F RID: 6671 RVA: 0x000EC47C File Offset: 0x000EB07C
		[return: Nullable(2)]
		public virtual XmlAttribute GetAttributeNode(string name)
		{
			if (this.HasAttributes)
			{
				return this.Attributes[name];
			}
			return null;
		}

		// Token: 0x06001A10 RID: 6672 RVA: 0x000EC494 File Offset: 0x000EB094
		[return: Nullable(2)]
		public virtual XmlAttribute SetAttributeNode(XmlAttribute newAttr)
		{
			if (newAttr.OwnerElement != null)
			{
				throw new InvalidOperationException(SR.Xdom_Attr_InUse);
			}
			return (XmlAttribute)this.Attributes.SetNamedItem(newAttr);
		}

		// Token: 0x06001A11 RID: 6673 RVA: 0x000EC4BA File Offset: 0x000EB0BA
		[return: Nullable(2)]
		public virtual XmlAttribute RemoveAttributeNode(XmlAttribute oldAttr)
		{
			if (this.HasAttributes)
			{
				return this.Attributes.Remove(oldAttr);
			}
			return null;
		}

		// Token: 0x06001A12 RID: 6674 RVA: 0x000E9B08 File Offset: 0x000E8708
		public virtual XmlNodeList GetElementsByTagName(string name)
		{
			return new XmlElementList(this, name);
		}

		// Token: 0x06001A13 RID: 6675 RVA: 0x000EC4D4 File Offset: 0x000EB0D4
		public virtual string GetAttribute(string localName, [Nullable(2)] string namespaceURI)
		{
			XmlAttribute attributeNode = this.GetAttributeNode(localName, namespaceURI);
			if (attributeNode != null)
			{
				return attributeNode.Value;
			}
			return string.Empty;
		}

		// Token: 0x06001A14 RID: 6676 RVA: 0x000EC4FC File Offset: 0x000EB0FC
		[NullableContext(2)]
		[return: NotNullIfNotNull("value")]
		public virtual string SetAttribute([Nullable(1)] string localName, string namespaceURI, string value)
		{
			XmlAttribute xmlAttribute = this.GetAttributeNode(localName, namespaceURI);
			if (xmlAttribute == null)
			{
				xmlAttribute = this.OwnerDocument.CreateAttribute(string.Empty, localName, namespaceURI);
				xmlAttribute.Value = value;
				this.Attributes.InternalAppendAttribute(xmlAttribute);
			}
			else
			{
				xmlAttribute.Value = value;
			}
			return value;
		}

		// Token: 0x06001A15 RID: 6677 RVA: 0x000EC546 File Offset: 0x000EB146
		public virtual void RemoveAttribute(string localName, [Nullable(2)] string namespaceURI)
		{
			this.RemoveAttributeNode(localName, namespaceURI);
		}

		// Token: 0x06001A16 RID: 6678 RVA: 0x000EC551 File Offset: 0x000EB151
		[NullableContext(2)]
		public virtual XmlAttribute GetAttributeNode([Nullable(1)] string localName, string namespaceURI)
		{
			if (this.HasAttributes)
			{
				return this.Attributes[localName, namespaceURI];
			}
			return null;
		}

		// Token: 0x06001A17 RID: 6679 RVA: 0x000EC56C File Offset: 0x000EB16C
		public virtual XmlAttribute SetAttributeNode(string localName, [Nullable(2)] string namespaceURI)
		{
			XmlAttribute xmlAttribute = this.GetAttributeNode(localName, namespaceURI);
			if (xmlAttribute == null)
			{
				xmlAttribute = this.OwnerDocument.CreateAttribute(string.Empty, localName, namespaceURI);
				this.Attributes.InternalAppendAttribute(xmlAttribute);
			}
			return xmlAttribute;
		}

		// Token: 0x06001A18 RID: 6680 RVA: 0x000EC5A8 File Offset: 0x000EB1A8
		[NullableContext(2)]
		public virtual XmlAttribute RemoveAttributeNode([Nullable(1)] string localName, string namespaceURI)
		{
			if (this.HasAttributes)
			{
				XmlAttribute attributeNode = this.GetAttributeNode(localName, namespaceURI);
				this.Attributes.Remove(attributeNode);
				return attributeNode;
			}
			return null;
		}

		// Token: 0x06001A19 RID: 6681 RVA: 0x000E9B6C File Offset: 0x000E876C
		public virtual XmlNodeList GetElementsByTagName(string localName, string namespaceURI)
		{
			return new XmlElementList(this, localName, namespaceURI);
		}

		// Token: 0x06001A1A RID: 6682 RVA: 0x000EC5D6 File Offset: 0x000EB1D6
		public virtual bool HasAttribute(string name)
		{
			return this.GetAttributeNode(name) != null;
		}

		// Token: 0x06001A1B RID: 6683 RVA: 0x000EC5E2 File Offset: 0x000EB1E2
		public virtual bool HasAttribute(string localName, [Nullable(2)] string namespaceURI)
		{
			return this.GetAttributeNode(localName, namespaceURI) != null;
		}

		// Token: 0x06001A1C RID: 6684 RVA: 0x000EC5F0 File Offset: 0x000EB1F0
		public override void WriteTo(XmlWriter w)
		{
			if (base.GetType() == typeof(XmlElement))
			{
				XmlElement.WriteElementTo(w, this);
				return;
			}
			this.WriteStartElement(w);
			if (this.IsEmpty)
			{
				w.WriteEndElement();
				return;
			}
			this.WriteContentTo(w);
			w.WriteFullEndElement();
		}

		// Token: 0x06001A1D RID: 6685 RVA: 0x000EC640 File Offset: 0x000EB240
		private static void WriteElementTo(XmlWriter writer, XmlElement el)
		{
			XmlNode xmlNode = el;
			for (;;)
			{
				XmlElement xmlElement = xmlNode as XmlElement;
				if (xmlElement != null && xmlElement.GetType() == typeof(XmlElement))
				{
					xmlElement.WriteStartElement(writer);
					if (xmlElement.IsEmpty)
					{
						writer.WriteEndElement();
					}
					else
					{
						if (xmlElement._lastChild != null)
						{
							xmlNode = xmlElement.FirstChild;
							continue;
						}
						writer.WriteFullEndElement();
					}
				}
				else
				{
					xmlNode.WriteTo(writer);
				}
				while (xmlNode != el && xmlNode == xmlNode.ParentNode.LastChild)
				{
					xmlNode = xmlNode.ParentNode;
					writer.WriteFullEndElement();
				}
				if (xmlNode == el)
				{
					break;
				}
				xmlNode = xmlNode.NextSibling;
			}
		}

		// Token: 0x06001A1E RID: 6686 RVA: 0x000EC6DC File Offset: 0x000EB2DC
		private void WriteStartElement(XmlWriter w)
		{
			w.WriteStartElement(this.Prefix, this.LocalName, this.NamespaceURI);
			if (this.HasAttributes)
			{
				XmlAttributeCollection attributes = this.Attributes;
				for (int i = 0; i < attributes.Count; i++)
				{
					XmlAttribute xmlAttribute = attributes[i];
					xmlAttribute.WriteTo(w);
				}
			}
		}

		// Token: 0x06001A1F RID: 6687 RVA: 0x000E7B7C File Offset: 0x000E677C
		public override void WriteContentTo(XmlWriter w)
		{
			for (XmlNode xmlNode = this.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
			{
				xmlNode.WriteTo(w);
			}
		}

		// Token: 0x06001A20 RID: 6688 RVA: 0x000EC730 File Offset: 0x000EB330
		[NullableContext(2)]
		public virtual XmlNode RemoveAttributeAt(int i)
		{
			if (this.HasAttributes)
			{
				return this._attributes.RemoveAt(i);
			}
			return null;
		}

		// Token: 0x06001A21 RID: 6689 RVA: 0x000EC748 File Offset: 0x000EB348
		public virtual void RemoveAllAttributes()
		{
			if (this.HasAttributes)
			{
				this._attributes.RemoveAll();
			}
		}

		// Token: 0x06001A22 RID: 6690 RVA: 0x000EC75D File Offset: 0x000EB35D
		public override void RemoveAll()
		{
			base.RemoveAll();
			this.RemoveAllAttributes();
		}

		// Token: 0x06001A23 RID: 6691 RVA: 0x000EC76B File Offset: 0x000EB36B
		internal void RemoveAllChildren()
		{
			base.RemoveAll();
		}

		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x06001A24 RID: 6692 RVA: 0x000EC0BC File Offset: 0x000EACBC
		public override IXmlSchemaInfo SchemaInfo
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x06001A25 RID: 6693 RVA: 0x000EA382 File Offset: 0x000E8F82
		// (set) Token: 0x06001A26 RID: 6694 RVA: 0x000EC774 File Offset: 0x000EB374
		public override string InnerXml
		{
			get
			{
				return base.InnerXml;
			}
			set
			{
				this.RemoveAllChildren();
				XmlLoader xmlLoader = new XmlLoader();
				xmlLoader.LoadInnerXmlElement(this, value);
			}
		}

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x06001A27 RID: 6695 RVA: 0x000EC795 File Offset: 0x000EB395
		// (set) Token: 0x06001A28 RID: 6696 RVA: 0x000EC7A0 File Offset: 0x000EB3A0
		public override string InnerText
		{
			get
			{
				return base.InnerText;
			}
			set
			{
				XmlLinkedNode lastNode = this.LastNode;
				if (lastNode != null && lastNode.NodeType == XmlNodeType.Text && lastNode.next == lastNode)
				{
					lastNode.Value = value;
					return;
				}
				this.RemoveAllChildren();
				this.AppendChild(this.OwnerDocument.CreateTextNode(value));
			}
		}

		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x06001A29 RID: 6697 RVA: 0x000EC7EA File Offset: 0x000EB3EA
		[Nullable(2)]
		public override XmlNode NextSibling
		{
			[NullableContext(2)]
			get
			{
				if (this.parentNode != null && this.parentNode.LastNode != this)
				{
					return this.next;
				}
				return null;
			}
		}

		// Token: 0x06001A2A RID: 6698 RVA: 0x000E7BBE File Offset: 0x000E67BE
		internal override void SetParent(XmlNode node)
		{
			this.parentNode = node;
		}

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x06001A2B RID: 6699 RVA: 0x0007108E File Offset: 0x0006FC8E
		internal override XPathNodeType XPNodeType
		{
			get
			{
				return XPathNodeType.Element;
			}
		}

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x06001A2C RID: 6700 RVA: 0x000EC80A File Offset: 0x000EB40A
		internal override string XPLocalName
		{
			get
			{
				return this.LocalName;
			}
		}

		// Token: 0x06001A2D RID: 6701 RVA: 0x000EC814 File Offset: 0x000EB414
		internal override string GetXPAttribute(string localName, string ns)
		{
			if (ns == this.OwnerDocument.strReservedXmlns)
			{
				return string.Empty;
			}
			XmlAttribute attributeNode = this.GetAttributeNode(localName, ns);
			if (attributeNode != null)
			{
				return attributeNode.Value;
			}
			return string.Empty;
		}

		// Token: 0x04000D91 RID: 3473
		private XmlName _name;

		// Token: 0x04000D92 RID: 3474
		private XmlAttributeCollection _attributes;

		// Token: 0x04000D93 RID: 3475
		private XmlLinkedNode _lastChild;
	}
}
