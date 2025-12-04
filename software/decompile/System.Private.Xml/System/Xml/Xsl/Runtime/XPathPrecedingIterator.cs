using System;
using System.ComponentModel;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004F2 RID: 1266
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct XPathPrecedingIterator
	{
		// Token: 0x060031E4 RID: 12772 RVA: 0x0016EDC0 File Offset: 0x0016D9C0
		public void Create(XPathNavigator context, XmlNavigatorFilter filter)
		{
			XPathPrecedingDocOrderIterator xpathPrecedingDocOrderIterator = default(XPathPrecedingDocOrderIterator);
			xpathPrecedingDocOrderIterator.Create(context, filter);
			this._stack.Reset();
			while (xpathPrecedingDocOrderIterator.MoveNext())
			{
				XPathNavigator xpathNavigator = xpathPrecedingDocOrderIterator.Current;
				this._stack.Push(xpathNavigator.Clone());
			}
		}

		// Token: 0x060031E5 RID: 12773 RVA: 0x0016EE0B File Offset: 0x0016DA0B
		public bool MoveNext()
		{
			if (this._stack.IsEmpty)
			{
				return false;
			}
			this._navCurrent = this._stack.Pop();
			return true;
		}

		// Token: 0x17000D75 RID: 3445
		// (get) Token: 0x060031E6 RID: 12774 RVA: 0x0016EE2E File Offset: 0x0016DA2E
		public XPathNavigator Current
		{
			get
			{
				return this._navCurrent;
			}
		}

		// Token: 0x04001C6B RID: 7275
		private XmlNavigatorStack _stack;

		// Token: 0x04001C6C RID: 7276
		private XPathNavigator _navCurrent;
	}
}
