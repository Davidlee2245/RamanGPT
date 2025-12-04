using System;
using System.Collections;
using System.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x0200048D RID: 1165
	internal struct DocumentKeyList
	{
		// Token: 0x06002FB2 RID: 12210 RVA: 0x00164B64 File Offset: 0x00163764
		public DocumentKeyList(XPathNavigator rootNav, Hashtable keyTable)
		{
			this._rootNav = rootNav;
			this._keyTable = keyTable;
		}

		// Token: 0x17000D15 RID: 3349
		// (get) Token: 0x06002FB3 RID: 12211 RVA: 0x00164B74 File Offset: 0x00163774
		public XPathNavigator RootNav
		{
			get
			{
				return this._rootNav;
			}
		}

		// Token: 0x17000D16 RID: 3350
		// (get) Token: 0x06002FB4 RID: 12212 RVA: 0x00164B7C File Offset: 0x0016377C
		public Hashtable KeyTable
		{
			get
			{
				return this._keyTable;
			}
		}

		// Token: 0x04001A79 RID: 6777
		private readonly XPathNavigator _rootNav;

		// Token: 0x04001A7A RID: 6778
		private readonly Hashtable _keyTable;
	}
}
