using System;
using System.Collections.Generic;
using dnlib.DotNet.MD;
using dnlib.IO;
using dnlib.PE;
using dnlib.W32Resources;

namespace dnlib.DotNet.Writer
{
	// Token: 0x020001A0 RID: 416
	public sealed class NativeModuleWriter : ModuleWriterBase
	{
		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x060016A7 RID: 5799 RVA: 0x00042AA4 File Offset: 0x00040CA4
		public ModuleDefMD ModuleDefMD
		{
			get
			{
				return this.module;
			}
		}

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x060016A8 RID: 5800 RVA: 0x00042AAC File Offset: 0x00040CAC
		public override ModuleDef Module
		{
			get
			{
				return this.module;
			}
		}

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x060016A9 RID: 5801 RVA: 0x00042AB4 File Offset: 0x00040CB4
		public override ModuleWriterOptionsBase TheOptions
		{
			get
			{
				return this.Options;
			}
		}

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x060016AA RID: 5802 RVA: 0x00042ABC File Offset: 0x00040CBC
		// (set) Token: 0x060016AB RID: 5803 RVA: 0x00042AE8 File Offset: 0x00040CE8
		public NativeModuleWriterOptions Options
		{
			get
			{
				NativeModuleWriterOptions result;
				if ((result = this.options) == null)
				{
					result = (this.options = new NativeModuleWriterOptions(this.module, true));
				}
				return result;
			}
			set
			{
				this.options = value;
			}
		}

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x060016AC RID: 5804 RVA: 0x00042AF1 File Offset: 0x00040CF1
		public override List<PESection> Sections
		{
			get
			{
				return this.sections;
			}
		}

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x060016AD RID: 5805 RVA: 0x00042AF9 File Offset: 0x00040CF9
		public List<NativeModuleWriter.OrigSection> OrigSections
		{
			get
			{
				return this.origSections;
			}
		}

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x060016AE RID: 5806 RVA: 0x00042B01 File Offset: 0x00040D01
		public override PESection TextSection
		{
			get
			{
				return this.textSection;
			}
		}

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x060016AF RID: 5807 RVA: 0x00042B09 File Offset: 0x00040D09
		public override PESection RsrcSection
		{
			get
			{
				return this.rsrcSection;
			}
		}

		// Token: 0x060016B0 RID: 5808 RVA: 0x00042B11 File Offset: 0x00040D11
		public NativeModuleWriter(ModuleDefMD module, NativeModuleWriterOptions options)
		{
			this.module = module;
			this.options = options;
			this.peImage = module.Metadata.PEImage;
			this.reusedChunks = new List<NativeModuleWriter.ReusedChunkInfo>();
		}

		// Token: 0x060016B1 RID: 5809 RVA: 0x00042B44 File Offset: 0x00040D44
		protected override long WriteImpl()
		{
			long result;
			try
			{
				result = this.Write();
			}
			finally
			{
				if (this.origSections != null)
				{
					foreach (NativeModuleWriter.OrigSection origSection in this.origSections)
					{
						origSection.Dispose();
					}
				}
			}
			return result;
		}

		// Token: 0x060016B2 RID: 5810 RVA: 0x00042BB4 File Offset: 0x00040DB4
		private long Write()
		{
			this.Initialize();
			this.metadata.KeepFieldRVA = true;
			this.metadata.CreateTables();
			return this.WriteFile();
		}

		// Token: 0x060016B3 RID: 5811 RVA: 0x00042BD9 File Offset: 0x00040DD9
		private void Initialize()
		{
			this.CreateSections();
			base.OnWriterEvent(ModuleWriterEvent.PESectionsCreated);
			this.CreateChunks();
			base.OnWriterEvent(ModuleWriterEvent.ChunksCreated);
			this.AddChunksToSections();
			base.OnWriterEvent(ModuleWriterEvent.ChunksAddedToSections);
		}

		// Token: 0x060016B4 RID: 5812 RVA: 0x00042C02 File Offset: 0x00040E02
		private void CreateSections()
		{
			this.CreatePESections();
			this.CreateRawSections();
			this.CreateExtraData();
		}

		// Token: 0x060016B5 RID: 5813 RVA: 0x00042C18 File Offset: 0x00040E18
		private void CreateChunks()
		{
			base.CreateMetadataChunks(this.module);
			this.methodBodies.CanReuseOldBodyLocation = this.Options.OptimizeImageSize;
			base.CreateDebugDirectory();
			this.imageCor20Header = new ByteArrayChunk(new byte[72]);
			base.CreateStrongNameSignature();
		}

		// Token: 0x060016B6 RID: 5814 RVA: 0x00042C68 File Offset: 0x00040E68
		private void AddChunksToSections()
		{
			this.textSection.Add(this.imageCor20Header, 4U);
			this.textSection.Add(this.strongNameSignature, 4U);
			this.textSection.Add(this.constants, 8U);
			this.textSection.Add(this.methodBodies, 4U);
			this.textSection.Add(this.netResources, 4U);
			this.textSection.Add(this.metadata, 4U);
			this.textSection.Add(this.debugDirectory, 4U);
			if (this.rsrcSection != null)
			{
				this.rsrcSection.Add(this.win32Resources, 8U);
			}
		}

