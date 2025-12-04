using System;
using System.ComponentModel;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004E1 RID: 1249
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct DifferenceIterator
	{
		// Token: 0x060031B3 RID: 12723 RVA: 0x0016E423 File Offset: 0x0016D023
		public void Create(XmlQueryRuntime runtime)
		{
			this._runtime = runtime;
			this._state = DifferenceIterator.IteratorState.InitLeft;
		}

		// Token: 0x060031B4 RID: 12724 RVA: 0x0016E434 File Offset: 0x0016D034
		public SetIteratorResult MoveNext(XPathNavigator nestedNavigator)
		{
			switch (this._state)
			{
			case DifferenceIterator.IteratorState.InitLeft:
				this._navLeft = nestedNavigator;
				this._state = DifferenceIterator.IteratorState.NeedRight;
				return SetIteratorResult.InitRightIterator;
			case DifferenceIterator.IteratorState.NeedLeft:
				this._navLeft = nestedNavigator;
				break;
			case DifferenceIterator.IteratorState.NeedRight:
				this._navRight = nestedNavigator;
				break;
			case DifferenceIterator.IteratorState.NeedLeftAndRight:
				this._navLeft = nestedNavigator;
				this._state = DifferenceIterator.IteratorState.NeedRight;
				return SetIteratorResult.NeedRightNode;
			case DifferenceIterator.IteratorState.HaveCurrent:
				this._state = DifferenceIterator.IteratorState.NeedLeft;
				return SetIteratorResult.NeedLeftNode;
			}
			if (this._navLeft == null)
			{
				return SetIteratorResult.NoMoreNodes;
			}
			if (this._navRight != null)
			{
				int num = this._runtime.ComparePosition(this._navLeft, this._navRight);
				if (num == 0)
				{
					this._state = DifferenceIterator.IteratorState.NeedLeftAndRight;
					return SetIteratorResult.NeedLeftNode;
				}
				if (num > 0)
				{
					this._state = DifferenceIterator.IteratorState.NeedRight;
					return SetIteratorResult.NeedRightNode;
				}
			}
			this._state = DifferenceIterator.IteratorState.HaveCurrent;
			return SetIteratorResult.HaveCurrentNode;
		}

		// Token: 0x17000D66 RID: 3430
		// (get) Token: 0x060031B5 RID: 12725 RVA: 0x0016E4EA File Offset: 0x0016D0EA
		public XPathNavigator Current
		{
			get
			{
				return this._navLeft;
			}
		}

		// Token: 0x04001C2C RID: 7212
		private XmlQueryRuntime _runtime;

		// Token: 0x04001C2D RID: 7213
		private XPathNavigator _navLeft;

		// Token: 0x04001C2E RID: 7214
		private XPathNavigator _navRight;

		// Token: 0x04001C2F RID: 7215
		private DifferenceIterator.IteratorState _state;

		// Token: 0x020004E2 RID: 1250
		private enum IteratorState
		{
			// Token: 0x04001C31 RID: 7217
			InitLeft,
			// Token: 0x04001C32 RID: 7218
			NeedLeft,
			// Token: 0x04001C33 RID: 7219
			NeedRight,
			// Token: 0x04001C34 RID: 7220
			NeedLeftAndRight,
			// Token: 0x04001C35 RID: 7221
			HaveCurrent
		}
	}
}
