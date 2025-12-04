using System;

namespace System.Xml.Schema
{
	// Token: 0x020002AD RID: 685
	internal class AxisElement
	{
		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x06001CE7 RID: 7399 RVA: 0x00101915 File Offset: 0x00100515
		internal DoubleLinkAxis CurNode
		{
			get
			{
				return this.curNode;
			}
		}

		// Token: 0x06001CE8 RID: 7400 RVA: 0x00101920 File Offset: 0x00100520
		internal AxisElement(DoubleLinkAxis node, int depth)
		{
			this.curNode = node;
			this.curDepth = depth;
			this.rootDepth = depth;
			this.isMatch = false;
		}

		// Token: 0x06001CE9 RID: 7401 RVA: 0x00101954 File Offset: 0x00100554
		internal void SetDepth(int depth)
		{
			this.curDepth = depth;
			this.rootDepth = depth;
		}

		// Token: 0x06001CEA RID: 7402 RVA: 0x00101974 File Offset: 0x00100574
		internal void MoveToParent(int depth, ForwardAxis parent)
		{
			if (depth != this.curDepth - 1)
			{
				if (depth == this.curDepth && this.isMatch)
				{
					this.isMatch = false;
				}
				return;
			}
			if (this.curNode.Input == parent.RootNode && parent.IsDss)
			{
				this.curNode = parent.RootNode;
				this.rootDepth = (this.curDepth = -1);
				return;
			}
			if (this.curNode.Input != null)
			{
				this.curNode = (DoubleLinkAxis)this.curNode.Input;
				this.curDepth--;
				return;
			}
		}

		// Token: 0x06001CEB RID: 7403 RVA: 0x00101A10 File Offset: 0x00100610
		internal bool MoveToChild(string name, string URN, int depth, ForwardAxis parent)
		{
			if (Asttree.IsAttribute(this.curNode))
			{
				return false;
			}
			if (this.isMatch)
			{
				this.isMatch = false;
			}
			if (!AxisStack.Equal(this.curNode.Name, this.curNode.Urn, name, URN))
			{
				return false;
			}
			if (this.curDepth == -1)
			{
				this.SetDepth(depth);
			}
			else if (depth > this.curDepth)
			{
				return false;
			}
			if (this.curNode == parent.TopNode)
			{
				this.isMatch = true;
				return true;
			}
			DoubleLinkAxis ast = (DoubleLinkAxis)this.curNode.Next;
			if (Asttree.IsAttribute(ast))
			{
				this.isMatch = true;
				return false;
			}
			this.curNode = ast;
			this.curDepth++;
			return false;
		}

		// Token: 0x04000F89 RID: 3977
		internal DoubleLinkAxis curNode;

		// Token: 0x04000F8A RID: 3978
		internal int rootDepth;

		// Token: 0x04000F8B RID: 3979
		internal int curDepth;

		// Token: 0x04000F8C RID: 3980
		internal bool isMatch;
	}
}
