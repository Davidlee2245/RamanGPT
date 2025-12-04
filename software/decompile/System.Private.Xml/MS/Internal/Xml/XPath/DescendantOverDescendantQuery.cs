using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x0200001B RID: 27
	internal sealed class DescendantOverDescendantQuery : DescendantBaseQuery
	{
		// Token: 0x06000090 RID: 144 RVA: 0x0007125C File Offset: 0x0006FE5C
		public DescendantOverDescendantQuery(Query qyParent, bool matchSelf, string name, string prefix, XPathNodeType typeTest, bool abbrAxis) : base(qyParent, name, prefix, typeTest, matchSelf, abbrAxis)
		{
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0007126D File Offset: 0x0006FE6D
		private DescendantOverDescendantQuery(DescendantOverDescendantQuery other) : base(other)
		{
			this._level = other._level;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00071282 File Offset: 0x0006FE82
		public override void Reset()
		{
			this._level = 0;
			base.Reset();
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00071294 File Offset: 0x0006FE94
		public override XPathNavigator Advance()
		{
			for (;;)
			{
				IL_00:
				if (this._level == 0)
				{
					this.currentNode = this.qyInput.Advance();
					this.position = 0;
					if (this.currentNode == null)
					{
						break;
					}
					if (this.matchSelf && this.matches(this.currentNode))
					{
						goto Block_3;
					}
					this.currentNode = this.currentNode.Clone();
					if (!this.MoveToFirstChild())
					{
						continue;
					}
				}
				else if (!this.MoveUpUntilNext())
				{
					continue;
				}
				while (!this.matches(this.currentNode))
				{
					if (!this.MoveToFirstChild())
					{
						goto IL_00;
					}
				}
				goto Block_5;
			}
			return null;
			Block_3:
			this.position = 1;
			return this.currentNode;
			Block_5:
			this.position++;
			return this.currentNode;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00071341 File Offset: 0x0006FF41
		private bool MoveToFirstChild()
		{
			if (this.currentNode.MoveToFirstChild())
			{
				this._level++;
				return true;
			}
			return false;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00071364 File Offset: 0x0006FF64
		private bool MoveUpUntilNext()
		{
			while (!this.currentNode.MoveToNext())
			{
				this._level--;
				if (this._level == 0)
				{
					return false;
				}
				bool flag = this.currentNode.MoveToParent();
			}
			return true;
		}

		// Token: 0x06000096 RID: 150 RVA: 0x000713A5 File Offset: 0x0006FFA5
		public override XPathNodeIterator Clone()
		{
			return new DescendantOverDescendantQuery(this);
		}

		// Token: 0x04000046 RID: 70
		private int _level;
	}
}
