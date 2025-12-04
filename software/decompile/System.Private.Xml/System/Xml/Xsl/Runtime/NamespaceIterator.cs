using System;
using System.ComponentModel;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004CC RID: 1228
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct NamespaceIterator
	{
		// Token: 0x06003161 RID: 12641 RVA: 0x0016D3D4 File Offset: 0x0016BFD4
		public void Create(XPathNavigator context)
		{
			this._navStack.Reset();
			if (context.MoveToFirstNamespace(XPathNamespaceScope.All))
			{
				do
				{
					if (context.LocalName.Length != 0 || context.Value.Length != 0)
					{
						this._navStack.Push(context.Clone());
					}
				}
				while (context.MoveToNextNamespace(XPathNamespaceScope.All));
				context.MoveToParent();
			}
		}

		// Token: 0x06003162 RID: 12642 RVA: 0x0016D430 File Offset: 0x0016C030
		public bool MoveNext()
		{
			if (this._navStack.IsEmpty)
			{
				return false;
			}
			this._navCurrent = this._navStack.Pop();
			return true;
		}

		// Token: 0x17000D54 RID: 3412
		// (get) Token: 0x06003163 RID: 12643 RVA: 0x0016D453 File Offset: 0x0016C053
		public XPathNavigator Current
		{
			get
			{
				return this._navCurrent;
			}
		}

		// Token: 0x04001BC7 RID: 7111
		private XPathNavigator _navCurrent;

		// Token: 0x04001BC8 RID: 7112
		private XmlNavigatorStack _navStack;
	}
}
