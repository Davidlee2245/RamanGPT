using System;
using System.ComponentModel;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004F1 RID: 1265
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct PrecedingIterator
	{
		// Token: 0x060031E1 RID: 12769 RVA: 0x0016ED04 File Offset: 0x0016D904
		public void Create(XPathNavigator context, XmlNavigatorFilter filter)
		{
			this._navCurrent = XmlQueryRuntime.SyncToNavigator(this._navCurrent, context);
			this._navCurrent.MoveToRoot();
			this._stack.Reset();
			if (!this._navCurrent.IsSamePosition(context))
			{
				if (!filter.IsFiltered(this._navCurrent))
				{
					this._stack.Push(this._navCurrent.Clone());
				}
				while (filter.MoveToFollowing(this._navCurrent, context))
				{
					this._stack.Push(this._navCurrent.Clone());
				}
			}
		}

		// Token: 0x060031E2 RID: 12770 RVA: 0x0016ED92 File Offset: 0x0016D992
		public bool MoveNext()
		{
			if (this._stack.IsEmpty)
			{
				return false;
			}
			this._navCurrent = this._stack.Pop();
			return true;
		}

		// Token: 0x17000D74 RID: 3444
		// (get) Token: 0x060031E3 RID: 12771 RVA: 0x0016EDB5 File Offset: 0x0016D9B5
		public XPathNavigator Current
		{
			get
			{
				return this._navCurrent;
			}
		}

		// Token: 0x04001C69 RID: 7273
		private XmlNavigatorStack _stack;

		// Token: 0x04001C6A RID: 7274
		private XPathNavigator _navCurrent;
	}
}
