using System;
using System.ComponentModel;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004ED RID: 1261
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct AncestorDocOrderIterator
	{
		// Token: 0x060031D5 RID: 12757 RVA: 0x0016EA88 File Offset: 0x0016D688
		public void Create(XPathNavigator context, XmlNavigatorFilter filter, bool orSelf)
		{
			AncestorIterator ancestorIterator = default(AncestorIterator);
			ancestorIterator.Create(context, filter, orSelf);
			this._stack.Reset();
			while (ancestorIterator.MoveNext())
			{
				XPathNavigator xpathNavigator = ancestorIterator.Current;
				this._stack.Push(xpathNavigator.Clone());
			}
		}

		// Token: 0x060031D6 RID: 12758 RVA: 0x0016EAD4 File Offset: 0x0016D6D4
		public bool MoveNext()
		{
			if (this._stack.IsEmpty)
			{
				return false;
			}
			this._navCurrent = this._stack.Pop();
			return true;
		}

		// Token: 0x17000D71 RID: 3441
		// (get) Token: 0x060031D7 RID: 12759 RVA: 0x0016EAF7 File Offset: 0x0016D6F7
		public XPathNavigator Current
		{
			get
			{
				return this._navCurrent;
			}
		}

		// Token: 0x04001C5A RID: 7258
		private XmlNavigatorStack _stack;

		// Token: 0x04001C5B RID: 7259
		private XPathNavigator _navCurrent;
	}
}
