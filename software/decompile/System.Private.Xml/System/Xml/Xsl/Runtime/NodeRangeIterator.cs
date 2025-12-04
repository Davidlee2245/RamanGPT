using System;
using System.ComponentModel;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004F6 RID: 1270
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct NodeRangeIterator
	{
		// Token: 0x060031EF RID: 12783 RVA: 0x0016F060 File Offset: 0x0016DC60
		public void Create(XPathNavigator start, XmlNavigatorFilter filter, XPathNavigator end)
		{
			this._navCurrent = XmlQueryRuntime.SyncToNavigator(this._navCurrent, start);
			this._navEnd = XmlQueryRuntime.SyncToNavigator(this._navEnd, end);
			this._filter = filter;
			if (start.IsSamePosition(end))
			{
				this._state = ((!filter.IsFiltered(start)) ? NodeRangeIterator.IteratorState.HaveCurrentNoNext : NodeRangeIterator.IteratorState.NoNext);
				return;
			}
			this._state = ((!filter.IsFiltered(start)) ? NodeRangeIterator.IteratorState.HaveCurrent : NodeRangeIterator.IteratorState.NeedCurrent);
		}

		// Token: 0x060031F0 RID: 12784 RVA: 0x0016F0C8 File Offset: 0x0016DCC8
		public bool MoveNext()
		{
			switch (this._state)
			{
			case NodeRangeIterator.IteratorState.HaveCurrent:
				this._state = NodeRangeIterator.IteratorState.NeedCurrent;
				return true;
			case NodeRangeIterator.IteratorState.NeedCurrent:
				if (!this._filter.MoveToFollowing(this._navCurrent, this._navEnd))
				{
					if (this._filter.IsFiltered(this._navEnd))
					{
						this._state = NodeRangeIterator.IteratorState.NoNext;
						return false;
					}
					this._navCurrent.MoveTo(this._navEnd);
					this._state = NodeRangeIterator.IteratorState.NoNext;
				}
				return true;
			case NodeRangeIterator.IteratorState.HaveCurrentNoNext:
				this._state = NodeRangeIterator.IteratorState.NoNext;
				return true;
			default:
				return false;
			}
		}

		// Token: 0x17000D78 RID: 3448
		// (get) Token: 0x060031F1 RID: 12785 RVA: 0x0016F153 File Offset: 0x0016DD53
		public XPathNavigator Current
		{
			get
			{
				return this._navCurrent;
			}
		}

		// Token: 0x04001C7A RID: 7290
		private XmlNavigatorFilter _filter;

		// Token: 0x04001C7B RID: 7291
		private XPathNavigator _navCurrent;

		// Token: 0x04001C7C RID: 7292
		private XPathNavigator _navEnd;

		// Token: 0x04001C7D RID: 7293
		private NodeRangeIterator.IteratorState _state;

		// Token: 0x020004F7 RID: 1271
		private enum IteratorState
		{
			// Token: 0x04001C7F RID: 7295
			HaveCurrent,
			// Token: 0x04001C80 RID: 7296
			NeedCurrent,
			// Token: 0x04001C81 RID: 7297
			HaveCurrentNoNext,
			// Token: 0x04001C82 RID: 7298
			NoNext
		}
	}
}
