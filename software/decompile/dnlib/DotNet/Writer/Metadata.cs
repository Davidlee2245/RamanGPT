using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using dnlib.DotNet.Emit;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;
using dnlib.DotNet.Pdb.Portable;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet.Writer
{
	// Token: 0x0200018B RID: 395
	public abstract class Metadata : IReuseChunk, IChunk, ISignatureWriterHelper, IWriterError, ITokenProvider, ICustomAttributeWriterHelper, IFullNameFactoryHelper, IPortablePdbCustomDebugInfoWriterHelper
	{
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060014B3 RID: 5299 RVA: 0x00039528 File Offset: 0x00037728
		// (remove) Token: 0x060014B4 RID: 5300 RVA: 0x00039560 File Offset: 0x00037760
		public event EventHandler2<MetadataWriterEventArgs> MetadataEvent;

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060014B5 RID: 5301 RVA: 0x00039598 File Offset: 0x00037798
		// (remove) Token: 0x060014B6 RID: 5302 RVA: 0x000395D0 File Offset: 0x000377D0
		public event EventHandler2<MetadataProgressEventArgs> ProgressUpdated;

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x060014B7 RID: 5303 RVA: 0x00039605 File Offset: 0x00037805
		// (set) Token: 0x060014B8 RID: 5304 RVA: 0x0003960D File Offset: 0x0003780D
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

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x060014B9 RID: 5305 RVA: 0x00039616 File Offset: 0x00037816
		public ModuleDef Module
		{
			get
			{
				return this.module;
			}
		}

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x060014BA RID: 5306 RVA: 0x0003961E File Offset: 0x0003781E
		public UniqueChunkList<ByteArrayChunk> Constants
		{
			get
			{
				return this.constants;
			}
		}

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x060014BB RID: 5307 RVA: 0x00039626 File Offset: 0x00037826
		public MethodBodyChunks MethodBodyChunks
		{
			get
			{
				return this.methodBodies;
			}
		}

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x060014BC RID: 5308 RVA: 0x0003962E File Offset: 0x0003782E
		public NetResources NetResources
		{
			get
			{
				return this.netResources;
			}
		}

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x060014BD RID: 5309 RVA: 0x00039636 File Offset: 0x00037836
		public MetadataHeader MetadataHeader
		{
			get
			{
				return this.metadataHeader;
			}
		}

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x060014BE RID: 5310 RVA: 0x0003963E File Offset: 0x0003783E
		public TablesHeap TablesHeap
		{
			get
			{
				return this.tablesHeap;
			}
		}

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x060014BF RID: 5311 RVA: 0x00039646 File Offset: 0x00037846
		public StringsHeap StringsHeap
		{
			get
			{
				return this.stringsHeap;
			}
		}

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x060014C0 RID: 5312 RVA: 0x0003964E File Offset: 0x0003784E
		public USHeap USHeap
		{
			get
			{
				return this.usHeap;
			}
		}

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x060014C1 RID: 5313 RVA: 0x00039656 File Offset: 0x00037856
		public GuidHeap GuidHeap
		{
			get
			{
				return this.guidHeap;
			}
		}

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x060014C2 RID: 5314 RVA: 0x0003965E File Offset: 0x0003785E
		public BlobHeap BlobHeap
		{
			get
			{
				return this.blobHeap;
			}
		}

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x060014C3 RID: 5315 RVA: 0x00039666 File Offset: 0x00037866
		public PdbHeap PdbHeap
		{
			get
			{
				return this.pdbHeap;
			}
		}

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x060014C4 RID: 5316 RVA: 0x0003966E File Offset: 0x0003786E
		public List<MethodDef> ExportedMethods
		{
			get
			{
				return this.exportedMethods;
			}
		}

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x060014C5 RID: 5317 RVA: 0x00039676 File Offset: 0x00037876
		// (set) Token: 0x060014C6 RID: 5318 RVA: 0x0003967E File Offset: 0x0003787E
		internal byte[] AssemblyPublicKey { get; set; }

		// Token: 0x060014C7 RID: 5319 RVA: 0x00039688 File Offset: 0x00037888
		public static Metadata Create(ModuleDef module, UniqueChunkList<ByteArrayChunk> constants, MethodBodyChunks methodBodies, NetResources netResources, MetadataOptions options = null, DebugMetadataKind debugKind = DebugMetadataKind.None)
		{
			if (options == null)
			{
				options = new MetadataOptions();
			}
			if ((options.Flags & MetadataFlags.PreserveRids) != (MetadataFlags)0U && module is ModuleDefMD)
			{
				return new PreserveTokensMetadata(module, constants, methodBodies, netResources, options, debugKind, false);
			}
			return new NormalMetadata(module, constants, methodBodies, netResources, options, debugKind, false);
		}

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x060014C8 RID: 5320 RVA: 0x000396D4 File Offset: 0x000378D4
		public FileOffset FileOffset
		{
			get
			{
				return this.offset;
			}
		}

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x060014C9 RID: 5321 RVA: 0x000396DC File Offset: 0x000378DC
		public RVA RVA
		{
			get
			{
				return this.rva;
			}
		}

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x060014CA RID: 5322 RVA: 0x000396E4 File Offset: 0x000378E4
		public bool PreserveTypeRefRids
		{
			get
			{
				return (this.options.Flags & MetadataFlags.PreserveTypeRefRids) > (MetadataFlags)0U;
			}
		}

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x060014CB RID: 5323 RVA: 0x000396F6 File Offset: 0x000378F6
		public bool PreserveTypeDefRids
		{
			get
			{
				return (this.options.Flags & MetadataFlags.PreserveTypeDefRids) > (MetadataFlags)0U;
			}
		}

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x060014CC RID: 5324 RVA: 0x00039708 File Offset: 0x00037908
		public bool PreserveFieldRids
		{
			get
			{
				return (this.options.Flags & MetadataFlags.PreserveFieldRids) > (MetadataFlags)0U;
			}
		}

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x060014CD RID: 5325 RVA: 0x0003971A File Offset: 0x0003791A
		public bool PreserveMethodRids
		{
			get
			{
				return (this.options.Flags & MetadataFlags.PreserveMethodRids) > (MetadataFlags)0U;
			}
		}

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x060014CE RID: 5326 RVA: 0x0003972C File Offset: 0x0003792C
		public bool PreserveParamRids
		{
			get
			{
				return (this.options.Flags & MetadataFlags.PreserveParamRids) > (MetadataFlags)0U;
			}
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x060014CF RID: 5327 RVA: 0x0003973F File Offset: 0x0003793F
		public bool PreserveMemberRefRids
		{
			get
			{
				return (this.options.Flags & MetadataFlags.PreserveMemberRefRids) > (MetadataFlags)0U;
			}
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x060014D0 RID: 5328 RVA: 0x00039752 File Offset: 0x00037952
		public bool PreserveStandAloneSigRids
		{
			get
			{
				return (this.options.Flags & MetadataFlags.PreserveStandAloneSigRids) > (MetadataFlags)0U;
			}
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x060014D1 RID: 5329 RVA: 0x00039765 File Offset: 0x00037965
		public bool PreserveEventRids
		{
			get
			{
				return (this.options.Flags & MetadataFlags.PreserveEventRids) > (MetadataFlags)0U;
			}
		}

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x060014D2 RID: 5330 RVA: 0x0003977B File Offset: 0x0003797B
		public bool PreservePropertyRids
		{
			get
			{
				return (this.options.Flags & MetadataFlags.PreservePropertyRids) > (MetadataFlags)0U;
			}
		}

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x060014D3 RID: 5331 RVA: 0x00039791 File Offset: 0x00037991
		public bool PreserveTypeSpecRids
		{
			get
			{
				return (this.options.Flags & MetadataFlags.PreserveTypeSpecRids) > (MetadataFlags)0U;
			}
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x060014D4 RID: 5332 RVA: 0x000397A7 File Offset: 0x000379A7
		public bool PreserveMethodSpecRids
		{
			get
			{
				return (this.options.Flags & MetadataFlags.PreserveMethodSpecRids) > (MetadataFlags)0U;
			}
		}

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x060014D5 RID: 5333 RVA: 0x000397BD File Offset: 0x000379BD
		// (set) Token: 0x060014D6 RID: 5334 RVA: 0x000397D3 File Offset: 0x000379D3
		public bool PreserveStringsOffsets
		{
			get
			{
				return (this.options.Flags & MetadataFlags.PreserveStringsOffsets) > (MetadataFlags)0U;
			}
			set
			{
				if (value)
				{
					this.options.Flags |= MetadataFlags.PreserveStringsOffsets;
					return;
				}
				this.options.Flags &= ~MetadataFlags.PreserveStringsOffsets;
			}
		}

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x060014D7 RID: 5335 RVA: 0x00039807 File Offset: 0x00037A07
		// (set) Token: 0x060014D8 RID: 5336 RVA: 0x0003981D File Offset: 0x00037A1D
		public bool PreserveUSOffsets
		{
			get
			{
				return (this.options.Flags & MetadataFlags.PreserveUSOffsets) > (MetadataFlags)0U;
			}
			set
			{
				if (value)
				{
					this.options.Flags |= MetadataFlags.PreserveUSOffsets;
					return;
				}
				this.options.Flags &= ~MetadataFlags.PreserveUSOffsets;
			}
		}

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x060014D9 RID: 5337 RVA: 0x00039851 File Offset: 0x00037A51
		// (set) Token: 0x060014DA RID: 5338 RVA: 0x00039867 File Offset: 0x00037A67
		public bool PreserveBlobOffsets
		{
			get
			{
				return (this.options.Flags & MetadataFlags.PreserveBlobOffsets) > (MetadataFlags)0U;
			}
			set
			{
				if (value)
				{
					this.options.Flags |= MetadataFlags.PreserveBlobOffsets;
					return;
				}
				this.options.Flags &= ~MetadataFlags.PreserveBlobOffsets;
			}
		}

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x060014DB RID: 5339 RVA: 0x0003989B File Offset: 0x00037A9B
		// (set) Token: 0x060014DC RID: 5340 RVA: 0x000398B1 File Offset: 0x00037AB1
		public bool PreserveExtraSignatureData
		{
			get
			{
				return (this.options.Flags & MetadataFlags.PreserveExtraSignatureData) > (MetadataFlags)0U;
			}
			set
			{
				if (value)
				{
					this.options.Flags |= MetadataFlags.PreserveExtraSignatureData;
					return;
				}
				this.options.Flags &= ~MetadataFlags.PreserveExtraSignatureData;
			}
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x060014DD RID: 5341 RVA: 0x000398E5 File Offset: 0x00037AE5
		// (set) Token: 0x060014DE RID: 5342 RVA: 0x000398FB File Offset: 0x00037AFB
		public bool KeepOldMaxStack
		{
			get
			{
				return (this.options.Flags & MetadataFlags.KeepOldMaxStack) > (MetadataFlags)0U;
			}
			set
			{
				if (value)
				{
					this.options.Flags |= MetadataFlags.KeepOldMaxStack;
					return;
				}
				this.options.Flags &= ~MetadataFlags.KeepOldMaxStack;
			}
		}

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x060014DF RID: 5343 RVA: 0x0003992F File Offset: 0x00037B2F
		// (set) Token: 0x060014E0 RID: 5344 RVA: 0x00039945 File Offset: 0x00037B45
		public bool AlwaysCreateGuidHeap
		{
			get
			{
				return (this.options.Flags & MetadataFlags.AlwaysCreateGuidHeap) > (MetadataFlags)0U;
			}
			set
			{
				if (value)
				{
					this.options.Flags |= MetadataFlags.AlwaysCreateGuidHeap;
					return;
				}
				this.options.Flags &= ~MetadataFlags.AlwaysCreateGuidHeap;
			}
		}

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x060014E1 RID: 5345 RVA: 0x00039979 File Offset: 0x00037B79
		// (set) Token: 0x060014E2 RID: 5346 RVA: 0x0003998F File Offset: 0x00037B8F
		public bool AlwaysCreateStringsHeap
		{
			get
			{
				return (this.options.Flags & MetadataFlags.AlwaysCreateStringsHeap) > (MetadataFlags)0U;
			}
			set
			{
				if (value)
				{
					this.options.Flags |= MetadataFlags.AlwaysCreateStringsHeap;
					return;
				}
				this.options.Flags &= ~MetadataFlags.AlwaysCreateStringsHeap;
			}
		}

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x060014E3 RID: 5347 RVA: 0x000399C3 File Offset: 0x00037BC3
		// (set) Token: 0x060014E4 RID: 5348 RVA: 0x000399D9 File Offset: 0x00037BD9
		public bool AlwaysCreateUSHeap
		{
			get
			{
				return (this.options.Flags & MetadataFlags.AlwaysCreateUSHeap) > (MetadataFlags)0U;
			}
			set
			{
				if (value)
				{
					this.options.Flags |= MetadataFlags.AlwaysCreateUSHeap;
					return;
				}
				this.options.Flags &= ~MetadataFlags.AlwaysCreateUSHeap;
			}
		}

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x060014E5 RID: 5349 RVA: 0x00039A0D File Offset: 0x00037C0D
		// (set) Token: 0x060014E6 RID: 5350 RVA: 0x00039A23 File Offset: 0x00037C23
		public bool AlwaysCreateBlobHeap
		{
			get
			{
				return (this.options.Flags & MetadataFlags.AlwaysCreateBlobHeap) > (MetadataFlags)0U;
			}
			set
			{
				if (value)
				{
					this.options.Flags |= MetadataFlags.AlwaysCreateBlobHeap;
					return;
				}
				this.options.Flags &= ~MetadataFlags.AlwaysCreateBlobHeap;
			}
		}

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x060014E7 RID: 5351 RVA: 0x00039A57 File Offset: 0x00037C57
		// (set) Token: 0x060014E8 RID: 5352 RVA: 0x00039A6D File Offset: 0x00037C6D
		public bool RoslynSortInterfaceImpl
		{
			get
			{
				return (this.options.Flags & MetadataFlags.RoslynSortInterfaceImpl) > (MetadataFlags)0U;
			}
			set
			{
				if (value)
				{
					this.options.Flags |= MetadataFlags.RoslynSortInterfaceImpl;
					return;
				}
				this.options.Flags &= ~MetadataFlags.RoslynSortInterfaceImpl;
			}
		}

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x060014E9 RID: 5353 RVA: 0x00039AA1 File Offset: 0x00037CA1
		// (set) Token: 0x060014EA RID: 5354 RVA: 0x00039AB7 File Offset: 0x00037CB7
		public bool NoMethodBodies
		{
			get
			{
				return (this.options.Flags & MetadataFlags.NoMethodBodies) > (MetadataFlags)0U;
			}
			set
			{
				if (value)
				{
					this.options.Flags |= MetadataFlags.NoMethodBodies;
					return;
				}
				this.options.Flags &= ~MetadataFlags.NoMethodBodies;
			}
		}

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x060014EB RID: 5355 RVA: 0x00039AEB File Offset: 0x00037CEB
		// (set) Token: 0x060014EC RID: 5356 RVA: 0x00039B01 File Offset: 0x00037D01
		public bool NoDotNetResources
		{
			get
			{
				return (this.options.Flags & MetadataFlags.NoDotNetResources) > (MetadataFlags)0U;
			}
			set
			{
				if (value)
				{
					this.options.Flags |= MetadataFlags.NoDotNetResources;
					return;
				}
				this.options.Flags &= ~MetadataFlags.NoDotNetResources;
			}
		}

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x060014ED RID: 5357 RVA: 0x00039B35 File Offset: 0x00037D35
		// (set) Token: 0x060014EE RID: 5358 RVA: 0x00039B4B File Offset: 0x00037D4B
		public bool NoFieldData
		{
			get
			{
				return (this.options.Flags & MetadataFlags.NoFieldData) > (MetadataFlags)0U;
			}
			set
			{
				if (value)
				{
					this.options.Flags |= MetadataFlags.NoFieldData;
					return;
				}
				this.options.Flags &= ~MetadataFlags.NoFieldData;
			}
		}

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x060014EF RID: 5359 RVA: 0x00039B7F File Offset: 0x00037D7F
		// (set) Token: 0x060014F0 RID: 5360 RVA: 0x00039B95 File Offset: 0x00037D95
		public bool OptimizeCustomAttributeSerializedTypeNames
		{
			get
			{
				return (this.options.Flags & MetadataFlags.OptimizeCustomAttributeSerializedTypeNames) > (MetadataFlags)0U;
			}
			set
			{
				if (value)
				{
					this.options.Flags |= MetadataFlags.OptimizeCustomAttributeSerializedTypeNames;
					return;
				}
				this.options.Flags &= ~MetadataFlags.OptimizeCustomAttributeSerializedTypeNames;
			}
		}

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x060014F1 RID: 5361 RVA: 0x00039BC9 File Offset: 0x00037DC9
		// (set) Token: 0x060014F2 RID: 5362 RVA: 0x00039BD1 File Offset: 0x00037DD1
		internal bool KeepFieldRVA { get; set; }

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x060014F3 RID: 5363
		protected abstract int NumberOfMethods { get; }

		// Token: 0x060014F4 RID: 5364 RVA: 0x00039BDC File Offset: 0x00037DDC
		internal Metadata(ModuleDef module, UniqueChunkList<ByteArrayChunk> constants, MethodBodyChunks methodBodies, NetResources netResources, MetadataOptions options, DebugMetadataKind debugKind, bool isStandaloneDebugMetadata)
		{
			this.module = module;
			this.constants = constants;
			this.methodBodies = methodBodies;
			this.netResources = netResources;
			this.options = (options ?? new MetadataOptions());
			this.metadataHeader = new MetadataHeader(isStandaloneDebugMetadata ? this.options.DebugMetadataHeaderOptions : this.options.MetadataHeaderOptions);
			this.tablesHeap = new TablesHeap(this, isStandaloneDebugMetadata ? this.options.DebugTablesHeapOptions : this.options.TablesHeapOptions);
			this.stringsHeap = new StringsHeap();
			this.usHeap = new USHeap();
			this.guidHeap = new GuidHeap();
			this.blobHeap = new BlobHeap();
			this.pdbHeap = new PdbHeap();
			this.isStandaloneDebugMetadata = isStandaloneDebugMetadata;
			if (debugKind == DebugMetadataKind.None)
			{
				return;
			}
			if (debugKind == DebugMetadataKind.Standalone)
			{
				this.debugMetadata = new NormalMetadata(module, constants, methodBodies, netResources, options, DebugMetadataKind.None, true);
				return;
			}
			throw new ArgumentOutOfRangeException("debugKind");
		}

		// Token: 0x060014F5 RID: 5365 RVA: 0x00039E6C File Offset: 0x0003806C
		public uint GetRid(ModuleDef module)
		{
			uint result;
			this.moduleDefInfos.TryGetRid(module, out result);
			return result;
		}

		// Token: 0x060014F6 RID: 5366
		public abstract uint GetRid(TypeRef tr);

		// Token: 0x060014F7 RID: 5367
		public abstract uint GetRid(TypeDef td);

		// Token: 0x060014F8 RID: 5368
		public abstract uint GetRid(FieldDef fd);

		// Token: 0x060014F9 RID: 5369
		public abstract uint GetRid(MethodDef md);

		// Token: 0x060014FA RID: 5370
		public abstract uint GetRid(ParamDef pd);

		// Token: 0x060014FB RID: 5371 RVA: 0x00039E8C File Offset: 0x0003808C
		public uint GetRid(InterfaceImpl ii)
		{
			uint result;
			this.interfaceImplInfos.TryGetRid(ii, out result);
			return result;
		}

		// Token: 0x060014FC RID: 5372
		public abstract uint GetRid(MemberRef mr);

		// Token: 0x060014FD RID: 5373 RVA: 0x00039EAC File Offset: 0x000380AC
		public uint GetConstantRid(IHasConstant hc)
		{
			uint result;
			this.hasConstantInfos.TryGetRid(hc, out result);
			return result;
		}

		// Token: 0x060014FE RID: 5374 RVA: 0x00039ECC File Offset: 0x000380CC
		public uint GetCustomAttributeRid(CustomAttribute ca)
		{
			uint result;
			this.customAttributeInfos.TryGetRid(ca, out result);
			return result;
		}

		// Token: 0x060014FF RID: 5375 RVA: 0x00039EEC File Offset: 0x000380EC
		public uint GetFieldMarshalRid(IHasFieldMarshal hfm)
		{
			uint result;
			this.fieldMarshalInfos.TryGetRid(hfm, out result);
			return result;
		}

		// Token: 0x06001500 RID: 5376 RVA: 0x00039F0C File Offset: 0x0003810C
		public uint GetRid(DeclSecurity ds)
		{
			uint result;
			this.declSecurityInfos.TryGetRid(ds, out result);
			return result;
		}

		// Token: 0x06001501 RID: 5377 RVA: 0x00039F2C File Offset: 0x0003812C
		public uint GetClassLayoutRid(TypeDef td)
		{
			uint result;
			this.classLayoutInfos.TryGetRid(td, out result);
			return result;
		}

		// Token: 0x06001502 RID: 5378 RVA: 0x00039F4C File Offset: 0x0003814C
		public uint GetFieldLayoutRid(FieldDef fd)
		{
			uint result;
			this.fieldLayoutInfos.TryGetRid(fd, out result);
			return result;
		}

		// Token: 0x06001503 RID: 5379
		public abstract uint GetRid(StandAloneSig sas);

		// Token: 0x06001504 RID: 5380 RVA: 0x00039F6C File Offset: 0x0003816C
		public uint GetEventMapRid(TypeDef td)
		{
			uint result;
			this.eventMapInfos.TryGetRid(td, out result);
			return result;
		}

		// Token: 0x06001505 RID: 5381
		public abstract uint GetRid(EventDef ed);

		// Token: 0x06001506 RID: 5382 RVA: 0x00039F8C File Offset: 0x0003818C
		public uint GetPropertyMapRid(TypeDef td)
		{
			uint result;
			this.propertyMapInfos.TryGetRid(td, out result);
			return result;
		}

		// Token: 0x06001507 RID: 5383
		public abstract uint GetRid(PropertyDef pd);

		// Token: 0x06001508 RID: 5384 RVA: 0x00039FAC File Offset: 0x000381AC
		public uint GetMethodSemanticsRid(MethodDef md)
		{
			uint result;
			this.methodSemanticsInfos.TryGetRid(md, out result);
			return result;
		}

		// Token: 0x06001509 RID: 5385 RVA: 0x00039FCC File Offset: 0x000381CC
		public uint GetRid(ModuleRef mr)
		{
			uint result;
			this.moduleRefInfos.TryGetRid(mr, out result);
			return result;
		}

		// Token: 0x0600150A RID: 5386
		public abstract uint GetRid(TypeSpec ts);

		// Token: 0x0600150B RID: 5387 RVA: 0x00039FEC File Offset: 0x000381EC
		public uint GetImplMapRid(IMemberForwarded mf)
		{
			uint result;
			this.implMapInfos.TryGetRid(mf, out result);
			return result;
		}

		// Token: 0x0600150C RID: 5388 RVA: 0x0003A00C File Offset: 0x0003820C
		public uint GetFieldRVARid(FieldDef fd)
		{
			uint result;
			this.fieldRVAInfos.TryGetRid(fd, out result);
			return result;
		}

		// Token: 0x0600150D RID: 5389 RVA: 0x0003A02C File Offset: 0x0003822C
		public uint GetRid(AssemblyDef asm)
		{
			uint result;
			this.assemblyInfos.TryGetRid(asm, out result);
			return result;
		}

		// Token: 0x0600150E RID: 5390 RVA: 0x0003A04C File Offset: 0x0003824C
		public uint GetRid(AssemblyRef asmRef)
		{
			uint result;
			this.assemblyRefInfos.TryGetRid(asmRef, out result);
			return result;
		}

		// Token: 0x0600150F RID: 5391 RVA: 0x0003A06C File Offset: 0x0003826C
		public uint GetRid(FileDef fd)
		{
			uint result;
			this.fileDefInfos.TryGetRid(fd, out result);
			return result;
		}

		// Token: 0x06001510 RID: 5392 RVA: 0x0003A08C File Offset: 0x0003828C
		public uint GetRid(ExportedType et)
		{
			uint result;
			this.exportedTypeInfos.TryGetRid(et, out result);
			return result;
		}

		// Token: 0x06001511 RID: 5393 RVA: 0x0003A0AC File Offset: 0x000382AC
		public uint GetManifestResourceRid(Resource resource)
		{
			uint result;
			this.manifestResourceInfos.TryGetRid(resource, out result);
			return result;
		}

		// Token: 0x06001512 RID: 5394 RVA: 0x0003A0CC File Offset: 0x000382CC
		public uint GetNestedClassRid(TypeDef td)
		{
			uint result;
			this.nestedClassInfos.TryGetRid(td, out result);
			return result;
		}

		// Token: 0x06001513 RID: 5395 RVA: 0x0003A0EC File Offset: 0x000382EC
		public uint GetRid(GenericParam gp)
		{
			uint result;
			this.genericParamInfos.TryGetRid(gp, out result);
			return result;
		}

		// Token: 0x06001514 RID: 5396
		public abstract uint GetRid(MethodSpec ms);

		// Token: 0x06001515 RID: 5397 RVA: 0x0003A10C File Offset: 0x0003830C
		public uint GetRid(GenericParamConstraint gpc)
		{
			uint result;
			this.genericParamConstraintInfos.TryGetRid(gpc, out result);
			return result;
		}

		// Token: 0x06001516 RID: 5398 RVA: 0x0003A12C File Offset: 0x0003832C
		public uint GetRid(PdbDocument doc)
		{
			if (this.debugMetadata == null)
			{
				return 0U;
			}
			uint result;
			this.debugMetadata.pdbDocumentInfos.TryGetRid(doc, out result);
			return result;
		}

		// Token: 0x06001517 RID: 5399 RVA: 0x0003A158 File Offset: 0x00038358
		public uint GetRid(PdbScope scope)
		{
			if (this.debugMetadata == null)
			{
				return 0U;
			}
			uint result;
			this.debugMetadata.localScopeInfos.TryGetRid(scope, out result);
			return result;
		}

		// Token: 0x06001518 RID: 5400 RVA: 0x0003A184 File Offset: 0x00038384
		public uint GetRid(PdbLocal local)
		{
			if (this.debugMetadata == null)
			{
				return 0U;
			}
			uint result;
			this.debugMetadata.localVariableInfos.TryGetRid(local, out result);
			return result;
		}

		// Token: 0x06001519 RID: 5401 RVA: 0x0003A1B0 File Offset: 0x000383B0
		public uint GetRid(PdbConstant constant)
		{
			if (this.debugMetadata == null)
			{
				return 0U;
			}
			uint result;
			this.debugMetadata.localConstantInfos.TryGetRid(constant, out result);
			return result;
		}

		// Token: 0x0600151A RID: 5402 RVA: 0x0003A1DC File Offset: 0x000383DC
		public uint GetRid(PdbImportScope importScope)
		{
			if (this.debugMetadata == null)
			{
				return 0U;
			}
			uint result;
			this.debugMetadata.importScopeInfos.TryGetRid(importScope, out result);
			return result;
		}

		// Token: 0x0600151B RID: 5403 RVA: 0x0003A208 File Offset: 0x00038408
		public uint GetStateMachineMethodRid(PdbAsyncMethodCustomDebugInfo asyncMethod)
		{
			if (this.debugMetadata == null)
			{
				return 0U;
			}
			uint result;
			this.debugMetadata.stateMachineMethodInfos.TryGetRid(asyncMethod, out result);
			return result;
		}

		// Token: 0x0600151C RID: 5404 RVA: 0x0003A234 File Offset: 0x00038434
		public uint GetStateMachineMethodRid(PdbIteratorMethodCustomDebugInfo iteratorMethod)
		{
			if (this.debugMetadata == null)
			{
				return 0U;
			}
			uint result;
			this.debugMetadata.stateMachineMethodInfos.TryGetRid(iteratorMethod, out result);
			return result;
		}

		// Token: 0x0600151D RID: 5405 RVA: 0x0003A260 File Offset: 0x00038460
		public uint GetCustomDebugInfoRid(PdbCustomDebugInfo cdi)
		{
			if (this.debugMetadata == null)
			{
				return 0U;
			}
			uint result;
			this.debugMetadata.customDebugInfos.TryGetRid(cdi, out result);
			return result;
		}

		// Token: 0x0600151E RID: 5406 RVA: 0x0003A28C File Offset: 0x0003848C
		public MethodBody GetMethodBody(MethodDef md)
		{
			if (md == null)
			{
				return null;
			}
			MethodBody result;
			this.methodToBody.TryGetValue(md, out result);
			return result;
		}

		// Token: 0x0600151F RID: 5407 RVA: 0x0003A2AE File Offset: 0x000384AE
		public uint GetLocalVarSigToken(MethodDef md)
		{
			MethodBody methodBody = this.GetMethodBody(md);
			if (methodBody == null)
			{
				return 0U;
			}
			return methodBody.LocalVarSigTok;
		}

		// Token: 0x06001520 RID: 5408 RVA: 0x0003A2C4 File Offset: 0x000384C4
		public DataReaderChunk GetChunk(EmbeddedResource er)
		{
			if (er == null)
			{
				return null;
			}
			DataReaderChunk result;
			this.embeddedResourceToByteArray.TryGetValue(er, out result);
			return result;
		}

		// Token: 0x06001521 RID: 5409 RVA: 0x0003A2E8 File Offset: 0x000384E8
		public ByteArrayChunk GetInitialValueChunk(FieldDef fd)
		{
			if (fd == null)
			{
				return null;
			}
			ByteArrayChunk result;
			this.fieldToInitialValue.TryGetValue(fd, out result);
			return result;
		}

		// Token: 0x06001522 RID: 5410 RVA: 0x0003A30A File Offset: 0x0003850A
		private ILogger GetLogger()
		{
			return this.logger ?? DummyLogger.ThrowModuleWriterExceptionOnErrorInstance;
		}

		// Token: 0x06001523 RID: 5411 RVA: 0x0003A31B File Offset: 0x0003851B
		protected void Error(string message, params object[] args)
		{
			this.GetLogger().Log(this, LoggerEvent.Error, message, args);
		}

		// Token: 0x06001524 RID: 5412 RVA: 0x0003A32C File Offset: 0x0003852C
		protected void Warning(string message, params object[] args)
		{
			this.GetLogger().Log(this, LoggerEvent.Warning, message, args);
		}

		// Token: 0x06001525 RID: 5413 RVA: 0x0003A33D File Offset: 0x0003853D
		protected void OnMetadataEvent(MetadataEvent evt)
		{
			this.RaiseProgress(evt, 0.0);
			EventHandler2<MetadataWriterEventArgs> metadataEvent = this.MetadataEvent;
			if (metadataEvent == null)
			{
				return;
			}
			metadataEvent(this, new MetadataWriterEventArgs(this, evt));
		}

		// Token: 0x06001526 RID: 5414 RVA: 0x0003A368 File Offset: 0x00038568
		protected void RaiseProgress(MetadataEvent evt, double subProgress)
		{
			subProgress = Math.Min(1.0, Math.Max(0.0, subProgress));
			double num = Metadata.eventToProgress[(int)evt];
			double num2 = Metadata.eventToProgress[(int)(evt + 1)];
			double num3 = num + (num2 - num) * subProgress;
			num3 = Math.Min(1.0, Math.Max(0.0, num3));
			EventHandler2<MetadataProgressEventArgs> progressUpdated = this.ProgressUpdated;
			if (progressUpdated == null)
			{
				return;
			}
			progressUpdated(this, new MetadataProgressEventArgs(this, num3));
		}

		// Token: 0x06001527 RID: 5415 RVA: 0x0003A3E4 File Offset: 0x000385E4
		public void CreateTables()
		{
			this.OnMetadataEvent(dnlib.DotNet.Writer.MetadataEvent.BeginCreateTables);
			if (this.module.Types.Count == 0 || this.module.Types[0] == null)
			{
				throw new ModuleWriterException("Missing global <Module> type");
			}
			ModuleDefMD moduleDefMD = this.module as ModuleDefMD;
			if (moduleDefMD != null)
			{
				if (this.PreserveStringsOffsets)
				{
					this.stringsHeap.Populate(moduleDefMD.StringsStream);
				}
				if (this.PreserveUSOffsets)
				{
					this.usHeap.Populate(moduleDefMD.USStream);
				}
				if (this.PreserveBlobOffsets)
				{
					this.blobHeap.Populate(moduleDefMD.BlobStream);
				}
			}
			this.Create();
		}

		// Token: 0x06001528 RID: 5416 RVA: 0x0003A488 File Offset: 0x00038688
		private void UpdateMethodRvas()
		{
			foreach (KeyValuePair<MethodDef, MethodBody> keyValuePair in this.methodToBody)
			{
				MethodDef key = keyValuePair.Key;
				MethodBody value = keyValuePair.Value;
				uint rid = this.GetRid(key);
				RawMethodRow rawMethodRow = this.tablesHeap.MethodTable[rid];
				rawMethodRow = new RawMethodRow((uint)value.RVA, rawMethodRow.ImplFlags, rawMethodRow.Flags, rawMethodRow.Name, rawMethodRow.Signature, rawMethodRow.ParamList);
				this.tablesHeap.MethodTable[rid] = rawMethodRow;
			}
			foreach (KeyValuePair<MethodDef, NativeMethodBody> keyValuePair2 in this.methodToNativeBody)
			{
				MethodDef key2 = keyValuePair2.Key;
				NativeMethodBody value2 = keyValuePair2.Value;
				uint rid2 = this.GetRid(key2);
				RawMethodRow rawMethodRow2 = this.tablesHeap.MethodTable[rid2];
				rawMethodRow2 = new RawMethodRow((uint)value2.RVA, rawMethodRow2.ImplFlags, rawMethodRow2.Flags, rawMethodRow2.Name, rawMethodRow2.Signature, rawMethodRow2.ParamList);
				this.tablesHeap.MethodTable[rid2] = rawMethodRow2;
			}
		}

		// Token: 0x06001529 RID: 5417 RVA: 0x0003A600 File Offset: 0x00038800
		private void UpdateFieldRvas()
		{
			foreach (KeyValuePair<FieldDef, ByteArrayChunk> keyValuePair in this.fieldToInitialValue)
			{
				FieldDef key = keyValuePair.Key;
				ByteArrayChunk value = keyValuePair.Value;
				uint rid = this.fieldRVAInfos.Rid(key);
				RawFieldRVARow rawFieldRVARow = this.tablesHeap.FieldRVATable[rid];
				rawFieldRVARow = new RawFieldRVARow((uint)value.RVA, rawFieldRVARow.Field);
				this.tablesHeap.FieldRVATable[rid] = rawFieldRVARow;
			}
		}

		// Token: 0x0600152A RID: 5418 RVA: 0x0003A6A8 File Offset: 0x000388A8
		private void Create()
		{
			this.Initialize();
			this.allTypeDefs = this.GetAllTypeDefs();
			this.OnMetadataEvent(dnlib.DotNet.Writer.MetadataEvent.AllocateTypeDefRids);
			this.AllocateTypeDefRids();
			this.OnMetadataEvent(dnlib.DotNet.Writer.MetadataEvent.AllocateMemberDefRids);
			this.AllocateMemberDefRids();
			this.OnMetadataEvent(dnlib.DotNet.Writer.MetadataEvent.MemberDefRidsAllocated);
			this.AddModule(this.module);
			this.AddPdbDocuments();
			this.InitializeMethodDebugInformation();
			this.InitializeTypeDefsAndMemberDefs();
			this.OnMetadataEvent(dnlib.DotNet.Writer.MetadataEvent.MemberDefsInitialized);
			this.InitializeVTableFixups();
			this.AddExportedTypes();
			this.InitializeEntryPoint();
			if (this.module.Assembly != null)
			{
				this.AddAssembly(this.module.Assembly, this.AssemblyPublicKey);
			}
			this.OnMetadataEvent(dnlib.DotNet.Writer.MetadataEvent.BeforeSortTables);
			this.SortTables();
			this.InitializeGenericParamConstraintTable();
			this.OnMetadataEvent(dnlib.DotNet.Writer.MetadataEvent.MostTablesSorted);
			this.WriteTypeDefAndMemberDefCustomAttributesAndCustomDebugInfos();
			this.OnMetadataEvent(dnlib.DotNet.Writer.MetadataEvent.MemberDefCustomAttributesWritten);
			this.OnMetadataEvent(dnlib.DotNet.Writer.MetadataEvent.BeginAddResources);
			this.AddResources(this.module.Resources);
			this.OnMetadataEvent(dnlib.DotNet.Writer.MetadataEvent.EndAddResources);
			this.OnMetadataEvent(dnlib.DotNet.Writer.MetadataEvent.BeginWriteMethodBodies);
			this.WriteMethodBodies();
			this.OnMetadataEvent(dnlib.DotNet.Writer.MetadataEvent.EndWriteMethodBodies);
			this.BeforeSortingCustomAttributes();
			this.InitializeCustomAttributeAndCustomDebugInfoTables();
			this.OnMetadataEvent(dnlib.DotNet.Writer.MetadataEvent.OnAllTablesSorted);
			this.EverythingInitialized();
			this.OnMetadataEvent(dnlib.DotNet.Writer.MetadataEvent.EndCreateTables);
		}

		// Token: 0x0600152B RID: 5419 RVA: 0x0003A7C4 File Offset: 0x000389C4
		private void InitializeTypeDefsAndMemberDefs()
		{
			int num = this.allTypeDefs.Length;
			int num2 = 0;
			int num3 = 0;
			int num4 = num / 5;
			foreach (TypeDef typeDef in this.allTypeDefs)
			{
				if (num2++ == num4 && num3 < 5)
				{
					this.RaiseProgress(dnlib.DotNet.Writer.MetadataEvent.MemberDefRidsAllocated, (double)num2 / (double)num);
					num3++;
					num4 = (int)((double)num / 5.0 * (double)(num3 + 1));
				}
				if (typeDef == null)
				{
					this.Error("TypeDef is null", Array.Empty<object>());
				}
				else
				{
					uint rid = this.GetRid(typeDef);
					RawTypeDefRow rawTypeDefRow = this.tablesHeap.TypeDefTable[rid];
					rawTypeDefRow = new RawTypeDefRow((uint)typeDef.Attributes, this.stringsHeap.Add(typeDef.Name), this.stringsHeap.Add(typeDef.Namespace), (typeDef.BaseType == null) ? 0U : this.AddTypeDefOrRef(typeDef.BaseType), rawTypeDefRow.FieldList, rawTypeDefRow.MethodList);
					this.tablesHeap.TypeDefTable[rid] = rawTypeDefRow;
					this.AddGenericParams(new MDToken(Table.TypeDef, rid), typeDef.GenericParameters);
					this.AddDeclSecurities(new MDToken(Table.TypeDef, rid), typeDef.DeclSecurities);
					this.AddInterfaceImpls(rid, typeDef.Interfaces);
					this.AddClassLayout(typeDef);
					this.AddNestedType(typeDef, typeDef.DeclaringType);
					IList<FieldDef> fields = typeDef.Fields;
					int count = fields.Count;
					for (int j = 0; j < count; j++)
					{
						FieldDef fieldDef = fields[j];
						if (fieldDef == null)
						{
							this.Error("Field is null. TypeDef {0} ({1:X8})", new object[]
							{
								typeDef,
								typeDef.MDToken.Raw
							});
						}
						else
						{
							uint rid2 = this.GetRid(fieldDef);
							RawFieldRow value = new RawFieldRow((ushort)fieldDef.Attributes, this.stringsHeap.Add(fieldDef.Name), this.GetSignature(fieldDef.Signature));
							this.tablesHeap.FieldTable[rid2] = value;
							this.AddFieldLayout(fieldDef);
							this.AddFieldMarshal(new MDToken(Table.Field, rid2), fieldDef);
							this.AddFieldRVA(fieldDef);
							this.AddImplMap(new MDToken(Table.Field, rid2), fieldDef);
							this.AddConstant(new MDToken(Table.Field, rid2), fieldDef);
						}
					}
					IList<MethodDef> methods = typeDef.Methods;
					count = methods.Count;
					for (int k = 0; k < count; k++)
					{
						MethodDef methodDef = methods[k];
						if (methodDef == null)
						{
							this.Error("Method is null. TypeDef {0} ({1:X8})", new object[]
							{
								typeDef,
								typeDef.MDToken.Raw
							});
						}
						else
						{
							if (methodDef.ExportInfo != null)
							{
								this.ExportedMethods.Add(methodDef);
							}
							uint rid3 = this.GetRid(methodDef);
							RawMethodRow rawMethodRow = this.tablesHeap.MethodTable[rid3];
							rawMethodRow = new RawMethodRow(rawMethodRow.RVA, (ushort)methodDef.ImplAttributes, (ushort)methodDef.Attributes, this.stringsHeap.Add(methodDef.Name), this.GetSignature(methodDef.Signature), rawMethodRow.ParamList);
							this.tablesHeap.MethodTable[rid3] = rawMethodRow;
							this.AddGenericParams(new MDToken(Table.Method, rid3), methodDef.GenericParameters);
							this.AddDeclSecurities(new MDToken(Table.Method, rid3), methodDef.DeclSecurities);
							this.AddImplMap(new MDToken(Table.Method, rid3), methodDef);
							this.AddMethodImpls(methodDef, methodDef.Overrides);
							IList<ParamDef> paramDefs = methodDef.ParamDefs;
							int count2 = paramDefs.Count;
							for (int l = 0; l < count2; l++)
							{
								ParamDef paramDef = paramDefs[l];
								if (paramDef == null)
								{
									this.Error("Param is null. Method {0} ({1:X8})", new object[]
									{
										methodDef,
										methodDef.MDToken.Raw
									});
								}
								else
								{
									uint rid4 = this.GetRid(paramDef);
									RawParamRow value2 = new RawParamRow((ushort)paramDef.Attributes, paramDef.Sequence, this.stringsHeap.Add(paramDef.Name));
									this.tablesHeap.ParamTable[rid4] = value2;
									this.AddConstant(new MDToken(Table.Param, rid4), paramDef);
									this.AddFieldMarshal(new MDToken(Table.Param, rid4), paramDef);
								}
							}
						}
					}
					IList<EventDef> events = typeDef.Events;
					count = events.Count;
					for (int m = 0; m < count; m++)
					{
						EventDef eventDef = events[m];
						if (eventDef == null)
						{
							this.Error("Event is null. TypeDef {0} ({1:X8})", new object[]
							{
								typeDef,
								typeDef.MDToken.Raw
							});
						}
						else
						{
							uint rid5 = this.GetRid(eventDef);
							RawEventRow value3 = new RawEventRow((ushort)eventDef.Attributes, this.stringsHeap.Add(eventDef.Name), this.AddTypeDefOrRef(eventDef.EventType));
							this.tablesHeap.EventTable[rid5] = value3;
							this.AddMethodSemantics(eventDef);
						}
					}
					IList<PropertyDef> properties = typeDef.Properties;
					count = properties.Count;
					for (int n = 0; n < count; n++)
					{
						PropertyDef propertyDef = properties[n];
						if (propertyDef == null)
						{
							this.Error("Property is null. TypeDef {0} ({1:X8})", new object[]
							{
								typeDef,
								typeDef.MDToken.Raw
							});
						}
						else
						{
							uint rid6 = this.GetRid(propertyDef);
							RawPropertyRow value4 = new RawPropertyRow((ushort)propertyDef.Attributes, this.stringsHeap.Add(propertyDef.Name), this.GetSignature(propertyDef.Type));
							this.tablesHeap.PropertyTable[rid6] = value4;
							this.AddConstant(new MDToken(Table.Property, rid6), propertyDef);
							this.AddMethodSemantics(propertyDef);
						}
					}
				}
			}
		}

		// Token: 0x0600152C RID: 5420 RVA: 0x0003ADB0 File Offset: 0x00038FB0
		private void WriteTypeDefAndMemberDefCustomAttributesAndCustomDebugInfos()
		{
			int num = this.allTypeDefs.Length;
			int num2 = 0;
			int num3 = 0;
			int num4 = num / 5;
			foreach (TypeDef typeDef in this.allTypeDefs)
			{
				if (num2++ == num4 && num3 < 5)
				{
					this.RaiseProgress(dnlib.DotNet.Writer.MetadataEvent.MostTablesSorted, (double)num2 / (double)num);
					num3++;
					num4 = (int)((double)num / 5.0 * (double)(num3 + 1));
				}
				if (typeDef != null)
				{
					if (typeDef.HasCustomAttributes || typeDef.HasCustomDebugInfos)
					{
						uint rid = this.GetRid(typeDef);
						this.AddCustomAttributes(Table.TypeDef, rid, typeDef);
						this.AddCustomDebugInformationList(Table.TypeDef, rid, typeDef);
					}
					IList<FieldDef> fields = typeDef.Fields;
					int count = fields.Count;
					for (int j = 0; j < count; j++)
					{
						FieldDef fieldDef = fields[j];
						if (fieldDef != null && (fieldDef.HasCustomAttributes || fieldDef.HasCustomDebugInfos))
						{
							uint rid = this.GetRid(fieldDef);
							this.AddCustomAttributes(Table.Field, rid, fieldDef);
							this.AddCustomDebugInformationList(Table.Field, rid, fieldDef);
						}
					}
					IList<MethodDef> methods = typeDef.Methods;
					count = methods.Count;
					for (int k = 0; k < count; k++)
					{
						MethodDef methodDef = methods[k];
						if (methodDef != null)
						{
							if (methodDef.HasCustomAttributes)
							{
								uint rid = this.GetRid(methodDef);
								this.AddCustomAttributes(Table.Method, rid, methodDef);
							}
							IList<ParamDef> paramDefs = methodDef.ParamDefs;
							int count2 = paramDefs.Count;
							for (int l = 0; l < count2; l++)
							{
								ParamDef paramDef = paramDefs[l];
								if (paramDef != null && (paramDef.HasCustomAttributes || paramDef.HasCustomDebugInfos))
								{
									uint rid = this.GetRid(paramDef);
									this.AddCustomAttributes(Table.Param, rid, paramDef);
									this.AddCustomDebugInformationList(Table.Param, rid, paramDef);
								}
							}
						}
					}
					IList<EventDef> events = typeDef.Events;
					count = events.Count;
					for (int m = 0; m < count; m++)
					{
						EventDef eventDef = events[m];
						if (eventDef != null && (eventDef.HasCustomAttributes || eventDef.HasCustomDebugInfos))
						{
							uint rid = this.GetRid(eventDef);
							this.AddCustomAttributes(Table.Event, rid, eventDef);
							this.AddCustomDebugInformationList(Table.Event, rid, eventDef);
						}
					}
					IList<PropertyDef> properties = typeDef.Properties;
					count = properties.Count;
					for (int n = 0; n < count; n++)
					{
						PropertyDef propertyDef = properties[n];
						if (propertyDef != null && (propertyDef.HasCustomAttributes || propertyDef.HasCustomDebugInfos))
						{
							uint rid = this.GetRid(propertyDef);
							this.AddCustomAttributes(Table.Property, rid, propertyDef);
							this.AddCustomDebugInformationList(Table.Property, rid, propertyDef);
						}
					}
				}
			}
		}

		// Token: 0x0600152D RID: 5421 RVA: 0x0003B048 File Offset: 0x00039248
		private void InitializeVTableFixups()
		{
			VTableFixups vtableFixups = this.module.VTableFixups;
			if (vtableFixups == null || vtableFixups.VTables.Count == 0)
			{
				return;
			}
			foreach (VTable vtable in vtableFixups)
			{
				if (vtable == null)
				{
					this.Error("VTable is null", Array.Empty<object>());
				}
				else
				{
					foreach (IMethod method in vtable)
					{
						if (method != null)
						{
							this.AddMDTokenProvider(method);
						}
					}
				}
			}
		}

		// Token: 0x0600152E RID: 5422 RVA: 0x0003B0FC File Offset: 0x000392FC
		private void AddExportedTypes()
		{
			IList<ExportedType> exportedTypes = this.module.ExportedTypes;
			int count = exportedTypes.Count;
			for (int i = 0; i < count; i++)
			{
				this.AddExportedType(exportedTypes[i]);
			}
		}

		// Token: 0x0600152F RID: 5423 RVA: 0x0003B138 File Offset: 0x00039338
		private void InitializeEntryPoint()
		{
			FileDef fileDef = this.module.ManagedEntryPoint as FileDef;
			if (fileDef != null)
			{
				this.AddFile(fileDef);
			}
		}

		// Token: 0x06001530 RID: 5424 RVA: 0x0003B164 File Offset: 0x00039364
		private void SortTables()
		{
			this.classLayoutInfos.Sort((Metadata.SortedRows<TypeDef, RawClassLayoutRow>.Info a, Metadata.SortedRows<TypeDef, RawClassLayoutRow>.Info b) => a.row.Parent.CompareTo(b.row.Parent));
			this.hasConstantInfos.Sort((Metadata.SortedRows<IHasConstant, RawConstantRow>.Info a, Metadata.SortedRows<IHasConstant, RawConstantRow>.Info b) => a.row.Parent.CompareTo(b.row.Parent));
			this.declSecurityInfos.Sort((Metadata.SortedRows<DeclSecurity, RawDeclSecurityRow>.Info a, Metadata.SortedRows<DeclSecurity, RawDeclSecurityRow>.Info b) => a.row.Parent.CompareTo(b.row.Parent));
			this.fieldLayoutInfos.Sort((Metadata.SortedRows<FieldDef, RawFieldLayoutRow>.Info a, Metadata.SortedRows<FieldDef, RawFieldLayoutRow>.Info b) => a.row.Field.CompareTo(b.row.Field));
			this.fieldMarshalInfos.Sort((Metadata.SortedRows<IHasFieldMarshal, RawFieldMarshalRow>.Info a, Metadata.SortedRows<IHasFieldMarshal, RawFieldMarshalRow>.Info b) => a.row.Parent.CompareTo(b.row.Parent));
			this.fieldRVAInfos.Sort((Metadata.SortedRows<FieldDef, RawFieldRVARow>.Info a, Metadata.SortedRows<FieldDef, RawFieldRVARow>.Info b) => a.row.Field.CompareTo(b.row.Field));
			this.implMapInfos.Sort((Metadata.SortedRows<IMemberForwarded, RawImplMapRow>.Info a, Metadata.SortedRows<IMemberForwarded, RawImplMapRow>.Info b) => a.row.MemberForwarded.CompareTo(b.row.MemberForwarded));
			this.methodImplInfos.Sort((Metadata.SortedRows<MethodDef, RawMethodImplRow>.Info a, Metadata.SortedRows<MethodDef, RawMethodImplRow>.Info b) => a.row.Class.CompareTo(b.row.Class));
			this.methodSemanticsInfos.Sort((Metadata.SortedRows<MethodDef, RawMethodSemanticsRow>.Info a, Metadata.SortedRows<MethodDef, RawMethodSemanticsRow>.Info b) => a.row.Association.CompareTo(b.row.Association));
			this.nestedClassInfos.Sort((Metadata.SortedRows<TypeDef, RawNestedClassRow>.Info a, Metadata.SortedRows<TypeDef, RawNestedClassRow>.Info b) => a.row.NestedClass.CompareTo(b.row.NestedClass));
			this.genericParamInfos.Sort(delegate(Metadata.SortedRows<GenericParam, RawGenericParamRow>.Info a, Metadata.SortedRows<GenericParam, RawGenericParamRow>.Info b)
			{
				if (a.row.Owner != b.row.Owner)
				{
					return a.row.Owner.CompareTo(b.row.Owner);
				}
				return a.row.Number.CompareTo(b.row.Number);
			});
			if (this.RoslynSortInterfaceImpl)
			{
				this.interfaceImplInfos.Sort((Metadata.SortedRows<InterfaceImpl, RawInterfaceImplRow>.Info a, Metadata.SortedRows<InterfaceImpl, RawInterfaceImplRow>.Info b) => a.row.Class.CompareTo(b.row.Class));
			}
			else
			{
				this.interfaceImplInfos.Sort(delegate(Metadata.SortedRows<InterfaceImpl, RawInterfaceImplRow>.Info a, Metadata.SortedRows<InterfaceImpl, RawInterfaceImplRow>.Info b)
				{
					if (a.row.Class != b.row.Class)
					{
						return a.row.Class.CompareTo(b.row.Class);
					}
					return a.row.Interface.CompareTo(b.row.Interface);
				});
			}
			this.tablesHeap.ClassLayoutTable.IsSorted = true;
			this.tablesHeap.ConstantTable.IsSorted = true;
			this.tablesHeap.DeclSecurityTable.IsSorted = true;
			this.tablesHeap.FieldLayoutTable.IsSorted = true;
			this.tablesHeap.FieldMarshalTable.IsSorted = true;
			this.tablesHeap.FieldRVATable.IsSorted = true;
			this.tablesHeap.GenericParamTable.IsSorted = true;
			this.tablesHeap.ImplMapTable.IsSorted = true;
			this.tablesHeap.InterfaceImplTable.IsSorted = true;
			this.tablesHeap.MethodImplTable.IsSorted = true;
			this.tablesHeap.MethodSemanticsTable.IsSorted = true;
			this.tablesHeap.NestedClassTable.IsSorted = true;
			this.tablesHeap.EventMapTable.IsSorted = true;
			this.tablesHeap.PropertyMapTable.IsSorted = true;
			foreach (Metadata.SortedRows<TypeDef, RawClassLayoutRow>.Info info in this.classLayoutInfos.infos)
			{
				this.tablesHeap.ClassLayoutTable.Create(info.row);
			}
			foreach (Metadata.SortedRows<IHasConstant, RawConstantRow>.Info info2 in this.hasConstantInfos.infos)
			{
				this.tablesHeap.ConstantTable.Create(info2.row);
			}
			foreach (Metadata.SortedRows<DeclSecurity, RawDeclSecurityRow>.Info info3 in this.declSecurityInfos.infos)
			{
				this.tablesHeap.DeclSecurityTable.Create(info3.row);
			}
			foreach (Metadata.SortedRows<FieldDef, RawFieldLayoutRow>.Info info4 in this.fieldLayoutInfos.infos)
			{
				this.tablesHeap.FieldLayoutTable.Create(info4.row);
			}
			foreach (Metadata.SortedRows<IHasFieldMarshal, RawFieldMarshalRow>.Info info5 in this.fieldMarshalInfos.infos)
			{
				this.tablesHeap.FieldMarshalTable.Create(info5.row);
			}
			foreach (Metadata.SortedRows<FieldDef, RawFieldRVARow>.Info info6 in this.fieldRVAInfos.infos)
			{
				this.tablesHeap.FieldRVATable.Create(info6.row);
			}
			foreach (Metadata.SortedRows<GenericParam, RawGenericParamRow>.Info info7 in this.genericParamInfos.infos)
			{
				this.tablesHeap.GenericParamTable.Create(info7.row);
			}
			foreach (Metadata.SortedRows<IMemberForwarded, RawImplMapRow>.Info info8 in this.implMapInfos.infos)
			{
				this.tablesHeap.ImplMapTable.Create(info8.row);
			}
			foreach (Metadata.SortedRows<InterfaceImpl, RawInterfaceImplRow>.Info info9 in this.interfaceImplInfos.infos)
			{
				this.tablesHeap.InterfaceImplTable.Create(info9.row);
			}
			foreach (Metadata.SortedRows<MethodDef, RawMethodImplRow>.Info info10 in this.methodImplInfos.infos)
			{
				this.tablesHeap.MethodImplTable.Create(info10.row);
			}
			foreach (Metadata.SortedRows<MethodDef, RawMethodSemanticsRow>.Info info11 in this.methodSemanticsInfos.infos)
			{
				this.tablesHeap.MethodSemanticsTable.Create(info11.row);
			}
			foreach (Metadata.SortedRows<TypeDef, RawNestedClassRow>.Info info12 in this.nestedClassInfos.infos)
			{
				this.tablesHeap.NestedClassTable.Create(info12.row);
			}
			foreach (Metadata.SortedRows<InterfaceImpl, RawInterfaceImplRow>.Info info13 in this.interfaceImplInfos.infos)
			{
				if (info13.data.HasCustomAttributes || info13.data.HasCustomDebugInfos)
				{
					uint rid = this.interfaceImplInfos.Rid(info13.data);
					this.AddCustomAttributes(Table.InterfaceImpl, rid, info13.data);
					this.AddCustomDebugInformationList(Table.InterfaceImpl, rid, info13.data);
				}
			}
			foreach (Metadata.SortedRows<DeclSecurity, RawDeclSecurityRow>.Info info14 in this.declSecurityInfos.infos)
			{
				if (info14.data.HasCustomAttributes || info14.data.HasCustomDebugInfos)
				{
					uint rid2 = this.declSecurityInfos.Rid(info14.data);
					this.AddCustomAttributes(Table.DeclSecurity, rid2, info14.data);
					this.AddCustomDebugInformationList(Table.DeclSecurity, rid2, info14.data);
				}
			}
			foreach (Metadata.SortedRows<GenericParam, RawGenericParamRow>.Info info15 in this.genericParamInfos.infos)
			{
				if (info15.data.HasCustomAttributes || info15.data.HasCustomDebugInfos)
				{
					uint rid3 = this.genericParamInfos.Rid(info15.data);
					this.AddCustomAttributes(Table.GenericParam, rid3, info15.data);
					this.AddCustomDebugInformationList(Table.GenericParam, rid3, info15.data);
				}
			}
		}

		// Token: 0x06001531 RID: 5425 RVA: 0x0003BA80 File Offset: 0x00039C80
		private void InitializeGenericParamConstraintTable()
		{
			foreach (TypeDef typeDef in this.allTypeDefs)
			{
				if (typeDef != null)
				{
					this.AddGenericParamConstraints(typeDef.GenericParameters);
					IList<MethodDef> methods = typeDef.Methods;
					int count = methods.Count;
					for (int j = 0; j < count; j++)
					{
						MethodDef methodDef = methods[j];
						if (methodDef != null)
						{
							this.AddGenericParamConstraints(methodDef.GenericParameters);
						}
					}
				}
			}
			this.genericParamConstraintInfos.Sort((Metadata.SortedRows<GenericParamConstraint, RawGenericParamConstraintRow>.Info a, Metadata.SortedRows<GenericParamConstraint, RawGenericParamConstraintRow>.Info b) => a.row.Owner.CompareTo(b.row.Owner));
			this.tablesHeap.GenericParamConstraintTable.IsSorted = true;
			foreach (Metadata.SortedRows<GenericParamConstraint, RawGenericParamConstraintRow>.Info info in this.genericParamConstraintInfos.infos)
			{
				this.tablesHeap.GenericParamConstraintTable.Create(info.row);
			}
			foreach (Metadata.SortedRows<GenericParamConstraint, RawGenericParamConstraintRow>.Info info2 in this.genericParamConstraintInfos.infos)
			{
				if (info2.data.HasCustomAttributes || info2.data.HasCustomDebugInfos)
				{
					uint rid = this.genericParamConstraintInfos.Rid(info2.data);
					this.AddCustomAttributes(Table.GenericParamConstraint, rid, info2.data);
					this.AddCustomDebugInformationList(Table.GenericParamConstraint, rid, info2.data);
				}
			}
		}

		// Token: 0x06001532 RID: 5426 RVA: 0x0003BC20 File Offset: 0x00039E20
		private void InitializeCustomAttributeAndCustomDebugInfoTables()
		{
			this.customAttributeInfos.Sort((Metadata.SortedRows<CustomAttribute, RawCustomAttributeRow>.Info a, Metadata.SortedRows<CustomAttribute, RawCustomAttributeRow>.Info b) => a.row.Parent.CompareTo(b.row.Parent));
			this.tablesHeap.CustomAttributeTable.IsSorted = true;
			foreach (Metadata.SortedRows<CustomAttribute, RawCustomAttributeRow>.Info info in this.customAttributeInfos.infos)
			{
				this.tablesHeap.CustomAttributeTable.Create(info.row);
			}
			if (this.debugMetadata != null)
			{
				this.debugMetadata.stateMachineMethodInfos.Sort((Metadata.SortedRows<PdbCustomDebugInfo, RawStateMachineMethodRow>.Info a, Metadata.SortedRows<PdbCustomDebugInfo, RawStateMachineMethodRow>.Info b) => a.row.MoveNextMethod.CompareTo(b.row.MoveNextMethod));
				this.debugMetadata.tablesHeap.StateMachineMethodTable.IsSorted = true;
				foreach (Metadata.SortedRows<PdbCustomDebugInfo, RawStateMachineMethodRow>.Info info2 in this.debugMetadata.stateMachineMethodInfos.infos)
				{
					this.debugMetadata.tablesHeap.StateMachineMethodTable.Create(info2.row);
				}
				this.debugMetadata.customDebugInfos.Sort((Metadata.SortedRows<PdbCustomDebugInfo, RawCustomDebugInformationRow>.Info a, Metadata.SortedRows<PdbCustomDebugInfo, RawCustomDebugInformationRow>.Info b) => a.row.Parent.CompareTo(b.row.Parent));
				this.debugMetadata.tablesHeap.CustomDebugInformationTable.IsSorted = true;
				foreach (Metadata.SortedRows<PdbCustomDebugInfo, RawCustomDebugInformationRow>.Info info3 in this.debugMetadata.customDebugInfos.infos)
				{
					this.debugMetadata.tablesHeap.CustomDebugInformationTable.Create(info3.row);
				}
			}
		}

		// Token: 0x06001533 RID: 5427 RVA: 0x0003BE20 File Offset: 0x0003A020
		private void WriteMethodBodies()
		{
			if (this.NoMethodBodies)
			{
				return;
			}
			int numberOfMethods = this.NumberOfMethods;
			int num = 0;
			int num2 = 0;
			int num3 = numberOfMethods / 40;
			NormalMetadata normalMetadata = this.debugMetadata;
			MethodBodyChunks methodBodyChunks = this.methodBodies;
			Dictionary<MethodDef, MethodBody> dictionary = this.methodToBody;
			List<Metadata.MethodScopeDebugInfo> list;
			List<PdbScope> list2;
			SerializerMethodContext serializerMethodContext;
			if (normalMetadata == null)
			{
				list = null;
				list2 = null;
				serializerMethodContext = null;
			}
			else
			{
				list = new List<Metadata.MethodScopeDebugInfo>();
				list2 = new List<PdbScope>();
				serializerMethodContext = this.AllocSerializerMethodContext();
			}
			bool keepOldMaxStack = this.KeepOldMaxStack;
			MethodBodyWriter methodBodyWriter = new MethodBodyWriter(this);
			foreach (TypeDef typeDef in this.allTypeDefs)
			{
				if (typeDef != null)
				{
					IList<MethodDef> methods = typeDef.Methods;
					for (int j = 0; j < methods.Count; j++)
					{
						MethodDef methodDef = methods[j];
						if (methodDef != null)
						{
							if (num++ == num3 && num2 < 40)
							{
								this.RaiseProgress(dnlib.DotNet.Writer.MetadataEvent.BeginWriteMethodBodies, (double)num / (double)numberOfMethods);
								num2++;
								num3 = (int)((double)numberOfMethods / 40.0 * (double)(num2 + 1));
							}
							uint localVarSigToken = 0U;
							CilBody body = methodDef.Body;
							if (body != null)
							{
								if (body.Instructions.Count != 0 || body.Variables.Count != 0)
								{
									methodBodyWriter.Reset(body, keepOldMaxStack || body.KeepOldMaxStack);
									methodBodyWriter.Write();
									RVA origRva = methodDef.RVA;
									uint metadataBodySize = body.MetadataBodySize;
									MethodBody value = methodBodyChunks.Add(new MethodBody(methodBodyWriter.Code, methodBodyWriter.ExtraSections, methodBodyWriter.LocalVarSigTok), origRva, metadataBodySize);
									dictionary[methodDef] = value;
									localVarSigToken = methodBodyWriter.LocalVarSigTok;
								}
							}
							else
							{
								NativeMethodBody nativeBody = methodDef.NativeBody;
								if (nativeBody != null)
								{
									this.methodToNativeBody[methodDef] = nativeBody;
								}
								else if (methodDef.MethodBody != null)
								{
									this.Error("Unsupported method body", Array.Empty<object>());
								}
							}
							if (normalMetadata != null)
							{
								uint rid = this.GetRid(methodDef);
								if (body != null)
								{
									PdbMethod pdbMethod = body.PdbMethod;
									if (pdbMethod != null && !Metadata.IsEmptyRootScope(body, pdbMethod.Scope))
									{
										serializerMethodContext.SetBody(methodDef);
										list2.Add(pdbMethod.Scope);
										while (list2.Count > 0)
										{
											PdbScope pdbScope = list2[list2.Count - 1];
											list2.RemoveAt(list2.Count - 1);
											list2.AddRange(pdbScope.Scopes);
											uint num4 = serializerMethodContext.GetOffset(pdbScope.Start);
											uint num5 = serializerMethodContext.GetOffset(pdbScope.End);
											list.Add(new Metadata.MethodScopeDebugInfo
											{
												MethodRid = rid,
												Scope = pdbScope,
												ScopeStart = num4,
												ScopeLength = num5 - num4
											});
										}
									}
								}
								this.AddCustomDebugInformationList(methodDef, rid, localVarSigToken);
							}
						}
					}
				}
			}
			if (normalMetadata != null)
			{
				list.Sort(delegate(Metadata.MethodScopeDebugInfo a, Metadata.MethodScopeDebugInfo b)
				{
					int num6 = a.MethodRid.CompareTo(b.MethodRid);
					if (num6 != 0)
					{
						return num6;
					}
					num6 = a.ScopeStart.CompareTo(b.ScopeStart);
					if (num6 != 0)
					{
						return num6;
					}
					return b.ScopeLength.CompareTo(a.ScopeLength);
				});
				foreach (Metadata.MethodScopeDebugInfo methodScopeDebugInfo in list)
				{
					uint rid2 = (uint)(normalMetadata.localScopeInfos.infos.Count + 1);
					RawLocalScopeRow row = new RawLocalScopeRow(methodScopeDebugInfo.MethodRid, this.AddImportScope(methodScopeDebugInfo.Scope.ImportScope), (uint)(normalMetadata.tablesHeap.LocalVariableTable.Rows + 1), (uint)(normalMetadata.tablesHeap.LocalConstantTable.Rows + 1), methodScopeDebugInfo.ScopeStart, methodScopeDebugInfo.ScopeLength);
					normalMetadata.localScopeInfos.Add(methodScopeDebugInfo.Scope, row);
					IList<PdbLocal> variables = methodScopeDebugInfo.Scope.Variables;
					int count = variables.Count;
					for (int k = 0; k < count; k++)
					{
						PdbLocal local = variables[k];
						this.AddLocalVariable(local);
					}
					IList<PdbConstant> list3 = methodScopeDebugInfo.Scope.Constants;
					count = list3.Count;
					for (int l = 0; l < count; l++)
					{
						PdbConstant constant = list3[l];
						this.AddLocalConstant(constant);
					}
					this.AddCustomDebugInformationList(Table.LocalScope, rid2, methodScopeDebugInfo.Scope.CustomDebugInfos);
				}
				normalMetadata.tablesHeap.LocalScopeTable.IsSorted = true;
				foreach (Metadata.SortedRows<PdbScope, RawLocalScopeRow>.Info info in normalMetadata.localScopeInfos.infos)
				{
					normalMetadata.tablesHeap.LocalScopeTable.Create(info.row);
				}
			}
			if (serializerMethodContext != null)
			{
				this.Free(ref serializerMethodContext);
			}
		}

		// Token: 0x06001534 RID: 5428 RVA: 0x0003C304 File Offset: 0x0003A504
		private static bool IsEmptyRootScope(CilBody cilBody, PdbScope scope)
		{
			return scope.Variables.Count == 0 && scope.Constants.Count == 0 && scope.Namespaces.Count == 0 && scope.ImportScope == null && scope.Scopes.Count == 0 && scope.CustomDebugInfos.Count == 0 && scope.End == null && (cilBody.Instructions.Count == 0 || cilBody.Instructions[0] == scope.Start);
		}

		// Token: 0x06001535 RID: 5429 RVA: 0x0003C394 File Offset: 0x0003A594
		protected static bool IsEmpty<T>(IList<T> list) where T : class
		{
			if (list == null)
			{
				return true;
			}
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				if (list[i] != null)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001536 RID: 5430 RVA: 0x0003C3CC File Offset: 0x0003A5CC
		public MDToken GetToken(object o)
		{
			IMDTokenProvider imdtokenProvider = o as IMDTokenProvider;
			if (imdtokenProvider != null)
			{
				return new MDToken(imdtokenProvider.MDToken.Table, this.AddMDTokenProvider(imdtokenProvider));
			}
			string text = o as string;
			if (text != null)
			{
				return new MDToken((Table)112, this.usHeap.Add(text));
			}
			MethodSig methodSig = o as MethodSig;
			if (methodSig != null)
			{
				return new MDToken(Table.StandAloneSig, this.AddStandAloneSig(methodSig, methodSig.OriginalToken));
			}
			FieldSig fieldSig = o as FieldSig;
			if (fieldSig != null)
			{
				return new MDToken(Table.StandAloneSig, this.AddStandAloneSig(fieldSig, 0U));
			}
			if (o == null)
			{
				this.Error("Instruction operand is null", Array.Empty<object>());
			}
			else
			{
				this.Error("Invalid instruction operand", Array.Empty<object>());
			}
			return new MDToken((Table)255, 16777215);
		}

		// Token: 0x06001537 RID: 5431 RVA: 0x0003C48C File Offset: 0x0003A68C
		public virtual MDToken GetToken(IList<TypeSig> locals, uint origToken)
		{
			if (locals == null || locals.Count == 0)
			{
				return new MDToken(Table.Module, 0);
			}
			RawStandAloneSigRow row = new RawStandAloneSigRow(this.GetSignature(new LocalSig(locals, false)));
			uint rid = this.tablesHeap.StandAloneSigTable.Add(row);
			return new MDToken(Table.StandAloneSig, rid);
		}

		// Token: 0x06001538 RID: 5432 RVA: 0x0003C4DC File Offset: 0x0003A6DC
		protected virtual uint AddStandAloneSig(MethodSig methodSig, uint origToken)
		{
			if (methodSig == null)
			{
				this.Error("StandAloneSig: MethodSig is null", Array.Empty<object>());
				return 0U;
			}
			RawStandAloneSigRow row = new RawStandAloneSigRow(this.GetSignature(methodSig));
			return this.tablesHeap.StandAloneSigTable.Add(row);
		}

		// Token: 0x06001539 RID: 5433 RVA: 0x0003C520 File Offset: 0x0003A720
		protected virtual uint AddStandAloneSig(FieldSig fieldSig, uint origToken)
		{
			if (fieldSig == null)
			{
				this.Error("StandAloneSig: FieldSig is null", Array.Empty<object>());
				return 0U;
			}
			RawStandAloneSigRow row = new RawStandAloneSigRow(this.GetSignature(fieldSig));
			return this.tablesHeap.StandAloneSigTable.Add(row);
		}

		// Token: 0x0600153A RID: 5434 RVA: 0x0003C564 File Offset: 0x0003A764
		private uint AddMDTokenProvider(IMDTokenProvider tp)
		{
			if (tp != null)
			{
				switch (tp.MDToken.Table)
				{
				case Table.Module:
					return this.AddModule((ModuleDef)tp);
				case Table.TypeRef:
					return this.AddTypeRef((TypeRef)tp);
				case Table.TypeDef:
					return this.GetRid((TypeDef)tp);
				case Table.Field:
					return this.GetRid((FieldDef)tp);
				case Table.Method:
					return this.GetRid((MethodDef)tp);
				case Table.Param:
					return this.GetRid((ParamDef)tp);
				case Table.MemberRef:
					return this.AddMemberRef((MemberRef)tp);
				case Table.StandAloneSig:
					return this.AddStandAloneSig((StandAloneSig)tp);
				case Table.Event:
					return this.GetRid((EventDef)tp);
				case Table.Property:
					return this.GetRid((PropertyDef)tp);
				case Table.ModuleRef:
					return this.AddModuleRef((ModuleRef)tp);
				case Table.TypeSpec:
					return this.AddTypeSpec((TypeSpec)tp);
				case Table.Assembly:
					return this.AddAssembly((AssemblyDef)tp, null);
				case Table.AssemblyRef:
					return this.AddAssemblyRef((AssemblyRef)tp);
				case Table.File:
					return this.AddFile((FileDef)tp);
				case Table.ExportedType:
					return this.AddExportedType((ExportedType)tp);
				case Table.MethodSpec:
					return this.AddMethodSpec((MethodSpec)tp);
				}
			}
			if (tp == null)
			{
				this.Error("IMDTokenProvider is null", Array.Empty<object>());
			}
			else
			{
				this.Error("Invalid IMDTokenProvider", Array.Empty<object>());
			}
			return 0U;
		}

		// Token: 0x0600153B RID: 5435 RVA: 0x0003C778 File Offset: 0x0003A978
		protected uint AddTypeDefOrRef(ITypeDefOrRef tdr)
		{
			if (tdr == null)
			{
				this.Error("TypeDefOrRef is null", Array.Empty<object>());
				return 0U;
			}
			MDToken token = new MDToken(tdr.MDToken.Table, this.AddMDTokenProvider(tdr));
			uint result;
			if (!CodedToken.TypeDefOrRef.Encode(token, out result))
			{
				this.Error("Can't encode TypeDefOrRef token {0:X8}", new object[]
				{
					token.Raw
				});
				result = 0U;
			}
			return result;
		}

		// Token: 0x0600153C RID: 5436 RVA: 0x0003C7E8 File Offset: 0x0003A9E8
		protected uint AddResolutionScope(IResolutionScope rs)
		{
			if (rs == null)
			{
				this.Error("ResolutionScope is null", Array.Empty<object>());
				return 0U;
			}
			MDToken token = new MDToken(rs.MDToken.Table, this.AddMDTokenProvider(rs));
			uint result;
			if (!CodedToken.ResolutionScope.Encode(token, out result))
			{
				this.Error("Can't encode ResolutionScope token {0:X8}", new object[]
				{
					token.Raw
				});
				result = 0U;
			}
			return result;
		}

		// Token: 0x0600153D RID: 5437 RVA: 0x0003C858 File Offset: 0x0003AA58
		protected uint AddMethodDefOrRef(IMethodDefOrRef mdr)
		{
			if (mdr == null)
			{
				this.Error("MethodDefOrRef is null", Array.Empty<object>());
				return 0U;
			}
			MDToken token = new MDToken(mdr.MDToken.Table, this.AddMDTokenProvider(mdr));
			uint result;
			if (!CodedToken.MethodDefOrRef.Encode(token, out result))
			{
				this.Error("Can't encode MethodDefOrRef token {0:X8}", new object[]
				{
					token.Raw
				});
				result = 0U;
			}
			return result;
		}

		// Token: 0x0600153E RID: 5438 RVA: 0x0003C8C8 File Offset: 0x0003AAC8
		protected uint AddMemberRefParent(IMemberRefParent parent)
		{
			if (parent == null)
			{
				this.Error("MemberRefParent is null", Array.Empty<object>());
				return 0U;
			}
			MDToken token = new MDToken(parent.MDToken.Table, this.AddMDTokenProvider(parent));
			uint result;
			if (!CodedToken.MemberRefParent.Encode(token, out result))
			{
				this.Error("Can't encode MemberRefParent token {0:X8}", new object[]
				{
					token.Raw
				});
				result = 0U;
			}
			return result;
		}

		// Token: 0x0600153F RID: 5439 RVA: 0x0003C938 File Offset: 0x0003AB38
		protected uint AddImplementation(IImplementation impl)
		{
			if (impl == null)
			{
				this.Error("Implementation is null", Array.Empty<object>());
				return 0U;
			}
			MDToken token = new MDToken(impl.MDToken.Table, this.AddMDTokenProvider(impl));
			uint result;
			if (!CodedToken.Implementation.Encode(token, out result))
			{
				this.Error("Can't encode Implementation token {0:X8}", new object[]
				{
					token.Raw
				});
				result = 0U;
			}
			return result;
		}

		// Token: 0x06001540 RID: 5440 RVA: 0x0003C9A8 File Offset: 0x0003ABA8
		protected uint AddCustomAttributeType(ICustomAttributeType cat)
		{
			if (cat == null)
			{
				this.Error("CustomAttributeType is null", Array.Empty<object>());
				return 0U;
			}
			MDToken token = new MDToken(cat.MDToken.Table, this.AddMDTokenProvider(cat));
			uint result;
			if (!CodedToken.CustomAttributeType.Encode(token, out result))
			{
				this.Error("Can't encode CustomAttributeType token {0:X8}", new object[]
				{
					token.Raw
				});
				result = 0U;
			}
			return result;
		}

		// Token: 0x06001541 RID: 5441 RVA: 0x0003CA18 File Offset: 0x0003AC18
		protected void AddNestedType(TypeDef nestedType, TypeDef declaringType)
		{
			if (nestedType == null || declaringType == null)
			{
				return;
			}
			uint rid = this.GetRid(nestedType);
			uint rid2 = this.GetRid(declaringType);
			if (rid == 0U || rid2 == 0U)
			{
				return;
			}
			RawNestedClassRow row = new RawNestedClassRow(rid, rid2);
			this.nestedClassInfos.Add(declaringType, row);
		}

		// Token: 0x06001542 RID: 5442 RVA: 0x0003CA5C File Offset: 0x0003AC5C
		protected uint AddModule(ModuleDef module)
		{
			if (module == null)
			{
				this.Error("Module is null", Array.Empty<object>());
				return 0U;
			}
			if (this.module != module)
			{
				this.Error("Module {0} must be referenced with a ModuleRef, not a ModuleDef", new object[]
				{
					module
				});
			}
			uint num;
			if (this.moduleDefInfos.TryGetRid(module, out num))
			{
				return num;
			}
			RawModuleRow row = new RawModuleRow(module.Generation, this.stringsHeap.Add(module.Name), this.guidHeap.Add(module.Mvid), this.guidHeap.Add(module.EncId), this.guidHeap.Add(module.EncBaseId));
			num = this.tablesHeap.ModuleTable.Add(row);
			this.moduleDefInfos.Add(module, num);
			this.AddCustomAttributes(Table.Module, num, module);
			this.AddCustomDebugInformationList(Table.Module, num, module);
			return num;
		}

		// Token: 0x06001543 RID: 5443 RVA: 0x0003CB34 File Offset: 0x0003AD34
		protected uint AddModuleRef(ModuleRef modRef)
		{
			if (modRef == null)
			{
				this.Error("ModuleRef is null", Array.Empty<object>());
				return 0U;
			}
			uint num;
			if (this.moduleRefInfos.TryGetRid(modRef, out num))
			{
				return num;
			}
			RawModuleRefRow row = new RawModuleRefRow(this.stringsHeap.Add(modRef.Name));
			num = this.tablesHeap.ModuleRefTable.Add(row);
			this.moduleRefInfos.Add(modRef, num);
			this.AddCustomAttributes(Table.ModuleRef, num, modRef);
			this.AddCustomDebugInformationList(Table.ModuleRef, num, modRef);
			return num;
		}

		// Token: 0x06001544 RID: 5444 RVA: 0x0003CBB4 File Offset: 0x0003ADB4
		protected uint AddAssemblyRef(AssemblyRef asmRef)
		{
			if (asmRef == null)
			{
				this.Error("AssemblyRef is null", Array.Empty<object>());
				return 0U;
			}
			uint num;
			if (this.assemblyRefInfos.TryGetRid(asmRef, out num))
			{
				return num;
			}
			Version version = Utils.CreateVersionWithNoUndefinedValues(asmRef.Version);
			RawAssemblyRefRow row = new RawAssemblyRefRow((ushort)version.Major, (ushort)version.Minor, (ushort)version.Build, (ushort)version.Revision, (uint)asmRef.Attributes, this.blobHeap.Add(PublicKeyBase.GetRawData(asmRef.PublicKeyOrToken)), this.stringsHeap.Add(asmRef.Name), this.stringsHeap.Add(asmRef.Culture), this.blobHeap.Add(asmRef.Hash));
			num = this.tablesHeap.AssemblyRefTable.Add(row);
			this.assemblyRefInfos.Add(asmRef, num);
			this.AddCustomAttributes(Table.AssemblyRef, num, asmRef);
			this.AddCustomDebugInformationList(Table.AssemblyRef, num, asmRef);
			return num;
		}

		// Token: 0x06001545 RID: 5445 RVA: 0x0003CC9C File Offset: 0x0003AE9C
		protected uint AddAssembly(AssemblyDef asm, byte[] publicKey)
		{
			if (asm == null)
			{
				this.Error("Assembly is null", Array.Empty<object>());
				return 0U;
			}
			uint num;
			if (this.assemblyInfos.TryGetRid(asm, out num))
			{
				return num;
			}
			AssemblyAttributes assemblyAttributes = asm.Attributes;
			if (publicKey != null)
			{
				assemblyAttributes |= AssemblyAttributes.PublicKey;
			}
			else
			{
				publicKey = PublicKeyBase.GetRawData(asm.PublicKeyOrToken);
			}
			Version version = Utils.CreateVersionWithNoUndefinedValues(asm.Version);
			RawAssemblyRow row = new RawAssemblyRow((uint)asm.HashAlgorithm, (ushort)version.Major, (ushort)version.Minor, (ushort)version.Build, (ushort)version.Revision, (uint)assemblyAttributes, this.blobHeap.Add(publicKey), this.stringsHeap.Add(asm.Name), this.stringsHeap.Add(asm.Culture));
			num = this.tablesHeap.AssemblyTable.Add(row);
			this.assemblyInfos.Add(asm, num);
			this.AddDeclSecurities(new MDToken(Table.Assembly, num), asm.DeclSecurities);
			this.AddCustomAttributes(Table.Assembly, num, asm);
			this.AddCustomDebugInformationList(Table.Assembly, num, asm);
			return num;
		}

		// Token: 0x06001546 RID: 5446 RVA: 0x0003CD9C File Offset: 0x0003AF9C
		protected void AddGenericParams(MDToken token, IList<GenericParam> gps)
		{
			if (gps == null)
			{
				return;
			}
			int count = gps.Count;
			for (int i = 0; i < count; i++)
			{
				this.AddGenericParam(token, gps[i]);
			}
		}

		// Token: 0x06001547 RID: 5447 RVA: 0x0003CDD0 File Offset: 0x0003AFD0
		protected void AddGenericParam(MDToken owner, GenericParam gp)
		{
			if (gp == null)
			{
				this.Error("GenericParam is null", Array.Empty<object>());
				return;
			}
			uint owner2;
			if (!CodedToken.TypeOrMethodDef.Encode(owner, out owner2))
			{
				this.Error("Can't encode TypeOrMethodDef token {0:X8}", new object[]
				{
					owner.Raw
				});
				owner2 = 0U;
			}
			RawGenericParamRow row = new RawGenericParamRow(gp.Number, (ushort)gp.Flags, owner2, this.stringsHeap.Add(gp.Name), (gp.Kind == null) ? 0U : this.AddTypeDefOrRef(gp.Kind));
			this.genericParamInfos.Add(gp, row);
		}

		// Token: 0x06001548 RID: 5448 RVA: 0x0003CE6C File Offset: 0x0003B06C
		private void AddGenericParamConstraints(IList<GenericParam> gps)
		{
			if (gps == null)
			{
				return;
			}
			int count = gps.Count;
			for (int i = 0; i < count; i++)
			{
				GenericParam genericParam = gps[i];
				if (genericParam != null)
				{
					uint gpRid = this.genericParamInfos.Rid(genericParam);
					this.AddGenericParamConstraints(gpRid, genericParam.GenericParamConstraints);
				}
			}
		}

		// Token: 0x06001549 RID: 5449 RVA: 0x0003CEB8 File Offset: 0x0003B0B8
		protected void AddGenericParamConstraints(uint gpRid, IList<GenericParamConstraint> constraints)
		{
			if (constraints == null)
			{
				return;
			}
			int count = constraints.Count;
			for (int i = 0; i < count; i++)
			{
				this.AddGenericParamConstraint(gpRid, constraints[i]);
			}
		}

		// Token: 0x0600154A RID: 5450 RVA: 0x0003CEEC File Offset: 0x0003B0EC
		protected void AddGenericParamConstraint(uint gpRid, GenericParamConstraint gpc)
		{
			if (gpc == null)
			{
				this.Error("GenericParamConstraint is null", Array.Empty<object>());
				return;
			}
			RawGenericParamConstraintRow row = new RawGenericParamConstraintRow(gpRid, this.AddTypeDefOrRef(gpc.Constraint));
			this.genericParamConstraintInfos.Add(gpc, row);
		}

		// Token: 0x0600154B RID: 5451 RVA: 0x0003CF30 File Offset: 0x0003B130
		protected void AddInterfaceImpls(uint typeDefRid, IList<InterfaceImpl> ifaces)
		{
			int count = ifaces.Count;
			for (int i = 0; i < count; i++)
			{
				InterfaceImpl interfaceImpl = ifaces[i];
				if (interfaceImpl != null)
				{
					RawInterfaceImplRow row = new RawInterfaceImplRow(typeDefRid, this.AddTypeDefOrRef(interfaceImpl.Interface));
					this.interfaceImplInfos.Add(interfaceImpl, row);
				}
			}
		}

		// Token: 0x0600154C RID: 5452 RVA: 0x0003CF7C File Offset: 0x0003B17C
		protected void AddFieldLayout(FieldDef field)
		{
			if (field == null || field.FieldOffset == null)
			{
				return;
			}
			uint rid = this.GetRid(field);
			RawFieldLayoutRow row = new RawFieldLayoutRow(field.FieldOffset.Value, rid);
			this.fieldLayoutInfos.Add(field, row);
		}

		// Token: 0x0600154D RID: 5453 RVA: 0x0003CFC8 File Offset: 0x0003B1C8
		protected void AddFieldMarshal(MDToken parent, IHasFieldMarshal hfm)
		{
			if (hfm == null || hfm.MarshalType == null)
			{
				return;
			}
			MarshalType marshalType = hfm.MarshalType;
			uint parent2;
			if (!CodedToken.HasFieldMarshal.Encode(parent, out parent2))
			{
				this.Error("Can't encode HasFieldMarshal token {0:X8}", new object[]
				{
					parent.Raw
				});
				parent2 = 0U;
			}
			RawFieldMarshalRow row = new RawFieldMarshalRow(parent2, this.blobHeap.Add(MarshalBlobWriter.Write(this.module, marshalType, this, this.OptimizeCustomAttributeSerializedTypeNames)));
			this.fieldMarshalInfos.Add(hfm, row);
		}

		// Token: 0x0600154E RID: 5454 RVA: 0x0003D04C File Offset: 0x0003B24C
		protected void AddFieldRVA(FieldDef field)
		{
			if (this.NoFieldData)
			{
				return;
			}
			if (field.RVA != (RVA)0U && this.KeepFieldRVA)
			{
				uint rid = this.GetRid(field);
				RawFieldRVARow row = new RawFieldRVARow((uint)field.RVA, rid);
				this.fieldRVAInfos.Add(field, row);
				return;
			}
			if (field == null || field.InitialValue == null)
			{
				return;
			}
			byte[] initialValue = field.InitialValue;
			if (!Metadata.VerifyFieldSize(field, initialValue.Length))
			{
				this.Error("Field {0} ({1:X8}) initial value size != size of field type", new object[]
				{
					field,
					field.MDToken.Raw
				});
			}
			uint rid2 = this.GetRid(field);
			ByteArrayChunk value = this.constants.Add(new ByteArrayChunk(initialValue), 8U);
			this.fieldToInitialValue[field] = value;
			RawFieldRVARow row2 = new RawFieldRVARow(0U, rid2);
			this.fieldRVAInfos.Add(field, row2);
		}

		// Token: 0x0600154F RID: 5455 RVA: 0x0003D121 File Offset: 0x0003B321
		private static bool VerifyFieldSize(FieldDef field, int size)
		{
			return field != null && field.FieldSig != null && (ulong)field.GetFieldSize() == (ulong)((long)size);
		}

		// Token: 0x06001550 RID: 5456 RVA: 0x0003D140 File Offset: 0x0003B340
		protected void AddImplMap(MDToken parent, IMemberForwarded mf)
		{
			if (mf == null || mf.ImplMap == null)
			{
				return;
			}
			ImplMap implMap = mf.ImplMap;
			uint memberForwarded;
			if (!CodedToken.MemberForwarded.Encode(parent, out memberForwarded))
			{
				this.Error("Can't encode MemberForwarded token {0:X8}", new object[]
				{
					parent.Raw
				});
				memberForwarded = 0U;
			}
			RawImplMapRow row = new RawImplMapRow((ushort)implMap.Attributes, memberForwarded, this.stringsHeap.Add(implMap.Name), this.AddModuleRef(implMap.Module));
			this.implMapInfos.Add(mf, row);
		}

		// Token: 0x06001551 RID: 5457 RVA: 0x0003D1CC File Offset: 0x0003B3CC
		protected void AddConstant(MDToken parent, IHasConstant hc)
		{
			if (hc == null || hc.Constant == null)
			{
				return;
			}
			Constant constant = hc.Constant;
			uint parent2;
			if (!CodedToken.HasConstant.Encode(parent, out parent2))
			{
				this.Error("Can't encode HasConstant token {0:X8}", new object[]
				{
					parent.Raw
				});
				parent2 = 0U;
			}
			RawConstantRow row = new RawConstantRow((byte)constant.Type, 0, parent2, this.blobHeap.Add(this.GetConstantValueAsByteArray(constant.Type, constant.Value)));
			this.hasConstantInfos.Add(hc, row);
		}

		// Token: 0x06001552 RID: 5458 RVA: 0x0003D258 File Offset: 0x0003B458
		private byte[] GetConstantValueAsByteArray(ElementType etype, object o)
		{
			if (o != null)
			{
				TypeCode typeCode = Type.GetTypeCode(o.GetType());
				switch (typeCode)
				{
				case TypeCode.Boolean:
					this.VerifyConstantType(etype, ElementType.Boolean);
					return BitConverter.GetBytes((bool)o);
				case TypeCode.Char:
					this.VerifyConstantType(etype, ElementType.Char);
					return BitConverter.GetBytes((char)o);
				case TypeCode.SByte:
					this.VerifyConstantType(etype, ElementType.I1);
					return new byte[]
					{
						(byte)((sbyte)o)
					};
				case TypeCode.Byte:
					this.VerifyConstantType(etype, ElementType.U1);
					return new byte[]
					{
						(byte)o
					};
				case TypeCode.Int16:
					this.VerifyConstantType(etype, ElementType.I2);
					return BitConverter.GetBytes((short)o);
				case TypeCode.UInt16:
					this.VerifyConstantType(etype, ElementType.U2);
					return BitConverter.GetBytes((ushort)o);
				case TypeCode.Int32:
					this.VerifyConstantType(etype, ElementType.I4);
					return BitConverter.GetBytes((int)o);
				case TypeCode.UInt32:
					this.VerifyConstantType(etype, ElementType.U4);
					return BitConverter.GetBytes((uint)o);
				case TypeCode.Int64:
					this.VerifyConstantType(etype, ElementType.I8);
					return BitConverter.GetBytes((long)o);
				case TypeCode.UInt64:
					this.VerifyConstantType(etype, ElementType.U8);
					return BitConverter.GetBytes((ulong)o);
				case TypeCode.Single:
					this.VerifyConstantType(etype, ElementType.R4);
					return BitConverter.GetBytes((float)o);
				case TypeCode.Double:
					this.VerifyConstantType(etype, ElementType.R8);
					return BitConverter.GetBytes((double)o);
				case TypeCode.String:
					this.VerifyConstantType(etype, ElementType.String);
					return Encoding.Unicode.GetBytes((string)o);
				}
				this.Error("Invalid constant type: {0}", new object[]
				{
					typeCode
				});
				return Metadata.constantDefaultByteArray;
			}
			if (etype == ElementType.Class)
			{
				return Metadata.constantClassByteArray;
			}
			this.Error("Constant is null", Array.Empty<object>());
			return Metadata.constantDefaultByteArray;
		}

		// Token: 0x06001553 RID: 5459 RVA: 0x0003D419 File Offset: 0x0003B619
		private void VerifyConstantType(ElementType realType, ElementType expectedType)
		{
			if (realType != expectedType)
			{
				this.Error("Constant value's type is the wrong type: {0} != {1}", new object[]
				{
					realType,
					expectedType
				});
			}
		}

		// Token: 0x06001554 RID: 5460 RVA: 0x0003D444 File Offset: 0x0003B644
		protected void AddDeclSecurities(MDToken parent, IList<DeclSecurity> declSecurities)
		{
			if (declSecurities == null)
			{
				return;
			}
			uint parent2;
			if (!CodedToken.HasDeclSecurity.Encode(parent, out parent2))
			{
				this.Error("Can't encode HasDeclSecurity token {0:X8}", new object[]
				{
					parent.Raw
				});
				parent2 = 0U;
			}
			DataWriterContext context = this.AllocBinaryWriterContext();
			int count = declSecurities.Count;
			for (int i = 0; i < count; i++)
			{
				DeclSecurity declSecurity = declSecurities[i];
				if (declSecurity != null)
				{
					RawDeclSecurityRow row = new RawDeclSecurityRow((short)declSecurity.Action, parent2, this.blobHeap.Add(DeclSecurityWriter.Write(this.module, declSecurity.SecurityAttributes, this, this.OptimizeCustomAttributeSerializedTypeNames, context)));
					this.declSecurityInfos.Add(declSecurity, row);
				}
			}
			this.Free(ref context);
		}

		// Token: 0x06001555 RID: 5461 RVA: 0x0003D4F8 File Offset: 0x0003B6F8
		protected void AddMethodSemantics(EventDef evt)
		{
			if (evt == null)
			{
				this.Error("Event is null", Array.Empty<object>());
				return;
			}
			uint rid = this.GetRid(evt);
			if (rid == 0U)
			{
				return;
			}
			MDToken owner = new MDToken(Table.Event, rid);
			this.AddMethodSemantics(owner, evt.AddMethod, MethodSemanticsAttributes.AddOn);
			this.AddMethodSemantics(owner, evt.RemoveMethod, MethodSemanticsAttributes.RemoveOn);
			this.AddMethodSemantics(owner, evt.InvokeMethod, MethodSemanticsAttributes.Fire);
			this.AddMethodSemantics(owner, evt.OtherMethods, MethodSemanticsAttributes.Other);
		}

		// Token: 0x06001556 RID: 5462 RVA: 0x0003D56C File Offset: 0x0003B76C
		protected void AddMethodSemantics(PropertyDef prop)
		{
			if (prop == null)
			{
				this.Error("Property is null", Array.Empty<object>());
				return;
			}
			uint rid = this.GetRid(prop);
			if (rid == 0U)
			{
				return;
			}
			MDToken owner = new MDToken(Table.Property, rid);
			this.AddMethodSemantics(owner, prop.GetMethods, MethodSemanticsAttributes.Getter);
			this.AddMethodSemantics(owner, prop.SetMethods, MethodSemanticsAttributes.Setter);
			this.AddMethodSemantics(owner, prop.OtherMethods, MethodSemanticsAttributes.Other);
		}

		// Token: 0x06001557 RID: 5463 RVA: 0x0003D5D0 File Offset: 0x0003B7D0
		private void AddMethodSemantics(MDToken owner, IList<MethodDef> methods, MethodSemanticsAttributes attrs)
		{
			if (methods == null)
			{
				return;
			}
			int count = methods.Count;
			for (int i = 0; i < count; i++)
			{
				this.AddMethodSemantics(owner, methods[i], attrs);
			}
		}

		// Token: 0x06001558 RID: 5464 RVA: 0x0003D604 File Offset: 0x0003B804
		private void AddMethodSemantics(MDToken owner, MethodDef method, MethodSemanticsAttributes flags)
		{
			if (method == null)
			{
				return;
			}
			uint rid = this.GetRid(method);
			if (rid == 0U)
			{
				return;
			}
			uint association;
			if (!CodedToken.HasSemantic.Encode(owner, out association))
			{
				this.Error("Can't encode HasSemantic token {0:X8}", new object[]
				{
					owner.Raw
				});
				association = 0U;
			}
			RawMethodSemanticsRow row = new RawMethodSemanticsRow((ushort)flags, rid, association);
			this.methodSemanticsInfos.Add(method, row);
		}

		// Token: 0x06001559 RID: 5465 RVA: 0x0003D66C File Offset: 0x0003B86C
		private void AddMethodImpls(MethodDef method, IList<MethodOverride> overrides)
		{
			if (overrides == null)
			{
				return;
			}
			if (method.DeclaringType == null)
			{
				this.Error("Method declaring type is null. Method {0} ({1:X8})", new object[]
				{
					method,
					method.MDToken.Raw
				});
				return;
			}
			if (overrides.Count != 0)
			{
				uint rid = this.GetRid(method.DeclaringType);
				int count = overrides.Count;
				for (int i = 0; i < count; i++)
				{
					MethodOverride methodOverride = overrides[i];
					RawMethodImplRow row = new RawMethodImplRow(rid, this.AddMethodDefOrRef(methodOverride.MethodBody), this.AddMethodDefOrRef(methodOverride.MethodDeclaration));
					this.methodImplInfos.Add(method, row);
				}
			}
		}

		// Token: 0x0600155A RID: 5466 RVA: 0x0003D714 File Offset: 0x0003B914
		protected void AddClassLayout(TypeDef type)
		{
			if (type == null || type.ClassLayout == null)
			{
				return;
			}
			uint rid = this.GetRid(type);
			ClassLayout classLayout = type.ClassLayout;
			RawClassLayoutRow row = new RawClassLayoutRow(classLayout.PackingSize, classLayout.ClassSize, rid);
			this.classLayoutInfos.Add(type, row);
		}

		// Token: 0x0600155B RID: 5467 RVA: 0x0003D760 File Offset: 0x0003B960
		private void AddResources(IList<Resource> resources)
		{
			if (this.NoDotNetResources)
			{
				return;
			}
			if (resources == null)
			{
				return;
			}
			int count = resources.Count;
			for (int i = 0; i < count; i++)
			{
				this.AddResource(resources[i]);
			}
		}

		// Token: 0x0600155C RID: 5468 RVA: 0x0003D79C File Offset: 0x0003B99C
		private void AddResource(Resource resource)
		{
			EmbeddedResource embeddedResource = resource as EmbeddedResource;
			if (embeddedResource != null)
			{
				this.AddEmbeddedResource(embeddedResource);
				return;
			}
			AssemblyLinkedResource assemblyLinkedResource = resource as AssemblyLinkedResource;
			if (assemblyLinkedResource != null)
			{
				this.AddAssemblyLinkedResource(assemblyLinkedResource);
				return;
			}
			LinkedResource linkedResource = resource as LinkedResource;
			if (linkedResource != null)
			{
				this.AddLinkedResource(linkedResource);
				return;
			}
			if (resource == null)
			{
				this.Error("Resource is null", Array.Empty<object>());
				return;
			}
			this.Error("Invalid resource type: {0}", new object[]
			{
				resource.GetType()
			});
		}

		// Token: 0x0600155D RID: 5469 RVA: 0x0003D810 File Offset: 0x0003BA10
		private uint AddEmbeddedResource(EmbeddedResource er)
		{
			if (er == null)
			{
				this.Error("EmbeddedResource is null", Array.Empty<object>());
				return 0U;
			}
			uint num;
			if (this.manifestResourceInfos.TryGetRid(er, out num))
			{
				return num;
			}
			RawManifestResourceRow row = new RawManifestResourceRow(this.netResources.NextOffset, (uint)er.Attributes, this.stringsHeap.Add(er.Name), 0U);
			num = this.tablesHeap.ManifestResourceTable.Add(row);
			this.manifestResourceInfos.Add(er, num);
			this.embeddedResourceToByteArray[er] = this.netResources.Add(er.CreateReader());
			return num;
		}

		// Token: 0x0600155E RID: 5470 RVA: 0x0003D8AC File Offset: 0x0003BAAC
		private uint AddAssemblyLinkedResource(AssemblyLinkedResource alr)
		{
			if (alr == null)
			{
				this.Error("AssemblyLinkedResource is null", Array.Empty<object>());
				return 0U;
			}
			uint num;
			if (this.manifestResourceInfos.TryGetRid(alr, out num))
			{
				return num;
			}
			RawManifestResourceRow row = new RawManifestResourceRow(0U, (uint)alr.Attributes, this.stringsHeap.Add(alr.Name), this.AddImplementation(alr.Assembly));
			num = this.tablesHeap.ManifestResourceTable.Add(row);
			this.manifestResourceInfos.Add(alr, num);
			return num;
		}

		// Token: 0x0600155F RID: 5471 RVA: 0x0003D92C File Offset: 0x0003BB2C
		private uint AddLinkedResource(LinkedResource lr)
		{
			if (lr == null)
			{
				this.Error("LinkedResource is null", Array.Empty<object>());
				return 0U;
			}
			uint num;
			if (this.manifestResourceInfos.TryGetRid(lr, out num))
			{
				return num;
			}
			RawManifestResourceRow row = new RawManifestResourceRow(0U, (uint)lr.Attributes, this.stringsHeap.Add(lr.Name), this.AddImplementation(lr.File));
			num = this.tablesHeap.ManifestResourceTable.Add(row);
			this.manifestResourceInfos.Add(lr, num);
			return num;
		}

		// Token: 0x06001560 RID: 5472 RVA: 0x0003D9AC File Offset: 0x0003BBAC
		protected uint AddFile(FileDef file)
		{
			if (file == null)
			{
				this.Error("FileDef is null", Array.Empty<object>());
				return 0U;
			}
			uint num;
			if (this.fileDefInfos.TryGetRid(file, out num))
			{
				return num;
			}
			RawFileRow row = new RawFileRow((uint)file.Flags, this.stringsHeap.Add(file.Name), this.blobHeap.Add(file.HashValue));
			num = this.tablesHeap.FileTable.Add(row);
			this.fileDefInfos.Add(file, num);
			this.AddCustomAttributes(Table.File, num, file);
			this.AddCustomDebugInformationList(Table.File, num, file);
			return num;
		}

		// Token: 0x06001561 RID: 5473 RVA: 0x0003DA44 File Offset: 0x0003BC44
		protected uint AddExportedType(ExportedType et)
		{
			if (et == null)
			{
				this.Error("ExportedType is null", Array.Empty<object>());
				return 0U;
			}
			uint num;
			if (this.exportedTypeInfos.TryGetRid(et, out num))
			{
				return num;
			}
			this.exportedTypeInfos.Add(et, 0U);
			RawExportedTypeRow row = new RawExportedTypeRow((uint)et.Attributes, et.TypeDefId, this.stringsHeap.Add(et.TypeName), this.stringsHeap.Add(et.TypeNamespace), this.AddImplementation(et.Implementation));
			num = this.tablesHeap.ExportedTypeTable.Add(row);
			this.exportedTypeInfos.SetRid(et, num);
			this.AddCustomAttributes(Table.ExportedType, num, et);
			this.AddCustomDebugInformationList(Table.ExportedType, num, et);
			return num;
		}

		// Token: 0x06001562 RID: 5474 RVA: 0x0003DAFC File Offset: 0x0003BCFC
		protected uint GetSignature(TypeSig ts, byte[] extraData)
		{
			byte[] data;
			if (ts == null)
			{
				this.Error("TypeSig is null", Array.Empty<object>());
				data = null;
			}
			else
			{
				DataWriterContext context = this.AllocBinaryWriterContext();
				data = SignatureWriter.Write(this, ts, context);
				this.Free(ref context);
			}
			this.AppendExtraData(ref data, extraData);
			return this.blobHeap.Add(data);
		}

		// Token: 0x06001563 RID: 5475 RVA: 0x0003DB50 File Offset: 0x0003BD50
		protected uint GetSignature(CallingConventionSig sig)
		{
			if (sig == null)
			{
				this.Error("CallingConventionSig is null", Array.Empty<object>());
				return 0U;
			}
			DataWriterContext context = this.AllocBinaryWriterContext();
			byte[] data = SignatureWriter.Write(this, sig, context);
			this.Free(ref context);
			this.AppendExtraData(ref data, sig.ExtraData);
			return this.blobHeap.Add(data);
		}

		// Token: 0x06001564 RID: 5476 RVA: 0x0003DBA4 File Offset: 0x0003BDA4
		private void AppendExtraData(ref byte[] blob, byte[] extraData)
		{
			if (this.PreserveExtraSignatureData && extraData != null && extraData.Length != 0)
			{
				int num = (blob == null) ? 0 : blob.Length;
				Array.Resize<byte>(ref blob, num + extraData.Length);
				Array.Copy(extraData, 0, blob, num, extraData.Length);
			}
		}

		// Token: 0x06001565 RID: 5477 RVA: 0x0003DBE4 File Offset: 0x0003BDE4
		protected void AddCustomAttributes(Table table, uint rid, IHasCustomAttribute hca)
		{
			this.AddCustomAttributes(table, rid, hca.CustomAttributes);
		}

		// Token: 0x06001566 RID: 5478 RVA: 0x0003DBF4 File Offset: 0x0003BDF4
		private void AddCustomAttributes(Table table, uint rid, CustomAttributeCollection caList)
		{
			MDToken token = new MDToken(table, rid);
			int count = caList.Count;
			for (int i = 0; i < count; i++)
			{
				this.AddCustomAttribute(token, caList[i]);
			}
		}

		// Token: 0x06001567 RID: 5479 RVA: 0x0003DC2C File Offset: 0x0003BE2C
		private void AddCustomAttribute(MDToken token, CustomAttribute ca)
		{
			if (ca == null)
			{
				this.Error("Custom attribute is null", Array.Empty<object>());
				return;
			}
			uint parent;
			if (!CodedToken.HasCustomAttribute.Encode(token, out parent))
			{
				this.Error("Can't encode HasCustomAttribute token {0:X8}", new object[]
				{
					token.Raw
				});
				parent = 0U;
			}
			DataWriterContext context = this.AllocBinaryWriterContext();
			byte[] data = CustomAttributeWriter.Write(this, ca, context);
			this.Free(ref context);
			RawCustomAttributeRow row = new RawCustomAttributeRow(parent, this.AddCustomAttributeType(ca.Constructor), this.blobHeap.Add(data));
			this.customAttributeInfos.Add(ca, row);
		}

		// Token: 0x06001568 RID: 5480 RVA: 0x0003DCC4 File Offset: 0x0003BEC4
		private void AddCustomDebugInformationList(MethodDef method, uint rid, uint localVarSigToken)
		{
			if (this.debugMetadata == null)
			{
				return;
			}
			SerializerMethodContext serializerMethodContext = this.AllocSerializerMethodContext();
			serializerMethodContext.SetBody(method);
			if (method.CustomDebugInfos.Count != 0)
			{
				this.AddCustomDebugInformationCore(serializerMethodContext, Table.Method, rid, method.CustomDebugInfos);
			}
			this.AddMethodDebugInformation(method, rid, localVarSigToken);
			this.Free(ref serializerMethodContext);
		}

		// Token: 0x06001569 RID: 5481 RVA: 0x0003DD18 File Offset: 0x0003BF18
		private void AddMethodDebugInformation(MethodDef method, uint rid, uint localVarSigToken)
		{
			CilBody body = method.Body;
			if (body == null)
			{
				return;
			}
			PdbDocument pdbDocument;
			PdbDocument pdbDocument2;
			bool flag;
			Metadata.GetSingleDocument(body, out pdbDocument, out pdbDocument2, out flag);
			if (flag)
			{
				return;
			}
			DataWriterContext dataWriterContext = this.AllocBinaryWriterContext();
			MemoryStream outStream = dataWriterContext.OutStream;
			DataWriter writer = dataWriterContext.Writer;
			outStream.SetLength(0L);
			outStream.Position = 0L;
			writer.WriteCompressedUInt32(localVarSigToken);
			if (pdbDocument == null)
			{
				writer.WriteCompressedUInt32(this.VerifyGetRid(pdbDocument2));
			}
			IList<Instruction> instructions = body.Instructions;
			PdbDocument pdbDocument3 = pdbDocument2;
			uint num = uint.MaxValue;
			int num2 = -1;
			int num3 = 0;
			uint num4 = 0U;
			int i = 0;
			while (i < instructions.Count)
			{
				Instruction instruction = instructions[i];
				SequencePoint sequencePoint = instruction.SequencePoint;
				if (sequencePoint != null)
				{
					if (sequencePoint.Document == null)
					{
						this.Error("PDB document is null", Array.Empty<object>());
						return;
					}
					if (pdbDocument3 != sequencePoint.Document)
					{
						pdbDocument3 = sequencePoint.Document;
						writer.WriteCompressedUInt32(0U);
						writer.WriteCompressedUInt32(this.VerifyGetRid(pdbDocument3));
					}
					if (num == 4294967295U)
					{
						writer.WriteCompressedUInt32(num4);
					}
					else
					{
						writer.WriteCompressedUInt32(num4 - num);
					}
					num = num4;
					if (sequencePoint.StartLine == 16707566 && sequencePoint.EndLine == 16707566)
					{
						writer.WriteCompressedUInt32(0U);
						writer.WriteCompressedUInt32(0U);
					}
					else
					{
						uint num5 = (uint)(sequencePoint.EndLine - sequencePoint.StartLine);
						int value = sequencePoint.EndColumn - sequencePoint.StartColumn;
						writer.WriteCompressedUInt32(num5);
						if (num5 == 0U)
						{
							writer.WriteCompressedUInt32((uint)value);
						}
						else
						{
							writer.WriteCompressedInt32(value);
						}
						if (num2 < 0)
						{
							writer.WriteCompressedUInt32((uint)sequencePoint.StartLine);
							writer.WriteCompressedUInt32((uint)sequencePoint.StartColumn);
						}
						else
						{
							writer.WriteCompressedInt32(sequencePoint.StartLine - num2);
							writer.WriteCompressedInt32(sequencePoint.StartColumn - num3);
						}
						num2 = sequencePoint.StartLine;
						num3 = sequencePoint.StartColumn;
					}
				}
				i++;
				num4 += (uint)instruction.GetSize();
			}
			byte[] data = outStream.ToArray();
			RawMethodDebugInformationRow value2 = new RawMethodDebugInformationRow((pdbDocument == null) ? 0U : this.AddPdbDocument(pdbDocument), this.debugMetadata.blobHeap.Add(data));
			this.debugMetadata.tablesHeap.MethodDebugInformationTable[rid] = value2;
			this.debugMetadata.methodDebugInformationInfosUsed = true;
			this.Free(ref dataWriterContext);
		}

		// Token: 0x0600156A RID: 5482 RVA: 0x0003DF70 File Offset: 0x0003C170
		private uint VerifyGetRid(PdbDocument doc)
		{
			uint result;
			if (!this.debugMetadata.pdbDocumentInfos.TryGetRid(doc, out result))
			{
				this.Error("PDB document has been removed", Array.Empty<object>());
				return 0U;
			}
			return result;
		}

		// Token: 0x0600156B RID: 5483 RVA: 0x0003DFA8 File Offset: 0x0003C1A8
		private static void GetSingleDocument(CilBody body, out PdbDocument singleDoc, out PdbDocument firstDoc, out bool hasNoSeqPoints)
		{
			IList<Instruction> instructions = body.Instructions;
			int num = 0;
			singleDoc = null;
			firstDoc = null;
			for (int i = 0; i < instructions.Count; i++)
			{
				SequencePoint sequencePoint = instructions[i].SequencePoint;
				if (sequencePoint != null)
				{
					PdbDocument document = sequencePoint.Document;
					if (document != null)
					{
						if (firstDoc == null)
						{
							firstDoc = document;
						}
						if (singleDoc != document)
						{
							singleDoc = document;
							num++;
							if (num > 1)
							{
								break;
							}
						}
					}
				}
			}
			hasNoSeqPoints = (num == 0);
			if (num != 1)
			{
				singleDoc = null;
			}
		}

		// Token: 0x0600156C RID: 5484 RVA: 0x0003E018 File Offset: 0x0003C218
		protected void AddCustomDebugInformationList(Table table, uint rid, IHasCustomDebugInformation hcdi)
		{
			if (this.debugMetadata == null)
			{
				return;
			}
			if (hcdi.CustomDebugInfos.Count == 0)
			{
				return;
			}
			SerializerMethodContext serializerMethodContext = this.AllocSerializerMethodContext();
			serializerMethodContext.SetBody(null);
			this.AddCustomDebugInformationCore(serializerMethodContext, table, rid, hcdi.CustomDebugInfos);
			this.Free(ref serializerMethodContext);
		}

		// Token: 0x0600156D RID: 5485 RVA: 0x0003E064 File Offset: 0x0003C264
		private void AddCustomDebugInformationList(Table table, uint rid, IList<PdbCustomDebugInfo> cdis)
		{
			if (this.debugMetadata == null)
			{
				return;
			}
			if (cdis.Count == 0)
			{
				return;
			}
			SerializerMethodContext serializerMethodContext = this.AllocSerializerMethodContext();
			serializerMethodContext.SetBody(null);
			this.AddCustomDebugInformationCore(serializerMethodContext, table, rid, cdis);
			this.Free(ref serializerMethodContext);
		}

		// Token: 0x0600156E RID: 5486 RVA: 0x0003E0A4 File Offset: 0x0003C2A4
		private void AddCustomDebugInformationCore(SerializerMethodContext serializerMethodContext, Table table, uint rid, IList<PdbCustomDebugInfo> cdis)
		{
			MDToken token = new MDToken(table, rid);
			uint encodedToken;
			if (!CodedToken.HasCustomDebugInformation.Encode(token, out encodedToken))
			{
				this.Error("Couldn't encode HasCustomDebugInformation token {0:X8}", new object[]
				{
					token.Raw
				});
				return;
			}
			for (int i = 0; i < cdis.Count; i++)
			{
				PdbCustomDebugInfo pdbCustomDebugInfo = cdis[i];
				if (pdbCustomDebugInfo == null)
				{
					this.Error("Custom debug info is null", Array.Empty<object>());
				}
				else
				{
					this.AddCustomDebugInformation(serializerMethodContext, token.Raw, encodedToken, pdbCustomDebugInfo);
				}
			}
		}

		// Token: 0x0600156F RID: 5487 RVA: 0x0003E12C File Offset: 0x0003C32C
		private void AddCustomDebugInformation(SerializerMethodContext serializerMethodContext, uint token, uint encodedToken, PdbCustomDebugInfo cdi)
		{
			PdbCustomDebugInfoKind kind = cdi.Kind;
			switch (kind)
			{
			case PdbCustomDebugInfoKind.Unknown:
			case PdbCustomDebugInfoKind.TupleElementNames_PortablePdb:
			case PdbCustomDebugInfoKind.DefaultNamespace:
			case PdbCustomDebugInfoKind.DynamicLocalVariables:
			case PdbCustomDebugInfoKind.EmbeddedSource:
			case PdbCustomDebugInfoKind.SourceLink:
				goto IL_85;
			case PdbCustomDebugInfoKind.SourceServer:
				break;
			case PdbCustomDebugInfoKind.AsyncMethod:
				this.AddCustomDebugInformationCore(serializerMethodContext, encodedToken, cdi, CustomDebugInfoGuids.AsyncMethodSteppingInformationBlob);
				this.AddStateMachineMethod(cdi, token, ((PdbAsyncMethodCustomDebugInfo)cdi).KickoffMethod);
				return;
			case PdbCustomDebugInfoKind.IteratorMethod:
				this.AddStateMachineMethod(cdi, token, ((PdbIteratorMethodCustomDebugInfo)cdi).KickoffMethod);
				return;
			default:
				switch (kind)
				{
				case PdbCustomDebugInfoKind.UsingGroups:
				case PdbCustomDebugInfoKind.ForwardMethodInfo:
				case PdbCustomDebugInfoKind.ForwardModuleInfo:
				case PdbCustomDebugInfoKind.StateMachineTypeName:
				case PdbCustomDebugInfoKind.DynamicLocals:
				case PdbCustomDebugInfoKind.TupleElementNames:
					break;
				case PdbCustomDebugInfoKind.StateMachineHoistedLocalScopes:
				case PdbCustomDebugInfoKind.EditAndContinueLocalSlotMap:
				case PdbCustomDebugInfoKind.EditAndContinueLambdaMap:
					goto IL_85;
				default:
					this.Error("Unknown custom debug info {0}", new object[]
					{
						cdi.Kind.ToString()
					});
					return;
				}
				break;
			}
			this.Error("Unsupported custom debug info {0}", new object[]
			{
				cdi.Kind
			});
			return;
			IL_85:
			this.AddCustomDebugInformationCore(serializerMethodContext, encodedToken, cdi, cdi.Guid);
		}

		// Token: 0x06001570 RID: 5488 RVA: 0x0003E234 File Offset: 0x0003C434
		private void AddStateMachineMethod(PdbCustomDebugInfo cdi, uint moveNextMethodToken, MethodDef kickoffMethod)
		{
			if (kickoffMethod == null)
			{
				this.Error("KickoffMethod is null", Array.Empty<object>());
				return;
			}
			RawStateMachineMethodRow row = new RawStateMachineMethodRow(new MDToken(moveNextMethodToken).Rid, this.GetRid(kickoffMethod));
			this.debugMetadata.stateMachineMethodInfos.Add(cdi, row);
		}

		// Token: 0x06001571 RID: 5489 RVA: 0x0003E284 File Offset: 0x0003C484
		private void AddCustomDebugInformationCore(SerializerMethodContext serializerMethodContext, uint encodedToken, PdbCustomDebugInfo cdi, Guid cdiGuid)
		{
			DataWriterContext context = this.AllocBinaryWriterContext();
			byte[] data = PortablePdbCustomDebugInfoWriter.Write(this, serializerMethodContext, this, cdi, context);
			this.Free(ref context);
			RawCustomDebugInformationRow row = new RawCustomDebugInformationRow(encodedToken, this.debugMetadata.guidHeap.Add(new Guid?(cdiGuid)), this.debugMetadata.blobHeap.Add(data));
			this.debugMetadata.customDebugInfos.Add(cdi, row);
		}

		// Token: 0x06001572 RID: 5490 RVA: 0x0003E2F0 File Offset: 0x0003C4F0
		private void InitializeMethodDebugInformation()
		{
			if (this.debugMetadata == null)
			{
				return;
			}
			int numberOfMethods = this.NumberOfMethods;
			for (int i = 0; i < numberOfMethods; i++)
			{
				this.debugMetadata.tablesHeap.MethodDebugInformationTable.Create(default(RawMethodDebugInformationRow));
			}
		}

		// Token: 0x06001573 RID: 5491 RVA: 0x0003E338 File Offset: 0x0003C538
		private void AddPdbDocuments()
		{
			if (this.debugMetadata == null)
			{
				return;
			}
			foreach (PdbDocument doc in this.module.PdbState.Documents)
			{
				this.AddPdbDocument(doc);
			}
		}

		// Token: 0x06001574 RID: 5492 RVA: 0x0003E39C File Offset: 0x0003C59C
		private uint AddPdbDocument(PdbDocument doc)
		{
			if (doc == null)
			{
				this.Error("PdbDocument is null", Array.Empty<object>());
				return 0U;
			}
			uint num;
			if (this.debugMetadata.pdbDocumentInfos.TryGetRid(doc, out num))
			{
				return num;
			}
			RawDocumentRow row = new RawDocumentRow(this.GetDocumentNameBlobOffset(doc.Url), this.debugMetadata.guidHeap.Add(new Guid?(doc.CheckSumAlgorithmId)), this.debugMetadata.blobHeap.Add(doc.CheckSum), this.debugMetadata.guidHeap.Add(new Guid?(doc.Language)));
			num = this.debugMetadata.tablesHeap.DocumentTable.Add(row);
			this.debugMetadata.pdbDocumentInfos.Add(doc, num);
			this.AddCustomDebugInformationList(Table.Document, num, doc.CustomDebugInfos);
			return num;
		}

		// Token: 0x06001575 RID: 5493 RVA: 0x0003E470 File Offset: 0x0003C670
		private uint GetDocumentNameBlobOffset(string name)
		{
			if (name == null)
			{
				this.Error("Document name is null", Array.Empty<object>());
				name = string.Empty;
			}
			DataWriterContext dataWriterContext = this.AllocBinaryWriterContext();
			MemoryStream outStream = dataWriterContext.OutStream;
			DataWriter writer = dataWriterContext.Writer;
			outStream.SetLength(0L);
			outStream.Position = 0L;
			string[] array = name.Split(Metadata.directorySeparatorCharArray);
			if (array.Length == 1)
			{
				writer.WriteByte(0);
			}
			else
			{
				writer.WriteBytes(Metadata.directorySeparatorCharUtf8);
			}
			foreach (string s in array)
			{
				uint value = this.debugMetadata.blobHeap.Add(Encoding.UTF8.GetBytes(s));
				writer.WriteCompressedUInt32(value);
			}
			uint result = this.debugMetadata.blobHeap.Add(outStream.ToArray());
			this.Free(ref dataWriterContext);
			return result;
		}

		// Token: 0x06001576 RID: 5494 RVA: 0x0003E540 File Offset: 0x0003C740
		private uint AddImportScope(PdbImportScope scope)
		{
			if (scope == null)
			{
				return 0U;
			}
			uint num;
			if (this.debugMetadata.importScopeInfos.TryGetRid(scope, out num))
			{
				if (num == 0U)
				{
					this.Error("PdbImportScope has an infinite Parent loop", Array.Empty<object>());
				}
				return num;
			}
			this.debugMetadata.importScopeInfos.Add(scope, 0U);
			DataWriterContext dataWriterContext = this.AllocBinaryWriterContext();
			MemoryStream outStream = dataWriterContext.OutStream;
			DataWriter writer = dataWriterContext.Writer;
			outStream.SetLength(0L);
			outStream.Position = 0L;
			ImportScopeBlobWriter.Write(this, this, writer, this.debugMetadata.blobHeap, scope.Imports);
			byte[] data = outStream.ToArray();
			this.Free(ref dataWriterContext);
			RawImportScopeRow row = new RawImportScopeRow(this.AddImportScope(scope.Parent), this.debugMetadata.blobHeap.Add(data));
			num = this.debugMetadata.tablesHeap.ImportScopeTable.Add(row);
			this.debugMetadata.importScopeInfos.SetRid(scope, num);
			this.AddCustomDebugInformationList(Table.ImportScope, num, scope.CustomDebugInfos);
			return num;
		}

		// Token: 0x06001577 RID: 5495 RVA: 0x0003E638 File Offset: 0x0003C838
		private void AddLocalVariable(PdbLocal local)
		{
			if (local == null)
			{
				this.Error("PDB local is null", Array.Empty<object>());
				return;
			}
			RawLocalVariableRow row = new RawLocalVariableRow((ushort)local.Attributes, (ushort)local.Index, this.debugMetadata.stringsHeap.Add(local.Name));
			uint rid = this.debugMetadata.tablesHeap.LocalVariableTable.Create(row);
			this.debugMetadata.localVariableInfos.Add(local, rid);
			this.AddCustomDebugInformationList(Table.LocalVariable, rid, local.CustomDebugInfos);
		}

		// Token: 0x06001578 RID: 5496 RVA: 0x0003E6C4 File Offset: 0x0003C8C4
		private void AddLocalConstant(PdbConstant constant)
		{
			if (constant == null)
			{
				this.Error("PDB constant is null", Array.Empty<object>());
				return;
			}
			DataWriterContext dataWriterContext = this.AllocBinaryWriterContext();
			MemoryStream outStream = dataWriterContext.OutStream;
			DataWriter writer = dataWriterContext.Writer;
			outStream.SetLength(0L);
			outStream.Position = 0L;
			LocalConstantSigBlobWriter.Write(this, this, writer, constant.Type, constant.Value);
			byte[] data = outStream.ToArray();
			this.Free(ref dataWriterContext);
			RawLocalConstantRow row = new RawLocalConstantRow(this.debugMetadata.stringsHeap.Add(constant.Name), this.debugMetadata.blobHeap.Add(data));
			uint rid = this.debugMetadata.tablesHeap.LocalConstantTable.Create(row);
			this.debugMetadata.localConstantInfos.Add(constant, rid);
			this.AddCustomDebugInformationList(Table.LocalConstant, rid, constant.CustomDebugInfos);
		}

		// Token: 0x06001579 RID: 5497 RVA: 0x0003E79C File Offset: 0x0003C99C
		internal void WritePortablePdb(Stream output, uint entryPointToken, out long pdbIdOffset)
		{
			if (this.debugMetadata == null)
			{
				throw new InvalidOperationException();
			}
			PdbHeap pdbHeap = this.debugMetadata.PdbHeap;
			pdbHeap.EntryPoint = entryPointToken;
			ulong referencedTypeSystemTables;
			this.tablesHeap.GetSystemTableRows(out referencedTypeSystemTables, pdbHeap.TypeSystemTableRows);
			this.debugMetadata.tablesHeap.SetSystemTableRows(pdbHeap.TypeSystemTableRows);
			if (!this.debugMetadata.methodDebugInformationInfosUsed)
			{
				this.debugMetadata.tablesHeap.MethodDebugInformationTable.Reset();
			}
			pdbHeap.ReferencedTypeSystemTables = referencedTypeSystemTables;
			DataWriter writer = new DataWriter(output);
			this.debugMetadata.OnBeforeSetOffset();
			this.debugMetadata.SetOffset((FileOffset)0U, (RVA)0U);
			this.debugMetadata.GetFileLength();
			this.debugMetadata.VerifyWriteTo(writer);
			pdbIdOffset = (long)((ulong)pdbHeap.PdbIdOffset);
		}

		// Token: 0x0600157A RID: 5498 RVA: 0x0003E85C File Offset: 0x0003CA5C
		uint ISignatureWriterHelper.ToEncodedToken(ITypeDefOrRef typeDefOrRef)
		{
			return this.AddTypeDefOrRef(typeDefOrRef);
		}

		// Token: 0x0600157B RID: 5499 RVA: 0x0003E865 File Offset: 0x0003CA65
		void IWriterError.Error(string message)
		{
			this.Error(message, Array.Empty<object>());
		}

		// Token: 0x0600157C RID: 5500 RVA: 0x0003E873 File Offset: 0x0003CA73
		bool IFullNameFactoryHelper.MustUseAssemblyName(IType type)
		{
			return FullNameFactory.MustUseAssemblyName(this.module, type, this.OptimizeCustomAttributeSerializedTypeNames);
		}

		// Token: 0x0600157D RID: 5501 RVA: 0x0003E887 File Offset: 0x0003CA87
		protected virtual void Initialize()
		{
		}

		// Token: 0x0600157E RID: 5502
		protected abstract TypeDef[] GetAllTypeDefs();

		// Token: 0x0600157F RID: 5503
		protected abstract void AllocateTypeDefRids();

		// Token: 0x06001580 RID: 5504
		protected abstract void AllocateMemberDefRids();

		// Token: 0x06001581 RID: 5505
		protected abstract uint AddTypeRef(TypeRef tr);

		// Token: 0x06001582 RID: 5506
		protected abstract uint AddTypeSpec(TypeSpec ts);

		// Token: 0x06001583 RID: 5507
		protected abstract uint AddMemberRef(MemberRef mr);

		// Token: 0x06001584 RID: 5508
		protected abstract uint AddStandAloneSig(StandAloneSig sas);

		// Token: 0x06001585 RID: 5509
		protected abstract uint AddMethodSpec(MethodSpec ms);

		// Token: 0x06001586 RID: 5510 RVA: 0x0003E889 File Offset: 0x0003CA89
		protected virtual void BeforeSortingCustomAttributes()
		{
		}

		// Token: 0x06001587 RID: 5511 RVA: 0x0003E88B File Offset: 0x0003CA8B
		protected virtual void EverythingInitialized()
		{
		}

		// Token: 0x06001588 RID: 5512 RVA: 0x0003E88D File Offset: 0x0003CA8D
		bool IReuseChunk.CanReuse(RVA origRva, uint origSize)
		{
			if (this.length == 0U)
			{
				throw new InvalidOperationException();
			}
			return this.length <= origSize;
		}

		// Token: 0x06001589 RID: 5513 RVA: 0x0003E8A9 File Offset: 0x0003CAA9
		internal void OnBeforeSetOffset()
		{
			this.stringsHeap.AddOptimizedStringsAndSetReadOnly();
		}

		// Token: 0x0600158A RID: 5514 RVA: 0x0003E8B8 File Offset: 0x0003CAB8
		public void SetOffset(FileOffset offset, RVA rva)
		{
			bool flag = this.offset == (FileOffset)0U;
			this.offset = offset;
			this.rva = rva;
			if (flag)
			{
				this.blobHeap.SetReadOnly();
				this.guidHeap.SetReadOnly();
				this.tablesHeap.SetReadOnly();
				this.pdbHeap.SetReadOnly();
				this.tablesHeap.BigStrings = this.stringsHeap.IsBig;
				this.tablesHeap.BigBlob = this.blobHeap.IsBig;
				this.tablesHeap.BigGuid = this.guidHeap.IsBig;
				this.metadataHeader.Heaps = this.GetHeaps();
			}
			this.metadataHeader.SetOffset(offset, rva);
			uint fileLength = this.metadataHeader.GetFileLength();
			offset += fileLength;
			rva += fileLength;
			foreach (IHeap heap in this.metadataHeader.Heaps)
			{
				offset = offset.AlignUp(4U);
				rva = rva.AlignUp(4U);
				heap.SetOffset(offset, rva);
				fileLength = heap.GetFileLength();
				offset += fileLength;
				rva += fileLength;
			}
			if (!flag && this.length != rva - this.rva)
			{
				throw new InvalidOperationException();
			}
			this.length = rva - this.rva;
			if (!this.isStandaloneDebugMetadata && flag)
			{
				this.UpdateMethodAndFieldRvas();
			}
		}

		// Token: 0x0600158B RID: 5515 RVA: 0x0003EA24 File Offset: 0x0003CC24
		internal void UpdateMethodAndFieldRvas()
		{
			this.UpdateMethodRvas();
			this.UpdateFieldRvas();
		}

		// Token: 0x0600158C RID: 5516 RVA: 0x0003EA34 File Offset: 0x0003CC34
		private IList<IHeap> GetHeaps()
		{
			List<IHeap> list = new List<IHeap>();
			if (this.isStandaloneDebugMetadata)
			{
				list.Add(this.pdbHeap);
				list.Add(this.tablesHeap);
				if (!this.stringsHeap.IsEmpty)
				{
					list.Add(this.stringsHeap);
				}
				if (!this.usHeap.IsEmpty)
				{
					list.Add(this.usHeap);
				}
				if (!this.guidHeap.IsEmpty)
				{
					list.Add(this.guidHeap);
				}
				if (!this.blobHeap.IsEmpty)
				{
					list.Add(this.blobHeap);
				}
			}
			else
			{
				list.Add(this.tablesHeap);
				if (!this.stringsHeap.IsEmpty || this.AlwaysCreateStringsHeap)
				{
					list.Add(this.stringsHeap);
				}
				if (!this.usHeap.IsEmpty || this.AlwaysCreateUSHeap)
				{
					list.Add(this.usHeap);
				}
				if (!this.guidHeap.IsEmpty || this.AlwaysCreateGuidHeap)
				{
					list.Add(this.guidHeap);
				}
				if (!this.blobHeap.IsEmpty || this.AlwaysCreateBlobHeap)
				{
					list.Add(this.blobHeap);
				}
				list.AddRange(this.options.CustomHeaps);
				this.options.RaiseMetadataHeapsAdded(new MetadataHeapsAddedEventArgs(this, list));
			}
			return list;
		}

		// Token: 0x0600158D RID: 5517 RVA: 0x0003EB8A File Offset: 0x0003CD8A
		public uint GetFileLength()
		{
			return this.length;
		}

		// Token: 0x0600158E RID: 5518 RVA: 0x0003EB92 File Offset: 0x0003CD92
		public uint GetVirtualSize()
		{
			return this.GetFileLength();
		}

		// Token: 0x0600158F RID: 5519 RVA: 0x0003EB9C File Offset: 0x0003CD9C
		public void WriteTo(DataWriter writer)
		{
			RVA rva = this.rva;
			this.metadataHeader.VerifyWriteTo(writer);
			rva += this.metadataHeader.GetFileLength();
			foreach (IHeap heap in this.metadataHeader.Heaps)
			{
				writer.WriteZeroes((int)(rva.AlignUp(4U) - rva));
				rva = rva.AlignUp(4U);
				heap.VerifyWriteTo(writer);
				rva += heap.GetFileLength();
			}
		}

		// Token: 0x06001590 RID: 5520 RVA: 0x0003EC30 File Offset: 0x0003CE30
		protected static List<ParamDef> Sort(IEnumerable<ParamDef> pds)
		{
			List<ParamDef> list = new List<ParamDef>(pds);
			list.Sort(delegate(ParamDef a, ParamDef b)
			{
				if (a == null)
				{
					return -1;
				}
				if (b == null)
				{
					return 1;
				}
				return a.Sequence.CompareTo(b.Sequence);
			});
			return list;
		}

		// Token: 0x06001591 RID: 5521 RVA: 0x0003EC60 File Offset: 0x0003CE60
		private DataWriterContext AllocBinaryWriterContext()
		{
			if (this.binaryWriterContexts.Count == 0)
			{
				return new DataWriterContext();
			}
			DataWriterContext result = this.binaryWriterContexts[this.binaryWriterContexts.Count - 1];
			this.binaryWriterContexts.RemoveAt(this.binaryWriterContexts.Count - 1);
			return result;
		}

		// Token: 0x06001592 RID: 5522 RVA: 0x0003ECB0 File Offset: 0x0003CEB0
		private void Free(ref DataWriterContext ctx)
		{
			this.binaryWriterContexts.Add(ctx);
			ctx = null;
		}

		// Token: 0x06001593 RID: 5523 RVA: 0x0003ECC4 File Offset: 0x0003CEC4
		private SerializerMethodContext AllocSerializerMethodContext()
		{
			if (this.serializerMethodContexts.Count == 0)
			{
				return new SerializerMethodContext(this);
			}
			SerializerMethodContext result = this.serializerMethodContexts[this.serializerMethodContexts.Count - 1];
			this.serializerMethodContexts.RemoveAt(this.serializerMethodContexts.Count - 1);
			return result;
		}

		// Token: 0x06001594 RID: 5524 RVA: 0x0003ED15 File Offset: 0x0003CF15
		private void Free(ref SerializerMethodContext ctx)
		{
			this.serializerMethodContexts.Add(ctx);
			ctx = null;
		}

		// Token: 0x0400068C RID: 1676
		private uint length;

		// Token: 0x0400068D RID: 1677
		private FileOffset offset;

		// Token: 0x0400068E RID: 1678
		private RVA rva;

		// Token: 0x0400068F RID: 1679
		private readonly MetadataOptions options;

		// Token: 0x04000690 RID: 1680
		private ILogger logger;

		// Token: 0x04000691 RID: 1681
		private readonly NormalMetadata debugMetadata;

		// Token: 0x04000692 RID: 1682
		private readonly bool isStandaloneDebugMetadata;

		// Token: 0x04000693 RID: 1683
		internal readonly ModuleDef module;

		// Token: 0x04000694 RID: 1684
		internal readonly UniqueChunkList<ByteArrayChunk> constants;

		// Token: 0x04000695 RID: 1685
		internal readonly MethodBodyChunks methodBodies;

		// Token: 0x04000696 RID: 1686
		internal readonly NetResources netResources;

		// Token: 0x04000697 RID: 1687
		internal readonly MetadataHeader metadataHeader;

		// Token: 0x04000698 RID: 1688
		internal readonly PdbHeap pdbHeap;

		// Token: 0x04000699 RID: 1689
		internal readonly TablesHeap tablesHeap;

		// Token: 0x0400069A RID: 1690
		internal readonly StringsHeap stringsHeap;

		// Token: 0x0400069B RID: 1691
		internal readonly USHeap usHeap;

		// Token: 0x0400069C RID: 1692
		internal readonly GuidHeap guidHeap;

		// Token: 0x0400069D RID: 1693
		internal readonly BlobHeap blobHeap;

		// Token: 0x0400069E RID: 1694
		internal TypeDef[] allTypeDefs;

		// Token: 0x0400069F RID: 1695
		internal readonly Metadata.Rows<ModuleDef> moduleDefInfos = new Metadata.Rows<ModuleDef>();

		// Token: 0x040006A0 RID: 1696
		internal readonly Metadata.SortedRows<InterfaceImpl, RawInterfaceImplRow> interfaceImplInfos = new Metadata.SortedRows<InterfaceImpl, RawInterfaceImplRow>();

		// Token: 0x040006A1 RID: 1697
		internal readonly Metadata.SortedRows<IHasConstant, RawConstantRow> hasConstantInfos = new Metadata.SortedRows<IHasConstant, RawConstantRow>();

		// Token: 0x040006A2 RID: 1698
		internal readonly Metadata.SortedRows<CustomAttribute, RawCustomAttributeRow> customAttributeInfos = new Metadata.SortedRows<CustomAttribute, RawCustomAttributeRow>();

		// Token: 0x040006A3 RID: 1699
		internal readonly Metadata.SortedRows<IHasFieldMarshal, RawFieldMarshalRow> fieldMarshalInfos = new Metadata.SortedRows<IHasFieldMarshal, RawFieldMarshalRow>();

		// Token: 0x040006A4 RID: 1700
		internal readonly Metadata.SortedRows<DeclSecurity, RawDeclSecurityRow> declSecurityInfos = new Metadata.SortedRows<DeclSecurity, RawDeclSecurityRow>();

		// Token: 0x040006A5 RID: 1701
		internal readonly Metadata.SortedRows<TypeDef, RawClassLayoutRow> classLayoutInfos = new Metadata.SortedRows<TypeDef, RawClassLayoutRow>();

		// Token: 0x040006A6 RID: 1702
		internal readonly Metadata.SortedRows<FieldDef, RawFieldLayoutRow> fieldLayoutInfos = new Metadata.SortedRows<FieldDef, RawFieldLayoutRow>();

		// Token: 0x040006A7 RID: 1703
		internal readonly Metadata.Rows<TypeDef> eventMapInfos = new Metadata.Rows<TypeDef>();

		// Token: 0x040006A8 RID: 1704
		internal readonly Metadata.Rows<TypeDef> propertyMapInfos = new Metadata.Rows<TypeDef>();

		// Token: 0x040006A9 RID: 1705
		internal readonly Metadata.SortedRows<MethodDef, RawMethodSemanticsRow> methodSemanticsInfos = new Metadata.SortedRows<MethodDef, RawMethodSemanticsRow>();

		// Token: 0x040006AA RID: 1706
		internal readonly Metadata.SortedRows<MethodDef, RawMethodImplRow> methodImplInfos = new Metadata.SortedRows<MethodDef, RawMethodImplRow>();

		// Token: 0x040006AB RID: 1707
		internal readonly Metadata.Rows<ModuleRef> moduleRefInfos = new Metadata.Rows<ModuleRef>();

		// Token: 0x040006AC RID: 1708
		internal readonly Metadata.SortedRows<IMemberForwarded, RawImplMapRow> implMapInfos = new Metadata.SortedRows<IMemberForwarded, RawImplMapRow>();

		// Token: 0x040006AD RID: 1709
		internal readonly Metadata.SortedRows<FieldDef, RawFieldRVARow> fieldRVAInfos = new Metadata.SortedRows<FieldDef, RawFieldRVARow>();

		// Token: 0x040006AE RID: 1710
		internal readonly Metadata.Rows<AssemblyDef> assemblyInfos = new Metadata.Rows<AssemblyDef>();

		// Token: 0x040006AF RID: 1711
		internal readonly Metadata.Rows<AssemblyRef> assemblyRefInfos = new Metadata.Rows<AssemblyRef>();

		// Token: 0x040006B0 RID: 1712
		internal readonly Metadata.Rows<FileDef> fileDefInfos = new Metadata.Rows<FileDef>();

		// Token: 0x040006B1 RID: 1713
		internal readonly Metadata.Rows<ExportedType> exportedTypeInfos = new Metadata.Rows<ExportedType>();

		// Token: 0x040006B2 RID: 1714
		internal readonly Metadata.Rows<Resource> manifestResourceInfos = new Metadata.Rows<Resource>();

		// Token: 0x040006B3 RID: 1715
		internal readonly Metadata.SortedRows<TypeDef, RawNestedClassRow> nestedClassInfos = new Metadata.SortedRows<TypeDef, RawNestedClassRow>();

		// Token: 0x040006B4 RID: 1716
		internal readonly Metadata.SortedRows<GenericParam, RawGenericParamRow> genericParamInfos = new Metadata.SortedRows<GenericParam, RawGenericParamRow>();

		// Token: 0x040006B5 RID: 1717
		internal readonly Metadata.SortedRows<GenericParamConstraint, RawGenericParamConstraintRow> genericParamConstraintInfos = new Metadata.SortedRows<GenericParamConstraint, RawGenericParamConstraintRow>();

		// Token: 0x040006B6 RID: 1718
		internal readonly Dictionary<MethodDef, MethodBody> methodToBody = new Dictionary<MethodDef, MethodBody>();

		// Token: 0x040006B7 RID: 1719
		internal readonly Dictionary<MethodDef, NativeMethodBody> methodToNativeBody = new Dictionary<MethodDef, NativeMethodBody>();

		// Token: 0x040006B8 RID: 1720
		internal readonly Dictionary<EmbeddedResource, DataReaderChunk> embeddedResourceToByteArray = new Dictionary<EmbeddedResource, DataReaderChunk>();

		// Token: 0x040006B9 RID: 1721
		private readonly Dictionary<FieldDef, ByteArrayChunk> fieldToInitialValue = new Dictionary<FieldDef, ByteArrayChunk>();

		// Token: 0x040006BA RID: 1722
		private readonly Metadata.Rows<PdbDocument> pdbDocumentInfos = new Metadata.Rows<PdbDocument>();

		// Token: 0x040006BB RID: 1723
		private bool methodDebugInformationInfosUsed;

		// Token: 0x040006BC RID: 1724
		private readonly Metadata.SortedRows<PdbScope, RawLocalScopeRow> localScopeInfos = new Metadata.SortedRows<PdbScope, RawLocalScopeRow>();

		// Token: 0x040006BD RID: 1725
		private readonly Metadata.Rows<PdbLocal> localVariableInfos = new Metadata.Rows<PdbLocal>();

		// Token: 0x040006BE RID: 1726
		private readonly Metadata.Rows<PdbConstant> localConstantInfos = new Metadata.Rows<PdbConstant>();

		// Token: 0x040006BF RID: 1727
		private readonly Metadata.Rows<PdbImportScope> importScopeInfos = new Metadata.Rows<PdbImportScope>();

		// Token: 0x040006C0 RID: 1728
		private readonly Metadata.SortedRows<PdbCustomDebugInfo, RawStateMachineMethodRow> stateMachineMethodInfos = new Metadata.SortedRows<PdbCustomDebugInfo, RawStateMachineMethodRow>();

		// Token: 0x040006C1 RID: 1729
		private readonly Metadata.SortedRows<PdbCustomDebugInfo, RawCustomDebugInformationRow> customDebugInfos = new Metadata.SortedRows<PdbCustomDebugInfo, RawCustomDebugInformationRow>();

		// Token: 0x040006C2 RID: 1730
		private readonly List<DataWriterContext> binaryWriterContexts = new List<DataWriterContext>();

		// Token: 0x040006C3 RID: 1731
		private readonly List<SerializerMethodContext> serializerMethodContexts = new List<SerializerMethodContext>();

		// Token: 0x040006C4 RID: 1732
		private readonly List<MethodDef> exportedMethods = new List<MethodDef>();

		// Token: 0x040006C9 RID: 1737
		private static readonly double[] eventToProgress = new double[]
		{
			0.0,
			0.00134240009466231,
			0.00257484711254305,
			0.0762721800615359,
			0.196633787905108,
			0.207788892253819,
			0.270543867900699,
			0.451478814851716,
			0.451478949929206,
			0.454664752528583,
			0.454664887606073,
			0.992591810143725,
			0.999984331011171,
			1.0,
			1.0
		};

		// Token: 0x040006CA RID: 1738
		private static readonly byte[] constantClassByteArray = new byte[4];

		// Token: 0x040006CB RID: 1739
		private static readonly byte[] constantDefaultByteArray = new byte[8];

		// Token: 0x040006CC RID: 1740
		private static readonly byte[] directorySeparatorCharUtf8 = Encoding.UTF8.GetBytes(Path.DirectorySeparatorChar.ToString());

		// Token: 0x040006CD RID: 1741
		private static readonly char[] directorySeparatorCharArray = new char[]
		{
			Path.DirectorySeparatorChar
		};

		// Token: 0x040006CE RID: 1742
		private const uint HEAP_ALIGNMENT = 4U;

		// Token: 0x02000328 RID: 808
		internal sealed class SortedRows<T, TRow> where T : class where TRow : struct
		{
			// Token: 0x060022EC RID: 8940 RVA: 0x0006CA0C File Offset: 0x0006AC0C
			public void Add(T data, TRow row)
			{
				if (this.isSorted)
				{
					throw new ModuleWriterException(string.Format("Adding a row after it's been sorted. Table: {0}", row.GetType()));
				}
				this.infos.Add(new Metadata.SortedRows<T, TRow>.Info(data, ref row));
				this.toRid[data] = (uint)(this.toRid.Count + 1);
			}

			// Token: 0x060022ED RID: 8941 RVA: 0x0006CA6C File Offset: 0x0006AC6C
			public void Sort(Comparison<Metadata.SortedRows<T, TRow>.Info> comparison)
			{
				this.infos.Sort(this.CreateComparison(comparison));
				this.toRid.Clear();
				for (int i = 0; i < this.infos.Count; i++)
				{
					this.toRid[this.infos[i].data] = (uint)(i + 1);
				}
				this.isSorted = true;
			}

			// Token: 0x060022EE RID: 8942 RVA: 0x0006CAD2 File Offset: 0x0006ACD2
			private Comparison<Metadata.SortedRows<T, TRow>.Info> CreateComparison(Comparison<Metadata.SortedRows<T, TRow>.Info> comparison)
			{
				return delegate(Metadata.SortedRows<T, TRow>.Info a, Metadata.SortedRows<T, TRow>.Info b)
				{
					int num = comparison(a, b);
					if (num != 0)
					{
						return num;
					}
					return this.toRid[a.data].CompareTo(this.toRid[b.data]);
				};
			}

			// Token: 0x060022EF RID: 8943 RVA: 0x0006CAF2 File Offset: 0x0006ACF2
			public uint Rid(T data)
			{
				return this.toRid[data];
			}

			// Token: 0x060022F0 RID: 8944 RVA: 0x0006CB00 File Offset: 0x0006AD00
			public bool TryGetRid(T data, out uint rid)
			{
				if (data == null)
				{
					rid = 0U;
					return false;
				}
				return this.toRid.TryGetValue(data, out rid);
			}

			// Token: 0x0400114C RID: 4428
			public List<Metadata.SortedRows<T, TRow>.Info> infos = new List<Metadata.SortedRows<T, TRow>.Info>();

			// Token: 0x0400114D RID: 4429
			private Dictionary<T, uint> toRid = new Dictionary<T, uint>();

			// Token: 0x0400114E RID: 4430
			private bool isSorted;

			// Token: 0x0200035D RID: 861
			public struct Info
			{
				// Token: 0x0600237C RID: 9084 RVA: 0x0006E57B File Offset: 0x0006C77B
				public Info(T data, ref TRow row)
				{
					this.data = data;
					this.row = row;
				}

				// Token: 0x04001204 RID: 4612
				public readonly T data;

				// Token: 0x04001205 RID: 4613
				public TRow row;
			}
		}

		// Token: 0x02000329 RID: 809
		internal sealed class Rows<T> where T : class
		{
			// Token: 0x170009EF RID: 2543
			// (get) Token: 0x060022F2 RID: 8946 RVA: 0x0006CB3A File Offset: 0x0006AD3A
			public int Count
			{
				get
				{
					return this.dict.Count;
				}
			}

			// Token: 0x060022F3 RID: 8947 RVA: 0x0006CB47 File Offset: 0x0006AD47
			public bool TryGetRid(T value, out uint rid)
			{
				if (value == null)
				{
					rid = 0U;
					return false;
				}
				return this.dict.TryGetValue(value, out rid);
			}

			// Token: 0x060022F4 RID: 8948 RVA: 0x0006CB63 File Offset: 0x0006AD63
			public bool Exists(T value)
			{
				return this.dict.ContainsKey(value);
			}

			// Token: 0x060022F5 RID: 8949 RVA: 0x0006CB71 File Offset: 0x0006AD71
			public void Add(T value, uint rid)
			{
				this.dict.Add(value, rid);
			}

			// Token: 0x060022F6 RID: 8950 RVA: 0x0006CB80 File Offset: 0x0006AD80
			public uint Rid(T value)
			{
				return this.dict[value];
			}

			// Token: 0x060022F7 RID: 8951 RVA: 0x0006CB8E File Offset: 0x0006AD8E
			public void SetRid(T value, uint rid)
			{
				this.dict[value] = rid;
			}

			// Token: 0x0400114F RID: 4431
			private Dictionary<T, uint> dict = new Dictionary<T, uint>();
		}

		// Token: 0x0200032A RID: 810
		private struct MethodScopeDebugInfo
		{
			// Token: 0x04001150 RID: 4432
			public uint MethodRid;

			// Token: 0x04001151 RID: 4433
			public PdbScope Scope;

			// Token: 0x04001152 RID: 4434
			public uint ScopeStart;

			// Token: 0x04001153 RID: 4435
			public uint ScopeLength;
		}
	}
}
