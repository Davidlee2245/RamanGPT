using System;

namespace System.Xml.Schema
{
	// Token: 0x020002C6 RID: 710
	internal abstract class SyntaxTreeNode
	{
		// Token: 0x06001DE4 RID: 7652
		public abstract void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions);

		// Token: 0x06001DE5 RID: 7653
		public abstract void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos);

		// Token: 0x17000910 RID: 2320
		// (get) Token: 0x06001DE6 RID: 7654
		public abstract bool IsNullable { get; }

		// Token: 0x17000911 RID: 2321
		// (get) Token: 0x06001DE7 RID: 7655 RVA: 0x00070238 File Offset: 0x0006EE38
		public virtual bool IsRangeNode
		{
			get
			{
				return false;
			}
		}
	}
}
