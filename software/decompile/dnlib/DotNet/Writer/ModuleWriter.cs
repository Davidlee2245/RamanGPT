using System;
using System.Collections.Generic;
using dnlib.DotNet.MD;
using dnlib.IO;
using dnlib.PE;
using dnlib.W32Resources;

namespace dnlib.DotNet.Writer
{
	// Token: 0x02000195 RID: 405
	public sealed class ModuleWriter : ModuleWriterBase
	{
		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x06001606 RID: 5638 RVA: 0x000406C2 File Offset: 0x0003E8C2
		public override ModuleDef Module
		{
			get
			{
				return this.module;
			}
		}

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x06001607 RID: 5639 RVA: 0x000406CA File Offset: 0x0003E8CA
		public override ModuleWriterOptionsBase TheOptions
		{
			get
			{
				return this.Options;
			}
		}

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x06001608 RID: 5640 RVA: 0x000406D4 File Offset: 0x0003E8D4
		// (set) Token: 0x06001609 RID: 5641 RVA: 0x000406FF File Offset: 0x0003E8FF
		public ModuleWriterOptions Options
		{
			get
			{
				ModuleWriterOptions result;
				if ((result = this.options) == null)
				{
					result = (this.options = new ModuleWriterOptions(this.module));
				}
				return result;
			}
			set
			{
				this.options = value;
			}
		}

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x0600160A RID: 5642 RVA: 0x00040708 File Offset: 0x0003E908
		public override List<PESection> Sections
		{
			get
			{
				return this.sections;
			}
		}

