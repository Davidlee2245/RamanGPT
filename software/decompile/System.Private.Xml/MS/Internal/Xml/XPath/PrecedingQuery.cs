using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x0200003A RID: 58
	internal sealed class PrecedingQuery : BaseAxisQuery
	{
		// Token: 0x06000171 RID: 369 RVA: 0x0007371C File Offset: 0x0007231C
		public PrecedingQuery(Query qyInput, string name, string prefix, XPathNodeType typeTest) : base(qyInput, name, prefix, typeTest)
		{
			this._ancestorStk = new ClonableStack<XPathNavigator>();
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00073734 File Offset: 0x00072334
		private PrecedingQuery(PrecedingQuery other) : base(other)
		{
			this._workIterator = Query.Clone(other._workIterator);
			this._ancestorStk = other._ancestorStk.Clone();
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0007375F File Offset: 0x0007235F
		public override void Reset()
		{
			this._workIterator = null;
			this._ancestorStk.Clear();
			base.Reset();
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0007377C File Offset: 0x0007237C
		public override XPathNavigator Advance()
		{
			if (this._workIterator == null)
			{
				XPathNavigator xpathNavigator = this.qyInput.Advance();
				if (xpathNavigator == null)
				{
					return null;
				}
				XPathNavigator xpathNavigator2 = xpathNavigator.Clone();
				do
				{
					xpathNavigator2.MoveTo(xpathNavigator);
				}
				while ((xpathNavigator = this.qyInput.Advance()) != null);
				if (xpathNavigator2.NodeType == XPathNodeType.Attribute || xpathNavigator2.NodeType == XPathNodeType.Namespace)
				{
					xpathNavigator2.MoveToParent();
				}
				do
				{
					this._ancestorStk.Push(xpathNavigator2.Clone());
				}
				while (xpathNavigator2.MoveToParent());
				this._workIterator = xpathNavigator2.SelectDescendants(XPathNodeType.All, true);
			}
			while (this._workIterator.MoveNext())
			{
				this.currentNode = this._workIterator.Current;
				if (this.currentNode.IsSamePosition(this._ancestorStk.Peek()))
				{
					this._ancestorStk.Pop();
					if (this._ancestorStk.Count == 0)
					{
						this.currentNode = null;
						this._workIterator = null;
						return null;
					}
				}
				else if (this.matches(this.currentNode))
				{
					this.position++;
					return this.currentNode;
				}
			}
			return null;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0007388C File Offset: 0x0007248C
		public override XPathNodeIterator Clone()
		{
			return new PrecedingQuery(this);
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000176 RID: 374 RVA: 0x00073894 File Offset: 0x00072494
		public override QueryProps Properties
		{
			get
			{
				return base.Properties | QueryProps.Reverse;
			}
		}

		// Token: 0x040000AB RID: 171
		private XPathNodeIterator _workIterator;

		// Token: 0x040000AC RID: 172
		private readonly ClonableStack<XPathNavigator> _ancestorStk;
	}
}
