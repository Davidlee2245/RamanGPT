using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x0200001C RID: 28
	internal sealed class DocumentOrderQuery : CacheOutputQuery
	{
		// Token: 0x06000097 RID: 151 RVA: 0x000713AD File Offset: 0x0006FFAD
		public DocumentOrderQuery(Query qyParent) : base(qyParent)
		{
		}

		// Token: 0x06000098 RID: 152 RVA: 0x000713B6 File Offset: 0x0006FFB6
		private DocumentOrderQuery(DocumentOrderQuery other) : base(other)
		{
		}

		// Token: 0x06000099 RID: 153 RVA: 0x000713C0 File Offset: 0x0006FFC0
		public override object Evaluate(XPathNodeIterator context)
		{
			base.Evaluate(context);
			XPathNavigator nav;
			while ((nav = this.input.Advance()) != null)
			{
				Query.Insert(this.outputBuffer, nav);
			}
			return this;
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000713F4 File Offset: 0x0006FFF4
		public override XPathNavigator MatchNode(XPathNavigator context)
		{
			return this.input.MatchNode(context);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00071402 File Offset: 0x00070002
		public override XPathNodeIterator Clone()
		{
			return new DocumentOrderQuery(this);
		}
	}
}
