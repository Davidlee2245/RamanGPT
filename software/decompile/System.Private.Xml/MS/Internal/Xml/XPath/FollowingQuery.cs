using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000022 RID: 34
	internal sealed class FollowingQuery : BaseAxisQuery
	{
		// Token: 0x060000C6 RID: 198 RVA: 0x000700D0 File Offset: 0x0006ECD0
		public FollowingQuery(Query qyInput, string name, string prefix, XPathNodeType typeTest) : base(qyInput, name, prefix, typeTest)
		{
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00071CCE File Offset: 0x000708CE
		private FollowingQuery(FollowingQuery other) : base(other)
		{
			this._input = Query.Clone(other._input);
			this._iterator = Query.Clone(other._iterator);
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00071CF9 File Offset: 0x000708F9
		public override void Reset()
		{
			this._iterator = null;
			base.Reset();
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00071D08 File Offset: 0x00070908
		public override XPathNavigator Advance()
		{
			if (this._iterator == null)
			{
				this._input = this.qyInput.Advance();
				if (this._input == null)
				{
					return null;
				}
				XPathNavigator xpathNavigator;
				do
				{
					xpathNavigator = this._input.Clone();
					this._input = this.qyInput.Advance();
				}
				while (xpathNavigator.IsDescendant(this._input));
				this._input = xpathNavigator;
				this._iterator = XPathEmptyIterator.Instance;
			}
			while (!this._iterator.MoveNext())
			{
				bool matchSelf;
				if (this._input.NodeType == XPathNodeType.Attribute || this._input.NodeType == XPathNodeType.Namespace)
				{
					this._input.MoveToParent();
					matchSelf = false;
				}
				else
				{
					while (!this._input.MoveToNext())
					{
						if (!this._input.MoveToParent())
						{
							return null;
						}
					}
					matchSelf = true;
				}
				if (base.NameTest)
				{
					this._iterator = this._input.SelectDescendants(base.Name, base.Namespace, matchSelf);
				}
				else
				{
					this._iterator = this._input.SelectDescendants(base.TypeTest, matchSelf);
				}
			}
			this.position++;
			this.currentNode = this._iterator.Current;
			return this.currentNode;
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00071E3C File Offset: 0x00070A3C
		public override XPathNodeIterator Clone()
		{
			return new FollowingQuery(this);
		}

		// Token: 0x04000051 RID: 81
		private XPathNavigator _input;

		// Token: 0x04000052 RID: 82
		private XPathNodeIterator _iterator;
	}
}
