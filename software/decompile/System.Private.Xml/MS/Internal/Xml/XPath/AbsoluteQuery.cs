using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000007 RID: 7
	internal sealed class AbsoluteQuery : ContextQuery
	{
		// Token: 0x06000006 RID: 6 RVA: 0x00070079 File Offset: 0x0006EC79
		public AbsoluteQuery()
		{
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00070081 File Offset: 0x0006EC81
		private AbsoluteQuery(AbsoluteQuery other) : base(other)
		{
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0007008A File Offset: 0x0006EC8A
		public override object Evaluate(XPathNodeIterator context)
		{
			this.contextNode = context.Current.Clone();
			this.contextNode.MoveToRoot();
			this.count = 0;
			return this;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000700B0 File Offset: 0x0006ECB0
		public override XPathNavigator MatchNode(XPathNavigator context)
		{
			if (context != null && context.NodeType == XPathNodeType.Root)
			{
				return context;
			}
			return null;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000700C0 File Offset: 0x0006ECC0
		public override XPathNodeIterator Clone()
		{
			return new AbsoluteQuery(this);
		}
	}
}
