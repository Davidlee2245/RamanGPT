using System;
using System.ComponentModel;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004E8 RID: 1256
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct DescendantIterator
	{
		// Token: 0x060031C9 RID: 12745 RVA: 0x0016E838 File Offset: 0x0016D438
		public void Create(XPathNavigator input, XmlNavigatorFilter filter, bool orSelf)
		{
			this._navCurrent = XmlQueryRuntime.SyncToNavigator(this._navCurrent, input);
			this._filter = filter;
			if (input.NodeType == XPathNodeType.Root)
			{
				this._navEnd = null;
			}
			else
			{
				this._navEnd = XmlQueryRuntime.SyncToNavigator(this._navEnd, input);
				this._navEnd.MoveToNonDescendant();
			}
			this._hasFirst = (orSelf && !this._filter.IsFiltered(this._navCurrent));
		}

		// Token: 0x060031CA RID: 12746 RVA: 0x0016E8AD File Offset: 0x0016D4AD
		public bool MoveNext()
		{
			if (this._hasFirst)
			{
				this._hasFirst = false;
				return true;
			}
			return this._filter.MoveToFollowing(this._navCurrent, this._navEnd);
		}

		// Token: 0x17000D6D RID: 3437
		// (get) Token: 0x060031CB RID: 12747 RVA: 0x0016E8D7 File Offset: 0x0016D4D7
		public XPathNavigator Current
		{
			get
			{
				return this._navCurrent;
			}
		}

		// Token: 0x04001C47 RID: 7239
		private XmlNavigatorFilter _filter;

		// Token: 0x04001C48 RID: 7240
		private XPathNavigator _navCurrent;

		// Token: 0x04001C49 RID: 7241
		private XPathNavigator _navEnd;

		// Token: 0x04001C4A RID: 7242
		private bool _hasFirst;
	}
}
