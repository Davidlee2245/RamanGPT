using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x02000060 RID: 96
	internal class XPathDocumentElementDescendantIterator : XPathDocumentBaseIterator
	{
		// Token: 0x060002AE RID: 686 RVA: 0x00078614 File Offset: 0x00077214
		public XPathDocumentElementDescendantIterator(XPathDocumentNavigator root, string name, string namespaceURI, bool matchSelf) : base(root)
		{
			if (namespaceURI == null)
			{
				throw new ArgumentNullException("namespaceURI");
			}
			this._localName = root.NameTable.Get(name);
			this._namespaceUri = namespaceURI;
			this._matchSelf = matchSelf;
			if (root.NodeType != XPathNodeType.Root)
			{
				this._end = new XPathDocumentNavigator(root);
				this._end.MoveToNonDescendant();
			}
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00078677 File Offset: 0x00077277
		public XPathDocumentElementDescendantIterator(XPathDocumentElementDescendantIterator iter) : base(iter)
		{
			this._end = iter._end;
			this._localName = iter._localName;
			this._namespaceUri = iter._namespaceUri;
			this._matchSelf = iter._matchSelf;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x000786B0 File Offset: 0x000772B0
		public override XPathNodeIterator Clone()
		{
			return new XPathDocumentElementDescendantIterator(this);
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x000786B8 File Offset: 0x000772B8
		public override bool MoveNext()
		{
			if (this._matchSelf)
			{
				this._matchSelf = false;
				if (this.ctxt.IsElementMatch(this._localName, this._namespaceUri))
				{
					this.pos++;
					return true;
				}
			}
			if (!this.ctxt.MoveToFollowing(this._localName, this._namespaceUri, this._end))
			{
				return false;
			}
			this.pos++;
			return true;
		}

		// Token: 0x0400014A RID: 330
		private readonly XPathDocumentNavigator _end;

		// Token: 0x0400014B RID: 331
		private readonly string _localName;

		// Token: 0x0400014C RID: 332
		private readonly string _namespaceUri;

		// Token: 0x0400014D RID: 333
		private bool _matchSelf;
	}
}
