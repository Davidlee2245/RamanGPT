using System;
using dnlib.DotNet.Writer;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet
{
	// Token: 0x02000069 RID: 105
	internal sealed class X86CpuArch : CpuArch
	{
		// Token: 0x060004B0 RID: 1200 RVA: 0x0000C800 File Offset: 0x0000AA00
		public override uint GetStubAlignment(StubType stubType)
		{
			if (stubType <= StubType.EntryPoint)
			{
				return 4U;
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x0000C80D File Offset: 0x0000AA0D
		public override uint GetStubSize(StubType stubType)
		{
			if (stubType <= StubType.EntryPoint)
			{
				return 8U;
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x0000C81A File Offset: 0x0000AA1A
		public override uint GetStubCodeOffset(StubType stubType)
		{
			if (stubType <= StubType.EntryPoint)
			{
				return 2U;
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x0000C827 File Offset: 0x0000AA27
		protected override bool TryGetExportedRvaFromStubCore(ref DataReader reader, IPEImage peImage, out uint funcRva)
		{
			funcRva = 0U;
			if (reader.ReadUInt16() != 9727)
			{
				return false;
			}
			funcRva = reader.ReadUInt32() - (uint)peImage.ImageNTHeaders.OptionalHeader.ImageBase;
			return true;
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x0000C856 File Offset: 0x0000AA56
		public override void WriteStubRelocs(StubType stubType, RelocDirectory relocDirectory, IChunk chunk, uint stubOffset)
		{
			if (stubType <= StubType.EntryPoint)
			{
				relocDirectory.Add(chunk, stubOffset + 4U);
				return;
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x0000C86D File Offset: 0x0000AA6D
		public override void WriteStub(StubType stubType, DataWriter writer, ulong imageBase, uint stubRva, uint managedFuncRva)
		{
			if (stubType <= StubType.EntryPoint)
			{
				writer.WriteUInt16(0);
				writer.WriteUInt16(9727);
				writer.WriteUInt32((uint)imageBase + managedFuncRva);
				return;
			}
			throw new ArgumentOutOfRangeException();
		}
	}
}
