using System;
using dnlib.DotNet.Writer;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet
{
	// Token: 0x02000068 RID: 104
	internal abstract class CpuArch
	{
		// Token: 0x060004A6 RID: 1190
		public abstract uint GetStubAlignment(StubType stubType);

		// Token: 0x060004A7 RID: 1191
		public abstract uint GetStubSize(StubType stubType);

		// Token: 0x060004A8 RID: 1192
		public abstract uint GetStubCodeOffset(StubType stubType);

		// Token: 0x060004A9 RID: 1193 RVA: 0x0000C674 File Offset: 0x0000A874
		public static bool TryGetCpuArch(Machine machine, out CpuArch cpuArch)
		{
			if (machine <= Machine.I386_Native_Linux)
			{
				if (machine <= Machine.ARMNT_Native_NetBSD)
				{
					if (machine <= Machine.ARMNT)
					{
						if (machine != Machine.I386)
						{
							if (machine != Machine.ARMNT)
							{
								goto IL_13E;
							}
							goto IL_135;
						}
					}
					else
					{
						if (machine == Machine.IA64)
						{
							cpuArch = CpuArch.itaniumCpuArch;
							return true;
						}
						if (machine == Machine.ARM64_Native_FreeBSD)
						{
							goto IL_13E;
						}
						if (machine != Machine.ARMNT_Native_NetBSD)
						{
							goto IL_13E;
						}
						goto IL_135;
					}
				}
				else if (machine <= Machine.AMD64_Native_FreeBSD)
				{
					if (machine != Machine.I386_Native_NetBSD)
					{
						if (machine != Machine.AMD64_Native_FreeBSD)
						{
							goto IL_13E;
						}
						goto IL_123;
					}
				}
				else if (machine != Machine.I386_Native_Apple)
				{
					if (machine == Machine.ARMNT_Native_Apple)
					{
						goto IL_135;
					}
					if (machine != Machine.I386_Native_Linux)
					{
						goto IL_13E;
					}
				}
			}
			else if (machine <= Machine.ARMNT_Native_FreeBSD)
			{
				if (machine <= Machine.AMD64)
				{
					if (machine == Machine.ARMNT_Native_Linux)
					{
						goto IL_135;
					}
					if (machine != Machine.AMD64)
					{
						goto IL_13E;
					}
					goto IL_123;
				}
				else
				{
					if (machine == Machine.AMD64_Native_NetBSD)
					{
						goto IL_123;
					}
					if (machine == Machine.ARM64)
					{
						goto IL_13E;
					}
					if (machine != Machine.ARMNT_Native_FreeBSD)
					{
						goto IL_13E;
					}
					goto IL_135;
				}
			}
			else if (machine <= Machine.AMD64_Native_Apple)
			{
				if (machine != Machine.I386_Native_FreeBSD)
				{
					if (machine == Machine.ARM64_Native_NetBSD)
					{
						goto IL_13E;
					}
					if (machine != Machine.AMD64_Native_Apple)
					{
						goto IL_13E;
					}
					goto IL_123;
				}
			}
			else
			{
				if (machine == Machine.ARM64_Native_Linux || machine == Machine.ARM64_Native_Apple)
				{
					goto IL_13E;
				}
				if (machine != Machine.AMD64_Native_Linux)
				{
					goto IL_13E;
				}
				goto IL_123;
			}
			cpuArch = CpuArch.x86CpuArch;
			return true;
			IL_123:
			cpuArch = CpuArch.x64CpuArch;
			return true;
			IL_135:
			cpuArch = CpuArch.armCpuArch;
			return true;
			IL_13E:
			cpuArch = null;
			return false;
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x0000C7C3 File Offset: 0x0000A9C3
		public bool TryGetExportedRvaFromStub(ref DataReader reader, IPEImage peImage, out uint funcRva)
		{
			return this.TryGetExportedRvaFromStubCore(ref reader, peImage, out funcRva);
		}

		// Token: 0x060004AB RID: 1195
		protected abstract bool TryGetExportedRvaFromStubCore(ref DataReader reader, IPEImage peImage, out uint funcRva);

		// Token: 0x060004AC RID: 1196
		public abstract void WriteStubRelocs(StubType stubType, RelocDirectory relocDirectory, IChunk chunk, uint stubOffset);

		// Token: 0x060004AD RID: 1197
		public abstract void WriteStub(StubType stubType, DataWriter writer, ulong imageBase, uint stubRva, uint managedFuncRva);

		// Token: 0x040001D7 RID: 471
		private static readonly X86CpuArch x86CpuArch = new X86CpuArch();

		// Token: 0x040001D8 RID: 472
		private static readonly X64CpuArch x64CpuArch = new X64CpuArch();

		// Token: 0x040001D9 RID: 473
		private static readonly ItaniumCpuArch itaniumCpuArch = new ItaniumCpuArch();

		// Token: 0x040001DA RID: 474
		private static readonly ArmCpuArch armCpuArch = new ArmCpuArch();
	}
}
