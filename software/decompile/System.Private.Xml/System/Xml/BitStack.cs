using System;

namespace System.Xml
{
	// Token: 0x0200008B RID: 139
	internal class BitStack
	{
		// Token: 0x060008B6 RID: 2230 RVA: 0x00086F9F File Offset: 0x00085B9F
		public BitStack()
		{
			this._curr = 1U;
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x00086FAE File Offset: 0x00085BAE
		public void PushBit(bool bit)
		{
			if ((this._curr & 2147483648U) != 0U)
			{
				this.PushCurr();
			}
			this._curr = (this._curr << 1 | (bit ? 1U : 0U));
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x00086FDC File Offset: 0x00085BDC
		public bool PopBit()
		{
			bool result = (this._curr & 1U) > 0U;
			this._curr >>= 1;
			if (this._curr == 1U)
			{
				this.PopCurr();
			}
			return result;
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x00087013 File Offset: 0x00085C13
		public bool PeekBit()
		{
			return (this._curr & 1U) > 0U;
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x00087020 File Offset: 0x00085C20
		private void PushCurr()
		{
			if (this._bitStack == null)
			{
				this._bitStack = new uint[16];
			}
			uint[] bitStack = this._bitStack;
			int stackPos = this._stackPos;
			this._stackPos = stackPos + 1;
			bitStack[stackPos] = this._curr;
			this._curr = 1U;
			int num = this._bitStack.Length;
			if (this._stackPos >= num)
			{
				uint[] array = new uint[2 * num];
				Array.Copy(this._bitStack, array, num);
				this._bitStack = array;
			}
		}

		// Token: 0x060008BB RID: 2235 RVA: 0x00087098 File Offset: 0x00085C98
		private void PopCurr()
		{
			if (this._stackPos > 0)
			{
				uint[] bitStack = this._bitStack;
				int num = this._stackPos - 1;
				this._stackPos = num;
				this._curr = bitStack[num];
			}
		}

		// Token: 0x0400026D RID: 621
		private uint[] _bitStack;

		// Token: 0x0400026E RID: 622
		private int _stackPos;

		// Token: 0x0400026F RID: 623
		private uint _curr;
	}
}
