using System;
using System.ComponentModel;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004DF RID: 1247
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct IntersectIterator
	{
		// Token: 0x060031B0 RID: 12720 RVA: 0x0016E353 File Offset: 0x0016CF53
		public void Create(XmlQueryRuntime runtime)
		{
			this._runtime = runtime;
			this._state = IntersectIterator.IteratorState.InitLeft;
		}

		// Token: 0x060031B1 RID: 12721 RVA: 0x0016E364 File Offset: 0x0016CF64
		public SetIteratorResult MoveNext(XPathNavigator nestedNavigator)
		{
			switch (this._state)
			{
			case IntersectIterator.IteratorState.InitLeft:
				this._navLeft = nestedNavigator;
				this._state = IntersectIterator.IteratorState.NeedRight;
				return SetIteratorResult.InitRightIterator;
			case IntersectIterator.IteratorState.NeedLeft:
				this._navLeft = nestedNavigator;
				break;
			case IntersectIterator.IteratorState.NeedRight:
				this._navRight = nestedNavigator;
				break;
			case IntersectIterator.IteratorState.NeedLeftAndRight:
				this._navLeft = nestedNavigator;
				this._state = IntersectIterator.IteratorState.NeedRight;
				return SetIteratorResult.NeedRightNode;
			case IntersectIterator.IteratorState.HaveCurrent:
				this._state = IntersectIterator.IteratorState.NeedLeftAndRight;
				return SetIteratorResult.NeedLeftNode;
			}
			if (this._navLeft == null || this._navRight == null)
			{
				return SetIteratorResult.NoMoreNodes;
			}
			int num = this._runtime.ComparePosition(this._navLeft, this._navRight);
			if (num < 0)
			{
				this._state = IntersectIterator.IteratorState.NeedLeft;
				return SetIteratorResult.NeedLeftNode;
			}
			if (num > 0)
			{
				this._state = IntersectIterator.IteratorState.NeedRight;
				return SetIteratorResult.NeedRightNode;
			}
			this._state = IntersectIterator.IteratorState.HaveCurrent;
			return SetIteratorResult.HaveCurrentNode;
		}

		// Token: 0x17000D65 RID: 3429
		// (get) Token: 0x060031B2 RID: 12722 RVA: 0x0016E41B File Offset: 0x0016D01B
		public XPathNavigator Current
		{
			get
			{
				return this._navLeft;
			}
		}

		// Token: 0x04001C22 RID: 7202
		private XmlQueryRuntime _runtime;

		// Token: 0x04001C23 RID: 7203
		private XPathNavigator _navLeft;

		// Token: 0x04001C24 RID: 7204
		private XPathNavigator _navRight;

		// Token: 0x04001C25 RID: 7205
		private IntersectIterator.IteratorState _state;

		// Token: 0x020004E0 RID: 1248
		private enum IteratorState
		{
			// Token: 0x04001C27 RID: 7207
			InitLeft,
			// Token: 0x04001C28 RID: 7208
			NeedLeft,
			// Token: 0x04001C29 RID: 7209
			NeedRight,
			// Token: 0x04001C2A RID: 7210
			NeedLeftAndRight,
			// Token: 0x04001C2B RID: 7211
			HaveCurrent
		}
	}
}
