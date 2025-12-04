using System;
using dnlib.DotNet.Writer;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet
{
	// Token: 0x0200006C RID: 108
	internal sealed class ArmCpuArch : CpuArch
	{
		// Token: 0x060004C5 RID: 1221 RVA: 0x0000CAD9 File Offset: 0x0000ACD9
		public override uint GetStubAlignment(StubType stubType)
		{
			if (stubType <= StubType.EntryPoint)
			{
				return 4U;
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x0000CAE6 File Offset: 0x0000ACE6
		public override uint GetStubSize(StubType stubType)
		{
			if (stubType <= StubType.EntryPoint)
			{
				return 8U;
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x0000CAF3 File Offset: 0x0000ACF3
		public override uint GetStubCodeOffset(StubType stubType)
		{
			if (stubType <= StubType.EntryPoint)
			{
				return 0U;
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x0000CB00 File Offset: 0x0000AD00
		protected override bool TryGetExportedRvaFromStubCore(ref DataReader reader, IPEImage peImage, out uint funcRva)
		{
			funcRva = 0U;
			if (reader.ReadUInt32() != 4026595551U)
			{
				return false;
			}
			funcRva = reader.ReadUInt32() - (uint)peImage.ImageNTHeaders.OptionalHeader.ImageBase;
			return true;
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x0000CB2F File Offset: 0x0000AD2F
		public override void WriteStubRelocs(StubType stubType, RelocDirectory relocDirectory, IChunk chunk, uint stubOffset)
		{
			if (stubType <= StubType.EntryPoint)
			{
				relocDirectory.Add(chunk, stubOffset + 4U);
				return;
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x0000CB46 File Offset: 0x0000AD46
		public override void WriteStub(StubType stubType, DataWriter writer, ulong imageBase, uint stubRva, uint managedFuncRva)
		{
			if (stubType <= StubType.EntryPoint)
			{
				writer.WriteUInt32(4026595551U);
				writer.WriteUInt32((uint)imageBase + managedFuncRva);
				return;
			}
			throw new ArgumentOutOfRangeException();
		}
	}
}
