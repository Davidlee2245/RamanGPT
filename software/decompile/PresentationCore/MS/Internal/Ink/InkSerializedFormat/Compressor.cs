using System;
using MS.Internal.PresentationCore;

namespace MS.Internal.Ink.InkSerializedFormat
{
	// Token: 0x02000356 RID: 854
	internal class Compressor
	{
		// Token: 0x06002418 RID: 9240 RVA: 0x000FED1B File Offset: 0x000FD31B
		internal static void DecompressPacketData(byte[] compressedInput, ref uint size, int[] decompressedPackets)
		{
			if (compressedInput == null || (ulong)size > (ulong)((long)compressedInput.Length) || decompressedPackets == null)
			{
				throw new InvalidOperationException(StrokeCollectionSerializer.ISFDebugMessage(SR.Get("DecompressPacketDataFailed")));
			}
			size = Compressor.AlgoModule.DecompressPacketData(compressedInput, decompressedPackets);
		}

		// Token: 0x06002419 RID: 9241 RVA: 0x000FED4F File Offset: 0x000FD34F
		internal static byte[] DecompressPropertyData(byte[] input)
		{
			if (input == null)
			{
				throw new InvalidOperationException(StrokeCollectionSerializer.ISFDebugMessage(SR.Get("DecompressPropertyFailed")));
			}
			return Compressor.AlgoModule.DecompressPropertyData(input);
		}

		// Token: 0x0600241A RID: 9242 RVA: 0x000FED74 File Offset: 0x000FD374
		internal static byte[] CompressPropertyData(byte[] data, byte algorithm)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			return Compressor.AlgoModule.CompressPropertyData(data, algorithm);
		}

		// Token: 0x0600241B RID: 9243 RVA: 0x000FED90 File Offset: 0x000FD390
		internal static byte[] CompressPacketData(int[] input, ref byte algorithm)
		{
			if (input == null)
			{
				throw new InvalidOperationException(SR.Get("IsfOperationFailed"));
			}
			return Compressor.AlgoModule.CompressPacketData(input, algorithm);
		}

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x0600241C RID: 9244 RVA: 0x000FEDB2 File Offset: 0x000FD3B2
		private static AlgoModule AlgoModule
		{
			get
			{
				if (Compressor._algoModule == null)
				{
					Compressor._algoModule = new AlgoModule();
				}
				return Compressor._algoModule;
			}
		}

		// Token: 0x040016E6 RID: 5862
		[ThreadStatic]
		private static AlgoModule _algoModule;
	}
}
