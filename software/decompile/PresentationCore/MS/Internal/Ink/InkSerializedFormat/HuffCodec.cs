using System;
using System.Collections.Generic;

namespace MS.Internal.Ink.InkSerializedFormat
{
	// Token: 0x02000353 RID: 851
	internal class HuffCodec
	{
		// Token: 0x0600240F RID: 9231 RVA: 0x000FE9E0 File Offset: 0x000FCFE0
		internal HuffCodec(uint defaultIndex)
		{
			HuffCodec.HuffBits huffBits = new HuffCodec.HuffBits();
			huffBits.InitBits(defaultIndex);
			this.InitHuffTable(huffBits);
		}

		// Token: 0x06002410 RID: 9232 RVA: 0x000FEA18 File Offset: 0x000FD018
		private void InitHuffTable(HuffCodec.HuffBits huffBits)
		{
			this._huffBits = huffBits;
			uint size = this._huffBits.GetSize();
			int num = 1;
			this._mins[0] = 0U;
			for (uint num2 = 1U; num2 < size; num2 += 1U)
			{
				this._mins[(int)num2] = (uint)num;
				num += 1 << (int)(this._huffBits.GetBitsAtIndex(num2) - 1);
			}
		}

		// Token: 0x06002411 RID: 9233 RVA: 0x000FEA70 File Offset: 0x000FD070
		internal void Compress(DataXform dataXf, int[] input, List<byte> compressedData)
		{
			BitStreamWriter writer = new BitStreamWriter(compressedData);
			if (dataXf != null)
			{
				dataXf.ResetState();
				int data = 0;
				int extra = 0;
				uint num = 0U;
				while ((ulong)num < (ulong)((long)input.Length))
				{
					dataXf.Transform(input[(int)num], ref data, ref extra);
					this.Encode(data, extra, writer);
					num += 1U;
				}
				return;
			}
			uint num2 = 0U;
			while ((ulong)num2 < (ulong)((long)input.Length))
			{
				this.Encode(input[(int)num2], 0, writer);
				num2 += 1U;
			}
		}

		// Token: 0x06002412 RID: 9234 RVA: 0x000FEADC File Offset: 0x000FD0DC
		internal uint Uncompress(DataXform dtxf, byte[] input, int startIndex, int[] outputBuffer)
		{
			BitStreamReader bitStreamReader = new BitStreamReader(input, startIndex);
			int extra = 0;
			int num = 0;
			int num2 = 0;
			if (dtxf != null)
			{
				dtxf.ResetState();
				while (!bitStreamReader.EndOfStream)
				{
					this.Decode(ref num, ref extra, bitStreamReader);
					int num3 = dtxf.InverseTransform(num, extra);
					outputBuffer[num2++] = num3;
					if (num2 == outputBuffer.Length)
					{
						break;
					}
				}
			}
			else
			{
				while (!bitStreamReader.EndOfStream)
				{
					this.Decode(ref num, ref extra, bitStreamReader);
					outputBuffer[num2++] = num;
					if (num2 == outputBuffer.Length)
					{
						break;
					}
				}
			}
			return (uint)(bitStreamReader.CurrentIndex + 1 - startIndex);
		}

		// Token: 0x06002413 RID: 9235 RVA: 0x000FEB60 File Offset: 0x000FD160
		internal byte Encode(int data, int extra, BitStreamWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			if (data == 0)
			{
				writer.Write(0, 1);
				return 1;
			}
			uint size = this._huffBits.GetSize();
			if (extra != 0)
			{
				byte b = (byte)(size + 1U);
				int bits = (1 << (int)b) - 2;
				writer.Write((uint)bits, (int)b);
				byte b2 = this.Encode(extra, 0, writer);
				byte b3 = this.Encode(data, 0, writer);
				return b + b2 + b3;
			}
			uint num = (uint)MathHelper.AbsNoThrow(data);
			byte b4 = 1;
			while ((uint)b4 < size && num >= this._mins[(int)b4])
			{
				b4 += 1;
			}
			uint bitsAtIndex = (uint)this._huffBits.GetBitsAtIndex((uint)(b4 - 1));
			int bits2 = (1 << (int)b4) - 2;
			writer.Write((uint)bits2, (int)b4);
			int num2 = (int)(bitsAtIndex - 1U);
			num = ((num - this._mins[(int)(b4 - 1)] & (1U << num2) - 1U) << 1 | ((data < 0) ? 1U : 0U));
			writer.Write(num, (int)bitsAtIndex);
			return (byte)((uint)b4 + bitsAtIndex);
		}

