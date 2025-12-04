using System;
using System.Collections.Generic;

namespace MS.Internal.Ink.InkSerializedFormat
{
	// Token: 0x0200034C RID: 844
	internal class AlgoModule
	{
		// Token: 0x060023E3 RID: 9187 RVA: 0x00084533 File Offset: 0x00082B33
		internal AlgoModule()
		{
		}

		// Token: 0x060023E4 RID: 9188 RVA: 0x000FD66C File Offset: 0x000FBC6C
		internal byte GetBestDefHuff(int[] input)
		{
			if (input.Length < 3)
			{
				return AlgoModule.NoCompression;
			}
			DeltaDelta deltaDelta = new DeltaDelta();
			int num = 0;
			int num2 = 0;
			deltaDelta.Transform(input[0], ref num, ref num2);
			deltaDelta.Transform(input[1], ref num, ref num2);
			double num3 = 0.0;
			uint num4 = 2U;
			while ((ulong)num4 < (ulong)((long)input.Length))
			{
				deltaDelta.Transform(input[(int)num4], ref num, ref num2);
				if (num2 == 0)
				{
					num3 += (double)num * (double)num;
				}
				num4 += 1U;
			}
			num3 *= 0.205625 / (num4 - 1.0);
			int num5 = AlgoModule.DefaultFirstSquareRoot.Length - 2;
			while (num5 > 1 && num3 <= AlgoModule.DefaultFirstSquareRoot[num5])
			{
				num5--;
			}
			return AlgoModule.IndexedHuffman | (byte)(num5 + 1);
		}

		// Token: 0x060023E5 RID: 9189 RVA: 0x000FD72C File Offset: 0x000FBD2C
		internal byte[] CompressPacketData(int[] input, byte compression)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			List<byte> list = new List<byte>();
			list.Add(0);
			if (AlgoModule.DefaultCompression == (AlgoModule.DefaultCompression & compression))
			{
				compression = this.GetBestDefHuff(input);
			}
			if (AlgoModule.IndexedHuffman == (AlgoModule.DefaultCompression & compression))
			{
				DataXform dataXf = this.HuffModule.FindDtXf(compression);
				this.HuffModule.FindCodec(compression).Compress(dataXf, input, list);
				if (list.Count - 1 >> 2 > input.Length)
				{
					compression = AlgoModule.NoCompression;
					list.Clear();
					list.Add(0);
				}
			}
			if (AlgoModule.NoCompression == (AlgoModule.DefaultCompression & compression))
			{
				bool testDelDel = (compression & 32) > 0;
				compression = this.GorillaCodec.FindPacketAlgoByte(input, testDelDel);
				DeltaDelta deltaDelta = null;
				if ((compression & 32) != 0)
				{
					deltaDelta = this.DeltaDelta;
				}
				int startInputIndex = 0;
				if (deltaDelta != null)
				{
					int data = 0;
					int num = 0;
					deltaDelta.ResetState();
					deltaDelta.Transform(input[0], ref data, ref num);
					this.MultiByteCodec.SignEncode(data, list);
					deltaDelta.Transform(input[1], ref data, ref num);
					this.MultiByteCodec.SignEncode(data, list);
					startInputIndex = 2;
				}
				int bitCount = (int)(compression & 31);
				this.GorillaCodec.Compress(bitCount, input, startInputIndex, deltaDelta, list);
			}
			list[0] = compression;
			return list.ToArray();
		}

