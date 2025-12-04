using System;
using System.ComponentModel;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004F4 RID: 1268
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct XPathPrecedingMergeIterator
	{
		// Token: 0x060031EB RID: 12779 RVA: 0x0016EEFB File Offset: 0x0016DAFB
		public void Create(XmlNavigatorFilter filter)
		{
			this._filter = filter;
			this._state = XPathPrecedingMergeIterator.IteratorState.NeedCandidateCurrent;
		}

		// Token: 0x060031EC RID: 12780 RVA: 0x0016EF0C File Offset: 0x0016DB0C
		public IteratorResult MoveNext(XPathNavigator input)
		{
			XPathPrecedingMergeIterator.IteratorState state = this._state;
			if (state != XPathPrecedingMergeIterator.IteratorState.NeedCandidateCurrent)
			{
				if (state == XPathPrecedingMergeIterator.IteratorState.HaveCandidateCurrent)
				{
					if (input == null)
					{
						this._state = XPathPrecedingMergeIterator.IteratorState.HaveCurrentNoNext;
					}
					else
					{
						if (this._navCurrent.ComparePosition(input) != XmlNodeOrder.Unknown)
						{
							this._navCurrent = XmlQueryRuntime.SyncToNavigator(this._navCurrent, input);
							return IteratorResult.NeedInputNode;
						}
						this._navNext = XmlQueryRuntime.SyncToNavigator(this._navNext, input);
						this._state = XPathPrecedingMergeIterator.IteratorState.HaveCurrentHaveNext;
					}
					this.PushAncestors();
				}
				if (!this._navStack.IsEmpty)
				{
					while (!this._filter.MoveToFollowing(this._navCurrent, this._navStack.Peek()))
					{
						this._navCurrent.MoveTo(this._navStack.Pop());
						if (this._navStack.IsEmpty)
						{
							goto IL_CF;
						}
					}
					return IteratorResult.HaveCurrentNode;
				}
				IL_CF:
				if (this._state == XPathPrecedingMergeIterator.IteratorState.HaveCurrentNoNext)
				{
					this._state = XPathPrecedingMergeIterator.IteratorState.NeedCandidateCurrent;
					return IteratorResult.NoMoreNodes;
				}
				this._navCurrent = XmlQueryRuntime.SyncToNavigator(this._navCurrent, this._navNext);
				this._state = XPathPrecedingMergeIterator.IteratorState.HaveCandidateCurrent;
				return IteratorResult.HaveCurrentNode;
			}
			else
			{
				if (input == null)
				{
					return IteratorResult.NoMoreNodes;
				}
				this._navCurrent = XmlQueryRuntime.SyncToNavigator(this._navCurrent, input);
				this._state = XPathPrecedingMergeIterator.IteratorState.HaveCandidateCurrent;
				return IteratorResult.NeedInputNode;
			}
		}

		// Token: 0x17000D77 RID: 3447
		// (get) Token: 0x060031ED RID: 12781 RVA: 0x0016F019 File Offset: 0x0016DC19
		public XPathNavigator Current
		{
			get
			{
				return this._navCurrent;
			}
		}

		// Token: 0x060031EE RID: 12782 RVA: 0x0016F021 File Offset: 0x0016DC21
		private void PushAncestors()
		{
			this._navStack.Reset();
			do
			{
				this._navStack.Push(this._navCurrent.Clone());
			}
			while (this._navCurrent.MoveToParent());
			this._navStack.Pop();
		}

		// Token: 0x04001C70 RID: 7280
		private XmlNavigatorFilter _filter;

		// Token: 0x04001C71 RID: 7281
		private XPathPrecedingMergeIterator.IteratorState _state;

		// Token: 0x04001C72 RID: 7282
		private XPathNavigator _navCurrent;

		// Token: 0x04001C73 RID: 7283
		private XPathNavigator _navNext;

		// Token: 0x04001C74 RID: 7284
		private XmlNavigatorStack _navStack;

		// Token: 0x020004F5 RID: 1269
		private enum IteratorState
		{
			// Token: 0x04001C76 RID: 7286
			NeedCandidateCurrent,
			// Token: 0x04001C77 RID: 7287
			HaveCandidateCurrent,
			// Token: 0x04001C78 RID: 7288
			HaveCurrentHaveNext,
			// Token: 0x04001C79 RID: 7289
			HaveCurrentNoNext
		}
	}
}
