using System;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x0200003F RID: 63
	internal sealed class UnionExpr : Query
	{
		// Token: 0x0600018C RID: 396 RVA: 0x00074490 File Offset: 0x00073090
		public UnionExpr(Query query1, Query query2)
		{
			this.qy1 = query1;
			this.qy2 = query2;
			this._advance1 = true;
			this._advance2 = true;
		}

		// Token: 0x0600018D RID: 397 RVA: 0x000744B4 File Offset: 0x000730B4
		private UnionExpr(UnionExpr other) : base(other)
		{
			this.qy1 = Query.Clone(other.qy1);
			this.qy2 = Query.Clone(other.qy2);
			this._advance1 = other._advance1;
			this._advance2 = other._advance2;
			this._currentNode = Query.Clone(other._currentNode);
			this._nextNode = Query.Clone(other._nextNode);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00074524 File Offset: 0x00073124
		public override void Reset()
		{
			this.qy1.Reset();
			this.qy2.Reset();
			this._advance1 = true;
			this._advance2 = true;
			this._nextNode = null;
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00074551 File Offset: 0x00073151
		public override void SetXsltContext(XsltContext xsltContext)
		{
			this.qy1.SetXsltContext(xsltContext);
			this.qy2.SetXsltContext(xsltContext);
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0007456B File Offset: 0x0007316B
		public override object Evaluate(XPathNodeIterator context)
		{
			this.qy1.Evaluate(context);
			this.qy2.Evaluate(context);
			this._advance1 = true;
			this._advance2 = true;
			this._nextNode = null;
			base.ResetCount();
			return this;
		}

		// Token: 0x06000191 RID: 401 RVA: 0x000745A4 File Offset: 0x000731A4
		private XPathNavigator ProcessSamePosition(XPathNavigator result)
		{
			this._currentNode = result;
			this._advance1 = (this._advance2 = true);
			return result;
		}

		// Token: 0x06000192 RID: 402 RVA: 0x000745C9 File Offset: 0x000731C9
		private XPathNavigator ProcessBeforePosition(XPathNavigator res1, XPathNavigator res2)
		{
			this._nextNode = res2;
			this._advance2 = false;
			this._advance1 = true;
			this._currentNode = res1;
			return res1;
		}

		// Token: 0x06000193 RID: 403 RVA: 0x000745E8 File Offset: 0x000731E8
		private XPathNavigator ProcessAfterPosition(XPathNavigator res1, XPathNavigator res2)
		{
			this._nextNode = res1;
			this._advance1 = false;
			this._advance2 = true;
			this._currentNode = res2;
			return res2;
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00074608 File Offset: 0x00073208
		public override XPathNavigator Advance()
		{
			XPathNavigator xpathNavigator;
			if (this._advance1)
			{
				xpathNavigator = this.qy1.Advance();
			}
			else
			{
				xpathNavigator = this._nextNode;
			}
			XPathNavigator xpathNavigator2;
			if (this._advance2)
			{
				xpathNavigator2 = this.qy2.Advance();
			}
			else
			{
				xpathNavigator2 = this._nextNode;
			}
			if (xpathNavigator != null && xpathNavigator2 != null)
			{
				XmlNodeOrder xmlNodeOrder = Query.CompareNodes(xpathNavigator, xpathNavigator2);
				if (xmlNodeOrder == XmlNodeOrder.Before)
				{
					return this.ProcessBeforePosition(xpathNavigator, xpathNavigator2);
				}
				if (xmlNodeOrder == XmlNodeOrder.After)
				{
					return this.ProcessAfterPosition(xpathNavigator, xpathNavigator2);
				}
				return this.ProcessSamePosition(xpathNavigator);
			}
			else
			{
				if (xpathNavigator2 == null)
				{
					this._advance1 = true;
					this._advance2 = false;
					this._currentNode = xpathNavigator;
					this._nextNode = null;
					return xpathNavigator;
				}
				this._advance1 = false;
				this._advance2 = true;
				this._currentNode = xpathNavigator2;
				this._nextNode = null;
				return xpathNavigator2;
			}
		}

		// Token: 0x06000195 RID: 405 RVA: 0x000746C0 File Offset: 0x000732C0
		public override XPathNavigator MatchNode(XPathNavigator xsltContext)
		{
			if (xsltContext == null)
			{
				return null;
			}
			XPathNavigator xpathNavigator = this.qy1.MatchNode(xsltContext);
			if (xpathNavigator != null)
			{
				return xpathNavigator;
			}
			return this.qy2.MatchNode(xsltContext);
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000196 RID: 406 RVA: 0x0007023B File Offset: 0x0006EE3B
		public override XPathResultType StaticType
		{
			get
			{
				return XPathResultType.NodeSet;
			}
		}

		// Token: 0x06000197 RID: 407 RVA: 0x000746F0 File Offset: 0x000732F0
		public override XPathNodeIterator Clone()
		{
			return new UnionExpr(this);
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000198 RID: 408 RVA: 0x000746F8 File Offset: 0x000732F8
		public override XPathNavigator Current
		{
			get
			{
				return this._currentNode;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000199 RID: 409 RVA: 0x00074700 File Offset: 0x00073300
		public override int CurrentPosition
		{
			get
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x040000BF RID: 191
		internal Query qy1;

		// Token: 0x040000C0 RID: 192
		internal Query qy2;

		// Token: 0x040000C1 RID: 193
		private bool _advance1;

		// Token: 0x040000C2 RID: 194
		private bool _advance2;

		// Token: 0x040000C3 RID: 195
		private XPathNavigator _currentNode;

		// Token: 0x040000C4 RID: 196
		private XPathNavigator _nextNode;
	}
}
