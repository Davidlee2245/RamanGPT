using System;
using System.ComponentModel;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004E5 RID: 1253
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct PrecedingSiblingIterator
	{
		// Token: 0x060031BC RID: 12732 RVA: 0x0016E552 File Offset: 0x0016D152
		public void Create(XPathNavigator context, XmlNavigatorFilter filter)
		{
			this._navCurrent = XmlQueryRuntime.SyncToNavigator(this._navCurrent, context);
			this._filter = filter;
		}

		// Token: 0x060031BD RID: 12733 RVA: 0x0016E56D File Offset: 0x0016D16D
		public bool MoveNext()
		{
			return this._filter.MoveToPreviousSibling(this._navCurrent);
		}

		// Token: 0x17000D69 RID: 3433
		// (get) Token: 0x060031BE RID: 12734 RVA: 0x0016E580 File Offset: 0x0016D180
		public XPathNavigator Current
		{
			get
			{
				return this._navCurrent;
			}
		}

		// Token: 0x04001C39 RID: 7225
		private XmlNavigatorFilter _filter;

		// Token: 0x04001C3A RID: 7226
		private XPathNavigator _navCurrent;
	}
}
