using System;

namespace System.Xml.Xsl
{
	// Token: 0x020003EB RID: 1003
	internal struct Int32Pair
	{
		// Token: 0x06002962 RID: 10594 RVA: 0x001413F9 File Offset: 0x0013FFF9
		public Int32Pair(int left, int right)
		{
			this._left = left;
			this._right = right;
		}

		// Token: 0x17000C01 RID: 3073
		// (get) Token: 0x06002963 RID: 10595 RVA: 0x00141409 File Offset: 0x00140009
		public int Left
		{
			get
			{
				return this._left;
			}
		}

		// Token: 0x17000C02 RID: 3074
		// (get) Token: 0x06002964 RID: 10596 RVA: 0x00141411 File Offset: 0x00140011
		public int Right
		{
			get
			{
				return this._right;
			}
		}

		// Token: 0x06002965 RID: 10597 RVA: 0x0014141C File Offset: 0x0014001C
		public override bool Equals(object other)
		{
			if (other is Int32Pair)
			{
				Int32Pair int32Pair = (Int32Pair)other;
				return this._left == int32Pair._left && this._right == int32Pair._right;
			}
			return false;
		}

		// Token: 0x06002966 RID: 10598 RVA: 0x00141458 File Offset: 0x00140058
		public override int GetHashCode()
		{
			return this._left.GetHashCode() ^ this._right.GetHashCode();
		}

		// Token: 0x0400169E RID: 5790
		private readonly int _left;

		// Token: 0x0400169F RID: 5791
		private readonly int _right;
	}
}
