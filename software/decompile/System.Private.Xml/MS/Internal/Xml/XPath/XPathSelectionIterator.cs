using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000056 RID: 86
	internal class XPathSelectionIterator : ResetableIterator
	{
		// Token: 0x0600025C RID: 604 RVA: 0x00077519 File Offset: 0x00076119
		internal XPathSelectionIterator(XPathNavigator nav, Query query)
		{
			this._nav = nav.Clone();
			this._query = query;
		}

		// Token: 0x0600025D RID: 605 RVA: 0x00077534 File Offset: 0x00076134
		protected XPathSelectionIterator(XPathSelectionIterator it)
		{
			this._nav = it._nav.Clone();
			this._query = (Query)it._query.Clone();
			this._position = it._position;
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0007756F File Offset: 0x0007616F
		public override void Reset()
		{
			this._query.Reset();
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0007757C File Offset: 0x0007617C
		public override bool MoveNext()
		{
			XPathNavigator xpathNavigator = this._query.Advance();
			if (xpathNavigator != null)
			{
				this._position++;
				if (!this._nav.MoveTo(xpathNavigator))
				{
					this._nav = xpathNavigator.Clone();
				}
				return true;
			}
			return false;
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000260 RID: 608 RVA: 0x000775C3 File Offset: 0x000761C3
		public override int Count
		{
			get
			{
				return this._query.Count;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000261 RID: 609 RVA: 0x000775D0 File Offset: 0x000761D0
		public override XPathNavigator Current
		{
			get
			{
				return this._nav;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000262 RID: 610 RVA: 0x000775D8 File Offset: 0x000761D8
		public override int CurrentPosition
		{
			get
			{
				return this._position;
			}
		}

		// Token: 0x06000263 RID: 611 RVA: 0x000775E0 File Offset: 0x000761E0
		public override XPathNodeIterator Clone()
		{
			return new XPathSelectionIterator(this);
		}

		// Token: 0x0400011F RID: 287
		private XPathNavigator _nav;

		// Token: 0x04000120 RID: 288
		private readonly Query _query;

		// Token: 0x04000121 RID: 289
		private int _position;
	}
}
