using System;
using System.Runtime.InteropServices;

namespace dnlib.PE
{
	// Token: 0x02000033 RID: 51
	internal static class ProcessorArchUtils
	{
		// Token: 0x06000170 RID: 368 RVA: 0x00004ACC File Offset: 0x00002CCC
		public static Machine GetProcessCpuArchitecture()
		{
			if (ProcessorArchUtils.cachedMachine == Machine.Unknown)
			{
				ProcessorArchUtils.cachedMachine = ProcessorArchUtils.GetProcessCpuArchitectureCore();
			}
			return ProcessorArchUtils.cachedMachine;
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00004AE4 File Offset: 0x00002CE4
		private static Machine GetProcessCpuArchitectureCore()
		{
			Machine result;
			if (ProcessorArchUtils.WindowsUtils.TryGetProcessCpuArchitecture(out result))
			{
				return result;
			}
			try
			{
				if (ProcessorArchUtils.RuntimeInformationUtils.TryGet_RuntimeInformation_Architecture(out result))
				{
					return result;
				}
			}
			catch (PlatformNotSupportedException)
			{
			}
			if (IntPtr.Size != 4)
			{
				return Machine.AMD64;
			}
			return Machine.I386;
		}

		// Token: 0x04000105 RID: 261
		private static Machine cachedMachine;

		// Token: 0x020002D1 RID: 721
		private static class RuntimeInformationUtils
		{
			// Token: 0x06002147 RID: 8519 RVA: 0x00068535 File Offset: 0x00066735
			public static bool TryGet_RuntimeInformation_Architecture(out Machine machine)
			{
				return ProcessorArchUtils.RuntimeInformationUtils.TryGetArchitecture((int)RuntimeInformation.ProcessArchitecture, out machine);
			}

			// Token: 0x06002148 RID: 8520 RVA: 0x00068544 File Offset: 0x00066744
			private static bool TryGetArchitecture(int architecture, out Machine machine)
			{
				switch (architecture)
				{
				case 0:
					machine = Machine.I386;
					return true;
				case 1:
					machine = Machine.AMD64;
					return true;
				case 2:
					machine = Machine.ARMNT;
					return true;
				case 3:
					machine = Machine.ARM64;
					return true;
				default:
					machine = Machine.Unknown;
					return false;
				}
			}
		}

		// Token: 0x020002D2 RID: 722
		private static class WindowsUtils
		{
			// Token: 0x06002149 RID: 8521
			[DllImport("kernel32")]
			private static extern void GetSystemInfo(out ProcessorArchUtils.WindowsUtils.SYSTEM_INFO lpSystemInfo);

			// Token: 0x0600214A RID: 8522 RVA: 0x00068594 File Offset: 0x00066794
			public static bool TryGetProcessCpuArchitecture(out Machine machine)
			{
				if (ProcessorArchUtils.WindowsUtils.canTryGetSystemInfo)
				{
					try
					{
						ProcessorArchUtils.WindowsUtils.SYSTEM_INFO system_INFO;
						ProcessorArchUtils.WindowsUtils.GetSystemInfo(out system_INFO);
						ProcessorArchUtils.WindowsUtils.ProcessorArchitecture wProcessorArchitecture = (ProcessorArchUtils.WindowsUtils.ProcessorArchitecture)system_INFO.wProcessorArchitecture;
						if (wProcessorArchitecture <= ProcessorArchUtils.WindowsUtils.ProcessorArchitecture.AMD64)
						{
							if (wProcessorArchitecture == ProcessorArchUtils.WindowsUtils.ProcessorArchitecture.INTEL)
							{
								machine = Machine.I386;
								return true;
							}
							switch (wProcessorArchitecture)
							{
							case ProcessorArchUtils.WindowsUtils.ProcessorArchitecture.ARM:
								machine = Machine.ARMNT;
								return true;
							case ProcessorArchUtils.WindowsUtils.ProcessorArchitecture.IA64:
								machine = Machine.IA64;
								return true;
							case ProcessorArchUtils.WindowsUtils.ProcessorArchitecture.AMD64:
								machine = Machine.AMD64;
								return true;
							}
						}
						else
						{
							if (wProcessorArchitecture == ProcessorArchUtils.WindowsUtils.ProcessorArchitecture.ARM64)
							{
								machine = Machine.ARM64;
								return true;
							}
							if (wProcessorArchitecture != ProcessorArchUtils.WindowsUtils.ProcessorArchitecture.UNKNOWN)
							{
							}
						}
					}
					catch (EntryPointNotFoundException)
					{
						ProcessorArchUtils.WindowsUtils.canTryGetSystemInfo = false;
					}
					catch (DllNotFoundException)
					{
						ProcessorArchUtils.WindowsUtils.canTryGetSystemInfo = false;
					}
				}
				machine = Machine.Unknown;
				return false;
			}

			// Token: 0x04000FAE RID: 4014
			private static bool canTryGetSystemInfo = true;

			// Token: 0x0200035A RID: 858
			private struct SYSTEM_INFO
			{
				// Token: 0x040011F0 RID: 4592
				public ushort wProcessorArchitecture;

				// Token: 0x040011F1 RID: 4593
				public ushort wReserved;

				// Token: 0x040011F2 RID: 4594
				public uint dwPageSize;

				// Token: 0x040011F3 RID: 4595
				public IntPtr lpMinimumApplicationAddress;

				// Token: 0x040011F4 RID: 4596
				public IntPtr lpMaximumApplicationAddress;

				// Token: 0x040011F5 RID: 4597
				public IntPtr dwActiveProcessorMask;

				// Token: 0x040011F6 RID: 4598
				public uint dwNumberOfProcessors;

				// Token: 0x040011F7 RID: 4599
				public uint dwProcessorType;

				// Token: 0x040011F8 RID: 4600
				public uint dwAllocationGranularity;

				// Token: 0x040011F9 RID: 4601
				public ushort wProcessorLevel;

				// Token: 0x040011FA RID: 4602
				public ushort wProcessorRevision;
			}

			// Token: 0x0200035B RID: 859
			private enum ProcessorArchitecture : ushort
			{
				// Token: 0x040011FC RID: 4604
				INTEL,
				// Token: 0x040011FD RID: 4605
				ARM = 5,
				// Token: 0x040011FE RID: 4606
				IA64,
				// Token: 0x040011FF RID: 4607
				AMD64 = 9,
				// Token: 0x04001200 RID: 4608
				ARM64 = 12,
				// Token: 0x04001201 RID: 4609
				UNKNOWN = 65535
			}
		}
	}
}
