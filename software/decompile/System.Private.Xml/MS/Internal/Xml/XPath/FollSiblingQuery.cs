using System;
using System.Collections.Generic;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000023 RID: 35
	internal sealed class FollSiblingQuery : BaseAxisQuery
	{
		// Token: 0x060000CB RID: 203 RVA: 0x00071E44 File Offset: 0x00070A44
		public FollSiblingQuery(Query qyInput, string name, string prefix, XPathNodeType type) : base(qyInput, name, prefix, type)
		{
			this._elementStk = new ClonableStack<XPathNavigator>();
			this._parentStk = new List<XPathNavigator>();
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00071E67 File Offset: 0x00070A67
		private FollSiblingQuery(FollSiblingQuery other) : base(other)
		{
			this._elementStk = other._elementStk.Clone();
			this._parentStk = new List<XPathNavigator>(other._parentStk);
			this._nextInput = Query.Clone(other._nextInput);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00071EA3 File Offset: 0x00070AA3
		public override void Reset()
		{
			this._elementStk.Clear();
			this._parentStk.Clear();
			this._nextInput = null;
			base.Reset();
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00071EC8 File Offset: 0x00070AC8
		private bool Visited(XPathNavigator nav)
		{
			XPathNavigator xpathNavigator = nav.Clone();
			xpathNavigator.MoveToParent();
			for (int i = 0; i < this._parentStk.Count; i++)
			{
				if (xpathNavigator.IsSamePosition(this._parentStk[i]))
				{
					return true;
				}
			}
			this._parentStk.Add(xpathNavigator);
			return false;
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00071F1C File Offset: 0x00070B1C
		private XPathNavigator FetchInput()
		{
			XPathNavigator xpathNavigator;
			for (;;)
			{
				xpathNavigator = this.qyInput.Advance();
				if (xpathNavigator == null)
				{
					break;
				}
				if (!this.Visited(xpathNavigator))
				{
					goto Block_1;
				}
			}
			return null;
			Block_1:
			return xpathNavigator.Clone();
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00071F4C File Offset: 0x00070B4C
		public override XPathNavigator Advance()
		{
			for (;;)
			{
				if (this.currentNode == null)
				{
					if (this._nextInput == null)
					{
						this._nextInput = this.FetchInput();
					}
					if (this._elementStk.Count == 0)
					{
						if (this._nextInput == null)
						{
							break;
						}
						this.currentNode = this._nextInput;
						this._nextInput = this.FetchInput();
					}
					else
					{
						this.currentNode = this._elementStk.Pop();
					}
				}
				while (this.currentNode.IsDescendant(this._nextInput))
				{
					this._elementStk.Push(this.currentNode);
					this.currentNode = this._nextInput;
					this._nextInput = this.qyInput.Advance();
					if (this._nextInput != null)
					{
						this._nextInput = this._nextInput.Clone();
					}
				}
				while (this.currentNode.MoveToNext())
				{
					if (this.matches(this.currentNode))
					{
						goto Block_6;
					}
				}
				this.currentNode = null;
			}
			return null;
			Block_6:
			this.position++;
			return this.currentNode;
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00072053 File Offset: 0x00070C53
		public override XPathNodeIterator Clone()
		{
			return new FollSiblingQuery(this);
		}

		// Token: 0x04000053 RID: 83
		private readonly ClonableStack<XPathNavigator> _elementStk;

		// Token: 0x04000054 RID: 84
		private readonly List<XPathNavigator> _parentStk;

		// Token: 0x04000055 RID: 85
		private XPathNavigator _nextInput;
	}
}
