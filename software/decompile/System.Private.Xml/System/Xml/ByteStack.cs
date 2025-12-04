using System;

namespace System.Xml
{
	// Token: 0x0200008C RID: 140
	internal class ByteStack
	{
		// Token: 0x060008BC RID: 2236 RVA: 0x000870CC File Offset: 0x00085CCC
		public ByteStack(int growthRate)
		{
			this._growthRate = growthRate;
			this._top = 0;
			this._stack = new byte[growthRate];
			this._size = growthRate;
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x000870F8 File Offset: 0x00085CF8
		public void Push(byte data)
		{
			if (this._size == this._top)
			{
				byte[] array = new byte[this._size + this._growthRate];
				if (this._top > 0)
				{
					Buffer.BlockCopy(this._stack, 0, array, 0, this._top);
				}
				this._stack = array;
				this._size += this._growthRate;
			}
			byte[] stack = this._stack;
			int top = this._top;
			this._top = top + 1;
			stack[top] = data;
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x00087178 File Offset: 0x00085D78
		public byte Pop()
		{
			if (this._top > 0)
			{
				byte[] stack = this._stack;
				int num = this._top - 1;
				this._top = num;
				return stack[num];
			}
			return 0;
		}

		// Token: 0x04000270 RID: 624
		private byte[] _stack;

		// Token: 0x04000271 RID: 625
		private readonly int _growthRate;

		// Token: 0x04000272 RID: 626
		private int _top;

		// Token: 0x04000273 RID: 627
		private int _size;
	}
}
