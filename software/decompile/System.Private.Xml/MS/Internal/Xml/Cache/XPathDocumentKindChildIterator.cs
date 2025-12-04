using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x0200005F RID: 95
	internal class XPathDocumentKindChildIterator : XPathDocumentBaseIterator
	{
		// Token: 0x060002AA RID: 682 RVA: 0x00078596 File Offset: 0x00077196
		public XPathDocumentKindChildIterator(XPathDocumentNavigator parent, XPathNodeType typ) : base(parent)
		{
			this._typ = typ;
		}

		// Token: 0x060002AB RID: 683 RVA: 0x000785A6 File Offset: 0x000771A6
		public XPathDocumentKindChildIterator(XPathDocumentKindChildIterator iter) : base(iter)
		{
			this._typ = iter._typ;
		}

		// Token: 0x060002AC RID: 684 RVA: 0x000785BB File Offset: 0x000771BB
		public override XPathNodeIterator Clone()
		{
			return new XPathDocumentKindChildIterator(this);
		}

		// Token: 0x060002AD RID: 685 RVA: 0x000785C4 File Offset: 0x000771C4
		public override bool MoveNext()
		{
			if (this.pos == 0)
			{
				if (!this.ctxt.MoveToChild(this._typ))
				{
					return false;
				}
			}
			else if (!this.ctxt.MoveToNext(this._typ))
			{
				return false;
			}
			this.pos++;
			return true;
		}

		// Token: 0x04000149 RID: 329
		private readonly XPathNodeType _typ;
	}
}
