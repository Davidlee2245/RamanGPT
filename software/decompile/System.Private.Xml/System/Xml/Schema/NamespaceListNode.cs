using System;
using System.Collections;

namespace System.Xml.Schema
{
	// Token: 0x020002C8 RID: 712
	internal class NamespaceListNode : SyntaxTreeNode
	{
		// Token: 0x06001DEF RID: 7663 RVA: 0x00109472 File Offset: 0x00108072
		public NamespaceListNode(NamespaceList namespaceList, object particle)
		{
			this.namespaceList = namespaceList;
			this.particle = particle;
		}

		// Token: 0x06001DF0 RID: 7664 RVA: 0x00109488 File Offset: 0x00108088
		public virtual ICollection GetResolvedSymbols(SymbolsDictionary symbols)
		{
			return symbols.GetNamespaceListSymbols(this.namespaceList);
		}

		// Token: 0x06001DF1 RID: 7665 RVA: 0x00109498 File Offset: 0x00108098
		public override void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions)
		{
			SyntaxTreeNode syntaxTreeNode = null;
			foreach (object obj in this.GetResolvedSymbols(symbols))
			{
				int symbol = (int)obj;
				if (symbols.GetParticle(symbol) != this.particle)
				{
					symbols.IsUpaEnforced = false;
				}
				LeafNode leafNode = new LeafNode(positions.Add(symbol, this.particle));
				if (syntaxTreeNode == null)
				{
					syntaxTreeNode = leafNode;
				}
				else
				{
					syntaxTreeNode = new ChoiceNode
					{
						LeftChild = syntaxTreeNode,
						RightChild = leafNode
					};
				}
			}
			if (parent.LeftChild == this)
			{
				parent.LeftChild = syntaxTreeNode;
				return;
			}
			parent.RightChild = syntaxTreeNode;
		}

		// Token: 0x06001DF2 RID: 7666 RVA: 0x00074700 File Offset: 0x00073300
		public override void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x17000914 RID: 2324
		// (get) Token: 0x06001DF3 RID: 7667 RVA: 0x00074700 File Offset: 0x00073300
		public override bool IsNullable
		{
			get
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x04000FF7 RID: 4087
		protected NamespaceList namespaceList;

		// Token: 0x04000FF8 RID: 4088
		protected object particle;
	}
}