		// Token: 0x060016B7 RID: 5815 RVA: 0x00042D0D File Offset: 0x00040F0D
		protected override Win32Resources GetWin32Resources()
		{
			if (this.Options.KeepWin32Resources)
			{
				return null;
			}
			if (this.Options.NoWin32Resources)
			{
				return null;
			}
			return this.Options.Win32Resources ?? this.module.Win32Resources;
		}

		// Token: 0x060016B8 RID: 5816 RVA: 0x00042D48 File Offset: 0x00040F48
		private void CreatePESections()
		{
			this.sections = new List<PESection>();
			this.sections.Add(this.textSection = new PESection(".text", 1610612768U));
			if (this.GetWin32Resources() != null)
			{
				this.sections.Add(this.rsrcSection = new PESection(".rsrc", 1073741888U));
			}
		}

		// Token: 0x060016B9 RID: 5817 RVA: 0x00042DB0 File Offset: 0x00040FB0
		private void CreateRawSections()
		{
			uint fileAlignment = this.peImage.ImageNTHeaders.OptionalHeader.FileAlignment;
			this.origSections = new List<NativeModuleWriter.OrigSection>(this.peImage.ImageSectionHeaders.Count);
			foreach (ImageSectionHeader imageSectionHeader in this.peImage.ImageSectionHeaders)
			{
				NativeModuleWriter.OrigSection origSection = new NativeModuleWriter.OrigSection(imageSectionHeader);
				this.origSections.Add(origSection);
				uint length = Utils.AlignUp(imageSectionHeader.SizeOfRawData, fileAlignment);
				origSection.Chunk = new DataReaderChunk(this.peImage.CreateReader(imageSectionHeader.VirtualAddress, length), imageSectionHeader.VirtualSize);
			}
		}

		// Token: 0x060016BA RID: 5818 RVA: 0x00042E74 File Offset: 0x00041074
		private DataReaderChunk CreateHeaderSection(out IChunk extraHeaderData)
		{
			uint num = this.GetOffsetAfterLastSectionHeader() + (uint)(this.sections.Count * 40);
			uint num2 = Math.Min(this.GetFirstRawDataFileOffset(), this.peImage.ImageNTHeaders.OptionalHeader.SectionAlignment);
			uint num3 = num;
			if (num2 > num3)
			{
				num3 = num2;
			}
			num3 = Utils.AlignUp(num3, this.peImage.ImageNTHeaders.OptionalHeader.FileAlignment);
			if (num3 <= this.peImage.ImageNTHeaders.OptionalHeader.SectionAlignment)
			{
				uint sizeOfHeaders = this.peImage.ImageNTHeaders.OptionalHeader.SizeOfHeaders;
				uint num4;
				if (num3 <= sizeOfHeaders)
				{
					num4 = 0U;
				}
				else
				{
					num4 = num3 - sizeOfHeaders;
					num3 = sizeOfHeaders;
				}
				if (num4 > 0U)
				{
					extraHeaderData = new ByteArrayChunk(new byte[num4]);
				}
				else
				{
					extraHeaderData = null;
				}
				return new DataReaderChunk(this.peImage.CreateReader((FileOffset)0U, num3));
			}
			throw new ModuleWriterException("Could not create header");
		}

		// Token: 0x060016BB RID: 5819 RVA: 0x00042F49 File Offset: 0x00041149
		private uint GetOffsetAfterLastSectionHeader()
		{
			return (uint)this.peImage.ImageSectionHeaders[this.peImage.ImageSectionHeaders.Count - 1].EndOffset;
		}

		// Token: 0x060016BC RID: 5820 RVA: 0x00042F74 File Offset: 0x00041174
		private uint GetFirstRawDataFileOffset()
		{
			uint num = uint.MaxValue;
			foreach (ImageSectionHeader imageSectionHeader in this.peImage.ImageSectionHeaders)
			{
				num = Math.Min(num, imageSectionHeader.PointerToRawData);
			}
			return num;
		}

		// Token: 0x060016BD RID: 5821 RVA: 0x00042FD0 File Offset: 0x000411D0
		private void CreateExtraData()
		{
			if (!this.Options.KeepExtraPEData)
			{
				return;
			}
			uint lastFileSectionOffset = this.GetLastFileSectionOffset();
			this.extraData = new DataReaderChunk(this.peImage.CreateReader((FileOffset)lastFileSectionOffset));
			if (this.extraData.CreateReader().Length == 0U)
			{
				this.extraData = null;
			}
		}

		// Token: 0x060016BE RID: 5822 RVA: 0x00043028 File Offset: 0x00041228
		private uint GetLastFileSectionOffset()
		{
			uint num = 0U;
			foreach (NativeModuleWriter.OrigSection origSection in this.origSections)
			{
				num = Math.Max(num, (uint)(origSection.PESection.VirtualAddress + origSection.PESection.SizeOfRawData));
			}
			return (uint)(this.peImage.ToFileOffset((RVA)(num - 1U)) + 1U);
		}

		// Token: 0x060016BF RID: 5823 RVA: 0x000430A4 File Offset: 0x000412A4
		private void ReuseIfPossible(PESection section, IReuseChunk chunk, RVA origRva, uint origSize, uint requiredAlignment)
		{
			if (origRva == (RVA)0U || origSize == 0U)
			{
				return;
			}
			if (chunk == null)
			{
				return;
			}
			if (!chunk.CanReuse(origRva, origSize))
			{
				return;
			}
			if ((origRva & (RVA)(requiredAlignment - 1U)) != (RVA)0U)
			{
				return;
			}
			if (section.Remove(chunk) == null)
			{
				throw new InvalidOperationException();
			}
			this.reusedChunks.Add(new NativeModuleWriter.ReusedChunkInfo(chunk, origRva));
		}

