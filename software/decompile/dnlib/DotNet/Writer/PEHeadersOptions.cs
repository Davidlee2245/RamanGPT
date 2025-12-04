using System;
using dnlib.PE;

namespace dnlib.DotNet.Writer
{
	// Token: 0x020001A4 RID: 420
	public sealed class PEHeadersOptions
	{
		// Token: 0x06001700 RID: 5888 RVA: 0x000454EC File Offset: 0x000436EC
		public static uint CreateNewTimeDateStamp()
		{
			return (uint)(DateTime.UtcNow - PEHeadersOptions.Epoch).TotalSeconds;
		}

		// Token: 0x0400079E RID: 1950
		public const DllCharacteristics DefaultDllCharacteristics = dnlib.PE.DllCharacteristics.DynamicBase | dnlib.PE.DllCharacteristics.NxCompat | dnlib.PE.DllCharacteristics.NoSeh | dnlib.PE.DllCharacteristics.TerminalServerAware;

		// Token: 0x0400079F RID: 1951
		public const Subsystem DEFAULT_SUBSYSTEM = dnlib.PE.Subsystem.WindowsGui;

		// Token: 0x040007A0 RID: 1952
		public const byte DEFAULT_MAJOR_LINKER_VERSION = 11;

		// Token: 0x040007A1 RID: 1953
		public const byte DEFAULT_MINOR_LINKER_VERSION = 0;

		// Token: 0x040007A2 RID: 1954
		public Machine? Machine;

		// Token: 0x040007A3 RID: 1955
		public uint? TimeDateStamp;

		// Token: 0x040007A4 RID: 1956
		public uint? PointerToSymbolTable;

		// Token: 0x040007A5 RID: 1957
		public uint? NumberOfSymbols;

		// Token: 0x040007A6 RID: 1958
		public Characteristics? Characteristics;

		// Token: 0x040007A7 RID: 1959
		public byte? MajorLinkerVersion;

		// Token: 0x040007A8 RID: 1960
		public byte? MinorLinkerVersion;

		// Token: 0x040007A9 RID: 1961
		public ulong? ImageBase;

		// Token: 0x040007AA RID: 1962
		public uint? SectionAlignment;

		// Token: 0x040007AB RID: 1963
		public uint? FileAlignment;

		// Token: 0x040007AC RID: 1964
		public ushort? MajorOperatingSystemVersion;

		// Token: 0x040007AD RID: 1965
		public ushort? MinorOperatingSystemVersion;

		// Token: 0x040007AE RID: 1966
		public ushort? MajorImageVersion;

		// Token: 0x040007AF RID: 1967
		public ushort? MinorImageVersion;

		// Token: 0x040007B0 RID: 1968
		public ushort? MajorSubsystemVersion;

		// Token: 0x040007B1 RID: 1969
		public ushort? MinorSubsystemVersion;

		// Token: 0x040007B2 RID: 1970
		public uint? Win32VersionValue;

		// Token: 0x040007B3 RID: 1971
		public Subsystem? Subsystem;

		// Token: 0x040007B4 RID: 1972
		public DllCharacteristics? DllCharacteristics;

		// Token: 0x040007B5 RID: 1973
		public ulong? SizeOfStackReserve;

		// Token: 0x040007B6 RID: 1974
		public ulong? SizeOfStackCommit;

		// Token: 0x040007B7 RID: 1975
		public ulong? SizeOfHeapReserve;

		// Token: 0x040007B8 RID: 1976
		public ulong? SizeOfHeapCommit;

		// Token: 0x040007B9 RID: 1977
		public uint? LoaderFlags;

		// Token: 0x040007BA RID: 1978
		public uint? NumberOfRvaAndSizes;

		// Token: 0x040007BB RID: 1979
		private static readonly DateTime Epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
	}
}
