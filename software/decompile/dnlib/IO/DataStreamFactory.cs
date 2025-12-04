using System;
using dnlib.PE;

namespace dnlib.IO
{
	// Token: 0x0200003F RID: 63
	public static class DataStreamFactory
	{
		// Token: 0x06000204 RID: 516 RVA: 0x00006048 File Offset: 0x00004248
		private static bool CalculateSupportsUnalignedAccesses()
		{
			Machine processCpuArchitecture = ProcessorArchUtils.GetProcessCpuArchitecture();
			if (processCpuArchitecture <= Machine.ARMNT)
			{
				if (processCpuArchitecture != Machine.I386)
				{
					if (processCpuArchitecture != Machine.ARMNT)
					{
						return true;
					}
					return false;
				}
			}
			else if (processCpuArchitecture != Machine.AMD64)
			{
				if (processCpuArchitecture != Machine.ARM64)
				{
					return true;
				}
				return false;
			}
			return true;
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0000608C File Offset: 0x0000428C
		public unsafe static DataStream Create(byte* data)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			if (DataStreamFactory.supportsUnalignedAccesses)
			{
				return new UnalignedNativeMemoryDataStream(data);
			}
			return new AlignedNativeMemoryDataStream(data);
		}

		// Token: 0x06000206 RID: 518 RVA: 0x000060B0 File Offset: 0x000042B0
		public static DataStream Create(byte[] data)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			if (DataStreamFactory.supportsUnalignedAccesses)
			{
				return new UnalignedByteArrayDataStream(data);
			}
			return new AlignedByteArrayDataStream(data);
		}

		// Token: 0x04000123 RID: 291
		private static bool supportsUnalignedAccesses = DataStreamFactory.CalculateSupportsUnalignedAccesses();
	}
}