		// Token: 0x060016C0 RID: 5824 RVA: 0x000430FC File Offset: 0x000412FC
		private FileOffset GetNewFileOffset(RVA rva)
		{
			foreach (NativeModuleWriter.OrigSection origSection in this.origSections)
			{
				ImageSectionHeader pesection = origSection.PESection;
				if (pesection.VirtualAddress <= rva && rva < pesection.VirtualAddress + Math.Max(pesection.VirtualSize, pesection.SizeOfRawData))
				{
					return origSection.Chunk.FileOffset + (rva - pesection.VirtualAddress);
				}
			}
			return (FileOffset)rva;
		}

		// Token: 0x060016C1 RID: 5825 RVA: 0x00043190 File Offset: 0x00041390
		private long WriteFile()
		{
			uint entryPointToken;
			bool entryPoint = this.GetEntryPoint(out entryPointToken);
			base.OnWriterEvent(ModuleWriterEvent.BeginWritePdb);
			base.WritePdbFile();
			base.OnWriterEvent(ModuleWriterEvent.EndWritePdb);
			this.metadata.OnBeforeSetOffset();
			base.OnWriterEvent(ModuleWriterEvent.BeginCalculateRvasAndFileOffsets);
			if (this.Options.OptimizeImageSize)
			{
				ImageDataDirectory metadata = this.module.Metadata.ImageCor20Header.Metadata;
				this.metadata.SetOffset(this.peImage.ToFileOffset(metadata.VirtualAddress), metadata.VirtualAddress);
				this.ReuseIfPossible(this.textSection, this.metadata, metadata.VirtualAddress, metadata.Size, 4U);
				ImageDataDirectory imageDataDirectory = this.peImage.ImageNTHeaders.OptionalHeader.DataDirectories[2];
				if (this.win32Resources != null && imageDataDirectory.VirtualAddress != (RVA)0U && imageDataDirectory.Size != 0U)
				{
					FileOffset offset = this.peImage.ToFileOffset(imageDataDirectory.VirtualAddress);
					if (this.win32Resources.CheckValidOffset(offset))
					{
						this.win32Resources.SetOffset(offset, imageDataDirectory.VirtualAddress);
						this.ReuseIfPossible(this.rsrcSection, this.win32Resources, imageDataDirectory.VirtualAddress, imageDataDirectory.Size, 8U);
					}
				}
				this.ReuseIfPossible(this.textSection, this.imageCor20Header, this.module.Metadata.PEImage.ImageNTHeaders.OptionalHeader.DataDirectories[14].VirtualAddress, this.module.Metadata.PEImage.ImageNTHeaders.OptionalHeader.DataDirectories[14].Size, 4U);
				if ((this.module.Metadata.ImageCor20Header.Flags & ComImageFlags.StrongNameSigned) != (ComImageFlags)0U)
				{
					this.ReuseIfPossible(this.textSection, this.strongNameSignature, this.module.Metadata.ImageCor20Header.StrongNameSignature.VirtualAddress, this.module.Metadata.ImageCor20Header.StrongNameSignature.Size, 4U);
				}
				this.ReuseIfPossible(this.textSection, this.netResources, this.module.Metadata.ImageCor20Header.Resources.VirtualAddress, this.module.Metadata.ImageCor20Header.Resources.Size, 4U);
				if (this.methodBodies.ReusedAllMethodBodyLocations)
				{
					this.textSection.Remove(this.methodBodies);
				}
				ImageDataDirectory imageDataDirectory2 = this.peImage.ImageNTHeaders.OptionalHeader.DataDirectories[6];
				uint origSize;
				if (imageDataDirectory2.VirtualAddress != (RVA)0U && imageDataDirectory2.Size != 0U && NativeModuleWriter.TryGetRealDebugDirectorySize(this.peImage, out origSize))
				{
					this.ReuseIfPossible(this.textSection, this.debugDirectory, imageDataDirectory2.VirtualAddress, origSize, 4U);
				}
			}
			if (this.constants.IsEmpty)
			{
				this.textSection.Remove(this.constants);
			}
			if (this.netResources.IsEmpty)
			{
				this.textSection.Remove(this.netResources);
			}
			if (this.textSection.IsEmpty)
			{
				this.sections.Remove(this.textSection);
			}
			if (this.rsrcSection != null && this.rsrcSection.IsEmpty)
			{
				this.sections.Remove(this.rsrcSection);
				this.rsrcSection = null;
			}
			IChunk chunk;
			DataReaderChunk dataReaderChunk = this.CreateHeaderSection(out chunk);
			List<IChunk> list = new List<IChunk>();
			uint headerLen;
			if (chunk != null)
			{
				ChunkList<IChunk> chunkList = new ChunkList<IChunk>();
				chunkList.Add(dataReaderChunk, 1U);
				chunkList.Add(chunk, 1U);
				list.Add(chunkList);
				headerLen = dataReaderChunk.GetVirtualSize() + chunk.GetVirtualSize();
			}
			else
			{
				list.Add(dataReaderChunk);
				headerLen = dataReaderChunk.GetVirtualSize();
			}
			foreach (NativeModuleWriter.OrigSection origSection in this.origSections)
			{
				list.Add(origSection.Chunk);
			}
			foreach (PESection item in this.sections)
			{
				list.Add(item);
			}
			if (this.extraData != null)
			{
				list.Add(this.extraData);
			}
			base.CalculateRvasAndFileOffsets(list, (FileOffset)0U, (RVA)0U, this.peImage.ImageNTHeaders.OptionalHeader.FileAlignment, this.peImage.ImageNTHeaders.OptionalHeader.SectionAlignment);
			if (this.reusedChunks.Count > 0 || this.methodBodies.HasReusedMethods)
			{
				this.methodBodies.InitializeReusedMethodBodies(new Func<RVA, FileOffset>(this.GetNewFileOffset));
				foreach (NativeModuleWriter.ReusedChunkInfo reusedChunkInfo in this.reusedChunks)
				{
					FileOffset newFileOffset = this.GetNewFileOffset(reusedChunkInfo.RVA);
					reusedChunkInfo.Chunk.SetOffset(newFileOffset, reusedChunkInfo.RVA);
				}
			}
			this.metadata.UpdateMethodAndFieldRvas();
			foreach (NativeModuleWriter.OrigSection origSection2 in this.origSections)
			{
				if (origSection2.Chunk.RVA != origSection2.PESection.VirtualAddress)
				{
					throw new ModuleWriterException("Invalid section RVA");
				}
			}
			base.OnWriterEvent(ModuleWriterEvent.EndCalculateRvasAndFileOffsets);
			base.OnWriterEvent(ModuleWriterEvent.BeginWriteChunks);
			DataWriter dataWriter = new DataWriter(this.destStream);
			base.WriteChunks(dataWriter, list, (FileOffset)0U, this.peImage.ImageNTHeaders.OptionalHeader.FileAlignment);
			long num = dataWriter.Position - this.destStreamBaseOffset;
			if (this.reusedChunks.Count > 0 || this.methodBodies.HasReusedMethods)
			{
				long position = dataWriter.Position;
				foreach (NativeModuleWriter.ReusedChunkInfo reusedChunkInfo2 in this.reusedChunks)
				{
					if (reusedChunkInfo2.Chunk.RVA != reusedChunkInfo2.RVA)
					{
						throw new InvalidOperationException();
					}
					dataWriter.Position = this.destStreamBaseOffset + (long)((ulong)reusedChunkInfo2.Chunk.FileOffset);
					reusedChunkInfo2.Chunk.VerifyWriteTo(dataWriter);
				}
				this.methodBodies.WriteReusedMethodBodies(dataWriter, this.destStreamBaseOffset);
				dataWriter.Position = position;
			}
			SectionSizes sectionSizes = new SectionSizes(this.peImage.ImageNTHeaders.OptionalHeader.FileAlignment, this.peImage.ImageNTHeaders.OptionalHeader.SectionAlignment, headerLen, new Func<IEnumerable<SectionSizeInfo>>(this.GetSectionSizeInfos));
			this.UpdateHeaderFields(dataWriter, entryPoint, entryPointToken, ref sectionSizes);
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
				this.destStream.Position = this.destStreamBaseOffset;
				uint value = this.destStream.CalculatePECheckSum(num, this.checkSumOffset);
				dataWriter.Position = this.checkSumOffset;
				dataWriter.WriteUInt32(value);
			}
			base.OnWriterEvent(ModuleWriterEvent.EndWritePEChecksum);
			return num;
		}

