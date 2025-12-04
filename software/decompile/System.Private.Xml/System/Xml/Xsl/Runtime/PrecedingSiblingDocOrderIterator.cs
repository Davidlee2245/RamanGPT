using System;
using System.ComponentModel;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004E6 RID: 1254
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct PrecedingSiblingDocOrderIterator
	{
		// Token: 0x060031BF RID: 12735 RVA: 0x0016E588 File Offset: 0x0016D188
		public void Create(XPathNavigator context, XmlNavigatorFilter filter)
		{
			this._filter = filter;
			this._navCurrent = XmlQueryRuntime.SyncToNavigator(this._navCurrent, context);
			this._navEnd = XmlQueryRuntime.SyncToNavigator(this._navEnd, context);
			this._needFirst = true;
			this._useCompPos = this._filter.IsFiltered(context);
		}

		// Token: 0x060031C0 RID: 12736 RVA: 0x0016E5DC File Offset: 0x0016D1DC
		public bool MoveNext()
		{
			if (this._needFirst)
			{
				if (!this._navCurrent.MoveToParent())
				{
					return false;
				}
				if (!this._filter.MoveToContent(this._navCurrent))
				{
					return false;
				}
				this._needFirst = false;
			}
			else if (!this._filter.MoveToFollowingSibling(this._navCurrent))
			{
				return false;
			}
			if (this._useCompPos)
			{
				return this._navCurrent.ComparePosition(this._navEnd) == XmlNodeOrder.Before;
			}
			if (this._navCurrent.IsSamePosition(this._navEnd))
			{
				this._useCompPos = true;
				return false;
			}
			return true;
		}

		// Token: 0x17000D6A RID: 3434
		// (get) Token: 0x060031C1 RID: 12737 RVA: 0x0016E66D File Offset: 0x0016D26D
		public XPathNavigator Current
		{
			get
			{
				return this._navCurrent;
			}
		}

		// Token: 0x04001C3B RID: 7227
		private XmlNavigatorFilter _filter;

		// Token: 0x04001C3C RID: 7228
		private XPathNavigator _navCurrent;

		// Token: 0x04001C3D RID: 7229
		private XPathNavigator _navEnd;

		// Token: 0x04001C3E RID: 7230
		private bool _needFirst;

		// Token: 0x04001C3F RID: 7231
		private bool _useCompPos;
	}
}
