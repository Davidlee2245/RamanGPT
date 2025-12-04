using System;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet.Writer
{
	// Token: 0x020001B0 RID: 432
	public sealed class StartupStub : IChunk
	{
		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x06001797 RID: 6039 RVA: 0x000497D1 File Offset: 0x000479D1
		// (set) Token: 0x06001798 RID: 6040 RVA: 0x000497D9 File Offset: 0x000479D9
		public ImportDirectory ImportDirectory { get; set; }

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x06001799 RID: 6041 RVA: 0x000497E2 File Offset: 0x000479E2
		// (set) Token: 0x0600179A RID: 6042 RVA: 0x000497EA File Offset: 0x000479EA
		public PEHeaders PEHeaders { get; set; }

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x0600179B RID: 6043 RVA: 0x000497F3 File Offset: 0x000479F3
		public FileOffset FileOffset
		{
			get
			{
				return this.offset;
			}
		}

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x0600179C RID: 6044 RVA: 0x000497FB File Offset: 0x000479FB
		public RVA RVA
		{
			get
			{
				return this.rva;
			}
		}

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x0600179D RID: 6045 RVA: 0x00049803 File Offset: 0x00047A03
		public RVA EntryPointRVA
		{
			get
			{
				return this.rva + ((this.cpuArch == null) ? 0U : this.cpuArch.GetStubCodeOffset(StubType.EntryPoint));
			}
		}

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x0600179E RID: 6046 RVA: 0x00049823 File Offset: 0x00047A23
		// (set) Token: 0x0600179F RID: 6047 RVA: 0x0004982B File Offset: 0x00047A2B
		internal bool Enable { get; set; }

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x060017A0 RID: 6048 RVA: 0x00049834 File Offset: 0x00047A34
		internal uint Alignment
		{
			get
			{
				if (this.cpuArch != null)
				{
					return this.cpuArch.GetStubAlignment(StubType.EntryPoint);
				}
				return 1U;
			}
		}

		// Token: 0x060017A1 RID: 6049 RVA: 0x0004984C File Offset: 0x00047A4C
		internal StartupStub(RelocDirectory relocDirectory, Machine machine, Action<string, object[]> logError)
		{
			this.relocDirectory = relocDirectory;
			this.machine = machine;
			this.logError = logError;
			CpuArch.TryGetCpuArch(machine, out this.cpuArch);
		}

		// Token: 0x060017A2 RID: 6050 RVA: 0x00049878 File Offset: 0x00047A78
		public void SetOffset(FileOffset offset, RVA rva)
		{
			this.offset = offset;
			this.rva = rva;
			if (!this.Enable)
			{
				return;
			}
			if (this.cpuArch == null)
			{
				this.logError("The module needs an unmanaged entry point but the CPU architecture isn't supported: {0} (0x{1:X4})", new object[]
				{
					this.machine,
					(ushort)this.machine
				});
				return;
			}
			this.cpuArch.WriteStubRelocs(StubType.EntryPoint, this.relocDirectory, this, 0U);
		}

		// Token: 0x060017A3 RID: 6051 RVA: 0x000498EB File Offset: 0x00047AEB
		public uint GetFileLength()
		{
			if (!this.Enable)
			{
				return 0U;
			}
			if (this.cpuArch == null)
			{
				return 0U;
			}
			return this.cpuArch.GetStubSize(StubType.EntryPoint);
		}

		// Token: 0x060017A4 RID: 6052 RVA: 0x0004990D File Offset: 0x00047B0D
		public uint GetVirtualSize()
		{
			return this.GetFileLength();
		}

		// Token: 0x060017A5 RID: 6053 RVA: 0x00049915 File Offset: 0x00047B15
		public void WriteTo(DataWriter writer)
		{
			if (!this.Enable)
			{
				return;
			}
			if (this.cpuArch == null)
			{
				return;
			}
			this.cpuArch.WriteStub(StubType.EntryPoint, writer, this.PEHeaders.ImageBase, (uint)this.rva, (uint)this.ImportDirectory.IatCorXxxMainRVA);
		}

		// Token: 0x04000803 RID: 2051
		private const StubType stubType = StubType.EntryPoint;

		// Token: 0x04000804 RID: 2052
		private readonly RelocDirectory relocDirectory;

		// Token: 0x04000805 RID: 2053
		private readonly Machine machine;

		// Token: 0x04000806 RID: 2054
		private readonly CpuArch cpuArch;

		// Token: 0x04000807 RID: 2055
		private readonly Action<string, object[]> logError;

		// Token: 0x04000808 RID: 2056
		private FileOffset offset;

		// Token: 0x04000809 RID: 2057
		private RVA rva;
	}
}
