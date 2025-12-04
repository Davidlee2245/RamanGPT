using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x0200005E RID: 94
	internal class XPathDocumentElementChildIterator : XPathDocumentBaseIterator
	{
		// Token: 0x060002A6 RID: 678 RVA: 0x000784E2 File Offset: 0x000770E2
		public XPathDocumentElementChildIterator(XPathDocumentNavigator parent, string name, string namespaceURI) : base(parent)
		{
			if (namespaceURI == null)
			{
				throw new ArgumentNullException("namespaceURI");
			}
			this._localName = parent.NameTable.Get(name);
			this._namespaceUri = namespaceURI;
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x00078512 File Offset: 0x00077112
		public XPathDocumentElementChildIterator(XPathDocumentElementChildIterator iter) : base(iter)
		{
			this._localName = iter._localName;
			this._namespaceUri = iter._namespaceUri;
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x00078533 File Offset: 0x00077133
		public override XPathNodeIterator Clone()
		{
			return new XPathDocumentElementChildIterator(this);
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0007853C File Offset: 0x0007713C
		public override bool MoveNext()
		{
			if (this.pos == 0)
			{
				if (!this.ctxt.MoveToChild(this._localName, this._namespaceUri))
				{
					return false;
				}
			}
			else if (!this.ctxt.MoveToNext(this._localName, this._namespaceUri))
			{
				return false;
			}
			this.pos++;
			return true;
		}

		// Token: 0x04000147 RID: 327
		private readonly string _localName;

		// Token: 0x04000148 RID: 328
		private readonly string _namespaceUri;
	}
}