		// Token: 0x060016C2 RID: 5826 RVA: 0x000438F0 File Offset: 0x00041AF0
		private static bool TryGetRealDebugDirectorySize(IPEImage peImage, out uint realSize)
		{
			realSize = 0U;
			if (peImage.ImageDebugDirectories.Count == 0)
			{
				return false;
			}
			List<ImageDebugDirectory> list = new List<ImageDebugDirectory>(peImage.ImageDebugDirectories);
			list.Sort((ImageDebugDirectory a, ImageDebugDirectory b) => a.AddressOfRawData.CompareTo(b.AddressOfRawData));
			ImageDataDirectory imageDataDirectory = peImage.ImageNTHeaders.OptionalHeader.DataDirectories[6];
			uint num = (uint)(imageDataDirectory.VirtualAddress + imageDataDirectory.Size);
			for (int i = 0; i < list.Count; i++)
			{
				uint num2 = num + 3U & 4294967292U;
				ImageDebugDirectory imageDebugDirectory = list[i];
				if (imageDebugDirectory.AddressOfRawData != (RVA)0U && imageDebugDirectory.SizeOfData != 0U)
				{
					if (num > (uint)imageDebugDirectory.AddressOfRawData || imageDebugDirectory.AddressOfRawData > (RVA)num2)
					{
						return false;
					}
					num = (uint)(imageDebugDirectory.AddressOfRawData + imageDebugDirectory.SizeOfData);
				}
			}
			realSize = num - (uint)imageDataDirectory.VirtualAddress;
			return true;
		}

		// Token: 0x060016C3 RID: 5827 RVA: 0x000439C7 File Offset: 0x00041BC7
		private bool Is64Bit()
		{
			return this.peImage.ImageNTHeaders.OptionalHeader is ImageOptionalHeader64;
		}

