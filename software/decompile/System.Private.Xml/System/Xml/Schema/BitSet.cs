using System;

namespace System.Xml.Schema
{
	// Token: 0x020002B6 RID: 694
	internal sealed class BitSet
	{
		// Token: 0x06001D47 RID: 7495 RVA: 0x00102FE0 File Offset: 0x00101BE0
		private BitSet(int count, uint[] bits)
		{
			this._count = count;
			this._bits = bits;
		}

		// Token: 0x06001D48 RID: 7496 RVA: 0x00102FF6 File Offset: 0x00101BF6
		public BitSet(int count)
		{
			this._count = count;
			this._bits = new uint[this.Subscript(count + 31)];
		}

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x06001D49 RID: 7497 RVA: 0x0010301A File Offset: 0x00101C1A
		public int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x170008F6 RID: 2294
		public bool this[int index]
		{
			get
			{
				return this.Get(index);
			}
		}

		// Token: 0x06001D4B RID: 7499 RVA: 0x0010302C File Offset: 0x00101C2C
		public void Clear()
		{
			int num = this._bits.Length;
			int num2 = num;
			while (num2-- > 0)
			{
				this._bits[num2] = 0U;
			}
		}

		// Token: 0x06001D4C RID: 7500 RVA: 0x00103058 File Offset: 0x00101C58
		public void Set(int index)
		{
			int num = this.Subscript(index);
			this.EnsureLength(num + 1);
			this._bits[num] |= 1U << index;
		}

		// Token: 0x06001D4D RID: 7501 RVA: 0x00103090 File Offset: 0x00101C90
		public bool Get(int index)
		{
			bool result = false;
			if (index < this._count)
			{
				int num = this.Subscript(index);
				result = (((ulong)this._bits[num] & (ulong)(1L << (index & 31 & 31))) > 0UL);
			}
			return result;
		}

		// Token: 0x06001D4E RID: 7502 RVA: 0x001030CC File Offset: 0x00101CCC
		public int NextSet(int startFrom)
		{
			int num = startFrom + 1;
			if (num == this._count)
			{
				return -1;
			}
			int num2 = this.Subscript(num);
			num &= 31;
			uint num3;
			for (num3 = this._bits[num2] >> num; num3 == 0U; num3 = this._bits[num2])
			{
				if (++num2 == this._bits.Length)
				{
					return -1;
				}
				num = 0;
			}
			while ((num3 & 1U) == 0U)
			{
				num3 >>= 1;
				num++;
			}
			return (num2 << 5) + num;
		}

		// Token: 0x06001D4F RID: 7503 RVA: 0x00103138 File Offset: 0x00101D38
		public void And(BitSet other)
		{
			if (this == other)
			{
				return;
			}
			int num = this._bits.Length;
			int num2 = other._bits.Length;
			int i = (num > num2) ? num2 : num;
			int num3 = i;
			while (num3-- > 0)
			{
				this._bits[num3] &= other._bits[num3];
			}
			while (i < num)
			{
				this._bits[i] = 0U;
				i++;
			}
		}

		// Token: 0x06001D50 RID: 7504 RVA: 0x0010319C File Offset: 0x00101D9C
		public void Or(BitSet other)
		{
			if (this == other)
			{
				return;
			}
			int num = other._bits.Length;
			this.EnsureLength(num);
			int num2 = num;
			while (num2-- > 0)
			{
				this._bits[num2] |= other._bits[num2];
			}
		}

		// Token: 0x06001D51 RID: 7505 RVA: 0x001031E4 File Offset: 0x00101DE4
		public override int GetHashCode()
		{
			int num = 1234;
			int num2 = this._bits.Length;
			while (--num2 >= 0)
			{
				num ^= (int)(this._bits[num2] * (uint)(num2 + 1));
			}
			return num ^ num;
		}

		// Token: 0x06001D52 RID: 7506 RVA: 0x0010321C File Offset: 0x00101E1C
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (this == obj)
			{
				return true;
			}
			BitSet bitSet = (BitSet)obj;
			int num = this._bits.Length;
			int num2 = bitSet._bits.Length;
			int num3 = (num > num2) ? num2 : num;
			int num4 = num3;
			while (num4-- > 0)
			{
				if (this._bits[num4] != bitSet._bits[num4])
				{
					return false;
				}
			}
			if (num > num3)
			{
				int num5 = num;
				while (num5-- > num3)
				{
					if (this._bits[num5] != 0U)
					{
						return false;
					}
				}
			}
			else
			{
				int num6 = num2;
				while (num6-- > num3)
				{
					if (bitSet._bits[num6] != 0U)
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06001D53 RID: 7507 RVA: 0x001032BD File Offset: 0x00101EBD
		public BitSet Clone()
		{
			return new BitSet(this._count, (uint[])this._bits.Clone());
		}

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x06001D54 RID: 7508 RVA: 0x001032DC File Offset: 0x00101EDC
		public bool IsEmpty
		{
			get
			{
				uint num = 0U;
				for (int i = 0; i < this._bits.Length; i++)
				{
					num |= this._bits[i];
				}
				return num == 0U;
			}
		}

		// Token: 0x06001D55 RID: 7509 RVA: 0x00103310 File Offset: 0x00101F10
		public bool Intersects(BitSet other)
		{
			int num = Math.Min(this._bits.Length, other._bits.Length);
			while (--num >= 0)
			{
				if ((this._bits[num] & other._bits[num]) != 0U)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001D56 RID: 7510 RVA: 0x00103353 File Offset: 0x00101F53
		private int Subscript(int bitIndex)
		{
			return bitIndex >> 5;
		}

		// Token: 0x06001D57 RID: 7511 RVA: 0x00103358 File Offset: 0x00101F58
		private void EnsureLength(int nRequiredLength)
		{
			if (nRequiredLength > this._bits.Length)
			{
				int num = 2 * this._bits.Length;
				if (num < nRequiredLength)
				{
					num = nRequiredLength;
				}
				uint[] array = new uint[num];
				Array.Copy(this._bits, array, this._bits.Length);
				this._bits = array;
			}
		}

		// Token: 0x04000FB3 RID: 4019
		private readonly int _count;

		// Token: 0x04000FB4 RID: 4020
		private uint[] _bits;
	}
}
