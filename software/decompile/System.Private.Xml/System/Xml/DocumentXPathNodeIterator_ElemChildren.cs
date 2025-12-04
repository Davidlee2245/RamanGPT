using System;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x02000247 RID: 583
	internal class DocumentXPathNodeIterator_ElemChildren : DocumentXPathNodeIterator_ElemDescendants
	{
		// Token: 0x060018A1 RID: 6305 RVA: 0x000E7461 File Offset: 0x000E6061
		internal DocumentXPathNodeIterator_ElemChildren(DocumentXPathNavigator nav, string localNameAtom, string nsAtom) : base(nav)
		{
			this.localNameAtom = localNameAtom;
			this.nsAtom = nsAtom;
		}

		// Token: 0x060018A2 RID: 6306 RVA: 0x000E7478 File Offset: 0x000E6078
		internal DocumentXPathNodeIterator_ElemChildren(DocumentXPathNodeIterator_ElemChildren other) : base(other)
		{
			this.localNameAtom = other.localNameAtom;
			this.nsAtom = other.nsAtom;
		}

		// Token: 0x060018A3 RID: 6307 RVA: 0x000E7499 File Offset: 0x000E6099
		public override XPathNodeIterator Clone()
		{
			return new DocumentXPathNodeIterator_ElemChildren(this);
		}

		// Token: 0x060018A4 RID: 6308 RVA: 0x000E74A1 File Offset: 0x000E60A1
		protected override bool Match(XmlNode node)
		{
			return Ref.Equal(node.LocalName, this.localNameAtom) && Ref.Equal(node.NamespaceURI, this.nsAtom);
		}

		// Token: 0x04000D35 RID: 3381
		protected string localNameAtom;

		// Token: 0x04000D36 RID: 3382
		protected string nsAtom;
	}
}
