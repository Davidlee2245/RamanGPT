using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000019 RID: 25
	internal abstract class DescendantBaseQuery : BaseAxisQuery
	{
		// Token: 0x06000088 RID: 136 RVA: 0x00071091 File Offset: 0x0006FC91
		public DescendantBaseQuery(Query qyParent, string Name, string Prefix, XPathNodeType Type, bool matchSelf, bool abbrAxis) : base(qyParent, Name, Prefix, Type)
		{
			this.matchSelf = matchSelf;
			this.abbrAxis = abbrAxis;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x000710AE File Offset: 0x0006FCAE
		public DescendantBaseQuery(DescendantBaseQuery other) : base(other)
		{
			this.matchSelf = other.matchSelf;
			this.abbrAxis = other.abbrAxis;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x000710D0 File Offset: 0x0006FCD0
		public override XPathNavigator MatchNode(XPathNavigator context)
		{
			if (context != null)
			{
				if (!this.abbrAxis)
				{
					throw XPathException.Create(SR.Xp_InvalidPattern);
				}
				if (this.matches(context))
				{
					XPathNavigator result;
					if (this.matchSelf && (result = this.qyInput.MatchNode(context)) != null)
					{
						return result;
					}
					XPathNavigator xpathNavigator = context.Clone();
					while (xpathNavigator.MoveToParent())
					{
						if ((result = this.qyInput.MatchNode(xpathNavigator)) != null)
						{
							return result;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x04000043 RID: 67
		protected bool matchSelf;

		// Token: 0x04000044 RID: 68
		protected bool abbrAxis;
	}
}
