using System;
using System.Xml;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000011 RID: 17
	internal sealed class CacheChildrenQuery : ChildrenQuery
	{
		// Token: 0x0600004A RID: 74 RVA: 0x00070872 File Offset: 0x0006F472
		public CacheChildrenQuery(Query qyInput, string name, string prefix, XPathNodeType type) : base(qyInput, name, prefix, type)
		{
			this._elementStk = new ClonableStack<XPathNavigator>();
			this._positionStk = new ClonableStack<int>();
			this._needInput = true;
		}

		// Token: 0x0600004B RID: 75 RVA: 0x0007089C File Offset: 0x0006F49C
		private CacheChildrenQuery(CacheChildrenQuery other) : base(other)
		{
			this._nextInput = Query.Clone(other._nextInput);
			this._elementStk = other._elementStk.Clone();
			this._positionStk = other._positionStk.Clone();
			this._needInput = other._needInput;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000708EF File Offset: 0x0006F4EF
		public override void Reset()
		{
			this._nextInput = null;
			this._elementStk.Clear();
			this._positionStk.Clear();
			this._needInput = true;
			base.Reset();
		}

		// Token: 0x0600004D RID: 77 RVA: 0x0007091C File Offset: 0x0006F51C
		public override XPathNavigator Advance()
		{
			for (;;)
			{
				if (this._needInput)
				{
					if (this._elementStk.Count == 0)
					{
						this.currentNode = this.GetNextInput();
						if (this.currentNode == null)
						{
							break;
						}
						if (!this.currentNode.MoveToFirstChild())
						{
							continue;
						}
						this.position = 0;
					}
					else
					{
						this.currentNode = this._elementStk.Pop();
						this.position = this._positionStk.Pop();
						if (!this.DecideNextNode())
						{
							continue;
						}
					}
					this._needInput = false;
				}
				else if (!this.currentNode.MoveToNext() || !this.DecideNextNode())
				{
					this._needInput = true;
					continue;
				}
				if (this.matches(this.currentNode))
				{
					goto Block_5;
				}
			}
			return null;
			Block_5:
			this.position++;
			return this.currentNode;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x000709E4 File Offset: 0x0006F5E4
		private bool DecideNextNode()
		{
			this._nextInput = this.GetNextInput();
			if (this._nextInput != null && Query.CompareNodes(this.currentNode, this._nextInput) == XmlNodeOrder.After)
			{
				this._elementStk.Push(this.currentNode);
				this._positionStk.Push(this.position);
				this.currentNode = this._nextInput;
				this._nextInput = null;
				if (!this.currentNode.MoveToFirstChild())
				{
					return false;
				}
				this.position = 0;
			}
			return true;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00070A68 File Offset: 0x0006F668
		private XPathNavigator GetNextInput()
		{
			XPathNavigator xpathNavigator;
			if (this._nextInput != null)
			{
				xpathNavigator = this._nextInput;
				this._nextInput = null;
			}
			else
			{
				xpathNavigator = this.qyInput.Advance();
				if (xpathNavigator != null)
				{
					xpathNavigator = xpathNavigator.Clone();
				}
			}
			return xpathNavigator;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00070AA4 File Offset: 0x0006F6A4
		public override XPathNodeIterator Clone()
		{
			return new CacheChildrenQuery(this);
		}

		// Token: 0x04000033 RID: 51
		private XPathNavigator _nextInput;

		// Token: 0x04000034 RID: 52
		private readonly ClonableStack<XPathNavigator> _elementStk;

		// Token: 0x04000035 RID: 53
		private readonly ClonableStack<int> _positionStk;

		// Token: 0x04000036 RID: 54
		private bool _needInput;
	}
}
