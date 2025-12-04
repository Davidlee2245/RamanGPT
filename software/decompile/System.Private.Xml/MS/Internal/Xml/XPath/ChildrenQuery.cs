using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000013 RID: 19
	internal class ChildrenQuery : BaseAxisQuery
	{
		// Token: 0x0600005C RID: 92 RVA: 0x00070B9E File Offset: 0x0006F79E
		public ChildrenQuery(Query qyInput, string name, string prefix, XPathNodeType type) : base(qyInput, name, prefix, type)
		{
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00070BB6 File Offset: 0x0006F7B6
		protected ChildrenQuery(ChildrenQuery other) : base(other)
		{
			this._iterator = Query.Clone(other._iterator);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00070BDB File Offset: 0x0006F7DB
		public override void Reset()
		{
			this._iterator = XPathEmptyIterator.Instance;
			base.Reset();
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00070BF0 File Offset: 0x0006F7F0
		public override XPathNavigator Advance()
		{
			while (!this._iterator.MoveNext())
			{
				XPathNavigator xpathNavigator = this.qyInput.Advance();
				if (xpathNavigator == null)
				{
					return null;
				}
				if (base.NameTest)
				{
					if (base.TypeTest == XPathNodeType.ProcessingInstruction)
					{
						this._iterator = new IteratorFilter(xpathNavigator.SelectChildren(base.TypeTest), base.Name);
					}
					else
					{
						this._iterator = xpathNavigator.SelectChildren(base.Name, base.Namespace);
					}
				}
				else
				{
					this._iterator = xpathNavigator.SelectChildren(base.TypeTest);
				}
				this.position = 0;
			}
			this.position++;
			this.currentNode = this._iterator.Current;
			return this.currentNode;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00070CA8 File Offset: 0x0006F8A8
		public sealed override XPathNavigator MatchNode(XPathNavigator context)
		{
			if (context == null || !this.matches(context))
			{
				return null;
			}
			XPathNavigator xpathNavigator = context.Clone();
			if (xpathNavigator.NodeType != XPathNodeType.Attribute && xpathNavigator.MoveToParent())
			{
				return this.qyInput.MatchNode(xpathNavigator);
			}
			return null;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00070CE9 File Offset: 0x0006F8E9
		public override XPathNodeIterator Clone()
		{
			return new ChildrenQuery(this);
		}

		// Token: 0x04000039 RID: 57
		private XPathNodeIterator _iterator = XPathEmptyIterator.Instance;
	}
}
