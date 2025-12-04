using System;
using System.IO;
using MS.Internal.PresentationCore;

namespace MS.Internal.Ink
{
	// Token: 0x02000325 RID: 805
	internal class BitStreamReader
	{
		// Token: 0x060021B0 RID: 8624 RVA: 0x000EDA6C File Offset: 0x000EC06C
		internal BitStreamReader(byte[] buffer)
		{
			this._byteArray = buffer;
			this._bufferLengthInBits = (uint)(buffer.Length * 8);
		}

		// Token: 0x060021B1 RID: 8625 RVA: 0x000EDA86 File Offset: 0x000EC086
		internal BitStreamReader(byte[] buffer, int startIndex)
		{
			if (startIndex < 0 || startIndex >= buffer.Length)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			this._byteArray = buffer;
			this._byteArrayIndex = startIndex;
			this._bufferLengthInBits = (uint)((buffer.Length - startIndex) * 8);
		}

		// Token: 0x060021B2 RID: 8626 RVA: 0x000EDABE File Offset: 0x000EC0BE
		internal BitStreamReader(byte[] buffer, uint bufferLengthInBits) : this(buffer)
		{
			if ((ulong)bufferLengthInBits > (ulong)((long)(buffer.Length * 8)))
			{
				throw new ArgumentOutOfRangeException("bufferLengthInBits", SR.Get("InvalidBufferLength"));
			}
			this._bufferLengthInBits = bufferLengthInBits;
		}

		// Token: 0x060021B3 RID: 8627 RVA: 0x000EDAF0 File Offset: 0x000EC0F0
		internal long ReadUInt64(int countOfBits)
		{
			if (countOfBits > 64 || countOfBits <= 0)
			{
				throw new ArgumentOutOfRangeException("countOfBits", countOfBits, SR.Get("CountOfBitsOutOfRange"));
			}
			long num = 0L;
			while (countOfBits > 0)
			{
				int num2 = 8;
				if (countOfBits < 8)
				{
					num2 = countOfBits;
				}
				num <<= num2;
				byte b = this.ReadByte(num2);
				num |= (long)((ulong)b);
				countOfBits -= num2;
			}
			return num;
		}

		// Token: 0x060021B4 RID: 8628 RVA: 0x000EDB4C File Offset: 0x000EC14C
		internal ushort ReadUInt16(int countOfBits)
		{
			if (countOfBits > 16 || countOfBits <= 0)
			{
				throw new ArgumentOutOfRangeException("countOfBits", countOfBits, SR.Get("CountOfBitsOutOfRange"));
			}
			ushort num = 0;
			while (countOfBits > 0)
			{
				int num2 = 8;
				if (countOfBits < 8)
				{
					num2 = countOfBits;
				}
				num = (ushort)(num << num2);
				byte b = this.ReadByte(num2);
				num |= (ushort)b;
				countOfBits -= num2;
			}
			return num;
		}

		// Token: 0x060021B5 RID: 8629 RVA: 0x000EDBA8 File Offset: 0x000EC1A8
		internal uint ReadUInt16Reverse(int countOfBits)
		{
			if (countOfBits > 16 || countOfBits <= 0)
			{
				throw new ArgumentOutOfRangeException("countOfBits", countOfBits, SR.Get("CountOfBitsOutOfRange"));
			}
			ushort num = 0;
			int num2 = 0;
			while (countOfBits > 0)
			{
				int num3 = 8;
				if (countOfBits < 8)
				{
					num3 = countOfBits;
				}
				ushort num4 = (ushort)this.ReadByte(num3);
				num4 = (ushort)(num4 << num2 * 8);
				num |= num4;
				num2++;
				countOfBits -= num3;
			}
			return (uint)num;
		}

