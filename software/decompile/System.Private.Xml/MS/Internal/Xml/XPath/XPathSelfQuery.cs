using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000057 RID: 87
	internal sealed class XPathSelfQuery : BaseAxisQuery
	{
		// Token: 0x06000264 RID: 612 RVA: 0x000700D0 File Offset: 0x0006ECD0
		public XPathSelfQuery(Query qyInput, string Name, string Prefix, XPathNodeType Type) : base(qyInput, Name, Prefix, Type)
		{
		}

		// Token: 0x06000265 RID: 613 RVA: 0x00072171 File Offset: 0x00070D71
		private XPathSelfQuery(XPathSelfQuery other) : base(other)
		{
		}

		// Token: 0x06000266 RID: 614 RVA: 0x000775E8 File Offset: 0x000761E8
		public override XPathNavigator Advance()
		{
			while ((this.currentNode = this.qyInput.Advance()) != null)
			{
				if (this.matches(this.currentNode))
				{
					this.position = 1;
					return this.currentNode;
				}
			}
			return null;
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0007762A File Offset: 0x0007622A
		public override XPathNodeIterator Clone()
		{
			return new XPathSelfQuery(this);
		}
	}
}
