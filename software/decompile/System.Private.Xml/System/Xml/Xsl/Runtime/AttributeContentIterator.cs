using System;
using System.ComponentModel;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004CD RID: 1229
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct AttributeContentIterator
	{
		// Token: 0x06003164 RID: 12644 RVA: 0x0016D45B File Offset: 0x0016C05B
		public void Create(XPathNavigator context)
		{
			this._navCurrent = XmlQueryRuntime.SyncToNavigator(this._navCurrent, context);
			this._needFirst = true;
		}

		// Token: 0x06003165 RID: 12645 RVA: 0x0016D476 File Offset: 0x0016C076
		public bool MoveNext()
		{
			if (this._needFirst)
			{
				this._needFirst = !XmlNavNeverFilter.MoveToFirstAttributeContent(this._navCurrent);
				return !this._needFirst;
			}
			return XmlNavNeverFilter.MoveToNextAttributeContent(this._navCurrent);
		}

		// Token: 0x17000D55 RID: 3413
		// (get) Token: 0x06003166 RID: 12646 RVA: 0x0016D4A9 File Offset: 0x0016C0A9
		public XPathNavigator Current
		{
			get
			{
				return this._navCurrent;
			}
		}

		// Token: 0x04001BC9 RID: 7113
		private XPathNavigator _navCurrent;

		// Token: 0x04001BCA RID: 7114
		private bool _needFirst;
	}
}
