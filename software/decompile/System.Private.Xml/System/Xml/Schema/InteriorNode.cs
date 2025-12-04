using System;
using System.Collections.Generic;

namespace System.Xml.Schema
{
	// Token: 0x020002C9 RID: 713
	internal abstract class InteriorNode : SyntaxTreeNode
	{
		// Token: 0x17000915 RID: 2325
		// (get) Token: 0x06001DF4 RID: 7668 RVA: 0x00109554 File Offset: 0x00108154
		// (set) Token: 0x06001DF5 RID: 7669 RVA: 0x0010955C File Offset: 0x0010815C
		public SyntaxTreeNode LeftChild
		{
			get
			{
				return this._leftChild;
			}
			set
			{
				this._leftChild = value;
			}
		}

		// Token: 0x17000916 RID: 2326
		// (get) Token: 0x06001DF6 RID: 7670 RVA: 0x00109565 File Offset: 0x00108165
		// (set) Token: 0x06001DF7 RID: 7671 RVA: 0x0010956D File Offset: 0x0010816D
		public SyntaxTreeNode RightChild
		{
			get
			{
				return this._rightChild;
			}
			set
			{
				this._rightChild = value;
			}
		}

		// Token: 0x06001DF8 RID: 7672 RVA: 0x00109578 File Offset: 0x00108178
		protected void ExpandTreeNoRecursive(InteriorNode parent, SymbolsDictionary symbols, Positions positions)
		{
			Stack<InteriorNode> stack = new Stack<InteriorNode>();
			InteriorNode interiorNode = this;
			while (interiorNode._leftChild is ChoiceNode || interiorNode._leftChild is SequenceNode)
			{
				stack.Push(interiorNode);
				interiorNode = (InteriorNode)interiorNode._leftChild;
			}
			interiorNode._leftChild.ExpandTree(interiorNode, symbols, positions);
			for (;;)
			{
				if (interiorNode._rightChild != null)
				{
					interiorNode._rightChild.ExpandTree(interiorNode, symbols, positions);
				}
				if (stack.Count == 0)
				{
					break;
				}
				interiorNode = stack.Pop();
			}
		}

		// Token: 0x06001DF9 RID: 7673 RVA: 0x001095F1 File Offset: 0x001081F1
		public override void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions)
		{
			this._leftChild.ExpandTree(this, symbols, positions);
			if (this._rightChild != null)
			{
				this._rightChild.ExpandTree(this, symbols, positions);
			}
		}

		// Token: 0x04000FF9 RID: 4089
		private SyntaxTreeNode _leftChild;

		// Token: 0x04000FFA RID: 4090
		private SyntaxTreeNode _rightChild;
	}
}