		// Token: 0x06002414 RID: 9236 RVA: 0x000FEC48 File Offset: 0x000FD248
		internal void Decode(ref int data, ref int extra, BitStreamReader reader)
		{
			byte b = 0;
			while (reader.ReadBit())
			{
				b += 1;
			}
			extra = 0;
			if (b == 0)
			{
				data = 0;
				return;
			}
			if ((uint)b < this._huffBits.GetSize())
			{
				uint bitsAtIndex = (uint)this._huffBits.GetBitsAtIndex((uint)b);
				long num = reader.ReadUInt64((int)((byte)bitsAtIndex));
				bool flag = (num & 1L) != 0L;
				num = (num >> 1) + (long)((ulong)this._mins[(int)b]);
				data = (flag ? (-(int)num) : ((int)num));
				return;
			}
			if ((uint)b == this._huffBits.GetSize())
			{
				int num2 = 0;
				int num3 = 0;
				this.Decode(ref num2, ref num3, reader);
				extra = num2;
				int num4 = 0;
				this.Decode(ref num4, ref num3, reader);
				data = num4;
				return;
			}
			throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("invalid huffman encoded data"));
		}

		// Token: 0x040016DF RID: 5855
		private HuffCodec.HuffBits _huffBits;

		// Token: 0x040016E0 RID: 5856
		private uint[] _mins = new uint[(int)HuffCodec.MaxBAASize];

		// Token: 0x040016E1 RID: 5857
		private static readonly byte MaxBAASize = 10;

		// Token: 0x02000369 RID: 873
		private class HuffBits
		{
			// Token: 0x0600246B RID: 9323 RVA: 0x00102BAB File Offset: 0x001011AB
			internal HuffBits()
			{
				this._size = 2U;
				this._bits[0] = 0;
				this._bits[1] = 32;
				this._matchIndex = 0U;
				this._prefixCount = 1U;
			}

			// Token: 0x0600246C RID: 9324 RVA: 0x00102BEC File Offset: 0x001011EC
			internal bool InitBits(uint defaultIndex)
			{
				if (defaultIndex < (uint)HuffCodec.HuffBits.DefaultBAACount && HuffCodec.HuffBits.DefaultBAASize[(int)defaultIndex] <= HuffCodec.HuffBits.MaxBAASize)
				{
					this._size = (uint)HuffCodec.HuffBits.DefaultBAASize[(int)defaultIndex];
					this._matchIndex = defaultIndex;
					this._prefixCount = this._size;
					this._bits = HuffCodec.HuffBits.DefaultBAAData[(int)defaultIndex];
					return true;
				}
				return false;
			}

			// Token: 0x0600246D RID: 9325 RVA: 0x00102C3F File Offset: 0x0010123F
			internal uint GetSize()
			{
				return this._size;
			}

			// Token: 0x0600246E RID: 9326 RVA: 0x00102C47 File Offset: 0x00101247
			internal byte GetBitsAtIndex(uint index)
			{
				return this._bits[(int)index];
			}

			// Token: 0x04001764 RID: 5988
			private byte[] _bits = new byte[(int)HuffCodec.HuffBits.MaxBAASize];

			// Token: 0x04001765 RID: 5989
			private uint _size;

			// Token: 0x04001766 RID: 5990
			private uint _matchIndex;

			// Token: 0x04001767 RID: 5991
			private uint _prefixCount;

			// Token: 0x04001768 RID: 5992
			private static readonly byte MaxBAASize = 10;

			// Token: 0x04001769 RID: 5993
			private static readonly byte DefaultBAACount = 8;

			// Token: 0x0400176A RID: 5994
			private static readonly byte[][] DefaultBAAData = new byte[][]
			{
				new byte[]
				{
					0,
					1,
					2,
					4,
					6,
					8,
					12,
					16,
					24,
					32
				},
				new byte[]
				{
					0,
					1,
					1,
					2,
					4,
					8,
					12,
					16,
					24,
					32
				},
				new byte[]
				{
					0,
					1,
					1,
					1,
					2,
					4,
					8,
					14,
					22,
					32
				},
				new byte[]
				{
					0,
					2,
					2,
					3,
					5,
					8,
					12,
					16,
					24,
					32
				},
				new byte[]
				{
					0,
					3,
					4,
					5,
					8,
					12,
					16,
					24,
					32,
					0
				},
				new byte[]
				{
					0,
					4,
					6,
					8,
					12,
					16,
					24,
					32,
					0,
					0
				},
				new byte[]
				{
					0,
					6,
					8,
					12,
					16,
					24,
					32,
					0,
					0,
					0
				},
				new byte[]
				{
					0,
					7,
					8,
					12,
					16,
					24,
					32,
					0,
					0,
					0
				}
			};

			// Token: 0x0400176B RID: 5995
			private static readonly byte[] DefaultBAASize = new byte[]
			{
				10,
				10,
				10,
				10,
				9,
				8,
				7,
				7
			};
		}
	}
}
