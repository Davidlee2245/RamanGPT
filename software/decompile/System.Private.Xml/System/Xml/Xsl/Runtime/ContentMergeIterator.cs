using System;
using System.ComponentModel;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004CE RID: 1230
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct ContentMergeIterator
	{
		// Token: 0x06003167 RID: 12647 RVA: 0x0016D4B1 File Offset: 0x0016C0B1
		public void Create(XmlNavigatorFilter filter)
		{
			this._filter = filter;
			this._navStack.Reset();
			this._state = ContentMergeIterator.IteratorState.NeedCurrent;
		}

		// Token: 0x06003168 RID: 12648 RVA: 0x0016D4CC File Offset: 0x0016C0CC
		public IteratorResult MoveNext(XPathNavigator input)
		{
			return this.MoveNext(input, true);
		}

		// Token: 0x06003169 RID: 12649 RVA: 0x0016D4D8 File Offset: 0x0016C0D8
		internal IteratorResult MoveNext(XPathNavigator input, bool isContent)
		{
			switch (this._state)
			{
			case ContentMergeIterator.IteratorState.NeedCurrent:
				if (input == null)
				{
					return IteratorResult.NoMoreNodes;
				}
				this._navCurrent = XmlQueryRuntime.SyncToNavigator(this._navCurrent, input);
				if (isContent ? this._filter.MoveToContent(this._navCurrent) : this._filter.MoveToFollowingSibling(this._navCurrent))
				{
					this._state = ContentMergeIterator.IteratorState.HaveCurrentNeedNext;
				}
				return IteratorResult.NeedInputNode;
			case ContentMergeIterator.IteratorState.HaveCurrentNeedNext:
				if (input == null)
				{
					this._state = ContentMergeIterator.IteratorState.HaveCurrentNoNext;
					return IteratorResult.HaveCurrentNode;
				}
				this._navNext = XmlQueryRuntime.SyncToNavigator(this._navNext, input);
				if (isContent ? this._filter.MoveToContent(this._navNext) : this._filter.MoveToFollowingSibling(this._navNext))
				{
					this._state = ContentMergeIterator.IteratorState.HaveCurrentHaveNext;
					return this.DocOrderMerge();
				}
				return IteratorResult.NeedInputNode;
			case ContentMergeIterator.IteratorState.HaveCurrentNoNext:
			case ContentMergeIterator.IteratorState.HaveCurrentHaveNext:
				if (isContent ? (!this._filter.MoveToNextContent(this._navCurrent)) : (!this._filter.MoveToFollowingSibling(this._navCurrent)))
				{
					if (this._navStack.IsEmpty)
					{
						if (this._state == ContentMergeIterator.IteratorState.HaveCurrentNoNext)
						{
							return IteratorResult.NoMoreNodes;
						}
						this._navCurrent = XmlQueryRuntime.SyncToNavigator(this._navCurrent, this._navNext);
						this._state = ContentMergeIterator.IteratorState.HaveCurrentNeedNext;
						return IteratorResult.NeedInputNode;
					}
					else
					{
						this._navCurrent = this._navStack.Pop();
					}
				}
				if (this._state == ContentMergeIterator.IteratorState.HaveCurrentNoNext)
				{
					return IteratorResult.HaveCurrentNode;
				}
				return this.DocOrderMerge();
			default:
				return IteratorResult.NoMoreNodes;
			}
		}

		// Token: 0x17000D56 RID: 3414
		// (get) Token: 0x0600316A RID: 12650 RVA: 0x0016D632 File Offset: 0x0016C232
		public XPathNavigator Current
		{
			get
			{
				return this._navCurrent;
			}
		}

		// Token: 0x0600316B RID: 12651 RVA: 0x0016D63C File Offset: 0x0016C23C
		private IteratorResult DocOrderMerge()
		{
			XmlNodeOrder xmlNodeOrder = this._navCurrent.ComparePosition(this._navNext);
			if (xmlNodeOrder == XmlNodeOrder.Before || xmlNodeOrder == XmlNodeOrder.Unknown)
			{
				return IteratorResult.HaveCurrentNode;
			}
			if (xmlNodeOrder == XmlNodeOrder.After)
			{
				this._navStack.Push(this._navCurrent);
				this._navCurrent = this._navNext;
				this._navNext = null;
			}
			this._state = ContentMergeIterator.IteratorState.HaveCurrentNeedNext;
			return IteratorResult.NeedInputNode;
		}

		// Token: 0x04001BCB RID: 7115
		private XmlNavigatorFilter _filter;

		// Token: 0x04001BCC RID: 7116
		private XPathNavigator _navCurrent;

		// Token: 0x04001BCD RID: 7117
		private XPathNavigator _navNext;

		// Token: 0x04001BCE RID: 7118
		private XmlNavigatorStack _navStack;

		// Token: 0x04001BCF RID: 7119
		private ContentMergeIterator.IteratorState _state;

		// Token: 0x020004CF RID: 1231
		private enum IteratorState
		{
			// Token: 0x04001BD1 RID: 7121
			NeedCurrent,
			// Token: 0x04001BD2 RID: 7122
			HaveCurrentNeedNext,
			// Token: 0x04001BD3 RID: 7123
			HaveCurrentNoNext,
			// Token: 0x04001BD4 RID: 7124
			HaveCurrentHaveNext
		}
	}
}
