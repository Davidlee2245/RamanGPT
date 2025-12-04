using System;
using System.Collections;

namespace System.Xml.Schema
{
	// Token: 0x020002AF RID: 687
	internal class ActiveAxis
	{
		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x06001CF5 RID: 7413 RVA: 0x00101D5A File Offset: 0x0010095A
		public int CurrentDepth
		{
			get
			{
				return this._currentDepth;
			}
		}

		// Token: 0x06001CF6 RID: 7414 RVA: 0x00101D62 File Offset: 0x00100962
		internal void Reactivate()
		{
			this._isActive = true;
			this._currentDepth = -1;
		}

		// Token: 0x06001CF7 RID: 7415 RVA: 0x00101D74 File Offset: 0x00100974
		internal ActiveAxis(Asttree axisTree)
		{
			this._axisTree = axisTree;
			this._currentDepth = -1;
			this._axisStack = new ArrayList(axisTree.SubtreeArray.Count);
			for (int i = 0; i < axisTree.SubtreeArray.Count; i++)
			{
				AxisStack value = new AxisStack((ForwardAxis)axisTree.SubtreeArray[i], this);
				this._axisStack.Add(value);
			}
			this._isActive = true;
		}

		// Token: 0x06001CF8 RID: 7416 RVA: 0x00101DF0 File Offset: 0x001009F0
		public bool MoveToStartElement(string localname, string URN)
		{
			if (!this._isActive)
			{
				return false;
			}
			this._currentDepth++;
			bool result = false;
			for (int i = 0; i < this._axisStack.Count; i++)
			{
				AxisStack axisStack = (AxisStack)this._axisStack[i];
				if (axisStack.Subtree.IsSelfAxis)
				{
					if (axisStack.Subtree.IsDss || this.CurrentDepth == 0)
					{
						result = true;
					}
				}
				else if (this.CurrentDepth != 0 && axisStack.MoveToChild(localname, URN, this._currentDepth))
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06001CF9 RID: 7417 RVA: 0x00101E80 File Offset: 0x00100A80
		public virtual bool EndElement(string localname, string URN)
		{
			if (this._currentDepth == 0)
			{
				this._isActive = false;
				this._currentDepth--;
			}
			if (!this._isActive)
			{
				return false;
			}
			for (int i = 0; i < this._axisStack.Count; i++)
			{
				((AxisStack)this._axisStack[i]).MoveToParent(localname, URN, this._currentDepth);
			}
			this._currentDepth--;
			return false;
		}

		// Token: 0x06001CFA RID: 7418 RVA: 0x00101EF8 File Offset: 0x00100AF8
		public bool MoveToAttribute(string localname, string URN)
		{
			if (!this._isActive)
			{
				return false;
			}
			bool result = false;
			for (int i = 0; i < this._axisStack.Count; i++)
			{
				if (((AxisStack)this._axisStack[i]).MoveToAttribute(localname, URN, this._currentDepth + 1))
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x04000F90 RID: 3984
		private int _currentDepth;

		// Token: 0x04000F91 RID: 3985
		private bool _isActive;

		// Token: 0x04000F92 RID: 3986
		private readonly Asttree _axisTree;

		// Token: 0x04000F93 RID: 3987
		private readonly ArrayList _axisStack;
	}
}