		// Token: 0x060016C4 RID: 5828 RVA: 0x000439E4 File Offset: 0x00041BE4
		private Characteristics GetCharacteristics()
		{
			Characteristics characteristics = this.module.Characteristics;
			if (this.Is64Bit())
			{
				characteristics &= ~Characteristics.Bit32Machine;
			}
			else
			{
				characteristics |= Characteristics.Bit32Machine;
			}
			if (this.Options.IsExeFile)
			{
				characteristics &= ~Characteristics.Dll;
			}
			else
			{
				characteristics |= Characteristics.Dll;
			}
			return characteristics;
		}

		// Token: 0x060016C5 RID: 5829 RVA: 0x00043A38 File Offset: 0x00041C38
		private void UpdateHeaderFields(DataWriter writer, bool entryPointIsManagedOrNoEntryPoint, uint entryPointToken, ref SectionSizes sectionSizes)
		{
			long position = this.destStreamBaseOffset + (long)((ulong)this.peImage.ImageNTHeaders.FileHeader.StartOffset);
			long position2 = this.destStreamBaseOffset + (long)((ulong)this.peImage.ImageNTHeaders.OptionalHeader.StartOffset);
			long position3 = this.destStreamBaseOffset + (long)((ulong)this.peImage.ImageSectionHeaders[0].StartOffset);
			long num = this.destStreamBaseOffset + (long)((ulong)this.peImage.ImageNTHeaders.OptionalHeader.EndOffset) - 128L;
			long position4 = this.destStreamBaseOffset + (long)((ulong)this.imageCor20Header.FileOffset);
			PEHeadersOptions peheadersOptions = this.Options.PEHeadersOptions;
			writer.Position = position;
			writer.WriteUInt16((ushort)(peheadersOptions.Machine ?? this.module.Machine));
			writer.WriteUInt16((ushort)(this.origSections.Count + this.sections.Count));
			NativeModuleWriter.WriteUInt32(writer, peheadersOptions.TimeDateStamp);
			NativeModuleWriter.WriteUInt32(writer, peheadersOptions.PointerToSymbolTable);
			NativeModuleWriter.WriteUInt32(writer, peheadersOptions.NumberOfSymbols);
			writer.Position += 2L;
			writer.WriteUInt16((ushort)(peheadersOptions.Characteristics ?? this.GetCharacteristics()));
			writer.Position = position2;
			if (this.peImage.ImageNTHeaders.OptionalHeader is ImageOptionalHeader32)
			{
				writer.Position += 2L;
				NativeModuleWriter.WriteByte(writer, peheadersOptions.MajorLinkerVersion);
				NativeModuleWriter.WriteByte(writer, peheadersOptions.MinorLinkerVersion);
				writer.WriteUInt32(sectionSizes.SizeOfCode);
				writer.WriteUInt32(sectionSizes.SizeOfInitdData);
				writer.WriteUInt32(sectionSizes.SizeOfUninitdData);
				writer.Position += 4L;
				writer.WriteUInt32(sectionSizes.BaseOfCode);
				writer.WriteUInt32(sectionSizes.BaseOfData);
				NativeModuleWriter.WriteUInt32(writer, peheadersOptions.ImageBase);
				writer.Position += 8L;
				NativeModuleWriter.WriteUInt16(writer, peheadersOptions.MajorOperatingSystemVersion);
				NativeModuleWriter.WriteUInt16(writer, peheadersOptions.MinorOperatingSystemVersion);
				NativeModuleWriter.WriteUInt16(writer, peheadersOptions.MajorImageVersion);
				NativeModuleWriter.WriteUInt16(writer, peheadersOptions.MinorImageVersion);
				NativeModuleWriter.WriteUInt16(writer, peheadersOptions.MajorSubsystemVersion);
				NativeModuleWriter.WriteUInt16(writer, peheadersOptions.MinorSubsystemVersion);
				NativeModuleWriter.WriteUInt32(writer, peheadersOptions.Win32VersionValue);
				writer.WriteUInt32(sectionSizes.SizeOfImage);
				writer.WriteUInt32(sectionSizes.SizeOfHeaders);
				this.checkSumOffset = writer.Position;
				writer.WriteInt32(0);
				NativeModuleWriter.WriteUInt16(writer, peheadersOptions.Subsystem);
				NativeModuleWriter.WriteUInt16(writer, peheadersOptions.DllCharacteristics);
				NativeModuleWriter.WriteUInt32(writer, peheadersOptions.SizeOfStackReserve);
				NativeModuleWriter.WriteUInt32(writer, peheadersOptions.SizeOfStackCommit);
				NativeModuleWriter.WriteUInt32(writer, peheadersOptions.SizeOfHeapReserve);
				NativeModuleWriter.WriteUInt32(writer, peheadersOptions.SizeOfHeapCommit);
				NativeModuleWriter.WriteUInt32(writer, peheadersOptions.LoaderFlags);
				NativeModuleWriter.WriteUInt32(writer, peheadersOptions.NumberOfRvaAndSizes);
			}
			else
			{
				writer.Position += 2L;
				NativeModuleWriter.WriteByte(writer, peheadersOptions.MajorLinkerVersion);
				NativeModuleWriter.WriteByte(writer, peheadersOptions.MinorLinkerVersion);
				writer.WriteUInt32(sectionSizes.SizeOfCode);
				writer.WriteUInt32(sectionSizes.SizeOfInitdData);
				writer.WriteUInt32(sectionSizes.SizeOfUninitdData);
				writer.Position += 4L;
				writer.WriteUInt32(sectionSizes.BaseOfCode);
				NativeModuleWriter.WriteUInt64(writer, peheadersOptions.ImageBase);
				writer.Position += 8L;
				NativeModuleWriter.WriteUInt16(writer, peheadersOptions.MajorOperatingSystemVersion);
				NativeModuleWriter.WriteUInt16(writer, peheadersOptions.MinorOperatingSystemVersion);
				NativeModuleWriter.WriteUInt16(writer, peheadersOptions.MajorImageVersion);
				NativeModuleWriter.WriteUInt16(writer, peheadersOptions.MinorImageVersion);
				NativeModuleWriter.WriteUInt16(writer, peheadersOptions.MajorSubsystemVersion);
				NativeModuleWriter.WriteUInt16(writer, peheadersOptions.MinorSubsystemVersion);
				NativeModuleWriter.WriteUInt32(writer, peheadersOptions.Win32VersionValue);
				writer.WriteUInt32(sectionSizes.SizeOfImage);
				writer.WriteUInt32(sectionSizes.SizeOfHeaders);
				this.checkSumOffset = writer.Position;
				writer.WriteInt32(0);
				NativeModuleWriter.WriteUInt16(writer, new Subsystem?(peheadersOptions.Subsystem ?? this.GetSubsystem()));
				NativeModuleWriter.WriteUInt16(writer, new DllCharacteristics?(peheadersOptions.DllCharacteristics ?? this.module.DllCharacteristics));
				NativeModuleWriter.WriteUInt64(writer, peheadersOptions.SizeOfStackReserve);
				NativeModuleWriter.WriteUInt64(writer, peheadersOptions.SizeOfStackCommit);
				NativeModuleWriter.WriteUInt64(writer, peheadersOptions.SizeOfHeapReserve);
				NativeModuleWriter.WriteUInt64(writer, peheadersOptions.SizeOfHeapCommit);
				NativeModuleWriter.WriteUInt32(writer, peheadersOptions.LoaderFlags);
				NativeModuleWriter.WriteUInt32(writer, peheadersOptions.NumberOfRvaAndSizes);
			}
			if (this.win32Resources != null)
			{
				writer.Position = num + 16L;
				writer.WriteDataDirectory(this.win32Resources);
			}
			writer.Position = num + 32L;
			writer.WriteDataDirectory(null);
			writer.Position = num + 48L;
			writer.WriteDebugDirectory(this.debugDirectory);
			writer.Position = num + 112L;
			writer.WriteDataDirectory(this.imageCor20Header);
			writer.Position = position3;
			foreach (NativeModuleWriter.OrigSection origSection in this.origSections)
			{
				writer.Position += 20L;
				writer.WriteUInt32((uint)origSection.Chunk.FileOffset);
				writer.Position += 16L;
			}
			foreach (PESection pesection in this.sections)
			{
				pesection.WriteHeaderTo(writer, this.peImage.ImageNTHeaders.OptionalHeader.FileAlignment, this.peImage.ImageNTHeaders.OptionalHeader.SectionAlignment, (uint)pesection.RVA);
			}
			writer.Position = position4;
			writer.WriteInt32(72);
			NativeModuleWriter.WriteUInt16(writer, this.Options.Cor20HeaderOptions.MajorRuntimeVersion);
			NativeModuleWriter.WriteUInt16(writer, this.Options.Cor20HeaderOptions.MinorRuntimeVersion);
			writer.WriteDataDirectory(this.metadata);
			writer.WriteUInt32((uint)this.GetComImageFlags(entryPointIsManagedOrNoEntryPoint));
			writer.WriteUInt32(entryPointToken);
			writer.WriteDataDirectory(this.netResources);
			writer.WriteDataDirectory(this.strongNameSignature);
			NativeModuleWriter.WriteDataDirectory(writer, this.module.Metadata.ImageCor20Header.CodeManagerTable);
			NativeModuleWriter.WriteDataDirectory(writer, this.module.Metadata.ImageCor20Header.VTableFixups);
			NativeModuleWriter.WriteDataDirectory(writer, this.module.Metadata.ImageCor20Header.ExportAddressTableJumps);
			NativeModuleWriter.WriteDataDirectory(writer, this.module.Metadata.ImageCor20Header.ManagedNativeHeader);
			this.UpdateVTableFixups(writer);
		}

