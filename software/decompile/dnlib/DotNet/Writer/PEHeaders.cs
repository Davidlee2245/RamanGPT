using System;
using System.Collections.Generic;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet.Writer
{
	// Token: 0x020001A5 RID: 421
	public sealed class PEHeaders : IChunk
	{
		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06001703 RID: 5891 RVA: 0x00045530 File Offset: 0x00043730
		// (set) Token: 0x06001704 RID: 5892 RVA: 0x00045538 File Offset: 0x00043738
		public StartupStub StartupStub { get; set; }

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06001705 RID: 5893 RVA: 0x00045541 File Offset: 0x00043741
		// (set) Token: 0x06001706 RID: 5894 RVA: 0x00045549 File Offset: 0x00043749
		public ImageCor20Header ImageCor20Header { get; set; }

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06001707 RID: 5895 RVA: 0x00045552 File Offset: 0x00043752
		// (set) Token: 0x06001708 RID: 5896 RVA: 0x0004555A File Offset: 0x0004375A
		public ImportAddressTable ImportAddressTable { get; set; }

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x06001709 RID: 5897 RVA: 0x00045563 File Offset: 0x00043763
		// (set) Token: 0x0600170A RID: 5898 RVA: 0x0004556B File Offset: 0x0004376B
		public ImportDirectory ImportDirectory { get; set; }

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x0600170B RID: 5899 RVA: 0x00045574 File Offset: 0x00043774
		// (set) Token: 0x0600170C RID: 5900 RVA: 0x0004557C File Offset: 0x0004377C
		public Win32ResourcesChunk Win32Resources { get; set; }

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x0600170D RID: 5901 RVA: 0x00045585 File Offset: 0x00043785
		// (set) Token: 0x0600170E RID: 5902 RVA: 0x0004558D File Offset: 0x0004378D
		public RelocDirectory RelocDirectory { get; set; }

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x0600170F RID: 5903 RVA: 0x00045596 File Offset: 0x00043796
		// (set) Token: 0x06001710 RID: 5904 RVA: 0x0004559E File Offset: 0x0004379E
		public DebugDirectory DebugDirectory { get; set; }

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x06001711 RID: 5905 RVA: 0x000455A7 File Offset: 0x000437A7
		// (set) Token: 0x06001712 RID: 5906 RVA: 0x000455AF File Offset: 0x000437AF
		internal IChunk ExportDirectory { get; set; }

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x06001713 RID: 5907 RVA: 0x000455B8 File Offset: 0x000437B8
		public ulong ImageBase
		{
			get
			{
				return this.imageBase;
			}
		}

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x06001714 RID: 5908 RVA: 0x000455C0 File Offset: 0x000437C0
		// (set) Token: 0x06001715 RID: 5909 RVA: 0x000455C8 File Offset: 0x000437C8
		public bool IsExeFile
		{
			get
			{
				return this.isExeFile;
			}
			set
			{
				this.isExeFile = value;
			}
		}

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x06001716 RID: 5910 RVA: 0x000455D1 File Offset: 0x000437D1
		public FileOffset FileOffset
		{
			get
			{
				return this.offset;
			}
		}

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x06001717 RID: 5911 RVA: 0x000455D9 File Offset: 0x000437D9
		public RVA RVA
		{
			get
			{
				return this.rva;
			}
		}

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x06001718 RID: 5912 RVA: 0x000455E1 File Offset: 0x000437E1
		public uint SectionAlignment
		{
			get
			{
				return this.sectionAlignment;
			}
		}

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x06001719 RID: 5913 RVA: 0x000455E9 File Offset: 0x000437E9
		public uint FileAlignment
		{
			get
			{
				return this.fileAlignment;
			}
		}

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x0600171A RID: 5914 RVA: 0x000455F1 File Offset: 0x000437F1
		// (set) Token: 0x0600171B RID: 5915 RVA: 0x000455F9 File Offset: 0x000437F9
		public IList<PESection> PESections
		{
			get
			{
				return this.sections;
			}
			set
			{
				this.sections = value;
			}
		}

		// Token: 0x0600171C RID: 5916 RVA: 0x00045602 File Offset: 0x00043802
		public PEHeaders() : this(new PEHeadersOptions())
		{
		}

		// Token: 0x0600171D RID: 5917 RVA: 0x00045610 File Offset: 0x00043810
		public PEHeaders(PEHeadersOptions options)
		{
			this.options = (options ?? new PEHeadersOptions());
			this.sectionAlignment = (this.options.SectionAlignment ?? 8192U);
			this.fileAlignment = (this.options.FileAlignment ?? 512U);
		}

		// Token: 0x0600171E RID: 5918 RVA: 0x00045688 File Offset: 0x00043888
		public void SetOffset(FileOffset offset, RVA rva)
		{
			this.offset = offset;
			this.rva = rva;
			this.length = (uint)PEHeaders.dosHeader.Length;
			this.length += 24U;
			this.length += (this.Use32BitOptionalHeader() ? 224U : 240U);
			this.length += (uint)(this.sections.Count * 40);
			if (this.Use32BitOptionalHeader())
			{
				this.imageBase = (this.options.ImageBase ?? (this.IsExeFile ? 4194304UL : 268435456UL));
				return;
			}
			this.imageBase = (this.options.ImageBase ?? (this.IsExeFile ? 5368709120UL : 6442450944UL));
		}

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x0600171F RID: 5919 RVA: 0x00045780 File Offset: 0x00043980
		private int SectionsCount
		{
			get
			{
				int num = 0;
				using (IEnumerator<PESection> enumerator = this.sections.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.GetVirtualSize() != 0U)
						{
							num++;
						}
					}
				}
				return num;
			}
		}

		// Token: 0x06001720 RID: 5920 RVA: 0x000457D4 File Offset: 0x000439D4
		public uint GetFileLength()
		{
			return this.length;
		}

		// Token: 0x06001721 RID: 5921 RVA: 0x000457DC File Offset: 0x000439DC
		public uint GetVirtualSize()
		{
			return this.GetFileLength();
		}

		// Token: 0x06001722 RID: 5922 RVA: 0x000457E4 File Offset: 0x000439E4
		private IEnumerable<SectionSizeInfo> GetSectionSizeInfos()
		{
			foreach (PESection pesection in this.sections)
			{
				uint virtualSize = pesection.GetVirtualSize();
				if (virtualSize != 0U)
				{
					yield return new SectionSizeInfo(virtualSize, pesection.Characteristics);
				}
			}
			IEnumerator<PESection> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06001723 RID: 5923 RVA: 0x000457F4 File Offset: 0x000439F4
		public void WriteTo(DataWriter writer)
		{
			this.startOffset = writer.Position;
			writer.WriteBytes(PEHeaders.dosHeader);
			writer.WriteInt32(17744);
			writer.WriteUInt16((ushort)this.GetMachine());
			writer.WriteUInt16((ushort)this.SectionsCount);
			writer.WriteUInt32(this.options.TimeDateStamp ?? PEHeadersOptions.CreateNewTimeDateStamp());
			writer.WriteUInt32(this.options.PointerToSymbolTable.GetValueOrDefault());
			writer.WriteUInt32(this.options.NumberOfSymbols.GetValueOrDefault());
			writer.WriteUInt16(this.Use32BitOptionalHeader() ? 224 : 240);
			writer.WriteUInt16((ushort)this.GetCharacteristics());
			SectionSizes sectionSizes = new SectionSizes(this.fileAlignment, this.sectionAlignment, this.length, () => this.GetSectionSizeInfos());
			uint value = (uint)((this.StartupStub == null || !this.StartupStub.Enable) ? ((RVA)0U) : this.StartupStub.EntryPointRVA);
			if (this.Use32BitOptionalHeader())
			{
				writer.WriteUInt16(267);
				writer.WriteByte(this.options.MajorLinkerVersion ?? 11);
				writer.WriteByte(this.options.MinorLinkerVersion.GetValueOrDefault());
				writer.WriteUInt32(sectionSizes.SizeOfCode);
				writer.WriteUInt32(sectionSizes.SizeOfInitdData);
				writer.WriteUInt32(sectionSizes.SizeOfUninitdData);
				writer.WriteUInt32(value);
				writer.WriteUInt32(sectionSizes.BaseOfCode);
				writer.WriteUInt32(sectionSizes.BaseOfData);
				writer.WriteUInt32((uint)this.imageBase);
				writer.WriteUInt32(this.sectionAlignment);
				writer.WriteUInt32(this.fileAlignment);
				writer.WriteUInt16(this.options.MajorOperatingSystemVersion ?? 4);
				writer.WriteUInt16(this.options.MinorOperatingSystemVersion.GetValueOrDefault());
				writer.WriteUInt16(this.options.MajorImageVersion.GetValueOrDefault());
				writer.WriteUInt16(this.options.MinorImageVersion.GetValueOrDefault());
				writer.WriteUInt16(this.options.MajorSubsystemVersion ?? 4);
				writer.WriteUInt16(this.options.MinorSubsystemVersion.GetValueOrDefault());
				writer.WriteUInt32(this.options.Win32VersionValue.GetValueOrDefault());
				writer.WriteUInt32(sectionSizes.SizeOfImage);
				writer.WriteUInt32(sectionSizes.SizeOfHeaders);
				this.checkSumOffset = writer.Position;
				writer.WriteInt32(0);
				writer.WriteUInt16((ushort)(this.options.Subsystem ?? Subsystem.WindowsGui));
				writer.WriteUInt16((ushort)(this.options.DllCharacteristics ?? (DllCharacteristics.DynamicBase | DllCharacteristics.NxCompat | DllCharacteristics.NoSeh | DllCharacteristics.TerminalServerAware)));
				writer.WriteUInt32((uint)(this.options.SizeOfStackReserve ?? 1048576UL));
				writer.WriteUInt32((uint)(this.options.SizeOfStackCommit ?? 4096UL));
				writer.WriteUInt32((uint)(this.options.SizeOfHeapReserve ?? 1048576UL));
				writer.WriteUInt32((uint)(this.options.SizeOfHeapCommit ?? 4096UL));
				writer.WriteUInt32(this.options.LoaderFlags.GetValueOrDefault());
				writer.WriteUInt32(this.options.NumberOfRvaAndSizes ?? 16U);
			}
			else
			{
				writer.WriteUInt16(523);
				writer.WriteByte(this.options.MajorLinkerVersion ?? 11);
				writer.WriteByte(this.options.MinorLinkerVersion.GetValueOrDefault());
				writer.WriteUInt32(sectionSizes.SizeOfCode);
				writer.WriteUInt32(sectionSizes.SizeOfInitdData);
				writer.WriteUInt32(sectionSizes.SizeOfUninitdData);
				writer.WriteUInt32(value);
				writer.WriteUInt32(sectionSizes.BaseOfCode);
				writer.WriteUInt64(this.imageBase);
				writer.WriteUInt32(this.sectionAlignment);
				writer.WriteUInt32(this.fileAlignment);
				writer.WriteUInt16(this.options.MajorOperatingSystemVersion ?? 4);
				writer.WriteUInt16(this.options.MinorOperatingSystemVersion.GetValueOrDefault());
				writer.WriteUInt16(this.options.MajorImageVersion.GetValueOrDefault());
				writer.WriteUInt16(this.options.MinorImageVersion.GetValueOrDefault());
				writer.WriteUInt16(this.options.MajorSubsystemVersion ?? 4);
				writer.WriteUInt16(this.options.MinorSubsystemVersion.GetValueOrDefault());
				writer.WriteUInt32(this.options.Win32VersionValue.GetValueOrDefault());
				writer.WriteUInt32(sectionSizes.SizeOfImage);
				writer.WriteUInt32(sectionSizes.SizeOfHeaders);
				this.checkSumOffset = writer.Position;
				writer.WriteInt32(0);
				writer.WriteUInt16((ushort)(this.options.Subsystem ?? Subsystem.WindowsGui));
				writer.WriteUInt16((ushort)(this.options.DllCharacteristics ?? (DllCharacteristics.DynamicBase | DllCharacteristics.NxCompat | DllCharacteristics.NoSeh | DllCharacteristics.TerminalServerAware)));
				writer.WriteUInt64(this.options.SizeOfStackReserve ?? 4194304UL);
				writer.WriteUInt64(this.options.SizeOfStackCommit ?? 16384UL);
				writer.WriteUInt64(this.options.SizeOfHeapReserve ?? 1048576UL);
				writer.WriteUInt64(this.options.SizeOfHeapCommit ?? 8192UL);
				writer.WriteUInt32(this.options.LoaderFlags.GetValueOrDefault());
				writer.WriteUInt32(this.options.NumberOfRvaAndSizes ?? 16U);
			}
			writer.WriteDataDirectory(this.ExportDirectory);
			writer.WriteDataDirectory(this.ImportDirectory);
			writer.WriteDataDirectory(this.Win32Resources);
			writer.WriteDataDirectory(null);
			writer.WriteDataDirectory(null);
			writer.WriteDataDirectory(this.RelocDirectory);
			writer.WriteDebugDirectory(this.DebugDirectory);
			writer.WriteDataDirectory(null);
			writer.WriteDataDirectory(null);
			writer.WriteDataDirectory(null);
			writer.WriteDataDirectory(null);
			writer.WriteDataDirectory(null);
			writer.WriteDataDirectory(this.ImportAddressTable);
			writer.WriteDataDirectory(null);
			writer.WriteDataDirectory(this.ImageCor20Header);
			writer.WriteDataDirectory(null);
			uint num = Utils.AlignUp(sectionSizes.SizeOfHeaders, this.sectionAlignment);
			int num2 = 0;
			foreach (PESection pesection in this.sections)
			{
				if (pesection.GetVirtualSize() != 0U)
				{
					num += pesection.WriteHeaderTo(writer, this.fileAlignment, this.sectionAlignment, num);
				}
				else
				{
					num2++;
				}
			}
			if (num2 != 0)
			{
				writer.Position += (long)(num2 * 40);
			}
		}

		// Token: 0x06001724 RID: 5924 RVA: 0x00045FC8 File Offset: 0x000441C8
		public void WriteCheckSum(DataWriter writer, long length)
		{
			writer.Position = this.startOffset;
			uint value = writer.InternalStream.CalculatePECheckSum(length, this.checkSumOffset);
			writer.Position = this.checkSumOffset;
			writer.WriteUInt32(value);
		}

		// Token: 0x06001725 RID: 5925 RVA: 0x00046008 File Offset: 0x00044208
		private Machine GetMachine()
		{
			Machine? machine = this.options.Machine;
			if (machine == null)
			{
				return Machine.I386;
			}
			return machine.GetValueOrDefault();
		}

		// Token: 0x06001726 RID: 5926 RVA: 0x00046037 File Offset: 0x00044237
		private bool Use32BitOptionalHeader()
		{
			return !this.GetMachine().Is64Bit();
		}

		// Token: 0x06001727 RID: 5927 RVA: 0x00046048 File Offset: 0x00044248
		private Characteristics GetCharacteristics()
		{
			Characteristics characteristics = this.options.Characteristics ?? this.GetDefaultCharacteristics();
			if (this.IsExeFile)
			{
				characteristics &= ~Characteristics.Dll;
			}
			else
			{
				characteristics |= Characteristics.Dll;
			}
			return characteristics;
		}

		// Token: 0x06001728 RID: 5928 RVA: 0x00046095 File Offset: 0x00044295
		private Characteristics GetDefaultCharacteristics()
		{
			if (this.Use32BitOptionalHeader())
			{
				return Characteristics.ExecutableImage | Characteristics.Bit32Machine;
			}
			return Characteristics.ExecutableImage | Characteristics.LargeAddressAware;
		}

		// Token: 0x040007BC RID: 1980
		private IList<PESection> sections;

		// Token: 0x040007BD RID: 1981
		private readonly PEHeadersOptions options;

		// Token: 0x040007BE RID: 1982
		private FileOffset offset;

		// Token: 0x040007BF RID: 1983
		private RVA rva;

		// Token: 0x040007C0 RID: 1984
		private uint length;

		// Token: 0x040007C1 RID: 1985
		private readonly uint sectionAlignment;

		// Token: 0x040007C2 RID: 1986
		private readonly uint fileAlignment;

		// Token: 0x040007C3 RID: 1987
		private ulong imageBase;

		// Token: 0x040007C4 RID: 1988
		private long startOffset;

		// Token: 0x040007C5 RID: 1989
		private long checkSumOffset;

		// Token: 0x040007C6 RID: 1990
		private bool isExeFile;

		// Token: 0x040007C7 RID: 1991
		private static readonly byte[] dosHeader = new byte[]
		{
			77,
			90,
			144,
			0,
			3,
			0,
			0,
			0,
			4,
			0,
			0,
			0,
			byte.MaxValue,
			byte.MaxValue,
			0,
			0,
			184,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			64,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			0,
			128,
			0,
			0,
			0,
			14,
			31,
			186,
			14,
			0,
			180,
			9,
			205,
			33,
			184,
			1,
			76,
			205,
			33,
			84,
			104,
			105,
			115,
			32,
			112,
			114,
			111,
			103,
			114,
			97,
			109,
			32,
			99,
			97,
			110,
			110,
			111,
			116,
			32,
			98,
			101,
			32,
			114,
			117,
			110,
			32,
			105,
			110,
			32,
			68,
			79,
			83,
			32,
			109,
			111,
			100,
			101,
			46,
			13,
			13,
			10,
			36,
			0,
			0,
			0,
			0,
			0,
			0,
			0
		};
	}
}
