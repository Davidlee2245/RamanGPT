using System;

namespace System.Xml.Schema
{
	// Token: 0x020002CE RID: 718
	internal sealed class QmarkNode : InteriorNode
	{
		// Token: 0x06001E08 RID: 7688 RVA: 0x0010994B File Offset: 0x0010854B
		public override void ConstructPos(BitSet firstpos, BitSet lastpos, BitSet[] followpos)
		{
			base.LeftChild.ConstructPos(firstpos, lastpos, followpos);
		}

		// Token: 0x1700091A RID: 2330
		// (get) Token: 0x06001E09 RID: 7689 RVA: 0x0007108E File Offset: 0x0006FC8E
		public override bool IsNullable
		{
			get
			{
				return true;
			}
		}
	}
}
