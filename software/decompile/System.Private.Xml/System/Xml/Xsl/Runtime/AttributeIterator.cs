using System;
using System.ComponentModel;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004CB RID: 1227
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct AttributeIterator
	{
		// Token: 0x0600315E RID: 12638 RVA: 0x0016D37B File Offset: 0x0016BF7B
		public void Create(XPathNavigator context)
		{
			this._navCurrent = XmlQueryRuntime.SyncToNavigator(this._navCurrent, context);
			this._needFirst = true;
		}

		// Token: 0x0600315F RID: 12639 RVA: 0x0016D396 File Offset: 0x0016BF96
		public bool MoveNext()
		{
			if (this._needFirst)
			{
				this._needFirst = !this._navCurrent.MoveToFirstAttribute();
				return !this._needFirst;
			}
			return this._navCurrent.MoveToNextAttribute();
		}

		// Token: 0x17000D53 RID: 3411
		// (get) Token: 0x06003160 RID: 12640 RVA: 0x0016D3C9 File Offset: 0x0016BFC9
		public XPathNavigator Current
		{
			get
			{
				return this._navCurrent;
			}
		}

		// Token: 0x04001BC5 RID: 7109
		private XPathNavigator _navCurrent;

		// Token: 0x04001BC6 RID: 7110
		private bool _needFirst;
	}
}
