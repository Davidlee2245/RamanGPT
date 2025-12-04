using System;
using System.ComponentModel;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004E3 RID: 1251
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct FollowingSiblingIterator
	{
		// Token: 0x060031B6 RID: 12726 RVA: 0x0016E4F2 File Offset: 0x0016D0F2
		public void Create(XPathNavigator context, XmlNavigatorFilter filter)
		{
			this._navCurrent = XmlQueryRuntime.SyncToNavigator(this._navCurrent, context);
			this._filter = filter;
		}

		// Token: 0x060031B7 RID: 12727 RVA: 0x0016E50D File Offset: 0x0016D10D
		public bool MoveNext()
		{
			return this._filter.MoveToFollowingSibling(this._navCurrent);
		}

		// Token: 0x17000D67 RID: 3431
		// (get) Token: 0x060031B8 RID: 12728 RVA: 0x0016E520 File Offset: 0x0016D120
		public XPathNavigator Current
		{
			get
			{
				return this._navCurrent;
			}
		}

		// Token: 0x04001C36 RID: 7222
		private XmlNavigatorFilter _filter;

		// Token: 0x04001C37 RID: 7223
		private XPathNavigator _navCurrent;
	}
}
