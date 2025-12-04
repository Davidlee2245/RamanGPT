using System;
using System.Collections.Generic;
using System.IO;
using dnlib.DotNet.MD;
using dnlib.IO;
using dnlib.PE;
using dnlib.W32Resources;

namespace dnlib.DotNet.Writer
{
	// Token: 0x0200019B RID: 411
	public class ModuleWriterOptionsBase
	{
		// Token: 0x14000006 RID: 6
		// (add) Token: 0x0600162E RID: 5678 RVA: 0x000410A0 File Offset: 0x0003F2A0
		// (remove) Token: 0x0600162F RID: 5679 RVA: 0x000410D8 File Offset: 0x0003F2D8
		public event EventHandler2<ModuleWriterEventArgs> WriterEvent;

		// Token: 0x06001630 RID: 5680 RVA: 0x0004110D File Offset: 0x0003F30D
		internal void RaiseEvent(object sender, ModuleWriterEventArgs e)
		{
			EventHandler2<ModuleWriterEventArgs> writerEvent = this.WriterEvent;
			if (writerEvent == null)
			{
				return;
			}
			writerEvent(sender, e);
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06001631 RID: 5681 RVA: 0x00041124 File Offset: 0x0003F324
		// (remove) Token: 0x06001632 RID: 5682 RVA: 0x0004115C File Offset: 0x0003F35C
		public event EventHandler2<ModuleWriterProgressEventArgs> ProgressUpdated;

		// Token: 0x06001633 RID: 5683 RVA: 0x00041191 File Offset: 0x0003F391
		internal void RaiseEvent(object sender, ModuleWriterProgressEventArgs e)
		{
			EventHandler2<ModuleWriterProgressEventArgs> progressUpdated = this.ProgressUpdated;
			if (progressUpdated == null)
			{
				return;
			}
			progressUpdated(sender, e);
		}

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x06001634 RID: 5684 RVA: 0x000411A5 File Offset: 0x0003F3A5
		// (set) Token: 0x06001635 RID: 5685 RVA: 0x000411AD File Offset: 0x0003F3AD
		public ILogger Logger
		{
			get
			{
				return this.logger;
			}
			set
			{
				this.logger = value;
			}
		}

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x06001636 RID: 5686 RVA: 0x000411B6 File Offset: 0x0003F3B6
		// (set) Token: 0x06001637 RID: 5687 RVA: 0x000411BE File Offset: 0x0003F3BE
		public ILogger MetadataLogger
		{
			get
			{
				return this.metadataLogger;
			}
			set
			{
				this.metadataLogger = value;
			}
		}

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x06001638 RID: 5688 RVA: 0x000411C8 File Offset: 0x0003F3C8
		// (set) Token: 0x06001639 RID: 5689 RVA: 0x000411ED File Offset: 0x0003F3ED
		public PEHeadersOptions PEHeadersOptions
		{
			get
			{
				PEHeadersOptions result;
				if ((result = this.peHeadersOptions) == null)
				{
					result = (this.peHeadersOptions = new PEHeadersOptions());
				}
				return result;
			}
			set
			{
				this.peHeadersOptions = value;
			}
		}

		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x0600163A RID: 5690 RVA: 0x000411F8 File Offset: 0x0003F3F8
		// (set) Token: 0x0600163B RID: 5691 RVA: 0x0004121D File Offset: 0x0003F41D
		public Cor20HeaderOptions Cor20HeaderOptions
		{
			get
			{
				Cor20HeaderOptions result;
				if ((result = this.cor20HeaderOptions) == null)
				{
					result = (this.cor20HeaderOptions = new Cor20HeaderOptions());
				}
				return result;
			}
			set
			{
				this.cor20HeaderOptions = value;
			}
		}

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x0600163C RID: 5692 RVA: 0x00041228 File Offset: 0x0003F428
		// (set) Token: 0x0600163D RID: 5693 RVA: 0x0004124D File Offset: 0x0003F44D
		public MetadataOptions MetadataOptions
		{
			get
			{
				MetadataOptions result;
				if ((result = this.metadataOptions) == null)
				{
					result = (this.metadataOptions = new MetadataOptions());
				}
				return result;
			}
			set
			{
				this.metadataOptions = value;
			}
		}

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x0600163E RID: 5694 RVA: 0x00041256 File Offset: 0x0003F456
		// (set) Token: 0x0600163F RID: 5695 RVA: 0x0004125E File Offset: 0x0003F45E
		public bool NoWin32Resources
		{
			get
			{
				return this.noWin32Resources;
			}
			set
			{
				this.noWin32Resources = value;
			}
		}

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x06001640 RID: 5696 RVA: 0x00041267 File Offset: 0x0003F467
		// (set) Token: 0x06001641 RID: 5697 RVA: 0x0004126F File Offset: 0x0003F46F
		public Win32Resources Win32Resources
		{
			get
			{
				return this.win32Resources;
			}
			set
			{
				this.win32Resources = value;
			}
		}

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x06001642 RID: 5698 RVA: 0x00041278 File Offset: 0x0003F478
		// (set) Token: 0x06001643 RID: 5699 RVA: 0x00041280 File Offset: 0x0003F480
		public bool DelaySign
		{
			get
			{
				return this.delaySign;
			}
			set
			{
				this.delaySign = value;
			}
		}

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x06001644 RID: 5700 RVA: 0x00041289 File Offset: 0x0003F489
		// (set) Token: 0x06001645 RID: 5701 RVA: 0x00041291 File Offset: 0x0003F491
		public StrongNameKey StrongNameKey
		{
			get
			{
				return this.strongNameKey;
			}
			set
			{
				this.strongNameKey = value;
			}
		}

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x06001646 RID: 5702 RVA: 0x0004129A File Offset: 0x0003F49A
		// (set) Token: 0x06001647 RID: 5703 RVA: 0x000412A2 File Offset: 0x0003F4A2
		public StrongNamePublicKey StrongNamePublicKey
		{
			get
			{
				return this.strongNamePublicKey;
			}
			set
			{
				this.strongNamePublicKey = value;
			}
		}

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x06001648 RID: 5704 RVA: 0x000412AB File Offset: 0x0003F4AB
		// (set) Token: 0x06001649 RID: 5705 RVA: 0x000412B3 File Offset: 0x0003F4B3
		public bool ShareMethodBodies { get; set; }

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x0600164A RID: 5706 RVA: 0x000412BC File Offset: 0x0003F4BC
		// (set) Token: 0x0600164B RID: 5707 RVA: 0x000412C4 File Offset: 0x0003F4C4
		public bool AddCheckSum { get; set; }

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x0600164C RID: 5708 RVA: 0x000412CD File Offset: 0x0003F4CD
		public bool Is64Bit
		{
			get
			{
				return this.PEHeadersOptions.Machine != null && this.PEHeadersOptions.Machine.Value.Is64Bit();
			}
		}

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x0600164D RID: 5709 RVA: 0x000412F8 File Offset: 0x0003F4F8
		// (set) Token: 0x0600164E RID: 5710 RVA: 0x00041300 File Offset: 0x0003F500
		public ModuleKind ModuleKind { get; set; }

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x0600164F RID: 5711 RVA: 0x00041309 File Offset: 0x0003F509
		public bool IsExeFile
		{
			get
			{
				return this.ModuleKind != ModuleKind.Dll && this.ModuleKind != ModuleKind.NetModule;
			}
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x06001650 RID: 5712 RVA: 0x00041322 File Offset: 0x0003F522
		// (set) Token: 0x06001651 RID: 5713 RVA: 0x0004132A File Offset: 0x0003F52A
		public bool WritePdb { get; set; }

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x06001652 RID: 5714 RVA: 0x00041333 File Offset: 0x0003F533
		// (set) Token: 0x06001653 RID: 5715 RVA: 0x0004133B File Offset: 0x0003F53B
		public PdbWriterOptions PdbOptions { get; set; }

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x06001654 RID: 5716 RVA: 0x00041344 File Offset: 0x0003F544
		// (set) Token: 0x06001655 RID: 5717 RVA: 0x0004134C File Offset: 0x0003F54C
		public string PdbFileName { get; set; }

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x06001656 RID: 5718 RVA: 0x00041355 File Offset: 0x0003F555
		// (set) Token: 0x06001657 RID: 5719 RVA: 0x0004135D File Offset: 0x0003F55D
		public string PdbFileNameInDebugDirectory { get; set; }

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x06001658 RID: 5720 RVA: 0x00041366 File Offset: 0x0003F566
		// (set) Token: 0x06001659 RID: 5721 RVA: 0x0004136E File Offset: 0x0003F56E
		public Stream PdbStream { get; set; }

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x0600165A RID: 5722 RVA: 0x00041377 File Offset: 0x0003F577
		// (set) Token: 0x0600165B RID: 5723 RVA: 0x0004137F File Offset: 0x0003F57F
		public Func<Stream, uint, ContentId> GetPdbContentId { get; set; }

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x0600165C RID: 5724 RVA: 0x00041388 File Offset: 0x0003F588
		// (set) Token: 0x0600165D RID: 5725 RVA: 0x00041390 File Offset: 0x0003F590
		public ChecksumAlgorithm PdbChecksumAlgorithm { get; set; } = ChecksumAlgorithm.SHA256;

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x0600165E RID: 5726 RVA: 0x00041399 File Offset: 0x0003F599
		// (set) Token: 0x0600165F RID: 5727 RVA: 0x000413A1 File Offset: 0x0003F5A1
		public bool AddMvidSection { get; set; }

		// Token: 0x06001660 RID: 5728 RVA: 0x000413AC File Offset: 0x0003F5AC
		protected ModuleWriterOptionsBase(ModuleDef module)
		{
			this.ShareMethodBodies = true;
			this.MetadataOptions.MetadataHeaderOptions.VersionString = module.RuntimeVersion;
			this.ModuleKind = module.Kind;
			this.PEHeadersOptions.Machine = new Machine?(module.Machine);
			this.PEHeadersOptions.Characteristics = new Characteristics?(module.Characteristics);
			this.PEHeadersOptions.DllCharacteristics = new DllCharacteristics?(module.DllCharacteristics);
			if (module.Kind == ModuleKind.Windows)
			{
				this.PEHeadersOptions.Subsystem = new Subsystem?(Subsystem.WindowsGui);
			}
			else
			{
				this.PEHeadersOptions.Subsystem = new Subsystem?(Subsystem.WindowsCui);
			}
			this.PEHeadersOptions.NumberOfRvaAndSizes = new uint?(16U);
			this.Cor20HeaderOptions.Flags = new ComImageFlags?(module.Cor20HeaderFlags);
			if (module.Assembly != null && !PublicKeyBase.IsNullOrEmpty2(module.Assembly.PublicKey))
			{
				this.Cor20HeaderOptions.Flags |= ComImageFlags.StrongNameSigned;
			}
			if (module.Cor20HeaderRuntimeVersion != null)
			{
				this.Cor20HeaderOptions.MajorRuntimeVersion = new ushort?((ushort)(module.Cor20HeaderRuntimeVersion.Value >> 16));
				this.Cor20HeaderOptions.MinorRuntimeVersion = new ushort?((ushort)module.Cor20HeaderRuntimeVersion.Value);
			}
			else if (module.IsClr1x)
			{
				this.Cor20HeaderOptions.MajorRuntimeVersion = new ushort?((ushort)2);
				this.Cor20HeaderOptions.MinorRuntimeVersion = new ushort?(0);
			}
			else
			{
				this.Cor20HeaderOptions.MajorRuntimeVersion = new ushort?((ushort)2);
				this.Cor20HeaderOptions.MinorRuntimeVersion = new ushort?((ushort)5);
			}
			if (module.TablesHeaderVersion != null)
			{
				this.MetadataOptions.TablesHeapOptions.MajorVersion = new byte?((byte)(module.TablesHeaderVersion.Value >> 8));
				this.MetadataOptions.TablesHeapOptions.MinorVersion = new byte?((byte)module.TablesHeaderVersion.Value);
			}
			else if (module.IsClr1x)
			{
				this.MetadataOptions.TablesHeapOptions.MajorVersion = new byte?((byte)1);
				this.MetadataOptions.TablesHeapOptions.MinorVersion = new byte?(0);
			}
			else
			{
				this.MetadataOptions.TablesHeapOptions.MajorVersion = new byte?((byte)2);
				this.MetadataOptions.TablesHeapOptions.MinorVersion = new byte?(0);
			}
			this.MetadataOptions.Flags |= MetadataFlags.AlwaysCreateGuidHeap;
			ModuleDefMD moduleDefMD = module as ModuleDefMD;
			if (moduleDefMD != null)
			{
				ImageNTHeaders imageNTHeaders = moduleDefMD.Metadata.PEImage.ImageNTHeaders;
				this.PEHeadersOptions.TimeDateStamp = new uint?(imageNTHeaders.FileHeader.TimeDateStamp);
				this.PEHeadersOptions.MajorLinkerVersion = new byte?(imageNTHeaders.OptionalHeader.MajorLinkerVersion);
				this.PEHeadersOptions.MinorLinkerVersion = new byte?(imageNTHeaders.OptionalHeader.MinorLinkerVersion);
				this.PEHeadersOptions.ImageBase = new ulong?(imageNTHeaders.OptionalHeader.ImageBase);
				this.PEHeadersOptions.MajorOperatingSystemVersion = new ushort?(imageNTHeaders.OptionalHeader.MajorOperatingSystemVersion);
				this.PEHeadersOptions.MinorOperatingSystemVersion = new ushort?(imageNTHeaders.OptionalHeader.MinorOperatingSystemVersion);
				this.PEHeadersOptions.MajorImageVersion = new ushort?(imageNTHeaders.OptionalHeader.MajorImageVersion);
				this.PEHeadersOptions.MinorImageVersion = new ushort?(imageNTHeaders.OptionalHeader.MinorImageVersion);
				this.PEHeadersOptions.MajorSubsystemVersion = new ushort?(imageNTHeaders.OptionalHeader.MajorSubsystemVersion);
				this.PEHeadersOptions.MinorSubsystemVersion = new ushort?(imageNTHeaders.OptionalHeader.MinorSubsystemVersion);
				this.PEHeadersOptions.Win32VersionValue = new uint?(imageNTHeaders.OptionalHeader.Win32VersionValue);
				this.AddCheckSum = (imageNTHeaders.OptionalHeader.CheckSum > 0U);
				this.AddMvidSection = ModuleWriterOptionsBase.HasMvidSection(moduleDefMD.Metadata.PEImage.ImageSectionHeaders);
				if (ModuleWriterOptionsBase.HasDebugDirectoryEntry(moduleDefMD.Metadata.PEImage.ImageDebugDirectories, ImageDebugType.Reproducible))
				{
					this.PdbOptions |= PdbWriterOptions.Deterministic;
				}
				if (ModuleWriterOptionsBase.HasDebugDirectoryEntry(moduleDefMD.Metadata.PEImage.ImageDebugDirectories, ImageDebugType.PdbChecksum))
				{
					this.PdbOptions |= PdbWriterOptions.PdbChecksum;
				}
				ChecksumAlgorithm pdbChecksumAlgorithm;
				if (ModuleWriterOptionsBase.TryGetPdbChecksumAlgorithm(moduleDefMD.Metadata.PEImage, moduleDefMD.Metadata.PEImage.ImageDebugDirectories, out pdbChecksumAlgorithm))
				{
					this.PdbChecksumAlgorithm = pdbChecksumAlgorithm;
				}
			}
			if (this.Is64Bit)
			{
				this.PEHeadersOptions.Characteristics &= ~Characteristics.Bit32Machine;
				this.PEHeadersOptions.Characteristics |= Characteristics.LargeAddressAware;
				return;
			}
			if (moduleDefMD == null)
			{
				this.PEHeadersOptions.Characteristics |= Characteristics.Bit32Machine;
			}
		}

		// Token: 0x06001661 RID: 5729 RVA: 0x00041908 File Offset: 0x0003FB08
		private static bool HasMvidSection(IList<ImageSectionHeader> sections)
		{
			int count = sections.Count;
			for (int i = 0; i < count; i++)
			{
				ImageSectionHeader imageSectionHeader = sections[i];
				if (imageSectionHeader.VirtualSize == 16U)
				{
					byte[] name = imageSectionHeader.Name;
					if (name[0] == 46 && name[1] == 109 && name[2] == 118 && name[3] == 105 && name[4] == 100 && name[5] == 0)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06001662 RID: 5730 RVA: 0x0004196C File Offset: 0x0003FB6C
		private static bool HasDebugDirectoryEntry(IList<ImageDebugDirectory> debugDirs, ImageDebugType type)
		{
			int count = debugDirs.Count;
			for (int i = 0; i < count; i++)
			{
				if (debugDirs[i].Type == type)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001663 RID: 5731 RVA: 0x000419A0 File Offset: 0x0003FBA0
		private static bool TryGetPdbChecksumAlgorithm(IPEImage peImage, IList<ImageDebugDirectory> debugDirs, out ChecksumAlgorithm pdbChecksumAlgorithm)
		{
			int count = debugDirs.Count;
			for (int i = 0; i < count; i++)
			{
				ImageDebugDirectory imageDebugDirectory = debugDirs[i];
				if (imageDebugDirectory.Type == ImageDebugType.PdbChecksum)
				{
					DataReader dataReader = peImage.CreateReader(imageDebugDirectory.AddressOfRawData, imageDebugDirectory.SizeOfData);
					if (ModuleWriterOptionsBase.TryGetPdbChecksumAlgorithm(ref dataReader, out pdbChecksumAlgorithm))
					{
						return true;
					}
				}
			}
			pdbChecksumAlgorithm = ChecksumAlgorithm.SHA256;
			return false;
		}

		// Token: 0x06001664 RID: 5732 RVA: 0x000419F8 File Offset: 0x0003FBF8
		private static bool TryGetPdbChecksumAlgorithm(ref DataReader reader, out ChecksumAlgorithm pdbChecksumAlgorithm)
		{
			try
			{
				int num;
				if (Hasher.TryGetChecksumAlgorithm(reader.TryReadZeroTerminatedUtf8String(), out pdbChecksumAlgorithm, out num) && num == (int)reader.BytesLeft)
				{
					return true;
				}
			}
			catch (IOException)
			{
			}
			catch (ArgumentException)
			{
			}
			pdbChecksumAlgorithm = ChecksumAlgorithm.SHA256;
			return false;
		}

		// Token: 0x06001665 RID: 5733 RVA: 0x00041A4C File Offset: 0x0003FC4C
		public void InitializeStrongNameSigning(ModuleDef module, StrongNameKey signatureKey)
		{
			this.StrongNameKey = signatureKey;
			this.StrongNamePublicKey = null;
			if (module.Assembly != null)
			{
				module.Assembly.CustomAttributes.RemoveAll("System.Reflection.AssemblySignatureKeyAttribute");
			}
		}

		// Token: 0x06001666 RID: 5734 RVA: 0x00041A79 File Offset: 0x0003FC79
		public void InitializeEnhancedStrongNameSigning(ModuleDef module, StrongNameKey signatureKey, StrongNamePublicKey signaturePubKey)
		{
			this.InitializeStrongNameSigning(module, signatureKey);
			this.StrongNameKey = this.StrongNameKey.WithHashAlgorithm(signaturePubKey.HashAlgorithm);
		}

		// Token: 0x06001667 RID: 5735 RVA: 0x00041A9A File Offset: 0x0003FC9A
		public void InitializeEnhancedStrongNameSigning(ModuleDef module, StrongNameKey signatureKey, StrongNamePublicKey signaturePubKey, StrongNameKey identityKey, StrongNamePublicKey identityPubKey)
		{
			this.StrongNameKey = signatureKey.WithHashAlgorithm(signaturePubKey.HashAlgorithm);
			this.StrongNamePublicKey = identityPubKey;
			if (module.Assembly != null)
			{
				module.Assembly.UpdateOrCreateAssemblySignatureKeyAttribute(identityPubKey, identityKey, signaturePubKey);
			}
		}

		// Token: 0x0400072F RID: 1839
		private PEHeadersOptions peHeadersOptions;

		// Token: 0x04000730 RID: 1840
		private Cor20HeaderOptions cor20HeaderOptions;

		// Token: 0x04000731 RID: 1841
		private MetadataOptions metadataOptions;

		// Token: 0x04000732 RID: 1842
		private ILogger logger;

		// Token: 0x04000733 RID: 1843
		private ILogger metadataLogger;

		// Token: 0x04000734 RID: 1844
		private bool noWin32Resources;

		// Token: 0x04000735 RID: 1845
		private Win32Resources win32Resources;

		// Token: 0x04000736 RID: 1846
		private StrongNameKey strongNameKey;

		// Token: 0x04000737 RID: 1847
		private StrongNamePublicKey strongNamePublicKey;

		// Token: 0x04000738 RID: 1848
		private bool delaySign;

		// Token: 0x04000744 RID: 1860
		private const ChecksumAlgorithm DefaultPdbChecksumAlgorithm = ChecksumAlgorithm.SHA256;
	}
}
