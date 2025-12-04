using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x0200005D RID: 93
	internal abstract class XPathDocumentBaseIterator : XPathNodeIterator
	{
		// Token: 0x060002A2 RID: 674 RVA: 0x00078499 File Offset: 0x00077099
		protected XPathDocumentBaseIterator(XPathDocumentNavigator ctxt)
		{
			this.ctxt = new XPathDocumentNavigator(ctxt);
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x000784AD File Offset: 0x000770AD
		protected XPathDocumentBaseIterator(XPathDocumentBaseIterator iter)
		{
			this.ctxt = new XPathDocumentNavigator(iter.ctxt);
			this.pos = iter.pos;
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x000784D2 File Offset: 0x000770D2
		public override XPathNavigator Current
		{
			get
			{
				return this.ctxt;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x000784DA File Offset: 0x000770DA
		public override int CurrentPosition
		{
			get
			{
				return this.pos;
			}
		}

		// Token: 0x04000145 RID: 325
		protected XPathDocumentNavigator ctxt;

		// Token: 0x04000146 RID: 326
		protected int pos;
	}
}