		// Token: 0x060023E6 RID: 9190 RVA: 0x000FD868 File Offset: 0x000FBE68
		internal uint DecompressPacketData(byte[] input, int[] outputBuffer)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (input.Length < 2)
			{
				throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Input buffer passed was shorter than expected"));
			}
			if (outputBuffer == null)
			{
				throw new ArgumentNullException("outputBuffer");
			}
			if (outputBuffer.Length == 0)
			{
				throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("output buffer length was zero"));
			}
			byte b = input[0];
			uint num = 1U;
			int num2 = 1;
			int num3 = (int)(b & 192);
			if (num3 == 0)
			{
				int outputBufferIndex = 0;
				DeltaDelta deltaDelta = null;
				if ((b & 32) != 0)
				{
					deltaDelta = this.DeltaDelta;
				}
				int bitCount;
				if ((b & 31) == 0)
				{
					bitCount = 32;
				}
				else
				{
					bitCount = (int)(b & 31);
				}
				if (deltaDelta != null)
				{
					if (input.Length < 3)
					{
						throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Input buffer was too short (must be at least 3 bytes)"));
					}
					int xfData = 0;
					int extra = 0;
					deltaDelta.ResetState();
					uint num4 = this.MultiByteCodec.SignDecode(input, num2, ref xfData);
					num2 += (int)num4;
					num += num4;
					int num5 = deltaDelta.InverseTransform(xfData, extra);
					outputBuffer[outputBufferIndex++] = num5;
					num4 = this.MultiByteCodec.SignDecode(input, num2, ref xfData);
					num2 += (int)num4;
					num += num4;
					num5 = deltaDelta.InverseTransform(xfData, extra);
					outputBuffer[outputBufferIndex++] = num5;
				}
				return num + this.GorillaCodec.Uncompress(bitCount, input, num2, deltaDelta, outputBuffer, outputBufferIndex);
			}
			if (num3 == 128)
			{
				DataXform dtxf = this.HuffModule.FindDtXf(b);
				HuffCodec huffCodec = this.HuffModule.FindCodec(b);
				return num + huffCodec.Uncompress(dtxf, input, num2, outputBuffer);
			}
			throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid decompression algo byte"));
		}

		// Token: 0x060023E7 RID: 9191 RVA: 0x000FD9E8 File Offset: 0x000FBFE8
		internal byte[] CompressPropertyData(byte[] input, byte compression)
		{
			List<byte> list = new List<byte>(input.Length + 1);
			list.Add(0);
			if (AlgoModule.DefaultCompression == (AlgoModule.DefaultCompression & compression))
			{
				compression = this.GorillaCodec.FindPropAlgoByte(input);
			}
			if (AlgoModule.LempelZiv == (compression & AlgoModule.LempelZiv))
			{
				throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("Invalid compression specified or computed by FindPropAlgoByte"));
			}
			int num = 0;
			int bitCount = 0;
			int num2 = 0;
			this.GorillaCodec.GetPropertyBitCount(compression, ref num, ref bitCount, ref num2);
			GorillaEncodingType encodingType = GorillaEncodingType.Byte;
			int num3 = input.Length;
			if (num == 4)
			{
				encodingType = GorillaEncodingType.Int;
				num3 >>= 2;
			}
			else if (num == 2)
			{
				encodingType = GorillaEncodingType.Short;
				num3 >>= 1;
			}
			BitStreamReader reader = new BitStreamReader(input);
			this.GorillaCodec.Compress(bitCount, reader, encodingType, num3, list);
			list[0] = compression;
			return list.ToArray();
		}

		// Token: 0x060023E8 RID: 9192 RVA: 0x000FDAA8 File Offset: 0x000FC0A8
		internal byte[] DecompressPropertyData(byte[] input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (input.Length < 2)
			{
				throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("input.Length must be at least 2"));
			}
			byte b = input[0];
			int num = 1;
			if (AlgoModule.LempelZiv != (b & AlgoModule.LempelZiv))
			{
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				this.GorillaCodec.GetPropertyBitCount(b, ref num2, ref num3, ref num4);
				GorillaEncodingType encodingType = GorillaEncodingType.Byte;
				if (num2 == 4)
				{
					encodingType = GorillaEncodingType.Int;
				}
				else if (num2 == 2)
				{
					encodingType = GorillaEncodingType.Short;
				}
				int unitsToDecode = (input.Length - num << 3) / num3 - num4;
				BitStreamReader reader = new BitStreamReader(input, num);
				return this.GorillaCodec.Uncompress(num3, reader, encodingType, unitsToDecode);
			}
			if ((b & ~(AlgoModule.LempelZiv != 0)) != 0)
			{
				throw new ArgumentException(StrokeCollectionSerializer.ISFDebugMessage("bogus isf, we don't decompress property data with lz"));
			}
			return this.LZCodec.Uncompress(input, num);
		}

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x060023E9 RID: 9193 RVA: 0x000FDB6A File Offset: 0x000FC16A
		private HuffModule HuffModule
		{
			get
			{
				if (this._huffModule == null)
				{
					this._huffModule = new HuffModule();
				}
				return this._huffModule;
			}
		}

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x060023EA RID: 9194 RVA: 0x000FDB85 File Offset: 0x000FC185
		private MultiByteCodec MultiByteCodec
		{
			get
			{
				if (this._multiByteCodec == null)
				{
					this._multiByteCodec = new MultiByteCodec();
				}
				return this._multiByteCodec;
			}
		}

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x060023EB RID: 9195 RVA: 0x000FDBA0 File Offset: 0x000FC1A0
		private DeltaDelta DeltaDelta
		{
			get
			{
				if (this._deltaDelta == null)
				{
					this._deltaDelta = new DeltaDelta();
				}
				return this._deltaDelta;
			}
		}

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x060023EC RID: 9196 RVA: 0x000FDBBB File Offset: 0x000FC1BB
		private GorillaCodec GorillaCodec
		{
			get
			{
				if (this._gorillaCodec == null)
				{
					this._gorillaCodec = new GorillaCodec();
				}
				return this._gorillaCodec;
			}
		}

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x060023ED RID: 9197 RVA: 0x000FDBD6 File Offset: 0x000FC1D6
		private LZCodec LZCodec
		{
			get
			{
				if (this._lzCodec == null)
				{
					this._lzCodec = new LZCodec();
				}
				return this._lzCodec;
			}
		}

		// Token: 0x040016C5 RID: 5829
		private HuffModule _huffModule;

		// Token: 0x040016C6 RID: 5830
		private MultiByteCodec _multiByteCodec;

		// Token: 0x040016C7 RID: 5831
		private DeltaDelta _deltaDelta;

		// Token: 0x040016C8 RID: 5832
		private GorillaCodec _gorillaCodec;

		// Token: 0x040016C9 RID: 5833
		private LZCodec _lzCodec;

		// Token: 0x040016CA RID: 5834
		internal static readonly byte NoCompression = 0;

		// Token: 0x040016CB RID: 5835
		internal static readonly byte DefaultCompression = 192;

		// Token: 0x040016CC RID: 5836
		internal static readonly byte IndexedHuffman = 128;

		// Token: 0x040016CD RID: 5837
		internal static readonly byte LempelZiv = 128;

		// Token: 0x040016CE RID: 5838
		internal static readonly byte DefaultBAACount = 8;

		// Token: 0x040016CF RID: 5839
		internal static readonly byte MaxBAACount = 10;

		// Token: 0x040016D0 RID: 5840
		private static readonly double[] DefaultFirstSquareRoot = new double[]
		{
			1.0,
			1.0,
			1.0,
			4.0,
			9.0,
			16.0,
			36.0,
			49.0
		};
	}
}