		// Token: 0x060016C6 RID: 5830 RVA: 0x00044138 File Offset: 0x00042338
		private static void WriteDataDirectory(DataWriter writer, ImageDataDirectory dataDir)
		{
			writer.WriteUInt32((uint)dataDir.VirtualAddress);
			writer.WriteUInt32(dataDir.Size);
		}

		// Token: 0x060016C7 RID: 5831 RVA: 0x00044154 File Offset: 0x00042354
		private static void WriteByte(DataWriter writer, byte? value)
		{
			if (value == null)
			{
				long position = writer.Position;
				writer.Position = position + 1L;
				return;
			}
			writer.WriteByte(value.Value);
		}

		// Token: 0x060016C8 RID: 5832 RVA: 0x00044189 File Offset: 0x00042389
		private static void WriteUInt16(DataWriter writer, ushort? value)
		{
			if (value == null)
			{
				writer.Position += 2L;
				return;
			}
			writer.WriteUInt16(value.Value);
		}

		// Token: 0x060016C9 RID: 5833 RVA: 0x000441B1 File Offset: 0x000423B1
		private static void WriteUInt16(DataWriter writer, Subsystem? value)
		{
			if (value == null)
			{
				writer.Position += 2L;
				return;
			}
			writer.WriteUInt16((ushort)value.Value);
		}

