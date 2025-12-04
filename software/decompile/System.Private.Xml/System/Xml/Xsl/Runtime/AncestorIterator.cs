using System;
using System.ComponentModel;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004EC RID: 1260
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct AncestorIterator
	{
		// Token: 0x060031D2 RID: 12754 RVA: 0x0016EA0C File Offset: 0x0016D60C
		public void Create(XPathNavigator context, XmlNavigatorFilter filter, bool orSelf)
		{
			this._filter = filter;
			this._navCurrent = XmlQueryRuntime.SyncToNavigator(this._navCurrent, context);
			this._haveCurrent = (orSelf && !this._filter.IsFiltered(this._navCurrent));
		}

		// Token: 0x060031D3 RID: 12755 RVA: 0x0016EA47 File Offset: 0x0016D647
		public bool MoveNext()
		{
			if (this._haveCurrent)
			{
				this._haveCurrent = false;
				return true;
			}
			while (this._navCurrent.MoveToParent())
			{
				if (!this._filter.IsFiltered(this._navCurrent))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x17000D70 RID: 3440
		// (get) Token: 0x060031D4 RID: 12756 RVA: 0x0016EA7D File Offset: 0x0016D67D
		public XPathNavigator Current
		{
			get
			{
				return this._navCurrent;
			}
		}

		// Token: 0x04001C57 RID: 7255
		private XmlNavigatorFilter _filter;

		// Token: 0x04001C58 RID: 7256
		private XPathNavigator _navCurrent;

		// Token: 0x04001C59 RID: 7257
		private bool _haveCurrent;
	}
}
