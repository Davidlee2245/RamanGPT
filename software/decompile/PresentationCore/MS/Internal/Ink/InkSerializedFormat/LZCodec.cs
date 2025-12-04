using System;
using System.Collections.Generic;

namespace MS.Internal.Ink.InkSerializedFormat
{
	// Token: 0x02000351 RID: 849
	internal class LZCodec
	{
		// Token: 0x06002408 RID: 9224 RVA: 0x000FE81F File Offset: 0x000FCE1F
		internal LZCodec()
		{
		}

		// Token: 0x06002409 RID: 9225 RVA: 0x000FE838 File Offset: 0x000FCE38
		internal byte[] Uncompress(byte[] input, int inputIndex)
		{
			List<byte> list = new List<byte>();
			BitStreamWriter bitStreamWriter = new BitStreamWriter(list);
			BitStreamReader bitStreamReader = new BitStreamReader(input, inputIndex);
			this._maxMatchLength = LZCodec.FirstMaxMatchLength;
			for (int i = 0; i < LZCodec.RingBufferLength - this._maxMatchLength; i++)
			{
				this._ringBuffer[i] = 0;
			}
			this._flags = 0;
			this._currentRingBufferPosition = LZCodec.RingBufferLength - this._maxMatchLength;
			while (!bitStreamReader.EndOfStream)
			{
				byte b = bitStreamReader.ReadByte(8);
				if (((this._flags >>= 1) & 256) == 0)
				{
					this._flags = ((int)b | 65280);
					b = bitStreamReader.ReadByte(8);
				}
				if ((this._flags & 1) != 0)
				{
					bitStreamWriter.Write(b, 8);
					byte[] ringBuffer = this._ringBuffer;
					int currentRingBufferPosition = this._currentRingBufferPosition;
					this._currentRingBufferPosition = currentRingBufferPosition + 1;
					ringBuffer[currentRingBufferPosition] = b;
					this._currentRingBufferPosition &= LZCodec.RingBufferLength - 1;
				}
				else
				{
					int num = (int)bitStreamReader.ReadByte(8);
					int num2 = (num & 240) << 4 | (int)b;
					num = (num & 15) + LZCodec.MaxLiteralLength;
					for (int i = 0; i <= num; i++)
					{
						b = this._ringBuffer[num2 + i & LZCodec.RingBufferLength - 1];
						bitStreamWriter.Write(b, 8);
						byte[] ringBuffer2 = this._ringBuffer;
						int currentRingBufferPosition = this._currentRingBufferPosition;
						this._currentRingBufferPosition = currentRingBufferPosition + 1;
						ringBuffer2[currentRingBufferPosition] = b;
						this._currentRingBufferPosition &= LZCodec.RingBufferLength - 1;
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x040016D8 RID: 5848
		private byte[] _ringBuffer = new byte[LZCodec.RingBufferLength];

		// Token: 0x040016D9 RID: 5849
		private int _maxMatchLength;

		// Token: 0x040016DA RID: 5850
		private int _flags;

		// Token: 0x040016DB RID: 5851
		private int _currentRingBufferPosition;

		// Token: 0x040016DC RID: 5852
		private static readonly int FirstMaxMatchLength = 16;

		// Token: 0x040016DD RID: 5853
		private static readonly int RingBufferLength = 4069;

		// Token: 0x040016DE RID: 5854
		private static readonly int MaxLiteralLength = 2;
	}
}
