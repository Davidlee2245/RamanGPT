using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000039 RID: 57
	internal sealed class ParentQuery : CacheAxisQuery
	{
		// Token: 0x0600016D RID: 365 RVA: 0x000736B0 File Offset: 0x000722B0
		public ParentQuery(Query qyInput, string Name, string Prefix, XPathNodeType Type) : base(qyInput, Name, Prefix, Type)
		{
		}

		// Token: 0x0600016E RID: 366 RVA: 0x000736BD File Offset: 0x000722BD
		private ParentQuery(ParentQuery other) : base(other)
		{
		}

		// Token: 0x0600016F RID: 367 RVA: 0x000736C8 File Offset: 0x000722C8
		public override object Evaluate(XPathNodeIterator context)
		{
			base.Evaluate(context);
			XPathNavigator xpathNavigator;
			while ((xpathNavigator = this.qyInput.Advance()) != null)
			{
				xpathNavigator = xpathNavigator.Clone();
				if (xpathNavigator.MoveToParent() && this.matches(xpathNavigator))
				{
					Query.Insert(this.outputBuffer, xpathNavigator);
				}
			}
			return this;
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00073714 File Offset: 0x00072314
		public override XPathNodeIterator Clone()
		{
			return new ParentQuery(this);
		}
	}
}
