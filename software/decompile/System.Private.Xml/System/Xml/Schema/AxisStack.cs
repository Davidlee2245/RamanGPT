using System;
using System.Collections;

namespace System.Xml.Schema
{
	// Token: 0x020002AE RID: 686
	internal class AxisStack
	{
		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x06001CEC RID: 7404 RVA: 0x00101AC9 File Offset: 0x001006C9
		internal ForwardAxis Subtree
		{
			get
			{
				return this._subtree;
			}
		}

		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x06001CED RID: 7405 RVA: 0x00101AD1 File Offset: 0x001006D1
		internal int Length
		{
			get
			{
				return this._stack.Count;
			}
		}

		// Token: 0x06001CEE RID: 7406 RVA: 0x00101ADE File Offset: 0x001006DE
		public AxisStack(ForwardAxis faxis, ActiveAxis parent)
		{
			this._subtree = faxis;
			this._stack = new ArrayList();
			this._parent = parent;
			if (!faxis.IsDss)
			{
				this.Push(1);
			}
		}

		// Token: 0x06001CEF RID: 7407 RVA: 0x00101B10 File Offset: 0x00100710
		internal void Push(int depth)
		{
			AxisElement value = new AxisElement(this._subtree.RootNode, depth);
			this._stack.Add(value);
		}

		// Token: 0x06001CF0 RID: 7408 RVA: 0x00101B3C File Offset: 0x0010073C
		internal void Pop()
		{
			this._stack.RemoveAt(this.Length - 1);
		}

		// Token: 0x06001CF1 RID: 7409 RVA: 0x00101B51 File Offset: 0x00100751
		internal static bool Equal(string thisname, string thisURN, string name, string URN)
		{
			if (thisURN == null)
			{
				if (URN != null && URN.Length != 0)
				{
					return false;
				}
			}
			else if (thisURN.Length != 0 && thisURN != URN)
			{
				return false;
			}
			return thisname.Length == 0 || !(thisname != name);
		}

		// Token: 0x06001CF2 RID: 7410 RVA: 0x00101B8C File Offset: 0x0010078C
		internal void MoveToParent(string name, string URN, int depth)
		{
			if (this._subtree.IsSelfAxis)
			{
				return;
			}
			for (int i = 0; i < this._stack.Count; i++)
			{
				((AxisElement)this._stack[i]).MoveToParent(depth, this._subtree);
			}
			if (this._subtree.IsDss && AxisStack.Equal(this._subtree.RootNode.Name, this._subtree.RootNode.Urn, name, URN))
			{
				this.Pop();
			}
		}

		// Token: 0x06001CF3 RID: 7411 RVA: 0x00101C18 File Offset: 0x00100818
		internal bool MoveToChild(string name, string URN, int depth)
		{
			bool result = false;
			if (this._subtree.IsDss && AxisStack.Equal(this._subtree.RootNode.Name, this._subtree.RootNode.Urn, name, URN))
			{
				this.Push(-1);
			}
			for (int i = 0; i < this._stack.Count; i++)
			{
				if (((AxisElement)this._stack[i]).MoveToChild(name, URN, depth, this._subtree))
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06001CF4 RID: 7412 RVA: 0x00101CA0 File Offset: 0x001008A0
		internal bool MoveToAttribute(string name, string URN, int depth)
		{
			if (!this._subtree.IsAttribute)
			{
				return false;
			}
			if (!AxisStack.Equal(this._subtree.TopNode.Name, this._subtree.TopNode.Urn, name, URN))
			{
				return false;
			}
			bool result = false;
			if (this._subtree.TopNode.Input == null)
			{
				return this._subtree.IsDss || depth == 1;
			}
			for (int i = 0; i < this._stack.Count; i++)
			{
				AxisElement axisElement = (AxisElement)this._stack[i];
				if (axisElement.isMatch && axisElement.CurNode == this._subtree.TopNode.Input)
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x04000F8D RID: 3981
		private readonly ArrayList _stack;

		// Token: 0x04000F8E RID: 3982
		private readonly ForwardAxis _subtree;

		// Token: 0x04000F8F RID: 3983
		private readonly ActiveAxis _parent;
	}
}
