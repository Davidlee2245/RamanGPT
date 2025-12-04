using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x0200000A RID: 10
	internal sealed class AttributeQuery : BaseAxisQuery
	{
		// Token: 0x0600000E RID: 14 RVA: 0x000700D0 File Offset: 0x0006ECD0
		public AttributeQuery(Query qyParent, string Name, string Prefix, XPathNodeType Type) : base(qyParent, Name, Prefix, Type)
		{
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000700DD File Offset: 0x0006ECDD
		private AttributeQuery(AttributeQuery other) : base(other)
		{
			this._onAttribute = other._onAttribute;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000700F2 File Offset: 0x0006ECF2
		public override void Reset()
		{
			this._onAttribute = false;
			base.Reset();
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00070104 File Offset: 0x0006ED04
		public override XPathNavigator Advance()
		{
			for (;;)
			{
				if (!this._onAttribute)
				{
					this.currentNode = this.qyInput.Advance();
					if (this.currentNode == null)
					{
						break;
					}
					this.position = 0;
					this.currentNode = this.currentNode.Clone();
					this._onAttribute = this.currentNode.MoveToFirstAttribute();
				}
				else
				{
					this._onAttribute = this.currentNode.MoveToNextAttribute();
				}
				if (this._onAttribute && this.matches(this.currentNode))
				{
					goto Block_3;
				}
			}
			return null;
			Block_3:
			this.position++;
			return this.currentNode;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x0007019C File Offset: 0x0006ED9C
		public override XPathNavigator MatchNode(XPathNavigator context)
		{
			if (context != null && context.NodeType == XPathNodeType.Attribute && this.matches(context))
			{
				XPathNavigator xpathNavigator = context.Clone();
				if (xpathNavigator.MoveToParent())
				{
					return this.qyInput.MatchNode(xpathNavigator);
				}
			}
			return null;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000701DB File Offset: 0x0006EDDB
		public override XPathNodeIterator Clone()
		{
			return new AttributeQuery(this);
		}

		// Token: 0x0400000E RID: 14
		private bool _onAttribute;
	}
}
