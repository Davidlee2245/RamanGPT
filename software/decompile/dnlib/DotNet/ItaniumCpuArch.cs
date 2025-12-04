using System;
using dnlib.DotNet.Writer;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet
{
	// Token: 0x0200006B RID: 107
	internal sealed class ItaniumCpuArch : CpuArch
	{
		// Token: 0x060004BE RID: 1214 RVA: 0x0000C96F File Offset: 0x0000AB6F
		public override uint GetStubAlignment(StubType stubType)
		{
			if (stubType <= StubType.EntryPoint)
			{
				return 16U;
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x0000C97D File Offset: 0x0000AB7D
		public override uint GetStubSize(StubType stubType)
		{
			if (stubType <= StubType.EntryPoint)
			{
				return 48U;
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0000C98B File Offset: 0x0000AB8B
		public override uint GetStubCodeOffset(StubType stubType)
		{
			if (stubType <= StubType.EntryPoint)
			{
				return 32U;
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x0000C99C File Offset: 0x0000AB9C
		protected override bool TryGetExportedRvaFromStubCore(ref DataReader reader, IPEImage peImage, out uint funcRva)
		{
			funcRva = 0U;
			ulong num = reader.ReadUInt64();
			ulong num2 = reader.ReadUInt64();
			reader.Position = (uint)peImage.ToFileOffset((RVA)(num - peImage.ImageNTHeaders.OptionalHeader.ImageBase));
			if (reader.ReadUInt64() != 4656739709999925259UL)
			{
				return false;
			}
			if (reader.ReadUInt64() != 1125899909476388UL)
			{
				return false;
			}
			if (reader.ReadUInt64() != 5791646816365709328UL)
			{
				return false;
			}
			if (reader.ReadUInt64() != 36029209336053764UL)
			{
				return false;
			}
			ulong num3 = num2 - peImage.ImageNTHeaders.OptionalHeader.ImageBase;
			if (num3 > (ulong)-1)
			{
				return false;
			}
			funcRva = (uint)num3;
			return true;
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x0000CA44 File Offset: 0x0000AC44
		public override void WriteStubRelocs(StubType stubType, RelocDirectory relocDirectory, IChunk chunk, uint stubOffset)
		{
			if (stubType <= StubType.EntryPoint)
			{
				relocDirectory.Add(chunk, stubOffset + 32U);
				relocDirectory.Add(chunk, stubOffset + 40U);
				return;
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x0000CA68 File Offset: 0x0000AC68
		public override void WriteStub(StubType stubType, DataWriter writer, ulong imageBase, uint stubRva, uint managedFuncRva)
		{
			if (stubType <= StubType.EntryPoint)
			{
				writer.WriteUInt64(4656739709999925259UL);
				writer.WriteUInt64(1125899909476388UL);
				writer.WriteUInt64(5791646816365709328UL);
				writer.WriteUInt64(36029209336053764UL);
				writer.WriteUInt64(imageBase + (ulong)stubRva);
				writer.WriteUInt64(imageBase + (ulong)managedFuncRva);
				return;
			}
			throw new ArgumentOutOfRangeException();
		}
	}
}
