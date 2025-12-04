using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x02000061 RID: 97
	internal class XPathDocumentKindDescendantIterator : XPathDocumentBaseIterator
	{
		// Token: 0x060002B2 RID: 690 RVA: 0x0007872D File Offset: 0x0007732D
		public XPathDocumentKindDescendantIterator(XPathDocumentNavigator root, XPathNodeType typ, bool matchSelf) : base(root)
		{
			this._typ = typ;
			this._matchSelf = matchSelf;
			if (root.NodeType != XPathNodeType.Root)
			{
				this._end = new XPathDocumentNavigator(root);
				this._end.MoveToNonDescendant();
			}
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x00078764 File Offset: 0x00077364
		public XPathDocumentKindDescendantIterator(XPathDocumentKindDescendantIterator iter) : base(iter)
		{
			this._end = iter._end;
			this._typ = iter._typ;
			this._matchSelf = iter._matchSelf;
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x00078791 File Offset: 0x00077391
		public override XPathNodeIterator Clone()
		{
			return new XPathDocumentKindDescendantIterator(this);
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0007879C File Offset: 0x0007739C
		public override bool MoveNext()
		{
			if (this._matchSelf)
			{
				this._matchSelf = false;
				if (this.ctxt.IsKindMatch(this._typ))
				{
					this.pos++;
					return true;
				}
			}
			if (!this.ctxt.MoveToFollowing(this._typ, this._end))
			{
				return false;
			}
			this.pos++;
			return true;
		}

		// Token: 0x0400014E RID: 334
		private readonly XPathDocumentNavigator _end;

		// Token: 0x0400014F RID: 335
		private readonly XPathNodeType _typ;

		// Token: 0x04000150 RID: 336
		private bool _matchSelf;
	}
}
