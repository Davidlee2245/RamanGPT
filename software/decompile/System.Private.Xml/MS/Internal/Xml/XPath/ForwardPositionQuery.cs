using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000024 RID: 36
	internal class ForwardPositionQuery : CacheOutputQuery
	{
		// Token: 0x060000D2 RID: 210 RVA: 0x000713AD File Offset: 0x0006FFAD
		public ForwardPositionQuery(Query input) : base(input)
		{
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x000713B6 File Offset: 0x0006FFB6
		protected ForwardPositionQuery(ForwardPositionQuery other) : base(other)
		{
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x0007205C File Offset: 0x00070C5C
		public override object Evaluate(XPathNodeIterator context)
		{
			base.Evaluate(context);
			XPathNavigator xpathNavigator;
			while ((xpathNavigator = this.input.Advance()) != null)
			{
				this.outputBuffer.Add(xpathNavigator.Clone());
			}
			return this;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x000713F4 File Offset: 0x0006FFF4
		public override XPathNavigator MatchNode(XPathNavigator context)
		{
			return this.input.MatchNode(context);
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00072094 File Offset: 0x00070C94
		public override XPathNodeIterator Clone()
		{
			return new ForwardPositionQuery(this);
		}
	}
}