		// Token: 0x060016CA RID: 5834 RVA: 0x000441D9 File Offset: 0x000423D9
		private static void WriteUInt16(DataWriter writer, DllCharacteristics? value)
		{
			if (value == null)
			{
				writer.Position += 2L;
				return;
			}
			writer.WriteUInt16((ushort)value.Value);
		}

		// Token: 0x060016CB RID: 5835 RVA: 0x00044201 File Offset: 0x00042401
		private static void WriteUInt32(DataWriter writer, uint? value)
		{
			if (value == null)
			{
				writer.Position += 4L;
				return;
			}
			writer.WriteUInt32(value.Value);
		}

		// Token: 0x060016CC RID: 5836 RVA: 0x00044229 File Offset: 0x00042429
		private static void WriteUInt32(DataWriter writer, ulong? value)
		{
			if (value == null)
			{
				writer.Position += 4L;
				return;
			}
			writer.WriteUInt32((uint)value.Value);
		}

		// Token: 0x060016CD RID: 5837 RVA: 0x00044252 File Offset: 0x00042452
		private static void WriteUInt64(DataWriter writer, ulong? value)
		{
			if (value == null)
			{
				writer.Position += 8L;
				return;
			}
			writer.WriteUInt64(value.Value);
		}

		// Token: 0x060016CE RID: 5838 RVA: 0x0004427C File Offset: 0x0004247C
		private ComImageFlags GetComImageFlags(bool isManagedEntryPoint)
		{
			ComImageFlags comImageFlags = this.Options.Cor20HeaderOptions.Flags ?? this.module.Cor20HeaderFlags;
			uint? entryPoint = this.Options.Cor20HeaderOptions.EntryPoint;
			if (entryPoint != null)
			{
				return comImageFlags;
			}
			if (isManagedEntryPoint)
			{
				return comImageFlags & ~ComImageFlags.NativeEntryPoint;
			}
			return comImageFlags | ComImageFlags.NativeEntryPoint;
		}

		// Token: 0x060016CF RID: 5839 RVA: 0x000442E0 File Offset: 0x000424E0
		private Subsystem GetSubsystem()
		{
			if (this.module.Kind == ModuleKind.Windows)
			{
				return Subsystem.WindowsGui;
			}
			return Subsystem.WindowsCui;
		}

		// Token: 0x060016D0 RID: 5840 RVA: 0x000442F4 File Offset: 0x000424F4
		private long ToWriterOffset(RVA rva)
		{
			if (rva == (RVA)0U)
			{
				return 0L;
			}
			foreach (NativeModuleWriter.OrigSection origSection in this.origSections)
			{
				ImageSectionHeader pesection = origSection.PESection;
				if (pesection.VirtualAddress <= rva && rva < pesection.VirtualAddress + Math.Max(pesection.VirtualSize, pesection.SizeOfRawData))
				{
					return this.destStreamBaseOffset + (long)((ulong)origSection.Chunk.FileOffset) + (long)((ulong)(rva - pesection.VirtualAddress));
				}
			}
			return 0L;
		}

		// Token: 0x060016D1 RID: 5841 RVA: 0x00044398 File Offset: 0x00042598
		private IEnumerable<SectionSizeInfo> GetSectionSizeInfos()
		{
			foreach (NativeModuleWriter.OrigSection origSection in this.origSections)
			{
				yield return new SectionSizeInfo(origSection.Chunk.GetVirtualSize(), origSection.PESection.Characteristics);
			}
			List<NativeModuleWriter.OrigSection>.Enumerator enumerator = default(List<NativeModuleWriter.OrigSection>.Enumerator);
			foreach (PESection pesection in this.sections)
			{
				yield return new SectionSizeInfo(pesection.GetVirtualSize(), pesection.Characteristics);
			}
			List<PESection>.Enumerator enumerator2 = default(List<PESection>.Enumerator);
			yield break;
			yield break;
		}

		// Token: 0x060016D2 RID: 5842 RVA: 0x000443A8 File Offset: 0x000425A8
		private void UpdateVTableFixups(DataWriter writer)
		{
			VTableFixups vtableFixups = this.module.VTableFixups;
			if (vtableFixups == null || vtableFixups.VTables.Count == 0)
			{
				return;
			}
			writer.Position = this.ToWriterOffset(vtableFixups.RVA);
			if (writer.Position == 0L)
			{
				base.Error("Could not convert RVA to file offset", Array.Empty<object>());
				return;
			}
			foreach (VTable vtable in vtableFixups)
			{
				if (vtable.Methods.Count > 65535)
				{
					throw new ModuleWriterException("Too many methods in vtable");
				}
				writer.WriteUInt32((uint)vtable.RVA);
				writer.WriteUInt16((ushort)vtable.Methods.Count);
				writer.WriteUInt16((ushort)vtable.Flags);
				long position = writer.Position;
				writer.Position = this.ToWriterOffset(vtable.RVA);
				if (writer.Position == 0L)
				{
					if (vtable.RVA != (RVA)0U || vtable.Methods.Count > 0)
					{
						base.Error("Could not convert RVA to file offset", Array.Empty<object>());
					}
				}
				else
				{
					IList<IMethod> methods = vtable.Methods;
					int count = methods.Count;
					for (int i = 0; i < count; i++)
					{
						IMethod method = methods[i];
						writer.WriteUInt32(this.GetMethodToken(method));
						if (vtable.Is64Bit)
						{
							writer.WriteInt32(0);
						}
					}
				}
				writer.Position = position;
			}
		}

