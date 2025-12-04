using System;
using System.Collections.Generic;
using MS.Internal.PresentationCore;

namespace MS.Internal.Ink
{
	// Token: 0x02000326 RID: 806
	internal class BitStreamWriter
	{
		// Token: 0x060021BC RID: 8636 RVA: 0x000EDE16 File Offset: 0x000EC416
		internal BitStreamWriter(List<byte> bufferToWriteTo)
		{
			if (bufferToWriteTo == null)
			{
				throw new ArgumentNullException("bufferToWriteTo");
			}
			this._targetBuffer = bufferToWriteTo;
		}

		// Token: 0x060021BD RID: 8637 RVA: 0x000EDE34 File Offset: 0x000EC434
		internal void Write(uint bits, int countOfBits)
		{
			if (countOfBits <= 0 || countOfBits > 32)
			{
				throw new ArgumentOutOfRangeException("countOfBits", countOfBits, SR.Get("CountOfBitsOutOfRange"));
			}
			int i = countOfBits / 8;
			int num = countOfBits % 8;
			while (i >= 0)
			{
				byte bits2 = (byte)(bits >> i * 8);
				if (num > 0)
				{
					this.Write(bits2, num);
				}
				if (i > 0)
				{
					num = 8;
				}
				i--;
			}
		}

		// Token: 0x060021BE RID: 8638 RVA: 0x000EDE94 File Offset: 0x000EC494
		internal void WriteReverse(uint bits, int countOfBits)
		{
			if (countOfBits <= 0 || countOfBits > 32)
			{
				throw new ArgumentOutOfRangeException("countOfBits", countOfBits, SR.Get("CountOfBitsOutOfRange"));
			}
			int num = countOfBits / 8;
			if (countOfBits % 8 > 0)
			{
				num++;
			}
			for (int i = 0; i < num; i++)
			{
				byte bits2 = (byte)(bits >> i * 8);
				this.Write(bits2, 8);
			}
		}

		// Token: 0x060021BF RID: 8639 RVA: 0x000EDEF4 File Offset: 0x000EC4F4
		internal void Write(byte bits, int countOfBits)
		{
			if (countOfBits <= 0 || countOfBits > 8)
			{
				throw new ArgumentOutOfRangeException("countOfBits", countOfBits, SR.Get("CountOfBitsOutOfRange"));
			}
			if (this._remaining > 0)
			{
				byte b = this._targetBuffer[this._targetBuffer.Count - 1];
				if (countOfBits > this._remaining)
				{
					b |= (byte)(((int)bits & 255 >> 8 - countOfBits) >> countOfBits - this._remaining);
				}
				else
				{
					b |= (byte)(((int)bits & 255 >> 8 - countOfBits) << this._remaining - countOfBits);
				}
				this._targetBuffer[this._targetBuffer.Count - 1] = b;
			}
			if (countOfBits > this._remaining)
			{
				this._remaining = 8 - (countOfBits - this._remaining);
				byte b = (byte)(bits << this._remaining);
				this._targetBuffer.Add(b);
				return;
			}
			this._remaining -= countOfBits;
		}

		// Token: 0x04001604 RID: 5636
		private List<byte> _targetBuffer;

		// Token: 0x04001605 RID: 5637
		private int _remaining;
	}
}
