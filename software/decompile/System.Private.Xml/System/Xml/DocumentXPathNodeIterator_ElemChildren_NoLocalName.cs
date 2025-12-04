using System;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x02000245 RID: 581
	internal class DocumentXPathNodeIterator_ElemChildren_NoLocalName : DocumentXPathNodeIterator_ElemDescendants
	{
		// Token: 0x06001899 RID: 6297 RVA: 0x000E7406 File Offset: 0x000E6006
		internal DocumentXPathNodeIterator_ElemChildren_NoLocalName(DocumentXPathNavigator nav, string nsAtom) : base(nav)
		{
			this._nsAtom = nsAtom;
		}

		// Token: 0x0600189A RID: 6298 RVA: 0x000E7416 File Offset: 0x000E6016
		internal DocumentXPathNodeIterator_ElemChildren_NoLocalName(DocumentXPathNodeIterator_ElemChildren_NoLocalName other) : base(other)
		{
			this._nsAtom = other._nsAtom;
		}

		// Token: 0x0600189B RID: 6299 RVA: 0x000E742B File Offset: 0x000E602B
		public override XPathNodeIterator Clone()
		{
			return new DocumentXPathNodeIterator_ElemChildren_NoLocalName(this);
		}

		// Token: 0x0600189C RID: 6300 RVA: 0x000E7433 File Offset: 0x000E6033
		protected override bool Match(XmlNode node)
		{
			return Ref.Equal(node.NamespaceURI, this._nsAtom);
		}

		// Token: 0x04000D34 RID: 3380
		private readonly string _nsAtom;
	}
}
