using System;
using System.ComponentModel;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004DD RID: 1245
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct UnionIterator
	{
		// Token: 0x060031AC RID: 12716 RVA: 0x0016E221 File Offset: 0x0016CE21
		public void Create(XmlQueryRuntime runtime)
		{
			this._runtime = runtime;
			this._state = UnionIterator.IteratorState.InitLeft;
		}

		// Token: 0x060031AD RID: 12717 RVA: 0x0016E234 File Offset: 0x0016CE34
		public SetIteratorResult MoveNext(XPathNavigator nestedNavigator)
		{
			switch (this._state)
			{
			case UnionIterator.IteratorState.InitLeft:
				this._navOther = nestedNavigator;
				this._state = UnionIterator.IteratorState.NeedRight;
				return SetIteratorResult.InitRightIterator;
			case UnionIterator.IteratorState.NeedLeft:
				this._navCurr = nestedNavigator;
				this._state = UnionIterator.IteratorState.LeftIsCurrent;
				break;
			case UnionIterator.IteratorState.NeedRight:
				this._navCurr = nestedNavigator;
				this._state = UnionIterator.IteratorState.RightIsCurrent;
				break;
			case UnionIterator.IteratorState.LeftIsCurrent:
				this._state = UnionIterator.IteratorState.NeedLeft;
				return SetIteratorResult.NeedLeftNode;
			case UnionIterator.IteratorState.RightIsCurrent:
				this._state = UnionIterator.IteratorState.NeedRight;
				return SetIteratorResult.NeedRightNode;
			}
			if (this._navCurr == null)
			{
				if (this._navOther == null)
				{
					return SetIteratorResult.NoMoreNodes;
				}
				this.Swap();
			}
			else if (this._navOther != null)
			{
				int num = this._runtime.ComparePosition(this._navOther, this._navCurr);
				if (num == 0)
				{
					if (this._state == UnionIterator.IteratorState.LeftIsCurrent)
					{
						this._state = UnionIterator.IteratorState.NeedLeft;
						return SetIteratorResult.NeedLeftNode;
					}
					this._state = UnionIterator.IteratorState.NeedRight;
					return SetIteratorResult.NeedRightNode;
				}
				else if (num < 0)
				{
					this.Swap();
				}
			}
			return SetIteratorResult.HaveCurrentNode;
		}

		// Token: 0x17000D64 RID: 3428
		// (get) Token: 0x060031AE RID: 12718 RVA: 0x0016E309 File Offset: 0x0016CF09
		public XPathNavigator Current
		{
			get
			{
				return this._navCurr;
			}
		}

		// Token: 0x060031AF RID: 12719 RVA: 0x0016E314 File Offset: 0x0016CF14
		private void Swap()
		{
			XPathNavigator navCurr = this._navCurr;
			this._navCurr = this._navOther;
			this._navOther = navCurr;
			if (this._state == UnionIterator.IteratorState.LeftIsCurrent)
			{
				this._state = UnionIterator.IteratorState.RightIsCurrent;
				return;
			}
			this._state = UnionIterator.IteratorState.LeftIsCurrent;
		}

		// Token: 0x04001C18 RID: 7192
		private XmlQueryRuntime _runtime;

		// Token: 0x04001C19 RID: 7193
		private XPathNavigator _navCurr;

		// Token: 0x04001C1A RID: 7194
		private XPathNavigator _navOther;

		// Token: 0x04001C1B RID: 7195
		private UnionIterator.IteratorState _state;

		// Token: 0x020004DE RID: 1246
		private enum IteratorState
		{
			// Token: 0x04001C1D RID: 7197
			InitLeft,
			// Token: 0x04001C1E RID: 7198
			NeedLeft,
			// Token: 0x04001C1F RID: 7199
			NeedRight,
			// Token: 0x04001C20 RID: 7200
			LeftIsCurrent,
			// Token: 0x04001C21 RID: 7201
			RightIsCurrent
		}
	}
}
