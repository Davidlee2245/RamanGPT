using System;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000030 RID: 48
	internal sealed class MergeFilterQuery : CacheOutputQuery
	{
		// Token: 0x06000136 RID: 310 RVA: 0x00072ECE File Offset: 0x00071ACE
		public MergeFilterQuery(Query input, Query child) : base(input)
		{
			this._child = child;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00072EDE File Offset: 0x00071ADE
		private MergeFilterQuery(MergeFilterQuery other) : base(other)
		{
			this._child = Query.Clone(other._child);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00072EF8 File Offset: 0x00071AF8
		public override void SetXsltContext(XsltContext xsltContext)
		{
			base.SetXsltContext(xsltContext);
			this._child.SetXsltContext(xsltContext);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00072F10 File Offset: 0x00071B10
		public override object Evaluate(XPathNodeIterator nodeIterator)
		{
			base.Evaluate(nodeIterator);
			while (this.input.Advance() != null)
			{
				this._child.Evaluate(this.input);
				XPathNavigator nav;
				while ((nav = this._child.Advance()) != null)
				{
					Query.Insert(this.outputBuffer, nav);
				}
			}
			return this;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00072F68 File Offset: 0x00071B68
		public override XPathNavigator MatchNode(XPathNavigator current)
		{
			XPathNavigator xpathNavigator = this._child.MatchNode(current);
			if (xpathNavigator == null)
			{
				return null;
			}
			xpathNavigator = this.input.MatchNode(xpathNavigator);
			if (xpathNavigator == null)
			{
				return null;
			}
			this.Evaluate(new XPathSingletonIterator(xpathNavigator.Clone(), true));
			for (XPathNavigator xpathNavigator2 = this.Advance(); xpathNavigator2 != null; xpathNavigator2 = this.Advance())
			{
				if (xpathNavigator2.IsSamePosition(current))
				{
					return xpathNavigator;
				}
			}
			return null;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00072FCB File Offset: 0x00071BCB
		public override XPathNodeIterator Clone()
		{
			return new MergeFilterQuery(this);
		}

		// Token: 0x0400008A RID: 138
		private readonly Query _child;
	}
}
