using System;
using System.ComponentModel;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004EF RID: 1263
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct XPathFollowingMergeIterator
	{
		// Token: 0x060031DC RID: 12764 RVA: 0x0016EBB9 File Offset: 0x0016D7B9
		public void Create(XmlNavigatorFilter filter)
		{
			this._filter = filter;
			this._state = XPathFollowingMergeIterator.IteratorState.NeedCandidateCurrent;
		}

		// Token: 0x060031DD RID: 12765 RVA: 0x0016EBCC File Offset: 0x0016D7CC
		public IteratorResult MoveNext(XPathNavigator input)
		{
			switch (this._state)
			{
			case XPathFollowingMergeIterator.IteratorState.NeedCandidateCurrent:
				break;
			case XPathFollowingMergeIterator.IteratorState.HaveCandidateCurrent:
				if (input == null)
				{
					this._state = XPathFollowingMergeIterator.IteratorState.HaveCurrentNoNext;
					return this.MoveFirst();
				}
				if (!this._navCurrent.IsDescendant(input))
				{
					this._state = XPathFollowingMergeIterator.IteratorState.HaveCurrentNeedNext;
					goto IL_64;
				}
				break;
			case XPathFollowingMergeIterator.IteratorState.HaveCurrentNeedNext:
				goto IL_64;
			default:
				if (!this._filter.MoveToFollowing(this._navCurrent, null))
				{
					return this.MoveFailed();
				}
				return IteratorResult.HaveCurrentNode;
			}
			if (input == null)
			{
				return IteratorResult.NoMoreNodes;
			}
			this._navCurrent = XmlQueryRuntime.SyncToNavigator(this._navCurrent, input);
			this._state = XPathFollowingMergeIterator.IteratorState.HaveCandidateCurrent;
			return IteratorResult.NeedInputNode;
			IL_64:
			if (input == null)
			{
				this._state = XPathFollowingMergeIterator.IteratorState.HaveCurrentNoNext;
				return this.MoveFirst();
			}
			if (this._navCurrent.ComparePosition(input) != XmlNodeOrder.Unknown)
			{
				return IteratorResult.NeedInputNode;
			}
			this._navNext = XmlQueryRuntime.SyncToNavigator(this._navNext, input);
			this._state = XPathFollowingMergeIterator.IteratorState.HaveCurrentHaveNext;
			return this.MoveFirst();
		}

		// Token: 0x17000D73 RID: 3443
		// (get) Token: 0x060031DE RID: 12766 RVA: 0x0016EC9B File Offset: 0x0016D89B
		public XPathNavigator Current
		{
			get
			{
				return this._navCurrent;
			}
		}

		// Token: 0x060031DF RID: 12767 RVA: 0x0016ECA4 File Offset: 0x0016D8A4
		private IteratorResult MoveFailed()
		{
			if (this._state == XPathFollowingMergeIterator.IteratorState.HaveCurrentNoNext)
			{
				this._state = XPathFollowingMergeIterator.IteratorState.NeedCandidateCurrent;
				return IteratorResult.NoMoreNodes;
			}
			this._state = XPathFollowingMergeIterator.IteratorState.HaveCandidateCurrent;
			XPathNavigator navCurrent = this._navCurrent;
			this._navCurrent = this._navNext;
			this._navNext = navCurrent;
			return IteratorResult.NeedInputNode;
		}

		// Token: 0x060031E0 RID: 12768 RVA: 0x0016ECE5 File Offset: 0x0016D8E5
		private IteratorResult MoveFirst()
		{
			if (!XPathFollowingIterator.MoveFirst(this._filter, this._navCurrent))
			{
				return this.MoveFailed();
			}
			return IteratorResult.HaveCurrentNode;
		}

		// Token: 0x04001C5F RID: 7263
		private XmlNavigatorFilter _filter;

		// Token: 0x04001C60 RID: 7264
		private XPathFollowingMergeIterator.IteratorState _state;

		// Token: 0x04001C61 RID: 7265
		private XPathNavigator _navCurrent;

		// Token: 0x04001C62 RID: 7266
		private XPathNavigator _navNext;

		// Token: 0x020004F0 RID: 1264
		private enum IteratorState
		{
			// Token: 0x04001C64 RID: 7268
			NeedCandidateCurrent,
			// Token: 0x04001C65 RID: 7269
			HaveCandidateCurrent,
			// Token: 0x04001C66 RID: 7270
			HaveCurrentNeedNext,
			// Token: 0x04001C67 RID: 7271
			HaveCurrentHaveNext,
			// Token: 0x04001C68 RID: 7272
			HaveCurrentNoNext
		}
	}
}
