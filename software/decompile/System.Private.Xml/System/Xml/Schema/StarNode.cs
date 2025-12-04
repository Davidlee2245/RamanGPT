using System;

namespace System.Xml.Schema
{
	// Token: 0x020002CF RID: 719
	internal sealed class StarNode : InteriorNode
	{
		// Token: 0x06001E0B RID: 7691 RVA: 0x00109904 File Offset: 0x00108504
		public override void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos)
		{
			base.LeftChild.ConstructPos(firstpos, lastpos, followpos);
			for (int num = lastpos.NextSet(-1); num != -1; num = lastpos.NextSet(num))
			{
				followpos[num].Or(firstpos);
			}
		}

		// Token: 0x1700091B RID: 2331
		// (get) Token: 0x06001E0C RID: 7692 RVA: 0x0007108E File Offset: 0x0006FC8E
		public override bool IsNullable
		{
			get
			{
				return true;
			}
		}
	}
}