		// Token: 0x060016D3 RID: 5843 RVA: 0x00044518 File Offset: 0x00042718
		private uint GetMethodToken(IMethod method)
		{
			MethodDef methodDef = method as MethodDef;
			if (methodDef != null)
			{
				return new MDToken(Table.Method, this.metadata.GetRid(methodDef)).Raw;
			}
			MemberRef memberRef = method as MemberRef;
			if (memberRef != null)
			{
				return new MDToken(Table.MemberRef, this.metadata.GetRid(memberRef)).Raw;
			}
			MethodSpec methodSpec = method as MethodSpec;
			if (methodSpec != null)
			{
				return new MDToken(Table.MethodSpec, this.metadata.GetRid(methodSpec)).Raw;
			}
			if (method == null)
			{
				return 0U;
			}
			base.Error("Invalid VTable method type: {0}", new object[]
			{
				method.GetType()
			});
			return 0U;
		}

		// Token: 0x060016D4 RID: 5844 RVA: 0x000445B8 File Offset: 0x000427B8
		private bool GetEntryPoint(out uint ep)
		{
			uint? entryPoint = this.Options.Cor20HeaderOptions.EntryPoint;
			if (entryPoint != null)
			{
				ep = entryPoint.Value;
				return ep == 0U || (this.Options.Cor20HeaderOptions.Flags.GetValueOrDefault() & ComImageFlags.NativeEntryPoint) == (ComImageFlags)0U;
			}
			MethodDef methodDef = this.module.ManagedEntryPoint as MethodDef;
			if (methodDef != null)
			{
				ep = new MDToken(Table.Method, this.metadata.GetRid(methodDef)).Raw;
				return true;
			}
			FileDef fileDef = this.module.ManagedEntryPoint as FileDef;
			if (fileDef != null)
			{
				ep = new MDToken(Table.File, this.metadata.GetRid(fileDef)).Raw;
				return true;
			}
			ep = (uint)this.module.NativeEntryPoint;
			return ep == 0U;
		}

		// Token: 0x0400077C RID: 1916
		private readonly ModuleDefMD module;

		// Token: 0x0400077D RID: 1917
		private NativeModuleWriterOptions options;

		// Token: 0x0400077E RID: 1918
		private DataReaderChunk extraData;

		// Token: 0x0400077F RID: 1919
		private List<NativeModuleWriter.OrigSection> origSections;

		// Token: 0x04000780 RID: 1920
		private List<NativeModuleWriter.ReusedChunkInfo> reusedChunks;

		// Token: 0x04000781 RID: 1921
		private readonly IPEImage peImage;

		// Token: 0x04000782 RID: 1922
		private List<PESection> sections;

		// Token: 0x04000783 RID: 1923
		private PESection textSection;

		// Token: 0x04000784 RID: 1924
		private ByteArrayChunk imageCor20Header;

		// Token: 0x04000785 RID: 1925
		private PESection rsrcSection;

		// Token: 0x04000786 RID: 1926
		private long checkSumOffset;

		// Token: 0x0200032D RID: 813
		private readonly struct ReusedChunkInfo
		{
			// Token: 0x170009F0 RID: 2544
			// (get) Token: 0x0600230F RID: 8975 RVA: 0x0006CFAB File Offset: 0x0006B1AB
			public IReuseChunk Chunk { get; }

			// Token: 0x170009F1 RID: 2545
			// (get) Token: 0x06002310 RID: 8976 RVA: 0x0006CFB3 File Offset: 0x0006B1B3
			public RVA RVA { get; }

			// Token: 0x06002311 RID: 8977 RVA: 0x0006CFBB File Offset: 0x0006B1BB
			public ReusedChunkInfo(IReuseChunk chunk, RVA rva)
			{
				this.Chunk = chunk;
				this.RVA = rva;
			}
		}

		// Token: 0x0200032E RID: 814
		public sealed class OrigSection : IDisposable
		{
			// Token: 0x06002312 RID: 8978 RVA: 0x0006CFCB File Offset: 0x0006B1CB
			public OrigSection(ImageSectionHeader peSection)
			{
				this.PESection = peSection;
			}

			// Token: 0x06002313 RID: 8979 RVA: 0x0006CFDA File Offset: 0x0006B1DA
			public void Dispose()
			{
				this.Chunk = null;
				this.PESection = null;
			}

			// Token: 0x06002314 RID: 8980 RVA: 0x0006CFEC File Offset: 0x0006B1EC
			public override string ToString()
			{
				uint startOffset = this.Chunk.CreateReader().StartOffset;
				return string.Format("{0} FO:{1:X8} L:{2:X8}", this.PESection.DisplayName, startOffset, this.Chunk.CreateReader().Length);
			}

			// Token: 0x0400116C RID: 4460
			public ImageSectionHeader PESection;

			// Token: 0x0400116D RID: 4461
			public DataReaderChunk Chunk;
		}
	}
}
