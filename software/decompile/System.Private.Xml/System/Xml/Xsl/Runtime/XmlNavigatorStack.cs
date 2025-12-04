using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x0200050E RID: 1294
	internal struct XmlNavigatorStack
	{
		// Token: 0x060032B6 RID: 12982 RVA: 0x00171070 File Offset: 0x0016FC70
		public void Push(XPathNavigator nav)
		{
			if (this._stkNav == null)
			{
				this._stkNav = new XPathNavigator[8];
			}
			else if (this._sp >= this._stkNav.Length)
			{
				XPathNavigator[] stkNav = this._stkNav;
				this._stkNav = new XPathNavigator[2 * this._sp];
				Array.Copy(stkNav, this._stkNav, this._sp);
			}
			XPathNavigator[] stkNav2 = this._stkNav;
			int sp = this._sp;
			this._sp = sp + 1;
			stkNav2[sp] = nav;
		}

		// Token: 0x060032B7 RID: 12983 RVA: 0x001710E8 File Offset: 0x0016FCE8
		public XPathNavigator Pop()
		{
			XPathNavigator[] stkNav = this._stkNav;
			int num = this._sp - 1;
			this._sp = num;
			return stkNav[num];
		}

		// Token: 0x060032B8 RID: 12984 RVA: 0x0017110D File Offset: 0x0016FD0D
		public XPathNavigator Peek()
		{
			return this._stkNav[this._sp - 1];
		}

		// Token: 0x060032B9 RID: 12985 RVA: 0x0017111E File Offset: 0x0016FD1E
		public void Reset()
		{
			this._sp = 0;
		}

		// Token: 0x17000DA6 RID: 3494
		// (get) Token: 0x060032BA RID: 12986 RVA: 0x00171127 File Offset: 0x0016FD27
		public bool IsEmpty
		{
			get
			{
				return this._sp == 0;
			}
		}

		// Token: 0x04001CC4 RID: 7364
		private XPathNavigator[] _stkNav;

		// Token: 0x04001CC5 RID: 7365
		private int _sp;
	}
}
