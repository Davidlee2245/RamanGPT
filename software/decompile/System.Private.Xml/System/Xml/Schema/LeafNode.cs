using System;

namespace System.Xml.Schema
{
	// Token: 0x020002C7 RID: 711
	internal class LeafNode : SyntaxTreeNode
	{
		// Token: 0x06001DE9 RID: 7657 RVA: 0x00109438 File Offset: 0x00108038
		public LeafNode(int pos)
		{
			this._pos = pos;
		}

		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x06001DEA RID: 7658 RVA: 0x00109447 File Offset: 0x00108047
		// (set) Token: 0x06001DEB RID: 7659 RVA: 0x0010944F File Offset: 0x0010804F
		public int Pos
		{
			get
			{
				return this._pos;
			}
			set
			{
				this._pos = value;
			}
		}

		// Token: 0x06001DEC RID: 7660 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions)
		{
		}

		// Token: 0x06001DED RID: 7661 RVA: 0x00109458 File Offset: 0x00108058
		public override void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos)
		{
			firstpos.Set(this._pos);
			lastpos.Set(this._pos);
		}

		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x06001DEE RID: 7662 RVA: 0x00070238 File Offset: 0x0006EE38
		public override bool IsNullable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000FF6 RID: 4086
		private int _pos;
	}
}
