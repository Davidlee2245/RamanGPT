using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x0200004F RID: 79
	internal class XPathDescendantIterator : XPathAxisIterator
	{
		// Token: 0x0600020A RID: 522 RVA: 0x000753DD File Offset: 0x00073FDD
		public XPathDescendantIterator(XPathNavigator nav, XPathNodeType type, bool matchSelf) : base(nav, type, matchSelf)
		{
		}

		// Token: 0x0600020B RID: 523 RVA: 0x000753E8 File Offset: 0x00073FE8
		public XPathDescendantIterator(XPathNavigator nav, string name, string namespaceURI, bool matchSelf) : base(nav, name, namespaceURI, matchSelf)
		{
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00075845 File Offset: 0x00074445
		public XPathDescendantIterator(XPathDescendantIterator it) : base(it)
		{
			this._level = it._level;
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0007585A File Offset: 0x0007445A
		public override XPathNodeIterator Clone()
		{
			return new XPathDescendantIterator(this);
		}

		// Token: 0x0600020E RID: 526 RVA: 0x00075864 File Offset: 0x00074464
		public override bool MoveNext()
		{
			if (this._level == -1)
			{
				return false;
			}
			if (this.first)
			{
				this.first = false;
				if (this.matchSelf && this.Matches)
				{
					this.position = 1;
					return true;
				}
			}
			for (;;)
			{
				if (!this.nav.MoveToFirstChild())
				{
					while (this._level != 0)
					{
						if (this.nav.MoveToNext())
						{
							goto IL_8A;
						}
						this.nav.MoveToParent();
						this._level--;
					}
					break;
				}
				this._level++;
				IL_8A:
				if (this.Matches)
				{
					goto Block_8;
				}
			}
			this._level = -1;
			return false;
			Block_8:
			this.position++;
			return true;
		}

		// Token: 0x040000DF RID: 223
		private int _level;
	}
}
