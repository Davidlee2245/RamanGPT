using System;
using System.Collections.Generic;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004D2 RID: 1234
	internal class DocumentOrderComparer : IComparer<XPathNavigator>
	{
		// Token: 0x06003171 RID: 12657 RVA: 0x0016DB70 File Offset: 0x0016C770
		public int Compare(XPathNavigator navThis, XPathNavigator navThat)
		{
			switch (navThis.ComparePosition(navThat))
			{
			case XmlNodeOrder.Before:
				return -1;
			case XmlNodeOrder.After:
				return 1;
			case XmlNodeOrder.Same:
				return 0;
			default:
				if (this._roots == null)
				{
					this._roots = new List<XPathNavigator>();
				}
				if (this.GetDocumentIndex(navThis) >= this.GetDocumentIndex(navThat))
				{
					return 1;
				}
				return -1;
			}
		}

		// Token: 0x06003172 RID: 12658 RVA: 0x0016DBC8 File Offset: 0x0016C7C8
		public int GetDocumentIndex(XPathNavigator nav)
		{
			if (this._roots == null)
			{
				this._roots = new List<XPathNavigator>();
			}
			XPathNavigator xpathNavigator = nav.Clone();
			xpathNavigator.MoveToRoot();
			for (int i = 0; i < this._roots.Count; i++)
			{
				if (xpathNavigator.IsSamePosition(this._roots[i]))
				{
					return i;
				}
			}
			this._roots.Add(xpathNavigator);
			return this._roots.Count - 1;
		}

		// Token: 0x04001BDE RID: 7134
		private List<XPathNavigator> _roots;
	}
}
