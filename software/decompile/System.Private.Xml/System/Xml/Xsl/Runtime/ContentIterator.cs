using System;
using System.ComponentModel;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004C8 RID: 1224
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct ContentIterator
	{
		// Token: 0x06003155 RID: 12629 RVA: 0x0016D233 File Offset: 0x0016BE33
		public void Create(XPathNavigator context)
		{
			this._navCurrent = XmlQueryRuntime.SyncToNavigator(this._navCurrent, context);
			this._needFirst = true;
		}

		// Token: 0x06003156 RID: 12630 RVA: 0x0016D24E File Offset: 0x0016BE4E
		public bool MoveNext()
		{
			if (this._needFirst)
			{
				this._needFirst = !this._navCurrent.MoveToFirstChild();
				return !this._needFirst;
			}
			return this._navCurrent.MoveToNext();
		}

		// Token: 0x17000D50 RID: 3408
		// (get) Token: 0x06003157 RID: 12631 RVA: 0x0016D281 File Offset: 0x0016BE81
		public XPathNavigator Current
		{
			get
			{
				return this._navCurrent;
			}
		}

		// Token: 0x04001BBC RID: 7100
		private XPathNavigator _navCurrent;

		// Token: 0x04001BBD RID: 7101
		private bool _needFirst;
	}
}
