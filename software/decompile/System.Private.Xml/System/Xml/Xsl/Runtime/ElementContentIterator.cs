using System;
using System.ComponentModel;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004C9 RID: 1225
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct ElementContentIterator
	{
		// Token: 0x06003158 RID: 12632 RVA: 0x0016D289 File Offset: 0x0016BE89
		public void Create(XPathNavigator context, string localName, string ns)
		{
			this._navCurrent = XmlQueryRuntime.SyncToNavigator(this._navCurrent, context);
			this._localName = localName;
			this._ns = ns;
			this._needFirst = true;
		}

		// Token: 0x06003159 RID: 12633 RVA: 0x0016D2B4 File Offset: 0x0016BEB4
		public bool MoveNext()
		{
			if (this._needFirst)
			{
				this._needFirst = !this._navCurrent.MoveToChild(this._localName, this._ns);
				return !this._needFirst;
			}
			return this._navCurrent.MoveToNext(this._localName, this._ns);
		}

		// Token: 0x17000D51 RID: 3409
		// (get) Token: 0x0600315A RID: 12634 RVA: 0x0016D30A File Offset: 0x0016BF0A
		public XPathNavigator Current
		{
			get
			{
				return this._navCurrent;
			}
		}

		// Token: 0x04001BBE RID: 7102
		private string _localName;

		// Token: 0x04001BBF RID: 7103
		private string _ns;

		// Token: 0x04001BC0 RID: 7104
		private XPathNavigator _navCurrent;

		// Token: 0x04001BC1 RID: 7105
		private bool _needFirst;
	}
}
