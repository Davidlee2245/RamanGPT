using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x0200004B RID: 75
	internal sealed class XPathAncestorQuery : CacheAxisQuery
	{
		// Token: 0x060001EC RID: 492 RVA: 0x00075463 File Offset: 0x00074063
		public XPathAncestorQuery(Query qyInput, string name, string prefix, XPathNodeType typeTest, bool matchSelf) : base(qyInput, name, prefix, typeTest)
		{
			this._matchSelf = matchSelf;
		}

		// Token: 0x060001ED RID: 493 RVA: 0x00075478 File Offset: 0x00074078
		private XPathAncestorQuery(XPathAncestorQuery other) : base(other)
		{
			this._matchSelf = other._matchSelf;
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00075490 File Offset: 0x00074090
		public override object Evaluate(XPathNodeIterator context)
		{
			base.Evaluate(context);
			XPathNavigator xpathNavigator = null;
			XPathNavigator xpathNavigator2;
			while ((xpathNavigator2 = this.qyInput.Advance()) != null)
			{
				if (!this._matchSelf || !this.matches(xpathNavigator2) || Query.Insert(this.outputBuffer, xpathNavigator2))
				{
					if (xpathNavigator == null || !xpathNavigator.MoveTo(xpathNavigator2))
					{
						xpathNavigator = xpathNavigator2.Clone();
					}
					while (xpathNavigator.MoveToParent() && (!this.matches(xpathNavigator) || Query.Insert(this.outputBuffer, xpathNavigator)))
					{
					}
				}
			}
			return this;
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0007550C File Offset: 0x0007410C
		public override XPathNodeIterator Clone()
		{
			return new XPathAncestorQuery(this);
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001F0 RID: 496 RVA: 0x00075514 File Offset: 0x00074114
		public override int CurrentPosition
		{
			get
			{
				return this.outputBuffer.Count - this.count + 1;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x000739AE File Offset: 0x000725AE
		public override QueryProps Properties
		{
			get
			{
				return base.Properties | QueryProps.Reverse;
			}
		}

		// Token: 0x040000D5 RID: 213
		private readonly bool _matchSelf;
	}
}
