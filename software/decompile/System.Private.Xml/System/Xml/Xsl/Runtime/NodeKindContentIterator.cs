using System;
using System.ComponentModel;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004CA RID: 1226
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct NodeKindContentIterator
	{
		// Token: 0x0600315B RID: 12635 RVA: 0x0016D312 File Offset: 0x0016BF12
		public void Create(XPathNavigator context, XPathNodeType nodeType)
		{
			this._navCurrent = XmlQueryRuntime.SyncToNavigator(this._navCurrent, context);
			this._nodeType = nodeType;
			this._needFirst = true;
		}

		// Token: 0x0600315C RID: 12636 RVA: 0x0016D334 File Offset: 0x0016BF34
		public bool MoveNext()
		{
			if (this._needFirst)
			{
				this._needFirst = !this._navCurrent.MoveToChild(this._nodeType);
				return !this._needFirst;
			}
			return this._navCurrent.MoveToNext(this._nodeType);
		}

		// Token: 0x17000D52 RID: 3410
		// (get) Token: 0x0600315D RID: 12637 RVA: 0x0016D373 File Offset: 0x0016BF73
		public XPathNavigator Current
		{
			get
			{
				return this._navCurrent;
			}
		}

		// Token: 0x04001BC2 RID: 7106
		private XPathNodeType _nodeType;

		// Token: 0x04001BC3 RID: 7107
		private XPathNavigator _navCurrent;

		// Token: 0x04001BC4 RID: 7108
		private bool _needFirst;
	}
}
