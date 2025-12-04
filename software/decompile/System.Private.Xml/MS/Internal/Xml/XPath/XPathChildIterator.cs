using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x0200004E RID: 78
	internal class XPathChildIterator : XPathAxisIterator
	{
		// Token: 0x06000205 RID: 517 RVA: 0x000757D5 File Offset: 0x000743D5
		public XPathChildIterator(XPathNavigator nav, XPathNodeType type) : base(nav, type, false)
		{
		}

		// Token: 0x06000206 RID: 518 RVA: 0x000757E0 File Offset: 0x000743E0
		public XPathChildIterator(XPathNavigator nav, string name, string namespaceURI) : base(nav, name, namespaceURI, false)
		{
		}

		// Token: 0x06000207 RID: 519 RVA: 0x000753F5 File Offset: 0x00073FF5
		public XPathChildIterator(XPathChildIterator it) : base(it)
		{
		}

		// Token: 0x06000208 RID: 520 RVA: 0x000757EC File Offset: 0x000743EC
		public override XPathNodeIterator Clone()
		{
			return new XPathChildIterator(this);
		}

		// Token: 0x06000209 RID: 521 RVA: 0x000757F4 File Offset: 0x000743F4
		public override bool MoveNext()
		{
			while (this.first ? this.nav.MoveToFirstChild() : this.nav.MoveToNext())
			{
				this.first = false;
				if (this.Matches)
				{
					this.position++;
					return true;
				}
			}
			return false;
		}
	}
}
