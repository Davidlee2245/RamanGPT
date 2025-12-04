using System;
using System.Runtime.CompilerServices;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x02000253 RID: 595
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlDocumentFragment : XmlNode
	{
		// Token: 0x060019B6 RID: 6582 RVA: 0x000EAD4B File Offset: 0x000E994B
		protected internal XmlDocumentFragment(XmlDocument ownerDocument)
		{
			if (ownerDocument == null)
			{
				throw new ArgumentException(SR.Xdom_Node_Null_Doc);
			}
			this.parentNode = ownerDocument;
		}

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x060019B7 RID: 6583 RVA: 0x000EAD68 File Offset: 0x000E9968
		public override string Name
		{
			get
			{
				return this.OwnerDocument.strDocumentFragmentName;
			}
		}

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x060019B8 RID: 6584 RVA: 0x000EAD68 File Offset: 0x000E9968
		public override string LocalName
		{
			get
			{
				return this.OwnerDocument.strDocumentFragmentName;
			}
		}

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x060019B9 RID: 6585 RVA: 0x000EAD75 File Offset: 0x000E9975
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.DocumentFragment;
			}
		}

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x060019BA RID: 6586 RVA: 0x0007140A File Offset: 0x0007000A
		[Nullable(2)]
		public override XmlNode ParentNode
		{
			[NullableContext(2)]
			get
			{
				return null;
			}
		}

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x060019BB RID: 6587 RVA: 0x000EAD79 File Offset: 0x000E9979
		public override XmlDocument OwnerDocument
		{
			get
			{
				return (XmlDocument)this.parentNode;
			}
		}

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x060019BC RID: 6588 RVA: 0x000EA382 File Offset: 0x000E8F82
		// (set) Token: 0x060019BD RID: 6589 RVA: 0x000EAD88 File Offset: 0x000E9988
		public override string InnerXml
		{
			get
			{
				return base.InnerXml;
			}
			set
			{
				this.RemoveAll();
				XmlLoader xmlLoader = new XmlLoader();
				xmlLoader.ParsePartialContent(this, value, XmlNodeType.Element);
			}
		}

		// Token: 0x060019BE RID: 6590 RVA: 0x000EADAC File Offset: 0x000E99AC
		public override XmlNode CloneNode(bool deep)
		{
			XmlDocument ownerDocument = this.OwnerDocument;
			XmlDocumentFragment xmlDocumentFragment = ownerDocument.CreateDocumentFragment();
			if (deep)
			{
				xmlDocumentFragment.CopyChildren(ownerDocument, this, deep);
			}
			return xmlDocumentFragment;
		}

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x060019BF RID: 6591 RVA: 0x0007108E File Offset: 0x0006FC8E
		internal override bool IsContainer
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x060019C0 RID: 6592 RVA: 0x000EADD4 File Offset: 0x000E99D4
		// (set) Token: 0x060019C1 RID: 6593 RVA: 0x000EADDC File Offset: 0x000E99DC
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

		// Token: 0x060019C2 RID: 6594 RVA: 0x000EADE8 File Offset: 0x000E99E8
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
			case XmlNodeType.XmlDeclaration:
			{
				XmlNode firstChild = this.FirstChild;
				return firstChild == null || firstChild.NodeType != XmlNodeType.XmlDeclaration;
			}
			}
			return false;
		}

		// Token: 0x060019C3 RID: 6595 RVA: 0x000EAE5E File Offset: 0x000E9A5E
		internal override bool CanInsertAfter(XmlNode newChild, XmlNode refChild)
		{
			return newChild.NodeType != XmlNodeType.XmlDeclaration || (refChild == null && this.LastNode == null);
		}

		// Token: 0x060019C4 RID: 6596 RVA: 0x000EAE7A File Offset: 0x000E9A7A
		internal override bool CanInsertBefore(XmlNode newChild, XmlNode refChild)
		{
			return newChild.NodeType != XmlNodeType.XmlDeclaration || refChild == null || refChild == this.FirstChild;
		}

		// Token: 0x060019C5 RID: 6597 RVA: 0x000EA4F9 File Offset: 0x000E90F9
		public override void WriteTo(XmlWriter w)
		{
			this.WriteContentTo(w);
		}

		// Token: 0x060019C6 RID: 6598 RVA: 0x000EA504 File Offset: 0x000E9104
		public override void WriteContentTo(XmlWriter w)
		{
			foreach (object obj in this)
			{
				XmlNode xmlNode = (XmlNode)obj;
				xmlNode.WriteTo(w);
			}
		}

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x060019C7 RID: 6599 RVA: 0x00070238 File Offset: 0x0006EE38
		internal override XPathNodeType XPNodeType
		{
			get
			{
				return XPathNodeType.Root;
			}
		}

		// Token: 0x04000D73 RID: 3443
		private XmlLinkedNode _lastChild;
	}
}
