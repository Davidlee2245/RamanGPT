using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000058 RID: 88
	internal class XPathSingletonIterator : ResetableIterator
	{
		// Token: 0x06000268 RID: 616 RVA: 0x00077632 File Offset: 0x00076232
		public XPathSingletonIterator(XPathNavigator nav)
		{
			this._nav = nav;
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00077641 File Offset: 0x00076241
		public XPathSingletonIterator(XPathNavigator nav, bool moved) : this(nav)
		{
			if (moved)
			{
				this._position = 1;
			}
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00077654 File Offset: 0x00076254
		public XPathSingletonIterator(XPathSingletonIterator it)
		{
			this._nav = it._nav.Clone();
			this._position = it._position;
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00077679 File Offset: 0x00076279
		public override XPathNodeIterator Clone()
		{
			return new XPathSingletonIterator(this);
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x0600026C RID: 620 RVA: 0x00077681 File Offset: 0x00076281
		public override XPathNavigator Current
		{
			get
			{
				return this._nav;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600026D RID: 621 RVA: 0x00077689 File Offset: 0x00076289
		public override int CurrentPosition
		{
			get
			{
				return this._position;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600026E RID: 622 RVA: 0x0007108E File Offset: 0x0006FC8E
		public override int Count
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x0600026F RID: 623 RVA: 0x00077691 File Offset: 0x00076291
		public override bool MoveNext()
		{
			if (this._position == 0)
			{
				this._position = 1;
				return true;
			}
			return false;
		}

		// Token: 0x06000270 RID: 624 RVA: 0x000776A5 File Offset: 0x000762A5
		public override void Reset()
		{
			this._position = 0;
		}

		// Token: 0x04000122 RID: 290
		private readonly XPathNavigator _nav;

		// Token: 0x04000123 RID: 291
		private int _position;
	}
}
