using System;

namespace System.Xml.Schema
{
	// Token: 0x020002D0 RID: 720
	internal sealed class LeafRangeNode : LeafNode
	{
		// Token: 0x06001E0E RID: 7694 RVA: 0x0010995B File Offset: 0x0010855B
		public LeafRangeNode(decimal min, decimal max) : this(-1, min, max)
		{
		}

		// Token: 0x06001E0F RID: 7695 RVA: 0x00109966 File Offset: 0x00108566
		public LeafRangeNode(int pos, decimal min, decimal max) : base(pos)
		{
			this._min = min;
			this._max = max;
		}

		// Token: 0x1700091C RID: 2332
		// (get) Token: 0x06001E10 RID: 7696 RVA: 0x0010997D File Offset: 0x0010857D
		public decimal Max
		{
			get
			{
				return this._max;
			}
		}

		// Token: 0x1700091D RID: 2333
		// (get) Token: 0x06001E11 RID: 7697 RVA: 0x00109985 File Offset: 0x00108585
		public decimal Min
		{
			get
			{
				return this._min;
			}
		}

		// Token: 0x1700091E RID: 2334
		// (get) Token: 0x06001E12 RID: 7698 RVA: 0x0010998D File Offset: 0x0010858D
		// (set) Token: 0x06001E13 RID: 7699 RVA: 0x00109995 File Offset: 0x00108595
		public BitSet NextIteration
		{
			get
			{
				return this._nextIteration;
			}
			set
			{
				this._nextIteration = value;
			}
		}

		// Token: 0x1700091F RID: 2335
		// (get) Token: 0x06001E14 RID: 7700 RVA: 0x0007108E File Offset: 0x0006FC8E
		public override bool IsRangeNode
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001E15 RID: 7701 RVA: 0x0010999E File Offset: 0x0010859E
		public override void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions)
		{
			if (parent.LeftChild.IsNullable)
			{
				this._min = 0m;
			}
		}

		// Token: 0x04001000 RID: 4096
		private decimal _min;

		// Token: 0x04001001 RID: 4097
		private readonly decimal _max;

		// Token: 0x04001002 RID: 4098
		private BitSet _nextIteration;
	}
}