		// Token: 0x0600160B RID: 5643 RVA: 0x00040710 File Offset: 0x0003E910
		public override void AddSection(PESection section)
		{
			if (this.sections.Count > 0 && this.sections[this.sections.Count - 1] == this.relocSection)
			{
				this.sections.Insert(this.sections.Count - 1, section);
				return;
			}
			this.sections.Add(section);
		}

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x0600160C RID: 5644 RVA: 0x00040771 File Offset: 0x0003E971
		public override PESection TextSection
		{
			get
			{
				return this.textSection;
			}
		}

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x0600160D RID: 5645 RVA: 0x00040779 File Offset: 0x0003E979
		internal PESection SdataSection
		{
			get
			{
				return this.sdataSection;
			}
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x0600160E RID: 5646 RVA: 0x00040781 File Offset: 0x0003E981
		public override PESection RsrcSection
		{
			get
			{
				return this.rsrcSection;
			}
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x0600160F RID: 5647 RVA: 0x00040789 File Offset: 0x0003E989
		public PESection RelocSection
		{
			get
			{
				return this.relocSection;
			}
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x06001610 RID: 5648 RVA: 0x00040791 File Offset: 0x0003E991
		public PEHeaders PEHeaders
		{
			get
			{
				return this.peHeaders;
			}
		}

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06001611 RID: 5649 RVA: 0x00040799 File Offset: 0x0003E999
		public ImportAddressTable ImportAddressTable
		{
			get
			{
				return this.importAddressTable;
			}
		}

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06001612 RID: 5650 RVA: 0x000407A1 File Offset: 0x0003E9A1
		public ImageCor20Header ImageCor20Header
		{
			get
			{
				return this.imageCor20Header;
			}
		}

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x06001613 RID: 5651 RVA: 0x000407A9 File Offset: 0x0003E9A9
		public ImportDirectory ImportDirectory
		{
			get
			{
				return this.importDirectory;
			}
		}

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x06001614 RID: 5652 RVA: 0x000407B1 File Offset: 0x0003E9B1
		public StartupStub StartupStub
		{
			get
			{
				return this.startupStub;
			}
		}

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x06001615 RID: 5653 RVA: 0x000407B9 File Offset: 0x0003E9B9
		public RelocDirectory RelocDirectory
		{
			get
			{
				return this.relocDirectory;
			}
		}

		// Token: 0x06001616 RID: 5654 RVA: 0x000407C1 File Offset: 0x0003E9C1
		public ModuleWriter(ModuleDef module) : this(module, null)
		{
		}

		// Token: 0x06001617 RID: 5655 RVA: 0x000407CB File Offset: 0x0003E9CB
		public ModuleWriter(ModuleDef module, ModuleWriterOptions options)
		{
			this.module = module;
			this.options = options;
		}

		// Token: 0x06001618 RID: 5656 RVA: 0x000407E1 File Offset: 0x0003E9E1
		protected override long WriteImpl()
		{
			this.Initialize();
			this.metadata.CreateTables();
			return this.WriteFile();
		}

		// Token: 0x06001619 RID: 5657 RVA: 0x000407FA File Offset: 0x0003E9FA
		private void Initialize()
		{
			this.CreateSections();
			base.OnWriterEvent(ModuleWriterEvent.PESectionsCreated);
			this.CreateChunks();
			base.OnWriterEvent(ModuleWriterEvent.ChunksCreated);
			this.AddChunksToSections();
			base.OnWriterEvent(ModuleWriterEvent.ChunksAddedToSections);
		}

		// Token: 0x0600161A RID: 5658 RVA: 0x00040823 File Offset: 0x0003EA23
		protected override Win32Resources GetWin32Resources()
		{
			if (this.Options.NoWin32Resources)
			{
				return null;
			}
			return this.Options.Win32Resources ?? this.module.Win32Resources;
		}

		// Token: 0x0600161B RID: 5659 RVA: 0x00040850 File Offset: 0x0003EA50
		private void CreateSections()
		{
			this.sections = new List<PESection>();
			if (this.TheOptions.AddMvidSection)
			{
				this.sections.Add(this.mvidSection = new PESection(".mvid", 1107296320U));
			}
			this.sections.Add(this.textSection = new PESection(".text", 1610612768U));
			this.sections.Add(this.sdataSection = new PESection(".sdata", 3221225536U));
			if (this.GetWin32Resources() != null)
			{
				this.sections.Add(this.rsrcSection = new PESection(".rsrc", 1073741888U));
			}
			this.sections.Add(this.relocSection = new PESection(".reloc", 1107296320U));
		}

		// Token: 0x0600161C RID: 5660 RVA: 0x0004092C File Offset: 0x0003EB2C
		private void CreateChunks()
		{
			this.peHeaders = new PEHeaders(this.Options.PEHeadersOptions);
			Machine machine = this.Options.PEHeadersOptions.Machine ?? Machine.I386;
			bool is64bit = machine.Is64Bit();
			this.relocDirectory = new RelocDirectory(machine);
			if (machine.IsI386())
			{
				this.needStartupStub = true;
			}
			this.importAddressTable = new ImportAddressTable(is64bit);
			this.importDirectory = new ImportDirectory(is64bit);
			this.startupStub = new StartupStub(this.relocDirectory, machine, delegate(string format, object[] args)
			{
				base.Error(format, args);
			});
			base.CreateStrongNameSignature();
			this.imageCor20Header = new ImageCor20Header(this.Options.Cor20HeaderOptions);
			base.CreateMetadataChunks(this.module);
			this.managedExportsWriter = new ManagedExportsWriter(UTF8String.ToSystemStringOrEmpty(this.module.Name), machine, this.relocDirectory, this.metadata, this.peHeaders, delegate(string format, object[] args)
			{
				base.Error(format, args);
			});
			base.CreateDebugDirectory();
			this.importDirectory.IsExeFile = this.Options.IsExeFile;
			this.peHeaders.IsExeFile = this.Options.IsExeFile;
		}

		// Token: 0x0600161D RID: 5661 RVA: 0x00040A64 File Offset: 0x0003EC64
		private void AddChunksToSections()
		{
			uint alignment = (this.Options.PEHeadersOptions.Machine ?? Machine.I386).Is64Bit() ? 8U : 4U;
			if (this.mvidSection != null)
			{
				this.mvidSection.Add(new ByteArrayChunk((this.module.Mvid ?? Guid.Empty).ToByteArray()), 1U);
			}
			this.textSection.Add(this.importAddressTable, alignment);
			this.textSection.Add(this.imageCor20Header, 4U);
			this.textSection.Add(this.strongNameSignature, 4U);
			this.managedExportsWriter.AddTextChunks(this.textSection);
			this.textSection.Add(this.constants, 8U);
			this.textSection.Add(this.methodBodies, 4U);
			this.textSection.Add(this.netResources, 4U);
			this.textSection.Add(this.metadata, 4U);
			this.textSection.Add(this.debugDirectory, 4U);
			this.textSection.Add(this.importDirectory, alignment);
			this.textSection.Add(this.startupStub, this.startupStub.Alignment);
			this.managedExportsWriter.AddSdataChunks(this.sdataSection);
			if (this.GetWin32Resources() != null)
			{
				this.rsrcSection.Add(this.win32Resources, 8U);
			}
			this.relocSection.Add(this.relocDirectory, 4U);
		}

		// Token: 0x0600161E RID: 5662 RVA: 0x00040BF8 File Offset: 0x0003EDF8
		private long WriteFile()
		{
			this.managedExportsWriter.AddExportedMethods(this.metadata.ExportedMethods, base.GetTimeDateStamp());
			if (this.managedExportsWriter.HasExports)
			{
				this.needStartupStub = true;
			}
			base.OnWriterEvent(ModuleWriterEvent.BeginWritePdb);
			base.WritePdbFile();
			base.OnWriterEvent(ModuleWriterEvent.EndWritePdb);
			this.metadata.OnBeforeSetOffset();
			base.OnWriterEvent(ModuleWriterEvent.BeginCalculateRvasAndFileOffsets);
			List<IChunk> list = new List<IChunk>();
			list.Add(this.peHeaders);
			if (!this.managedExportsWriter.HasExports)
			{
				this.sections.Remove(this.sdataSection);
			}
			if (!this.relocDirectory.NeedsRelocSection && !this.managedExportsWriter.HasExports && !this.needStartupStub)
			{
				this.sections.Remove(this.relocSection);
			}
			this.importAddressTable.Enable = this.needStartupStub;
			this.importDirectory.Enable = this.needStartupStub;
			this.startupStub.Enable = this.needStartupStub;
			foreach (PESection item in this.sections)
			{
				list.Add(item);
			}
			this.peHeaders.PESections = this.sections;
			int num = this.sections.IndexOf(this.relocSection);
			if (num >= 0 && num != this.sections.Count - 1)
			{
				throw new InvalidOperationException("Reloc section must be the last section, use AddSection() to add a section");
			}
			base.CalculateRvasAndFileOffsets(list, (FileOffset)0U, (RVA)0U, this.peHeaders.FileAlignment, this.peHeaders.SectionAlignment);
			base.OnWriterEvent(ModuleWriterEvent.EndCalculateRvasAndFileOffsets);
			this.InitializeChunkProperties();
			base.OnWriterEvent(ModuleWriterEvent.BeginWriteChunks);
			DataWriter dataWriter = new DataWriter(this.destStream);
			base.WriteChunks(dataWriter, list, (FileOffset)0U, this.peHeaders.FileAlignment);
			long num2 = dataWriter.Position - this.destStreamBaseOffset;
			base.OnWriterEvent(ModuleWriterEvent.EndWriteChunks);
			base.OnWriterEvent(ModuleWriterEvent.BeginStrongNameSign);
			if (this.Options.StrongNameKey != null)
			{
				base.StrongNameSign((long)((ulong)this.strongNameSignature.FileOffset));
			}
			base.OnWriterEvent(ModuleWriterEvent.EndStrongNameSign);
			base.OnWriterEvent(ModuleWriterEvent.BeginWritePEChecksum);
			if (this.Options.AddCheckSum)
			{
				this.peHeaders.WriteCheckSum(dataWriter, num2);
			}
			base.OnWriterEvent(ModuleWriterEvent.EndWritePEChecksum);
			return num2;
		}

		// Token: 0x0600161F RID: 5663 RVA: 0x00040E48 File Offset: 0x0003F048
		private void InitializeChunkProperties()
		{
			this.Options.Cor20HeaderOptions.EntryPoint = new uint?(this.GetEntryPoint());
			this.importAddressTable.ImportDirectory = this.importDirectory;
			this.importDirectory.ImportAddressTable = this.importAddressTable;
			this.startupStub.ImportDirectory = this.importDirectory;
			this.startupStub.PEHeaders = this.peHeaders;
			this.peHeaders.StartupStub = this.startupStub;
			this.peHeaders.ImageCor20Header = this.imageCor20Header;
			this.peHeaders.ImportAddressTable = this.importAddressTable;
			this.peHeaders.ImportDirectory = this.importDirectory;
			this.peHeaders.Win32Resources = this.win32Resources;
			this.peHeaders.RelocDirectory = this.relocDirectory;
			this.peHeaders.DebugDirectory = this.debugDirectory;
			this.imageCor20Header.Metadata = this.metadata;
			this.imageCor20Header.NetResources = this.netResources;
			this.imageCor20Header.StrongNameSignature = this.strongNameSignature;
			this.managedExportsWriter.InitializeChunkProperties();
		}

		// Token: 0x06001620 RID: 5664 RVA: 0x00040F6C File Offset: 0x0003F16C
		private uint GetEntryPoint()
		{
			MethodDef methodDef = this.module.ManagedEntryPoint as MethodDef;
			if (methodDef != null)
			{
				return new MDToken(Table.Method, this.metadata.GetRid(methodDef)).Raw;
			}
			FileDef fileDef = this.module.ManagedEntryPoint as FileDef;
			if (fileDef != null)
			{
				return new MDToken(Table.File, this.metadata.GetRid(fileDef)).Raw;
			}
			uint nativeEntryPoint = (uint)this.module.NativeEntryPoint;
			if (nativeEntryPoint != 0U)
			{
				return nativeEntryPoint;
			}
			return 0U;
		}

		// Token: 0x04000711 RID: 1809
		private const uint DEFAULT_RELOC_ALIGNMENT = 4U;

		// Token: 0x04000712 RID: 1810
		private const uint MVID_ALIGNMENT = 1U;

		// Token: 0x04000713 RID: 1811
		private readonly ModuleDef module;

		// Token: 0x04000714 RID: 1812
		private ModuleWriterOptions options;

		// Token: 0x04000715 RID: 1813
		private List<PESection> sections;

		// Token: 0x04000716 RID: 1814
		private PESection mvidSection;

		// Token: 0x04000717 RID: 1815
		private PESection textSection;

		// Token: 0x04000718 RID: 1816
		private PESection sdataSection;

		// Token: 0x04000719 RID: 1817
		private PESection rsrcSection;

		// Token: 0x0400071A RID: 1818
		private PESection relocSection;

		// Token: 0x0400071B RID: 1819
		private PEHeaders peHeaders;

		// Token: 0x0400071C RID: 1820
		private ImportAddressTable importAddressTable;

		// Token: 0x0400071D RID: 1821
		private ImageCor20Header imageCor20Header;

		// Token: 0x0400071E RID: 1822
		private ImportDirectory importDirectory;

		// Token: 0x0400071F RID: 1823
		private StartupStub startupStub;

		// Token: 0x04000720 RID: 1824
		private RelocDirectory relocDirectory;

		// Token: 0x04000721 RID: 1825
		private ManagedExportsWriter managedExportsWriter;

		// Token: 0x04000722 RID: 1826
		private bool needStartupStub;
	}
}
