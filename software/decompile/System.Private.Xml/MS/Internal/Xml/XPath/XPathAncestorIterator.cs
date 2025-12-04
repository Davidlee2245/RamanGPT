using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x0200004A RID: 74
	internal class XPathAncestorIterator : XPathAxisIterator
	{
		// Token: 0x060001E7 RID: 487 RVA: 0x000753DD File Offset: 0x00073FDD
		public XPathAncestorIterator(XPathNavigator nav, XPathNodeType type, bool matchSelf) : base(nav, type, matchSelf)
		{
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x000753E8 File Offset: 0x00073FE8
		public XPathAncestorIterator(XPathNavigator nav, string name, string namespaceURI, bool matchSelf) : base(nav, name, namespaceURI, matchSelf)
		{
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x000753F5 File Offset: 0x00073FF5
		public XPathAncestorIterator(XPathAncestorIterator other) : base(other)
		{
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00075400 File Offset: 0x00074000
		public override bool MoveNext()
		{
			if (this.first)
			{
				this.first = false;
				if (this.matchSelf && this.Matches)
				{
					this.position = 1;
					return true;
				}
			}
			while (this.nav.MoveToParent())
			{
				if (this.Matches)
				{
					this.position++;
					return true;
				}
			}
			return false;
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0007545B File Offset: 0x0007405B
		public override XPathNodeIterator Clone()
		{
			return new XPathAncestorIterator(this);
		}
	}
}
