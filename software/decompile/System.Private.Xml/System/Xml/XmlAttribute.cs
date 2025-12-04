using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Xml.Schema;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x0200024A RID: 586
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlAttribute : XmlNode
	{
		// Token: 0x060018AD RID: 6317 RVA: 0x000E7748 File Offset: 0x000E6348
		internal XmlAttribute(XmlName name, XmlDocument doc) : base(doc)
		{
			this.parentNode = null;
			if (!doc.IsLoading)
			{
				XmlDocument.CheckName(name.Prefix);
				XmlDocument.CheckName(name.LocalName);
			}
			if (name.LocalName.Length == 0)
			{
				throw new ArgumentException(SR.Xdom_Attr_Name);
			}
			this._name = name;
		}

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x060018AE RID: 6318 RVA: 0x000E77A0 File Offset: 0x000E63A0
		internal int LocalNameHash
		{
			get
			{
				return this._name.HashCode;
			}
		}

		// Token: 0x060018AF RID: 6319 RVA: 0x000E77AD File Offset: 0x000E63AD
		protected internal XmlAttribute([Nullable(2)] string prefix, string localName, [Nullable(2)] string namespaceURI, XmlDocument doc) : this(doc.AddAttrXmlName(prefix, localName, namespaceURI, null), doc)
		{
		}

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x060018B0 RID: 6320 RVA: 0x000E77C2 File Offset: 0x000E63C2
		// (set) Token: 0x060018B1 RID: 6321 RVA: 0x000E77CA File Offset: 0x000E63CA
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

		// Token: 0x060018B2 RID: 6322 RVA: 0x000E77D4 File Offset: 0x000E63D4
		public override XmlNode CloneNode(bool deep)
		{
			XmlDocument ownerDocument = this.OwnerDocument;
			XmlAttribute xmlAttribute = ownerDocument.CreateAttribute(this.Prefix, this.LocalName, this.NamespaceURI);
			xmlAttribute.CopyChildren(ownerDocument, this, true);
			return xmlAttribute;
		}

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x060018B3 RID: 6323 RVA: 0x0007140A File Offset: 0x0007000A
		[Nullable(2)]
		public override XmlNode ParentNode
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
		}

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x060018B4 RID: 6324 RVA: 0x000E780B File Offset: 0x000E640B
		public override string Name
		{
			get
			{
				return this._name.Name;
			}
		}

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x060018B5 RID: 6325 RVA: 0x000E7818 File Offset: 0x000E6418
		public override string LocalName
		{
			get
			{
				return this._name.LocalName;
			}
		}

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x060018B6 RID: 6326 RVA: 0x000E7825 File Offset: 0x000E6425
		public override string NamespaceURI
		{
			get
			{
				return this._name.NamespaceURI;
			}
		}

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x060018B7 RID: 6327 RVA: 0x000E7832 File Offset: 0x000E6432
		// (set) Token: 0x060018B8 RID: 6328 RVA: 0x000E783F File Offset: 0x000E643F
		public override string Prefix
		{
			get
			{
				return this._name.Prefix;
			}
			set
			{
				this._name = this._name.OwnerDocument.AddAttrXmlName(value, this.LocalName, this.NamespaceURI, this.SchemaInfo);
			}
		}

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x060018B9 RID: 6329 RVA: 0x000705DA File Offset: 0x0006F1DA
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.Attribute;
			}
		}

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x060018BA RID: 6330 RVA: 0x000E786A File Offset: 0x000E646A
		public override XmlDocument OwnerDocument
		{
			get
			{
				return this._name.OwnerDocument;
			}
		}

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x060018BB RID: 6331 RVA: 0x000E7877 File Offset: 0x000E6477
		// (set) Token: 0x060018BC RID: 6332 RVA: 0x000E787F File Offset: 0x000E647F
		public override string Value
		{
			get
			{
				return this.InnerText;
			}
			[param: AllowNull]
			set
			{
				this.InnerText = value;
			}
		}

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x060018BD RID: 6333 RVA: 0x000E77C2 File Offset: 0x000E63C2
		public override IXmlSchemaInfo SchemaInfo
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x170007AB RID: 1963
		// (set) Token: 0x060018BE RID: 6334 RVA: 0x000E7888 File Offset: 0x000E6488
		public override string InnerText
		{
			set
			{
				if (this.PrepareOwnerElementInElementIdAttrMap())
				{
					string innerText = base.InnerText;
					base.InnerText = value;
					this.ResetOwnerElementInElementIdAttrMap(innerText);
					return;
				}
				base.InnerText = value;
			}
		}

		// Token: 0x060018BF RID: 6335 RVA: 0x000E78BC File Offset: 0x000E64BC
		internal bool PrepareOwnerElementInElementIdAttrMap()
		{
			XmlDocument ownerDocument = this.OwnerDocument;
			if (ownerDocument.DtdSchemaInfo != null)
			{
				XmlElement ownerElement = this.OwnerElement;
				if (ownerElement != null)
				{
					return ownerElement.Attributes.PrepareParentInElementIdAttrMap(this.Prefix, this.LocalName);
				}
			}
			return false;
		}

		// Token: 0x060018C0 RID: 6336 RVA: 0x000E78FC File Offset: 0x000E64FC
		internal void ResetOwnerElementInElementIdAttrMap(string oldInnerText)
		{
			XmlElement ownerElement = this.OwnerElement;
			if (ownerElement != null)
			{
				ownerElement.Attributes.ResetParentInElementIdAttrMap(oldInnerText, this.InnerText);
			}
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x060018C1 RID: 6337 RVA: 0x0007108E File Offset: 0x0006FC8E
		internal override bool IsContainer
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060018C2 RID: 6338 RVA: 0x000E7928 File Offset: 0x000E6528
		internal override XmlNode AppendChildForLoad(XmlNode newChild, XmlDocument doc)
		{
			XmlNodeChangedEventArgs insertEventArgsForLoad = doc.GetInsertEventArgsForLoad(newChild, this);
			if (insertEventArgsForLoad != null)
			{
				doc.BeforeEvent(insertEventArgsForLoad);
			}
			XmlLinkedNode xmlLinkedNode = (XmlLinkedNode)newChild;
			if (this._lastChild == null)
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

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x060018C3 RID: 6339 RVA: 0x000E79BA File Offset: 0x000E65BA
		// (set) Token: 0x060018C4 RID: 6340 RVA: 0x000E79C2 File Offset: 0x000E65C2
		[Nullable(2)]
		internal override XmlLinkedNode LastNode
		{
			get
			{
				return this._lastChild;
			}
			set
			{
				this._lastChild = value;
			}
		}

		// Token: 0x060018C5 RID: 6341 RVA: 0x000E79CB File Offset: 0x000E65CB
		internal override bool IsValidChildType(XmlNodeType type)
		{
			return type == XmlNodeType.Text || type == XmlNodeType.EntityReference;
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x060018C6 RID: 6342 RVA: 0x0007108E File Offset: 0x0006FC8E
		public virtual bool Specified
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060018C7 RID: 6343 RVA: 0x000E79D8 File Offset: 0x000E65D8
		[NullableContext(2)]
		public override XmlNode InsertBefore([Nullable(1)] XmlNode newChild, XmlNode refChild)
		{
			XmlNode result;
			if (this.PrepareOwnerElementInElementIdAttrMap())
			{
				string innerText = this.InnerText;
				result = base.InsertBefore(newChild, refChild);
				this.ResetOwnerElementInElementIdAttrMap(innerText);
			}
			else
			{
				result = base.InsertBefore(newChild, refChild);
			}
			return result;
		}

		// Token: 0x060018C8 RID: 6344 RVA: 0x000E7A10 File Offset: 0x000E6610
		[NullableContext(2)]
		public override XmlNode InsertAfter([Nullable(1)] XmlNode newChild, XmlNode refChild)
		{
			XmlNode result;
			if (this.PrepareOwnerElementInElementIdAttrMap())
			{
				string innerText = this.InnerText;
				result = base.InsertAfter(newChild, refChild);
				this.ResetOwnerElementInElementIdAttrMap(innerText);
			}
			else
			{
				result = base.InsertAfter(newChild, refChild);
			}
			return result;
		}

		// Token: 0x060018C9 RID: 6345 RVA: 0x000E7A48 File Offset: 0x000E6648
		public override XmlNode ReplaceChild(XmlNode newChild, XmlNode oldChild)
		{
			XmlNode result;
			if (this.PrepareOwnerElementInElementIdAttrMap())
			{
				string innerText = this.InnerText;
				result = base.ReplaceChild(newChild, oldChild);
				this.ResetOwnerElementInElementIdAttrMap(innerText);
			}
			else
			{
				result = base.ReplaceChild(newChild, oldChild);
			}
			return result;
		}

		// Token: 0x060018CA RID: 6346 RVA: 0x000E7A80 File Offset: 0x000E6680
		public override XmlNode RemoveChild(XmlNode oldChild)
		{
			XmlNode result;
			if (this.PrepareOwnerElementInElementIdAttrMap())
			{
				string innerText = this.InnerText;
				result = base.RemoveChild(oldChild);
				this.ResetOwnerElementInElementIdAttrMap(innerText);
			}
			else
			{
				result = base.RemoveChild(oldChild);
			}
			return result;
		}

		// Token: 0x060018CB RID: 6347 RVA: 0x000E7AB8 File Offset: 0x000E66B8
		[return: Nullable(2)]
		public override XmlNode PrependChild(XmlNode newChild)
		{
			XmlNode result;
			if (this.PrepareOwnerElementInElementIdAttrMap())
			{
				string innerText = this.InnerText;
				result = base.PrependChild(newChild);
				this.ResetOwnerElementInElementIdAttrMap(innerText);
			}
			else
			{
				result = base.PrependChild(newChild);
			}
			return result;
		}

		// Token: 0x060018CC RID: 6348 RVA: 0x000E7AF0 File Offset: 0x000E66F0
		[return: Nullable(2)]
		public override XmlNode AppendChild(XmlNode newChild)
		{
			XmlNode result;
			if (this.PrepareOwnerElementInElementIdAttrMap())
			{
				string innerText = this.InnerText;
				result = base.AppendChild(newChild);
				this.ResetOwnerElementInElementIdAttrMap(innerText);
			}
			else
			{
				result = base.AppendChild(newChild);
			}
			return result;
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x060018CD RID: 6349 RVA: 0x000E7B26 File Offset: 0x000E6726
		[Nullable(2)]
		public virtual XmlElement OwnerElement
		{
			[NullableContext(2)]
			get
			{
				return this.parentNode as XmlElement;
			}
		}

		// Token: 0x170007B0 RID: 1968
		// (set) Token: 0x060018CE RID: 6350 RVA: 0x000E7B34 File Offset: 0x000E6734
		public override string InnerXml
		{
			set
			{
				this.RemoveAll();
				XmlLoader xmlLoader = new XmlLoader();
				xmlLoader.LoadInnerXmlAttribute(this, value);
			}
		}

		// Token: 0x060018CF RID: 6351 RVA: 0x000E7B55 File Offset: 0x000E6755
		public override void WriteTo(XmlWriter w)
		{
			w.WriteStartAttribute(this.Prefix, this.LocalName, this.NamespaceURI);
			this.WriteContentTo(w);
			w.WriteEndAttribute();
		}

		// Token: 0x060018D0 RID: 6352 RVA: 0x000E7B7C File Offset: 0x000E677C
		public override void WriteContentTo(XmlWriter w)
		{
			for (XmlNode xmlNode = this.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
			{
				xmlNode.WriteTo(w);
			}
		}

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x060018D1 RID: 6353 RVA: 0x000E7BA3 File Offset: 0x000E67A3
		public override string BaseURI
		{
			get
			{
				if (this.OwnerElement != null)
				{
					return this.OwnerElement.BaseURI;
				}
				return string.Empty;
			}
		}

		// Token: 0x060018D2 RID: 6354 RVA: 0x000E7BBE File Offset: 0x000E67BE
		internal override void SetParent(XmlNode node)
		{
			this.parentNode = node;
		}

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x060018D3 RID: 6355 RVA: 0x000E7BC7 File Offset: 0x000E67C7
		internal override XmlSpace XmlSpace
		{
			get
			{
				if (this.OwnerElement != null)
				{
					return this.OwnerElement.XmlSpace;
				}
				return XmlSpace.None;
			}
		}

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x060018D4 RID: 6356 RVA: 0x000E7BDE File Offset: 0x000E67DE
		internal override string XmlLang
		{
			get
			{
				if (this.OwnerElement != null)
				{
					return this.OwnerElement.XmlLang;
				}
				return string.Empty;
			}
		}

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x060018D5 RID: 6357 RVA: 0x000E7BF9 File Offset: 0x000E67F9
		internal override XPathNodeType XPNodeType
		{
			get
			{
				if (this.IsNamespace)
				{
					return XPathNodeType.Namespace;
				}
				return XPathNodeType.Attribute;
			}
		}

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x060018D6 RID: 6358 RVA: 0x000E7C06 File Offset: 0x000E6806
		internal override string XPLocalName
		{
			get
			{
				if (this._name.Prefix.Length == 0 && this._name.LocalName == "xmlns")
				{
					return string.Empty;
				}
				return this._name.LocalName;
			}
		}

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x060018D7 RID: 6359 RVA: 0x000E7C42 File Offset: 0x000E6842
		internal bool IsNamespace
		{
			get
			{
				return Ref.Equal(this._name.NamespaceURI, this._name.OwnerDocument.strReservedXmlns);
			}
		}

		// Token: 0x04000D3C RID: 3388
		private XmlName _name;

		// Token: 0x04000D3D RID: 3389
		private XmlLinkedNode _lastChild;
	}
}
