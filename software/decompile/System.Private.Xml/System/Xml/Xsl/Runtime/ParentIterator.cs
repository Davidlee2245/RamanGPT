using System;
using System.ComponentModel;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004EB RID: 1259
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct ParentIterator
	{
		// Token: 0x060031CF RID: 12751 RVA: 0x0016E9B7 File Offset: 0x0016D5B7
		public void Create(XPathNavigator context, XmlNavigatorFilter filter)
		{
			this._navCurrent = XmlQueryRuntime.SyncToNavigator(this._navCurrent, context);
			this._haveCurrent = (this._navCurrent.MoveToParent() && !filter.IsFiltered(this._navCurrent));
		}

		// Token: 0x060031D0 RID: 12752 RVA: 0x0016E9F0 File Offset: 0x0016D5F0
		public bool MoveNext()
		{
			if (this._haveCurrent)
			{
				this._haveCurrent = false;
				return true;
			}
			return false;
		}

		// Token: 0x17000D6F RID: 3439
		// (get) Token: 0x060031D1 RID: 12753 RVA: 0x0016EA04 File Offset: 0x0016D604
		public XPathNavigator Current
		{
			get
			{
				return this._navCurrent;
			}
		}

		// Token: 0x04001C55 RID: 7253
		private XPathNavigator _navCurrent;

		// Token: 0x04001C56 RID: 7254
		private bool _haveCurrent;
	}
}