		// Token: 0x060021B6 RID: 8630 RVA: 0x000EDC0C File Offset: 0x000EC20C
		internal uint ReadUInt32(int countOfBits)
		{
			if (countOfBits > 32 || countOfBits <= 0)
			{
				throw new ArgumentOutOfRangeException("countOfBits", countOfBits, SR.Get("CountOfBitsOutOfRange"));
			}
			uint num = 0U;
			while (countOfBits > 0)
			{
				int num2 = 8;
				if (countOfBits < 8)
				{
					num2 = countOfBits;
				}
				num <<= num2;
				byte b = this.ReadByte(num2);
				num |= (uint)b;
				countOfBits -= num2;
			}
			return num;
		}

		// Token: 0x060021B7 RID: 8631 RVA: 0x000EDC68 File Offset: 0x000EC268
		internal uint ReadUInt32Reverse(int countOfBits)
		{
			if (countOfBits > 32 || countOfBits <= 0)
			{
				throw new ArgumentOutOfRangeException("countOfBits", countOfBits, SR.Get("CountOfBitsOutOfRange"));
			}
			uint num = 0U;
			int num2 = 0;
			while (countOfBits > 0)
			{
				int num3 = 8;
				if (countOfBits < 8)
				{
					num3 = countOfBits;
				}
				uint num4 = (uint)this.ReadByte(num3);
				num4 <<= num2 * 8;
				num |= num4;
				num2++;
				countOfBits -= num3;
			}
			return num;
		}

		// Token: 0x060021B8 RID: 8632 RVA: 0x000EDCCA File Offset: 0x000EC2CA
		internal bool ReadBit()
		{
			return (this.ReadByte(1) & 1) == 1;
		}

		// Token: 0x060021B9 RID: 8633 RVA: 0x000EDCD8 File Offset: 0x000EC2D8
		internal byte ReadByte(int countOfBits)
		{
			if (this.EndOfStream)
			{
				throw new EndOfStreamException(SR.Get("EndOfStreamReached"));
			}
			if (countOfBits > 8 || countOfBits <= 0)
			{
				throw new ArgumentOutOfRangeException("countOfBits", countOfBits, SR.Get("CountOfBitsOutOfRange"));
			}
			if ((long)countOfBits > (long)((ulong)this._bufferLengthInBits))
			{
				throw new ArgumentOutOfRangeException("countOfBits", countOfBits, SR.Get("CountOfBitsGreatThanRemainingBits"));
			}
			this._bufferLengthInBits -= (uint)countOfBits;
			byte b;
			if (this._cbitsInPartialByte >= countOfBits)
			{
				int num = 8 - countOfBits;
				b = (byte)(this._partialByte >> num);
				this._partialByte = (byte)(this._partialByte << countOfBits);
				this._cbitsInPartialByte -= countOfBits;
			}
			else
			{
				byte b2 = this._byteArray[this._byteArrayIndex];
				this._byteArrayIndex++;
				int num2 = 8 - countOfBits;
				b = (byte)(this._partialByte >> num2);
				int num3 = Math.Abs(countOfBits - this._cbitsInPartialByte - 8);
				b |= (byte)(b2 >> num3);
				this._partialByte = (byte)(b2 << countOfBits - this._cbitsInPartialByte);
				this._cbitsInPartialByte = 8 - (countOfBits - this._cbitsInPartialByte);
			}
			return b;
		}

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x060021BA RID: 8634 RVA: 0x000EDE01 File Offset: 0x000EC401
		internal bool EndOfStream
		{
			get
			{
				return this._bufferLengthInBits == 0U;
			}
		}

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x060021BB RID: 8635 RVA: 0x000EDE0C File Offset: 0x000EC40C
		internal int CurrentIndex
		{
			get
			{
				return this._byteArrayIndex - 1;
			}
		}

		// Token: 0x040015FF RID: 5631
		private byte[] _byteArray;

		// Token: 0x04001600 RID: 5632
		private uint _bufferLengthInBits;

		// Token: 0x04001601 RID: 5633
		private int _byteArrayIndex;

		// Token: 0x04001602 RID: 5634
		private byte _partialByte;

		// Token: 0x04001603 RID: 5635
		private int _cbitsInPartialByte;
	}
}
