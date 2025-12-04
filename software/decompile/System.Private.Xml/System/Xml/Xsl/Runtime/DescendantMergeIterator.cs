using System;
using System.ComponentModel;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004E9 RID: 1257
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct DescendantMergeIterator
	{
		// Token: 0x060031CC RID: 12748 RVA: 0x0016E8DF File Offset: 0x0016D4DF
		public void Create(XmlNavigatorFilter filter, bool orSelf)
		{
			this._filter = filter;
			this._state = DescendantMergeIterator.IteratorState.NoPrevious;
			this._orSelf = orSelf;
		}

		// Token: 0x060031CD RID: 12749 RVA: 0x0016E8F8 File Offset: 0x0016D4F8
		public IteratorResult MoveNext(XPathNavigator input)
		{
			if (this._state != DescendantMergeIterator.IteratorState.NeedDescendant)
			{
				if (input == null)
				{
					return IteratorResult.NoMoreNodes;
				}
				if (this._state != DescendantMergeIterator.IteratorState.NoPrevious && this._navRoot.IsDescendant(input))
				{
					return IteratorResult.NeedInputNode;
				}
				this._navCurrent = XmlQueryRuntime.SyncToNavigator(this._navCurrent, input);
				this._navRoot = XmlQueryRuntime.SyncToNavigator(this._navRoot, input);
				this._navEnd = XmlQueryRuntime.SyncToNavigator(this._navEnd, input);
				this._navEnd.MoveToNonDescendant();
				this._state = DescendantMergeIterator.IteratorState.NeedDescendant;
				if (this._orSelf && !this._filter.IsFiltered(input))
				{
					return IteratorResult.HaveCurrentNode;
				}
			}
			if (this._filter.MoveToFollowing(this._navCurrent, this._navEnd))
			{
				return IteratorResult.HaveCurrentNode;
			}
			this._state = DescendantMergeIterator.IteratorState.NeedCurrent;
			return IteratorResult.NeedInputNode;
		}

		// Token: 0x17000D6E RID: 3438
		// (get) Token: 0x060031CE RID: 12750 RVA: 0x0016E9AF File Offset: 0x0016D5AF
		public XPathNavigator Current
		{
			get
			{
				return this._navCurrent;
			}
		}

		// Token: 0x04001C4B RID: 7243
		private XmlNavigatorFilter _filter;

		// Token: 0x04001C4C RID: 7244
		private XPathNavigator _navCurrent;

		// Token: 0x04001C4D RID: 7245
		private XPathNavigator _navRoot;

		// Token: 0x04001C4E RID: 7246
		private XPathNavigator _navEnd;

		// Token: 0x04001C4F RID: 7247
		private DescendantMergeIterator.IteratorState _state;

		// Token: 0x04001C50 RID: 7248
		private bool _orSelf;

		// Token: 0x020004EA RID: 1258
		private enum IteratorState
		{
			// Token: 0x04001C52 RID: 7250
			NoPrevious,
			// Token: 0x04001C53 RID: 7251
			NeedCurrent,
			// Token: 0x04001C54 RID: 7252
			NeedDescendant
		}
	}
}
