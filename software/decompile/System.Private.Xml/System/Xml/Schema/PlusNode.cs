using System;

namespace System.Xml.Schema
{
	// Token: 0x020002CD RID: 717
	internal sealed class PlusNode : InteriorNode
	{
		// Token: 0x06001E05 RID: 7685 RVA: 0x00109904 File Offset: 0x00108504
		public override void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos)
		{
			base.LeftChild.ConstructPos(firstpos, lastpos, followpos);
			for (int num = lastpos.NextSet(-1); num != -1; num = lastpos.NextSet(num))
			{
				followpos[num].Or(firstpos);
			}
		}

		// Token: 0x17000919 RID: 2329
		// (get) Token: 0x06001E06 RID: 7686 RVA: 0x0010993E File Offset: 0x0010853E
		public override bool IsNullable
		{
			get
			{
				return base.LeftChild.IsNullable;
			}
		}
	}
}
