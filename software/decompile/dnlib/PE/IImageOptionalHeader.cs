using System;
using dnlib.IO;

namespace dnlib.PE
{
	// Token: 0x0200001F RID: 31
	public interface IImageOptionalHeader : IFileSection
	{
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000095 RID: 149
		ushort Magic { get; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000096 RID: 150
		byte MajorLinkerVersion { get; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000097 RID: 151
		byte MinorLinkerVersion { get; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000098 RID: 152
		uint SizeOfCode { get; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000099 RID: 153
		uint SizeOfInitializedData { get; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600009A RID: 154
		uint SizeOfUninitializedData { get; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600009B RID: 155
		RVA AddressOfEntryPoint { get; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600009C RID: 156
		RVA BaseOfCode { get; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600009D RID: 157
		RVA BaseOfData { get; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600009E RID: 158
		ulong ImageBase { get; }

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600009F RID: 159
		uint SectionAlignment { get; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000A0 RID: 160
		uint FileAlignment { get; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000A1 RID: 161
		ushort MajorOperatingSystemVersion { get; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000A2 RID: 162
		ushort MinorOperatingSystemVersion { get; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000A3 RID: 163
		ushort MajorImageVersion { get; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000A4 RID: 164
		ushort MinorImageVersion { get; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000A5 RID: 165
		ushort MajorSubsystemVersion { get; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000A6 RID: 166
		ushort MinorSubsystemVersion { get; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000A7 RID: 167
		uint Win32VersionValue { get; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000A8 RID: 168
		uint SizeOfImage { get; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000A9 RID: 169
		uint SizeOfHeaders { get; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000AA RID: 170
		uint CheckSum { get; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000AB RID: 171
		Subsystem Subsystem { get; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000AC RID: 172
		DllCharacteristics DllCharacteristics { get; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000AD RID: 173
		ulong SizeOfStackReserve { get; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000AE RID: 174
		ulong SizeOfStackCommit { get; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000AF RID: 175
		ulong SizeOfHeapReserve { get; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000B0 RID: 176
		ulong SizeOfHeapCommit { get; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000B1 RID: 177
		uint LoaderFlags { get; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000B2 RID: 178
		uint NumberOfRvaAndSizes { get; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000B3 RID: 179
		ImageDataDirectory[] DataDirectories { get; }
	}
}
