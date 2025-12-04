using System;
using dnlib.DotNet.Writer;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet
{
	// Token: 0x0200006A RID: 106
	internal sealed class X64CpuArch : CpuArch
	{
		// Token: 0x060004B7 RID: 1207 RVA: 0x0000C89E File Offset: 0x0000AA9E
		public override uint GetStubAlignment(StubType stubType)
		{
			if (stubType <= StubType.EntryPoint)
			{
				return 4U;
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x0000C8AB File Offset: 0x0000AAAB
		public override uint GetStubSize(StubType stubType)
		{
			if (stubType <= StubType.EntryPoint)
			{
				return 14U;
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x0000C8B9 File Offset: 0x0000AAB9
		public override uint GetStubCodeOffset(StubType stubType)
		{
			if (stubType <= StubType.EntryPoint)
			{
				return 2U;
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x0000C8C8 File Offset: 0x0000AAC8
		protected override bool TryGetExportedRvaFromStubCore(ref DataReader reader, IPEImage peImage, out uint funcRva)
		{
			funcRva = 0U;
			if (reader.ReadUInt16() != 41288)
			{
				return false;
			}
			ulong num = reader.ReadUInt64();
			if (reader.ReadUInt16() != 57599)
			{
				return false;
			}
			ulong num2 = num - peImage.ImageNTHeaders.OptionalHeader.ImageBase;
			if (num2 > (ulong)-1)
			{
				return false;
			}
			funcRva = (uint)num2;
			return true;
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x0000C91C File Offset: 0x0000AB1C
		public override void WriteStubRelocs(StubType stubType, RelocDirectory relocDirectory, IChunk chunk, uint stubOffset)
		{
			if (stubType <= StubType.EntryPoint)
			{
				relocDirectory.Add(chunk, stubOffset + 4U);
				return;
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x0000C933 File Offset: 0x0000AB33
		public override void WriteStub(StubType stubType, DataWriter writer, ulong imageBase, uint stubRva, uint managedFuncRva)
		{
			if (stubType <= StubType.EntryPoint)
			{
				writer.WriteUInt16(0);
				writer.WriteUInt16(41288);
				writer.WriteUInt64(imageBase + (ulong)managedFuncRva);
				writer.WriteUInt16(57599);
				return;
			}
			throw new ArgumentOutOfRangeException();
		}
	}
}
