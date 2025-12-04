using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x0200001A RID: 26
	internal class DescendantQuery : DescendantBaseQuery
	{
		// Token: 0x0600008B RID: 139 RVA: 0x0007113C File Offset: 0x0006FD3C
		internal DescendantQuery(Query qyParent, string Name, string Prefix, XPathNodeType Type, bool matchSelf, bool abbrAxis) : base(qyParent, Name, Prefix, Type, matchSelf, abbrAxis)
		{
		}

		// Token: 0x0600008C RID: 140 RVA: 0x0007114D File Offset: 0x0006FD4D
		public DescendantQuery(DescendantQuery other) : base(other)
		{
			this._nodeIterator = Query.Clone(other._nodeIterator);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00071167 File Offset: 0x0006FD67
		public override void Reset()
		{
			this._nodeIterator = null;
			base.Reset();
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00071178 File Offset: 0x0006FD78
		public override XPathNavigator Advance()
		{
			for (;;)
			{
				if (this._nodeIterator == null)
				{
					this.position = 0;
					XPathNavigator xpathNavigator = this.qyInput.Advance();
					if (xpathNavigator == null)
					{
						break;
					}
					if (base.NameTest)
					{
						if (base.TypeTest == XPathNodeType.ProcessingInstruction)
						{
							this._nodeIterator = new IteratorFilter(xpathNavigator.SelectDescendants(base.TypeTest, this.matchSelf), base.Name);
						}
						else
						{
							this._nodeIterator = xpathNavigator.SelectDescendants(base.Name, base.Namespace, this.matchSelf);
						}
					}
					else
					{
						this._nodeIterator = xpathNavigator.SelectDescendants(base.TypeTest, this.matchSelf);
					}
				}
				if (this._nodeIterator.MoveNext())
				{
					goto Block_4;
				}
				this._nodeIterator = null;
			}
			return null;
			Block_4:
			this.position++;
			this.currentNode = this._nodeIterator.Current;
			return this.currentNode;
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00071254 File Offset: 0x0006FE54
		public override XPathNodeIterator Clone()
		{
			return new DescendantQuery(this);
		}

		// Token: 0x04000045 RID: 69
		private XPathNodeIterator _nodeIterator;
	}
}
