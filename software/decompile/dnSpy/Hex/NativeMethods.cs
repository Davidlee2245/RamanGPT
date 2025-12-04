using System;
using System.Runtime.InteropServices;

namespace dnSpy.Hex
{
	// Token: 0x0200033D RID: 829
	internal static class NativeMethods
	{
		// Token: 0x06001C8D RID: 7309
		[DllImport("kernel32", SetLastError = true)]
		public static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, IntPtr lpBuffer, IntPtr nSize, out IntPtr lpNumberOfBytesRead);

		// Token: 0x06001C8E RID: 7310
		[DllImport("kernel32", SetLastError = true)]
		public static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, IntPtr lpBuffer, IntPtr nSize, out IntPtr lpNumberOfBytesWritten);

		// Token: 0x06001C8F RID: 7311
		[DllImport("kernel32", SetLastError = true)]
		public static extern bool VirtualProtectEx(IntPtr hProcess, IntPtr lpAddress, IntPtr dwSize, uint flNewProtect, out uint lpflOldProtect);

		// Token: 0x06001C90 RID: 7312
		[DllImport("kernel32", EntryPoint = "VirtualQueryEx", SetLastError = true)]
		public static extern int VirtualQueryEx32(IntPtr hProcess, IntPtr lpAddress, out NativeMethods.MEMORY_BASIC_INFORMATION32 lpBuffer, uint dwLength);

		// Token: 0x06001C91 RID: 7313
		[DllImport("kernel32", EntryPoint = "VirtualQueryEx", SetLastError = true)]
		public static extern int VirtualQueryEx64(IntPtr hProcess, IntPtr lpAddress, out NativeMethods.MEMORY_BASIC_INFORMATION64 lpBuffer, ulong dwLength);

		// Token: 0x06001C92 RID: 7314
		[DllImport("kernel32", SetLastError = true)]
		public static extern uint GetProcessId(IntPtr hProcess);

		// Token: 0x06001C93 RID: 7315
		[DllImport("kernel32", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool IsWow64Process(IntPtr hProcess, out bool Wow64Process);

		// Token: 0x06001C94 RID: 7316
		[DllImport("kernel32")]
		public static extern void GetSystemInfo(out NativeMethods.SYSTEM_INFO Info);

		// Token: 0x06001C95 RID: 7317
		[DllImport("kernel32")]
		public static extern void GetNativeSystemInfo(out NativeMethods.SYSTEM_INFO Info);

		// Token: 0x04000A8E RID: 2702
		public const uint PAGE_NOACCESS = 1U;

		// Token: 0x04000A8F RID: 2703
		public const uint PAGE_READONLY = 2U;

		// Token: 0x04000A90 RID: 2704
		public const uint PAGE_READWRITE = 4U;

		// Token: 0x04000A91 RID: 2705
		public const uint PAGE_WRITECOPY = 8U;

		// Token: 0x04000A92 RID: 2706
		public const uint PAGE_EXECUTE = 16U;

		// Token: 0x04000A93 RID: 2707
		public const uint PAGE_EXECUTE_READ = 32U;

		// Token: 0x04000A94 RID: 2708
		public const uint PAGE_EXECUTE_READWRITE = 64U;

		// Token: 0x04000A95 RID: 2709
		public const uint PAGE_EXECUTE_WRITECOPY = 128U;

		// Token: 0x04000A96 RID: 2710
		public const uint PAGE_GUARD = 256U;

		// Token: 0x04000A97 RID: 2711
		public const uint PAGE_NOCACHE = 512U;

		// Token: 0x04000A98 RID: 2712
		public const uint PAGE_WRITECOMBINE = 1024U;

		// Token: 0x04000A99 RID: 2713
		public const int MEMORY_BASIC_INFORMATION32_SIZE = 28;

		// Token: 0x04000A9A RID: 2714
		public const int MEMORY_BASIC_INFORMATION64_SIZE = 48;

		// Token: 0x04000A9B RID: 2715
		public const uint MEM_COMMIT = 4096U;

		// Token: 0x04000A9C RID: 2716
		public const uint MEM_FREE = 65536U;

		// Token: 0x04000A9D RID: 2717
		public const uint MEM_RESERVE = 8192U;

		// Token: 0x02000A13 RID: 2579
		public struct MEMORY_BASIC_INFORMATION32
		{
			// Token: 0x04001B84 RID: 7044
			public uint BaseAddress;

			// Token: 0x04001B85 RID: 7045
			public uint AllocationBase;

			// Token: 0x04001B86 RID: 7046
			public uint AllocationProtect;

			// Token: 0x04001B87 RID: 7047
			public uint RegionSize;

			// Token: 0x04001B88 RID: 7048
			public uint State;

			// Token: 0x04001B89 RID: 7049
			public uint Protect;

			// Token: 0x04001B8A RID: 7050
			public uint Type;
		}

		// Token: 0x02000A14 RID: 2580
		public struct MEMORY_BASIC_INFORMATION64
		{
			// Token: 0x04001B8B RID: 7051
			public ulong BaseAddress;

			// Token: 0x04001B8C RID: 7052
			public ulong AllocationBase;

			// Token: 0x04001B8D RID: 7053
			public uint AllocationProtect;

			// Token: 0x04001B8E RID: 7054
			public uint __alignment1;

			// Token: 0x04001B8F RID: 7055
			public ulong RegionSize;

			// Token: 0x04001B90 RID: 7056
			public uint State;

			// Token: 0x04001B91 RID: 7057
			public uint Protect;

			// Token: 0x04001B92 RID: 7058
			public uint Type;

			// Token: 0x04001B93 RID: 7059
			public uint __alignment2;
		}

		// Token: 0x02000A15 RID: 2581
		public struct SYSTEM_INFO
		{
			// Token: 0x04001B94 RID: 7060
			public uint dwOemId;

			// Token: 0x04001B95 RID: 7061
			public uint dwPageSize;

			// Token: 0x04001B96 RID: 7062
			public IntPtr lpMinimumApplicationAddress;

			// Token: 0x04001B97 RID: 7063
			public IntPtr lpMaximumApplicationAddress;

			// Token: 0x04001B98 RID: 7064
			public IntPtr dwActiveProcessorMask;

			// Token: 0x04001B99 RID: 7065
			public uint dwNumberOfProcessors;

			// Token: 0x04001B9A RID: 7066
			public uint dwProcessorType;

			// Token: 0x04001B9B RID: 7067
			public uint dwAllocationGranularity;

			// Token: 0x04001B9C RID: 7068
			public ushort wProcessorLevel;

			// Token: 0x04001B9D RID: 7069
			public ushort wProcessorRevision;
		}
	}
}
