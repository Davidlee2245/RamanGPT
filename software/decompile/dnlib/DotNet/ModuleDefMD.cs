using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;
using dnlib.DotNet.Emit;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;
using dnlib.DotNet.Pdb.Symbols;
using dnlib.DotNet.Writer;
using dnlib.IO;
using dnlib.PE;
using dnlib.Utils;
using dnlib.W32Resources;

namespace dnlib.DotNet
{
	// Token: 0x020000F5 RID: 245
	public sealed class ModuleDefMD : ModuleDefMD2, IInstructionOperandResolver, ITokenResolver, IStringResolver
	{
		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06000BF4 RID: 3060 RVA: 0x0001D9EE File Offset: 0x0001BBEE
		// (set) Token: 0x06000BF5 RID: 3061 RVA: 0x0001D9F6 File Offset: 0x0001BBF6
		public IMethodDecrypter MethodDecrypter
		{
			get
			{
				return this.methodDecrypter;
			}
			set
			{
				this.methodDecrypter = value;
			}
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06000BF6 RID: 3062 RVA: 0x0001D9FF File Offset: 0x0001BBFF
		// (set) Token: 0x06000BF7 RID: 3063 RVA: 0x0001DA07 File Offset: 0x0001BC07
		public IStringDecrypter StringDecrypter
		{
			get
			{
				return this.stringDecrypter;
			}
			set
			{
				this.stringDecrypter = value;
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06000BF8 RID: 3064 RVA: 0x0001DA10 File Offset: 0x0001BC10
		public dnlib.DotNet.MD.Metadata Metadata
		{
			get
			{
				return this.metadata;
			}
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06000BF9 RID: 3065 RVA: 0x0001DA18 File Offset: 0x0001BC18
		public TablesStream TablesStream
		{
			get
			{
				return this.metadata.TablesStream;
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06000BFA RID: 3066 RVA: 0x0001DA25 File Offset: 0x0001BC25
		public StringsStream StringsStream
		{
			get
			{
				return this.metadata.StringsStream;
			}
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06000BFB RID: 3067 RVA: 0x0001DA32 File Offset: 0x0001BC32
		public BlobStream BlobStream
		{
			get
			{
				return this.metadata.BlobStream;
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06000BFC RID: 3068 RVA: 0x0001DA3F File Offset: 0x0001BC3F
		public GuidStream GuidStream
		{
			get
			{
				return this.metadata.GuidStream;
			}
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06000BFD RID: 3069 RVA: 0x0001DA4C File Offset: 0x0001BC4C
		public USStream USStream
		{
			get
			{
				return this.metadata.USStream;
			}
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x0001DA5C File Offset: 0x0001BC5C
		protected override void InitializeTypes()
		{
			RidList nonNestedClassRidList = this.Metadata.GetNonNestedClassRidList();
			LazyList<TypeDef, RidList> value = new LazyList<TypeDef, RidList>(nonNestedClassRidList.Count, this, nonNestedClassRidList, (RidList list2, int index) => this.ResolveTypeDef(list2[index]));
			Interlocked.CompareExchange<LazyList<TypeDef>>(ref this.types, value, null);
		}

		// Token: 0x06000BFF RID: 3071 RVA: 0x0001DAA0 File Offset: 0x0001BCA0
		protected override void InitializeExportedTypes()
		{
			RidList exportedTypeRidList = this.Metadata.GetExportedTypeRidList();
			LazyList<ExportedType, RidList> value = new LazyList<ExportedType, RidList>(exportedTypeRidList.Count, exportedTypeRidList, (RidList list2, int i) => this.ResolveExportedType(list2[i]));
			Interlocked.CompareExchange<IList<ExportedType>>(ref this.exportedTypes, value, null);
		}

		// Token: 0x06000C00 RID: 3072 RVA: 0x0001DAE4 File Offset: 0x0001BCE4
		protected override void InitializeResources()
		{
			ResourceCollection value = new ResourceCollection((int)this.TablesStream.ManifestResourceTable.Rows, null, (object ctx, int i) => this.CreateResource((uint)(i + 1)));
			Interlocked.CompareExchange<ResourceCollection>(ref this.resources, value, null);
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x0001DB22 File Offset: 0x0001BD22
		protected override Win32Resources GetWin32Resources_NoLock()
		{
			return this.metadata.PEImage.Win32Resources;
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x0001DB34 File Offset: 0x0001BD34
		protected override VTableFixups GetVTableFixups_NoLock()
		{
			ImageDataDirectory vtableFixups = this.metadata.ImageCor20Header.VTableFixups;
			if (vtableFixups.VirtualAddress == (RVA)0U || vtableFixups.Size == 0U)
			{
				return null;
			}
			return new VTableFixups(this);
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x0001DB6A File Offset: 0x0001BD6A
		public static ModuleDefMD Load(string fileName, ModuleContext context)
		{
			return ModuleDefMD.Load(fileName, new ModuleCreationOptions(context));
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x0001DB78 File Offset: 0x0001BD78
		public static ModuleDefMD Load(string fileName, ModuleCreationOptions options = null)
		{
			return ModuleDefMD.Load(MetadataFactory.Load(fileName, (options != null) ? options.Runtime : CLRRuntimeReaderKind.CLR), options);
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x0001DB92 File Offset: 0x0001BD92
		public static ModuleDefMD Load(byte[] data, ModuleContext context)
		{
			return ModuleDefMD.Load(data, new ModuleCreationOptions(context));
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x0001DBA0 File Offset: 0x0001BDA0
		public static ModuleDefMD Load(byte[] data, ModuleCreationOptions options = null)
		{
			return ModuleDefMD.Load(MetadataFactory.Load(data, (options != null) ? options.Runtime : CLRRuntimeReaderKind.CLR), options);
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x0001DBBA File Offset: 0x0001BDBA
		public static ModuleDefMD Load(Module mod)
		{
			return ModuleDefMD.Load(mod, null, ModuleDefMD.GetImageLayout(mod));
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x0001DBC9 File Offset: 0x0001BDC9
		public static ModuleDefMD Load(Module mod, ModuleContext context)
		{
			return ModuleDefMD.Load(mod, new ModuleCreationOptions(context), ModuleDefMD.GetImageLayout(mod));
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x0001DBDD File Offset: 0x0001BDDD
		public static ModuleDefMD Load(Module mod, ModuleCreationOptions options)
		{
			return ModuleDefMD.Load(mod, options, ModuleDefMD.GetImageLayout(mod));
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x0001DBEC File Offset: 0x0001BDEC
		private static ImageLayout GetImageLayout(Module mod)
		{
			string fullyQualifiedName = mod.FullyQualifiedName;
			if (fullyQualifiedName.Length > 0 && fullyQualifiedName[0] == '<' && fullyQualifiedName[fullyQualifiedName.Length - 1] == '>')
			{
				return ImageLayout.File;
			}
			return ImageLayout.Memory;
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x0001DC29 File Offset: 0x0001BE29
		public static ModuleDefMD Load(Module mod, ModuleContext context, ImageLayout imageLayout)
		{
			return ModuleDefMD.Load(mod, new ModuleCreationOptions(context), imageLayout);
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x0001DC38 File Offset: 0x0001BE38
		private static IntPtr GetModuleHandle(Module mod)
		{
			MethodInfo method = typeof(Marshal).GetMethod("GetHINSTANCE", new Type[]
			{
				typeof(Module)
			});
			if (method == null)
			{
				return IntPtr.Zero;
			}
			MethodBase methodBase = method;
			object obj = null;
			object[] parameters = new Module[]
			{
				mod
			};
			return (IntPtr)methodBase.Invoke(obj, parameters);
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x0001DC90 File Offset: 0x0001BE90
		public static ModuleDefMD Load(Module mod, ModuleCreationOptions options, ImageLayout imageLayout)
		{
			IntPtr moduleHandle = ModuleDefMD.GetModuleHandle(mod);
			if (moduleHandle != IntPtr.Zero && moduleHandle != new IntPtr(-1))
			{
				return ModuleDefMD.Load(moduleHandle, options, imageLayout);
			}
			string fullyQualifiedName = mod.FullyQualifiedName;
			if (string.IsNullOrEmpty(fullyQualifiedName) || fullyQualifiedName[0] == '<')
			{
				throw new InvalidOperationException(string.Format("Module {0} has no HINSTANCE", mod));
			}
			return ModuleDefMD.Load(fullyQualifiedName, options);
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x0001DCFA File Offset: 0x0001BEFA
		public static ModuleDefMD Load(IntPtr addr)
		{
			return ModuleDefMD.Load(MetadataFactory.Load(addr, CLRRuntimeReaderKind.CLR), null);
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x0001DD09 File Offset: 0x0001BF09
		public static ModuleDefMD Load(IntPtr addr, ModuleContext context)
		{
			return ModuleDefMD.Load(MetadataFactory.Load(addr, CLRRuntimeReaderKind.CLR), new ModuleCreationOptions(context));
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x0001DD1D File Offset: 0x0001BF1D
		public static ModuleDefMD Load(IntPtr addr, ModuleCreationOptions options)
		{
			return ModuleDefMD.Load(MetadataFactory.Load(addr, (options != null) ? options.Runtime : CLRRuntimeReaderKind.CLR), options);
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x0001DD37 File Offset: 0x0001BF37
		public static ModuleDefMD Load(IPEImage peImage)
		{
			return ModuleDefMD.Load(MetadataFactory.Load(peImage, CLRRuntimeReaderKind.CLR), null);
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x0001DD46 File Offset: 0x0001BF46
		public static ModuleDefMD Load(IPEImage peImage, ModuleContext context)
		{
			return ModuleDefMD.Load(MetadataFactory.Load(peImage, CLRRuntimeReaderKind.CLR), new ModuleCreationOptions(context));
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x0001DD5A File Offset: 0x0001BF5A
		public static ModuleDefMD Load(IPEImage peImage, ModuleCreationOptions options)
		{
			return ModuleDefMD.Load(MetadataFactory.Load(peImage, (options != null) ? options.Runtime : CLRRuntimeReaderKind.CLR), options);
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x0001DD74 File Offset: 0x0001BF74
		public static ModuleDefMD Load(IntPtr addr, ModuleContext context, ImageLayout imageLayout)
		{
			return ModuleDefMD.Load(MetadataFactory.Load(addr, imageLayout, CLRRuntimeReaderKind.CLR), new ModuleCreationOptions(context));
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x0001DD89 File Offset: 0x0001BF89
		public static ModuleDefMD Load(IntPtr addr, ModuleCreationOptions options, ImageLayout imageLayout)
		{
			return ModuleDefMD.Load(MetadataFactory.Load(addr, imageLayout, (options != null) ? options.Runtime : CLRRuntimeReaderKind.CLR), options);
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x0001DDA4 File Offset: 0x0001BFA4
		public static ModuleDefMD Load(Stream stream)
		{
			return ModuleDefMD.Load(stream, null);
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x0001DDAD File Offset: 0x0001BFAD
		public static ModuleDefMD Load(Stream stream, ModuleContext context)
		{
			return ModuleDefMD.Load(stream, new ModuleCreationOptions(context));
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x0001DDBC File Offset: 0x0001BFBC
		public static ModuleDefMD Load(Stream stream, ModuleCreationOptions options)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (stream.Length > 2147483647L)
			{
				throw new ArgumentException("Stream is too big");
			}
			byte[] array = new byte[(int)stream.Length];
			stream.Position = 0L;
			if (stream.Read(array, 0, array.Length) != array.Length)
			{
				throw new IOException("Could not read all bytes from the stream");
			}
			return ModuleDefMD.Load(array, options);
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x0001DE27 File Offset: 0x0001C027
		internal static ModuleDefMD Load(MetadataBase metadata, ModuleCreationOptions options)
		{
			return new ModuleDefMD(metadata, options);
		}

		// Token: 0x06000C1A RID: 3098 RVA: 0x0001DE30 File Offset: 0x0001C030
		private ModuleDefMD(MetadataBase metadata, ModuleCreationOptions options) : base(null, 1U)
		{
			if (options == null)
			{
				options = ModuleCreationOptions.Default;
			}
			this.metadata = metadata;
			this.context = options.Context;
			this.Initialize();
			base.InitializeFromRawRow();
			this.location = (metadata.PEImage.Filename ?? string.Empty);
			base.Kind = this.GetKind();
			base.Characteristics = this.Metadata.PEImage.ImageNTHeaders.FileHeader.Characteristics;
			base.DllCharacteristics = this.Metadata.PEImage.ImageNTHeaders.OptionalHeader.DllCharacteristics;
			base.RuntimeVersion = this.Metadata.VersionString;
			base.Machine = this.Metadata.PEImage.ImageNTHeaders.FileHeader.Machine;
			base.Cor20HeaderFlags = this.Metadata.ImageCor20Header.Flags;
			base.Cor20HeaderRuntimeVersion = new uint?((uint)((int)this.Metadata.ImageCor20Header.MajorRuntimeVersion << 16 | (int)this.Metadata.ImageCor20Header.MinorRuntimeVersion));
			base.TablesHeaderVersion = new ushort?(this.Metadata.TablesStream.Version);
			AssemblyRef corLibAssemblyRef;
			if ((corLibAssemblyRef = options.CorLibAssemblyRef) == null)
			{
				corLibAssemblyRef = (this.FindCorLibAssemblyRef() ?? this.CreateDefaultCorLibAssemblyRef());
			}
			this.corLibTypes = new CorLibTypes(this, corLibAssemblyRef);
			this.InitializePdb(options);
		}

		// Token: 0x06000C1B RID: 3099 RVA: 0x0001DF92 File Offset: 0x0001C192
		private void InitializePdb(ModuleCreationOptions options)
		{
			if (options == null)
			{
				return;
			}
			this.LoadPdb(this.CreateSymbolReader(options));
		}

		// Token: 0x06000C1C RID: 3100 RVA: 0x0001DFA8 File Offset: 0x0001C1A8
		private SymbolReader CreateSymbolReader(ModuleCreationOptions options)
		{
			if (options.PdbFileOrData != null)
			{
				string text = options.PdbFileOrData as string;
				if (!string.IsNullOrEmpty(text))
				{
					SymbolReader symbolReader = SymbolReaderFactory.Create(options.PdbOptions, this.metadata, text);
					if (symbolReader != null)
					{
						return symbolReader;
					}
				}
				byte[] array = options.PdbFileOrData as byte[];
				if (array != null)
				{
					return SymbolReaderFactory.Create(options.PdbOptions, this.metadata, array);
				}
				DataReaderFactory dataReaderFactory = options.PdbFileOrData as DataReaderFactory;
				if (dataReaderFactory != null)
				{
					return SymbolReaderFactory.Create(options.PdbOptions, this.metadata, dataReaderFactory);
				}
			}
			if (options.TryToLoadPdbFromDisk)
			{
				return SymbolReaderFactory.CreateFromAssemblyFile(options.PdbOptions, this.metadata, this.location ?? string.Empty);
			}
			return null;
		}

		// Token: 0x06000C1D RID: 3101 RVA: 0x0001E057 File Offset: 0x0001C257
		public void LoadPdb(SymbolReader symbolReader)
		{
			if (symbolReader == null)
			{
				return;
			}
			if (this.pdbState != null)
			{
				throw new InvalidOperationException("PDB file has already been initialized");
			}
			if (Interlocked.CompareExchange<PdbState>(ref this.pdbState, new PdbState(symbolReader, this), null) != null)
			{
				throw new InvalidOperationException("PDB file has already been initialized");
			}
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x0001E090 File Offset: 0x0001C290
		public void LoadPdb(string pdbFileName)
		{
			this.LoadPdb(PdbReaderOptions.None, pdbFileName);
		}

		// Token: 0x06000C1F RID: 3103 RVA: 0x0001E09A File Offset: 0x0001C29A
		public void LoadPdb(PdbReaderOptions options, string pdbFileName)
		{
			this.LoadPdb(SymbolReaderFactory.Create(options, this.metadata, pdbFileName));
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x0001E0AF File Offset: 0x0001C2AF
		public void LoadPdb(byte[] pdbData)
		{
			this.LoadPdb(PdbReaderOptions.None, pdbData);
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x0001E0B9 File Offset: 0x0001C2B9
		public void LoadPdb(PdbReaderOptions options, byte[] pdbData)
		{
			this.LoadPdb(SymbolReaderFactory.Create(options, this.metadata, pdbData));
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x0001E0CE File Offset: 0x0001C2CE
		public void LoadPdb(DataReaderFactory pdbStream)
		{
			this.LoadPdb(PdbReaderOptions.None, pdbStream);
		}

		// Token: 0x06000C23 RID: 3107 RVA: 0x0001E0D8 File Offset: 0x0001C2D8
		public void LoadPdb(PdbReaderOptions options, DataReaderFactory pdbStream)
		{
			this.LoadPdb(SymbolReaderFactory.Create(options, this.metadata, pdbStream));
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x0001E0ED File Offset: 0x0001C2ED
		public void LoadPdb()
		{
			this.LoadPdb(PdbReaderOptions.None);
		}

		// Token: 0x06000C25 RID: 3109 RVA: 0x0001E0F6 File Offset: 0x0001C2F6
		public void LoadPdb(PdbReaderOptions options)
		{
			this.LoadPdb(SymbolReaderFactory.CreateFromAssemblyFile(options, this.metadata, this.location ?? string.Empty));
		}

		// Token: 0x06000C26 RID: 3110 RVA: 0x0001E11C File Offset: 0x0001C31C
		internal void InitializeCustomDebugInfos(MDToken token, GenericParamContext gpContext, IList<PdbCustomDebugInfo> result)
		{
			PdbState pdbState = this.pdbState;
			if (pdbState == null)
			{
				return;
			}
			pdbState.InitializeCustomDebugInfos(token, gpContext, result);
		}

		// Token: 0x06000C27 RID: 3111 RVA: 0x0001E140 File Offset: 0x0001C340
		private ModuleKind GetKind()
		{
			if (this.TablesStream.AssemblyTable.Rows < 1U)
			{
				return ModuleKind.NetModule;
			}
			IPEImage peimage = this.Metadata.PEImage;
			if ((peimage.ImageNTHeaders.FileHeader.Characteristics & Characteristics.Dll) != ~(Characteristics.RelocsStripped | Characteristics.ExecutableImage | Characteristics.LineNumsStripped | Characteristics.LocalSymsStripped | Characteristics.AggressiveWsTrim | Characteristics.LargeAddressAware | Characteristics.Reserved1 | Characteristics.BytesReversedLo | Characteristics.Bit32Machine | Characteristics.DebugStripped | Characteristics.RemovableRunFromSwap | Characteristics.NetRunFromSwap | Characteristics.System | Characteristics.Dll | Characteristics.UpSystemOnly | Characteristics.BytesReversedHi))
			{
				return ModuleKind.Dll;
			}
			ModuleKind result;
			if (peimage.ImageNTHeaders.OptionalHeader.Subsystem == Subsystem.WindowsCui)
			{
				result = ModuleKind.Console;
			}
			else
			{
				result = ModuleKind.Windows;
			}
			return result;
		}

		// Token: 0x06000C28 RID: 3112 RVA: 0x0001E1A4 File Offset: 0x0001C3A4
		private void Initialize()
		{
			TablesStream tablesStream = this.metadata.TablesStream;
			this.listModuleDefMD = new SimpleLazyList<ModuleDefMD2>(tablesStream.ModuleTable.Rows, delegate(uint rid2)
			{
				if (rid2 != 1U)
				{
					return new ModuleDefMD2(this, rid2);
				}
				return this;
			});
			this.listTypeRefMD = new SimpleLazyList<TypeRefMD>(tablesStream.TypeRefTable.Rows, (uint rid2) => new TypeRefMD(this, rid2));
			this.listTypeDefMD = new SimpleLazyList<TypeDefMD>(tablesStream.TypeDefTable.Rows, (uint rid2) => new TypeDefMD(this, rid2));
			this.listFieldDefMD = new SimpleLazyList<FieldDefMD>(tablesStream.FieldTable.Rows, (uint rid2) => new FieldDefMD(this, rid2));
			this.listMethodDefMD = new SimpleLazyList<MethodDefMD>(tablesStream.MethodTable.Rows, (uint rid2) => new MethodDefMD(this, rid2));
			this.listParamDefMD = new SimpleLazyList<ParamDefMD>(tablesStream.ParamTable.Rows, (uint rid2) => new ParamDefMD(this, rid2));
			this.listInterfaceImplMD = new SimpleLazyList2<InterfaceImplMD>(tablesStream.InterfaceImplTable.Rows, (uint rid2, GenericParamContext gpContext) => new InterfaceImplMD(this, rid2, gpContext));
			this.listMemberRefMD = new SimpleLazyList2<MemberRefMD>(tablesStream.MemberRefTable.Rows, (uint rid2, GenericParamContext gpContext) => new MemberRefMD(this, rid2, gpContext));
			this.listConstantMD = new SimpleLazyList<ConstantMD>(tablesStream.ConstantTable.Rows, (uint rid2) => new ConstantMD(this, rid2));
			this.listDeclSecurityMD = new SimpleLazyList<DeclSecurityMD>(tablesStream.DeclSecurityTable.Rows, (uint rid2) => new DeclSecurityMD(this, rid2));
			this.listClassLayoutMD = new SimpleLazyList<ClassLayoutMD>(tablesStream.ClassLayoutTable.Rows, (uint rid2) => new ClassLayoutMD(this, rid2));
			this.listStandAloneSigMD = new SimpleLazyList2<StandAloneSigMD>(tablesStream.StandAloneSigTable.Rows, (uint rid2, GenericParamContext gpContext) => new StandAloneSigMD(this, rid2, gpContext));
			this.listEventDefMD = new SimpleLazyList<EventDefMD>(tablesStream.EventTable.Rows, (uint rid2) => new EventDefMD(this, rid2));
			this.listPropertyDefMD = new SimpleLazyList<PropertyDefMD>(tablesStream.PropertyTable.Rows, (uint rid2) => new PropertyDefMD(this, rid2));
			this.listModuleRefMD = new SimpleLazyList<ModuleRefMD>(tablesStream.ModuleRefTable.Rows, (uint rid2) => new ModuleRefMD(this, rid2));
			this.listTypeSpecMD = new SimpleLazyList2<TypeSpecMD>(tablesStream.TypeSpecTable.Rows, (uint rid2, GenericParamContext gpContext) => new TypeSpecMD(this, rid2, gpContext));
			this.listImplMapMD = new SimpleLazyList<ImplMapMD>(tablesStream.ImplMapTable.Rows, (uint rid2) => new ImplMapMD(this, rid2));
			this.listAssemblyDefMD = new SimpleLazyList<AssemblyDefMD>(tablesStream.AssemblyTable.Rows, (uint rid2) => new AssemblyDefMD(this, rid2));
			this.listFileDefMD = new SimpleLazyList<FileDefMD>(tablesStream.FileTable.Rows, (uint rid2) => new FileDefMD(this, rid2));
			this.listAssemblyRefMD = new SimpleLazyList<AssemblyRefMD>(tablesStream.AssemblyRefTable.Rows, (uint rid2) => new AssemblyRefMD(this, rid2));
			this.listExportedTypeMD = new SimpleLazyList<ExportedTypeMD>(tablesStream.ExportedTypeTable.Rows, (uint rid2) => new ExportedTypeMD(this, rid2));
			this.listManifestResourceMD = new SimpleLazyList<ManifestResourceMD>(tablesStream.ManifestResourceTable.Rows, (uint rid2) => new ManifestResourceMD(this, rid2));
			this.listGenericParamMD = new SimpleLazyList<GenericParamMD>(tablesStream.GenericParamTable.Rows, (uint rid2) => new GenericParamMD(this, rid2));
			this.listMethodSpecMD = new SimpleLazyList2<MethodSpecMD>(tablesStream.MethodSpecTable.Rows, (uint rid2, GenericParamContext gpContext) => new MethodSpecMD(this, rid2, gpContext));
			this.listGenericParamConstraintMD = new SimpleLazyList2<GenericParamConstraintMD>(tablesStream.GenericParamConstraintTable.Rows, (uint rid2, GenericParamContext gpContext) => new GenericParamConstraintMD(this, rid2, gpContext));
			for (int i = 0; i < 64; i++)
			{
				MDTable mdtable = this.TablesStream.Get((Table)i);
				this.lastUsedRids[i] = (int)((mdtable == null) ? 0U : mdtable.Rows);
			}
		}

		// Token: 0x06000C29 RID: 3113 RVA: 0x0001E540 File Offset: 0x0001C740
		private AssemblyRef FindCorLibAssemblyRef()
		{
			uint rows = this.TablesStream.AssemblyRefTable.Rows;
			AssemblyRef assemblyRef = null;
			int num = int.MinValue;
			for (uint num2 = 1U; num2 <= rows; num2 += 1U)
			{
				AssemblyRef assemblyRef2 = this.ResolveAssemblyRef(num2);
				int num3;
				if (ModuleDefMD.preferredCorLibs.TryGetValue(assemblyRef2.FullName, out num3) && num3 > num)
				{
					num = num3;
					assemblyRef = assemblyRef2;
				}
			}
			if (assemblyRef != null)
			{
				return assemblyRef;
			}
			foreach (string value in ModuleDefMD.corlibs)
			{
				for (uint num4 = 1U; num4 <= rows; num4 += 1U)
				{
					AssemblyRef assemblyRef3 = this.ResolveAssemblyRef(num4);
					if (UTF8String.ToSystemStringOrEmpty(assemblyRef3.Name).Equals(value, StringComparison.OrdinalIgnoreCase) && ModuleDef.IsGreaterAssemblyRefVersion(assemblyRef, assemblyRef3))
					{
						assemblyRef = assemblyRef3;
					}
				}
				if (assemblyRef != null)
				{
					return assemblyRef;
				}
			}
			AssemblyDef assembly = base.Assembly;
			if (assembly != null && (assembly.IsCorLib() || base.Find("System.Object", false) != null))
			{
				base.IsCoreLibraryModule = new bool?(true);
				return base.UpdateRowId<AssemblyRefUser>(new AssemblyRefUser(assembly));
			}
			return assemblyRef;
		}

		// Token: 0x06000C2A RID: 3114 RVA: 0x0001E644 File Offset: 0x0001C844
		private AssemblyRef CreateDefaultCorLibAssemblyRef()
		{
			AssemblyRef alternativeCorLibReference = this.GetAlternativeCorLibReference();
			if (alternativeCorLibReference != null)
			{
				return base.UpdateRowId<AssemblyRef>(alternativeCorLibReference);
			}
			if (base.IsClr40)
			{
				return base.UpdateRowId<AssemblyRefUser>(AssemblyRefUser.CreateMscorlibReferenceCLR40());
			}
			if (base.IsClr20)
			{
				return base.UpdateRowId<AssemblyRefUser>(AssemblyRefUser.CreateMscorlibReferenceCLR20());
			}
			if (base.IsClr11)
			{
				return base.UpdateRowId<AssemblyRefUser>(AssemblyRefUser.CreateMscorlibReferenceCLR11());
			}
			if (base.IsClr10)
			{
				return base.UpdateRowId<AssemblyRefUser>(AssemblyRefUser.CreateMscorlibReferenceCLR10());
			}
			return base.UpdateRowId<AssemblyRefUser>(AssemblyRefUser.CreateMscorlibReferenceCLR40());
		}

		// Token: 0x06000C2B RID: 3115 RVA: 0x0001E6C0 File Offset: 0x0001C8C0
		private AssemblyRef GetAlternativeCorLibReference()
		{
			foreach (AssemblyRef assemblyRef in base.GetAssemblyRefs())
			{
				if (ModuleDefMD.IsAssemblyRef(assemblyRef, ModuleDefMD.systemRuntimeName, ModuleDefMD.contractsPublicKeyToken))
				{
					return assemblyRef;
				}
			}
			foreach (AssemblyRef assemblyRef2 in base.GetAssemblyRefs())
			{
				if (ModuleDefMD.IsAssemblyRef(assemblyRef2, ModuleDefMD.corefxName, ModuleDefMD.contractsPublicKeyToken))
				{
					return assemblyRef2;
				}
			}
			return null;
		}

		// Token: 0x06000C2C RID: 3116 RVA: 0x0001E76C File Offset: 0x0001C96C
		private static bool IsAssemblyRef(AssemblyRef asmRef, UTF8String name, PublicKeyToken token)
		{
			if (asmRef.Name != name)
			{
				return false;
			}
			PublicKeyBase publicKeyOrToken = asmRef.PublicKeyOrToken;
			return publicKeyOrToken != null && token.Equals(publicKeyOrToken.Token);
		}

		// Token: 0x06000C2D RID: 3117 RVA: 0x0001E7A4 File Offset: 0x0001C9A4
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			if (disposing)
			{
				MetadataBase metadataBase = this.metadata;
				if (metadataBase != null)
				{
					metadataBase.Dispose();
				}
				this.metadata = null;
			}
		}

		// Token: 0x06000C2E RID: 3118 RVA: 0x0001E7D4 File Offset: 0x0001C9D4
		public override IMDTokenProvider ResolveToken(uint token, GenericParamContext gpContext)
		{
			uint rid = MDToken.ToRID(token);
			switch (MDToken.ToTable(token))
			{
			case Table.Module:
				return this.ResolveModule(rid);
			case Table.TypeRef:
				return this.ResolveTypeRef(rid);
			case Table.TypeDef:
				return this.ResolveTypeDef(rid);
			case Table.Field:
				return this.ResolveField(rid);
			case Table.Method:
				return this.ResolveMethod(rid);
			case Table.Param:
				return this.ResolveParam(rid);
			case Table.InterfaceImpl:
				return this.ResolveInterfaceImpl(rid, gpContext);
			case Table.MemberRef:
				return this.ResolveMemberRef(rid, gpContext);
			case Table.Constant:
				return this.ResolveConstant(rid);
			case Table.DeclSecurity:
				return this.ResolveDeclSecurity(rid);
			case Table.ClassLayout:
				return this.ResolveClassLayout(rid);
			case Table.StandAloneSig:
				return this.ResolveStandAloneSig(rid, gpContext);
			case Table.Event:
				return this.ResolveEvent(rid);
			case Table.Property:
				return this.ResolveProperty(rid);
			case Table.ModuleRef:
				return this.ResolveModuleRef(rid);
			case Table.TypeSpec:
				return this.ResolveTypeSpec(rid, gpContext);
			case Table.ImplMap:
				return this.ResolveImplMap(rid);
			case Table.Assembly:
				return this.ResolveAssembly(rid);
			case Table.AssemblyRef:
				return this.ResolveAssemblyRef(rid);
			case Table.File:
				return this.ResolveFile(rid);
			case Table.ExportedType:
				return this.ResolveExportedType(rid);
			case Table.ManifestResource:
				return this.ResolveManifestResource(rid);
			case Table.GenericParam:
				return this.ResolveGenericParam(rid);
			case Table.MethodSpec:
				return this.ResolveMethodSpec(rid, gpContext);
			case Table.GenericParamConstraint:
				return this.ResolveGenericParamConstraint(rid, gpContext);
			}
			return null;
		}

		// Token: 0x06000C2F RID: 3119 RVA: 0x0001E9D5 File Offset: 0x0001CBD5
		public ModuleDef ResolveModule(uint rid)
		{
			return this.listModuleDefMD[rid - 1U];
		}

		// Token: 0x06000C30 RID: 3120 RVA: 0x0001E9E5 File Offset: 0x0001CBE5
		public TypeRef ResolveTypeRef(uint rid)
		{
			return this.listTypeRefMD[rid - 1U];
		}

		// Token: 0x06000C31 RID: 3121 RVA: 0x0001E9F5 File Offset: 0x0001CBF5
		public TypeDef ResolveTypeDef(uint rid)
		{
			return this.listTypeDefMD[rid - 1U];
		}

		// Token: 0x06000C32 RID: 3122 RVA: 0x0001EA05 File Offset: 0x0001CC05
		public FieldDef ResolveField(uint rid)
		{
			return this.listFieldDefMD[rid - 1U];
		}

		// Token: 0x06000C33 RID: 3123 RVA: 0x0001EA15 File Offset: 0x0001CC15
		public MethodDef ResolveMethod(uint rid)
		{
			return this.listMethodDefMD[rid - 1U];
		}

		// Token: 0x06000C34 RID: 3124 RVA: 0x0001EA25 File Offset: 0x0001CC25
		public ParamDef ResolveParam(uint rid)
		{
			return this.listParamDefMD[rid - 1U];
		}

		// Token: 0x06000C35 RID: 3125 RVA: 0x0001EA38 File Offset: 0x0001CC38
		public InterfaceImpl ResolveInterfaceImpl(uint rid)
		{
			return this.listInterfaceImplMD[rid - 1U, default(GenericParamContext)];
		}

		// Token: 0x06000C36 RID: 3126 RVA: 0x0001EA5C File Offset: 0x0001CC5C
		public InterfaceImpl ResolveInterfaceImpl(uint rid, GenericParamContext gpContext)
		{
			return this.listInterfaceImplMD[rid - 1U, gpContext];
		}

		// Token: 0x06000C37 RID: 3127 RVA: 0x0001EA70 File Offset: 0x0001CC70
		public MemberRef ResolveMemberRef(uint rid)
		{
			return this.listMemberRefMD[rid - 1U, default(GenericParamContext)];
		}

		// Token: 0x06000C38 RID: 3128 RVA: 0x0001EA94 File Offset: 0x0001CC94
		public MemberRef ResolveMemberRef(uint rid, GenericParamContext gpContext)
		{
			return this.listMemberRefMD[rid - 1U, gpContext];
		}

		// Token: 0x06000C39 RID: 3129 RVA: 0x0001EAA5 File Offset: 0x0001CCA5
		public Constant ResolveConstant(uint rid)
		{
			return this.listConstantMD[rid - 1U];
		}

		// Token: 0x06000C3A RID: 3130 RVA: 0x0001EAB5 File Offset: 0x0001CCB5
		public DeclSecurity ResolveDeclSecurity(uint rid)
		{
			return this.listDeclSecurityMD[rid - 1U];
		}

		// Token: 0x06000C3B RID: 3131 RVA: 0x0001EAC5 File Offset: 0x0001CCC5
		public ClassLayout ResolveClassLayout(uint rid)
		{
			return this.listClassLayoutMD[rid - 1U];
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x0001EAD8 File Offset: 0x0001CCD8
		public StandAloneSig ResolveStandAloneSig(uint rid)
		{
			return this.listStandAloneSigMD[rid - 1U, default(GenericParamContext)];
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x0001EAFC File Offset: 0x0001CCFC
		public StandAloneSig ResolveStandAloneSig(uint rid, GenericParamContext gpContext)
		{
			return this.listStandAloneSigMD[rid - 1U, gpContext];
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x0001EB0D File Offset: 0x0001CD0D
		public EventDef ResolveEvent(uint rid)
		{
			return this.listEventDefMD[rid - 1U];
		}

		// Token: 0x06000C3F RID: 3135 RVA: 0x0001EB1D File Offset: 0x0001CD1D
		public PropertyDef ResolveProperty(uint rid)
		{
			return this.listPropertyDefMD[rid - 1U];
		}

		// Token: 0x06000C40 RID: 3136 RVA: 0x0001EB2D File Offset: 0x0001CD2D
		public ModuleRef ResolveModuleRef(uint rid)
		{
			return this.listModuleRefMD[rid - 1U];
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x0001EB40 File Offset: 0x0001CD40
		public TypeSpec ResolveTypeSpec(uint rid)
		{
			return this.listTypeSpecMD[rid - 1U, default(GenericParamContext)];
		}

		// Token: 0x06000C42 RID: 3138 RVA: 0x0001EB64 File Offset: 0x0001CD64
		public TypeSpec ResolveTypeSpec(uint rid, GenericParamContext gpContext)
		{
			return this.listTypeSpecMD[rid - 1U, gpContext];
		}

		// Token: 0x06000C43 RID: 3139 RVA: 0x0001EB75 File Offset: 0x0001CD75
		public ImplMap ResolveImplMap(uint rid)
		{
			return this.listImplMapMD[rid - 1U];
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x0001EB85 File Offset: 0x0001CD85
		public AssemblyDef ResolveAssembly(uint rid)
		{
			return this.listAssemblyDefMD[rid - 1U];
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x0001EB95 File Offset: 0x0001CD95
		public AssemblyRef ResolveAssemblyRef(uint rid)
		{
			return this.listAssemblyRefMD[rid - 1U];
		}

		// Token: 0x06000C46 RID: 3142 RVA: 0x0001EBA5 File Offset: 0x0001CDA5
		public FileDef ResolveFile(uint rid)
		{
			return this.listFileDefMD[rid - 1U];
		}

		// Token: 0x06000C47 RID: 3143 RVA: 0x0001EBB5 File Offset: 0x0001CDB5
		public ExportedType ResolveExportedType(uint rid)
		{
			return this.listExportedTypeMD[rid - 1U];
		}

		// Token: 0x06000C48 RID: 3144 RVA: 0x0001EBC5 File Offset: 0x0001CDC5
		public ManifestResource ResolveManifestResource(uint rid)
		{
			return this.listManifestResourceMD[rid - 1U];
		}

		// Token: 0x06000C49 RID: 3145 RVA: 0x0001EBD5 File Offset: 0x0001CDD5
		public GenericParam ResolveGenericParam(uint rid)
		{
			return this.listGenericParamMD[rid - 1U];
		}

		// Token: 0x06000C4A RID: 3146 RVA: 0x0001EBE8 File Offset: 0x0001CDE8
		public MethodSpec ResolveMethodSpec(uint rid)
		{
			return this.listMethodSpecMD[rid - 1U, default(GenericParamContext)];
		}

		// Token: 0x06000C4B RID: 3147 RVA: 0x0001EC0C File Offset: 0x0001CE0C
		public MethodSpec ResolveMethodSpec(uint rid, GenericParamContext gpContext)
		{
			return this.listMethodSpecMD[rid - 1U, gpContext];
		}

		// Token: 0x06000C4C RID: 3148 RVA: 0x0001EC20 File Offset: 0x0001CE20
		public GenericParamConstraint ResolveGenericParamConstraint(uint rid)
		{
			return this.listGenericParamConstraintMD[rid - 1U, default(GenericParamContext)];
		}

		// Token: 0x06000C4D RID: 3149 RVA: 0x0001EC44 File Offset: 0x0001CE44
		public GenericParamConstraint ResolveGenericParamConstraint(uint rid, GenericParamContext gpContext)
		{
			return this.listGenericParamConstraintMD[rid - 1U, gpContext];
		}

		// Token: 0x06000C4E RID: 3150 RVA: 0x0001EC58 File Offset: 0x0001CE58
		public ITypeDefOrRef ResolveTypeDefOrRef(uint codedToken)
		{
			return this.ResolveTypeDefOrRef(codedToken, default(GenericParamContext));
		}

		// Token: 0x06000C4F RID: 3151 RVA: 0x0001EC78 File Offset: 0x0001CE78
		public ITypeDefOrRef ResolveTypeDefOrRef(uint codedToken, GenericParamContext gpContext)
		{
			uint token;
			if (!CodedToken.TypeDefOrRef.Decode(codedToken, out token))
			{
				return null;
			}
			uint rid = MDToken.ToRID(token);
			Table table = MDToken.ToTable(token);
			ITypeDefOrRef result;
			if (table != Table.TypeRef)
			{
				if (table != Table.TypeDef)
				{
					if (table != Table.TypeSpec)
					{
						result = null;
					}
					else
					{
						result = this.ResolveTypeSpec(rid, gpContext);
					}
				}
				else
				{
					result = this.ResolveTypeDef(rid);
				}
			}
			else
			{
				result = this.ResolveTypeRef(rid);
			}
			return result;
		}

		// Token: 0x06000C50 RID: 3152 RVA: 0x0001ECD8 File Offset: 0x0001CED8
		public IHasConstant ResolveHasConstant(uint codedToken)
		{
			uint token;
			if (!CodedToken.HasConstant.Decode(codedToken, out token))
			{
				return null;
			}
			uint rid = MDToken.ToRID(token);
			Table table = MDToken.ToTable(token);
			IHasConstant result;
			if (table != Table.Field)
			{
				if (table != Table.Param)
				{
					if (table != Table.Property)
					{
						result = null;
					}
					else
					{
						result = this.ResolveProperty(rid);
					}
				}
				else
				{
					result = this.ResolveParam(rid);
				}
			}
			else
			{
				result = this.ResolveField(rid);
			}
			return result;
		}

		// Token: 0x06000C51 RID: 3153 RVA: 0x0001ED34 File Offset: 0x0001CF34
		public IHasCustomAttribute ResolveHasCustomAttribute(uint codedToken)
		{
			return this.ResolveHasCustomAttribute(codedToken, default(GenericParamContext));
		}

		// Token: 0x06000C52 RID: 3154 RVA: 0x0001ED54 File Offset: 0x0001CF54
		public IHasCustomAttribute ResolveHasCustomAttribute(uint codedToken, GenericParamContext gpContext)
		{
			uint token;
			if (!CodedToken.HasCustomAttribute.Decode(codedToken, out token))
			{
				return null;
			}
			uint rid = MDToken.ToRID(token);
			Table table = MDToken.ToTable(token);
			switch (table)
			{
			case Table.Module:
				return this.ResolveModule(rid);
			case Table.TypeRef:
				return this.ResolveTypeRef(rid);
			case Table.TypeDef:
				return this.ResolveTypeDef(rid);
			case Table.FieldPtr:
			case Table.MethodPtr:
			case Table.ParamPtr:
			case Table.Constant:
			case Table.CustomAttribute:
			case Table.FieldMarshal:
			case Table.ClassLayout:
			case Table.FieldLayout:
			case Table.EventMap:
			case Table.EventPtr:
				break;
			case Table.Field:
				return this.ResolveField(rid);
			case Table.Method:
				return this.ResolveMethod(rid);
			case Table.Param:
				return this.ResolveParam(rid);
			case Table.InterfaceImpl:
				return this.ResolveInterfaceImpl(rid, gpContext);
			case Table.MemberRef:
				return this.ResolveMemberRef(rid, gpContext);
			case Table.DeclSecurity:
				return this.ResolveDeclSecurity(rid);
			case Table.StandAloneSig:
				return this.ResolveStandAloneSig(rid, gpContext);
			case Table.Event:
				return this.ResolveEvent(rid);
			default:
				switch (table)
				{
				case Table.Property:
					return this.ResolveProperty(rid);
				case Table.MethodSemantics:
				case Table.MethodImpl:
					break;
				case Table.ModuleRef:
					return this.ResolveModuleRef(rid);
				case Table.TypeSpec:
					return this.ResolveTypeSpec(rid, gpContext);
				default:
					switch (table)
					{
					case Table.Assembly:
						return this.ResolveAssembly(rid);
					case Table.AssemblyRef:
						return this.ResolveAssemblyRef(rid);
					case Table.File:
						return this.ResolveFile(rid);
					case Table.ExportedType:
						return this.ResolveExportedType(rid);
					case Table.ManifestResource:
						return this.ResolveManifestResource(rid);
					case Table.GenericParam:
						return this.ResolveGenericParam(rid);
					case Table.MethodSpec:
						return this.ResolveMethodSpec(rid, gpContext);
					case Table.GenericParamConstraint:
						return this.ResolveGenericParamConstraint(rid, gpContext);
					}
					break;
				}
				break;
			}
			return null;
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x0001EF3C File Offset: 0x0001D13C
		public IHasFieldMarshal ResolveHasFieldMarshal(uint codedToken)
		{
			uint token;
			if (!CodedToken.HasFieldMarshal.Decode(codedToken, out token))
			{
				return null;
			}
			uint rid = MDToken.ToRID(token);
			Table table = MDToken.ToTable(token);
			IHasFieldMarshal result;
			if (table != Table.Field)
			{
				if (table != Table.Param)
				{
					result = null;
				}
				else
				{
					result = this.ResolveParam(rid);
				}
			}
			else
			{
				result = this.ResolveField(rid);
			}
			return result;
		}

		// Token: 0x06000C54 RID: 3156 RVA: 0x0001EF8C File Offset: 0x0001D18C
		public IHasDeclSecurity ResolveHasDeclSecurity(uint codedToken)
		{
			uint token;
			if (!CodedToken.HasDeclSecurity.Decode(codedToken, out token))
			{
				return null;
			}
			uint rid = MDToken.ToRID(token);
			Table table = MDToken.ToTable(token);
			IHasDeclSecurity result;
			if (table != Table.TypeDef)
			{
				if (table != Table.Method)
				{
					if (table != Table.Assembly)
					{
						result = null;
					}
					else
					{
						result = this.ResolveAssembly(rid);
					}
				}
				else
				{
					result = this.ResolveMethod(rid);
				}
			}
			else
			{
				result = this.ResolveTypeDef(rid);
			}
			return result;
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x0001EFE8 File Offset: 0x0001D1E8
		public IMemberRefParent ResolveMemberRefParent(uint codedToken)
		{
			return this.ResolveMemberRefParent(codedToken, default(GenericParamContext));
		}

		// Token: 0x06000C56 RID: 3158 RVA: 0x0001F008 File Offset: 0x0001D208
		public IMemberRefParent ResolveMemberRefParent(uint codedToken, GenericParamContext gpContext)
		{
			uint token;
			if (!CodedToken.MemberRefParent.Decode(codedToken, out token))
			{
				return null;
			}
			uint rid = MDToken.ToRID(token);
			Table table = MDToken.ToTable(token);
			if (table <= Table.TypeDef)
			{
				if (table == Table.TypeRef)
				{
					return this.ResolveTypeRef(rid);
				}
				if (table == Table.TypeDef)
				{
					return this.ResolveTypeDef(rid);
				}
			}
			else
			{
				if (table == Table.Method)
				{
					return this.ResolveMethod(rid);
				}
				if (table == Table.ModuleRef)
				{
					return this.ResolveModuleRef(rid);
				}
				if (table == Table.TypeSpec)
				{
					return this.ResolveTypeSpec(rid, gpContext);
				}
			}
			return null;
		}

		// Token: 0x06000C57 RID: 3159 RVA: 0x0001F088 File Offset: 0x0001D288
		public IHasSemantic ResolveHasSemantic(uint codedToken)
		{
			uint token;
			if (!CodedToken.HasSemantic.Decode(codedToken, out token))
			{
				return null;
			}
			uint rid = MDToken.ToRID(token);
			Table table = MDToken.ToTable(token);
			IHasSemantic result;
			if (table != Table.Event)
			{
				if (table != Table.Property)
				{
					result = null;
				}
				else
				{
					result = this.ResolveProperty(rid);
				}
			}
			else
			{
				result = this.ResolveEvent(rid);
			}
			return result;
		}

		// Token: 0x06000C58 RID: 3160 RVA: 0x0001F0D8 File Offset: 0x0001D2D8
		public IMethodDefOrRef ResolveMethodDefOrRef(uint codedToken)
		{
			return this.ResolveMethodDefOrRef(codedToken, default(GenericParamContext));
		}

		// Token: 0x06000C59 RID: 3161 RVA: 0x0001F0F8 File Offset: 0x0001D2F8
		public IMethodDefOrRef ResolveMethodDefOrRef(uint codedToken, GenericParamContext gpContext)
		{
			uint token;
			if (!CodedToken.MethodDefOrRef.Decode(codedToken, out token))
			{
				return null;
			}
			uint rid = MDToken.ToRID(token);
			Table table = MDToken.ToTable(token);
			IMethodDefOrRef result;
			if (table != Table.Method)
			{
				if (table != Table.MemberRef)
				{
					result = null;
				}
				else
				{
					result = this.ResolveMemberRef(rid, gpContext);
				}
			}
			else
			{
				result = this.ResolveMethod(rid);
			}
			return result;
		}

		// Token: 0x06000C5A RID: 3162 RVA: 0x0001F148 File Offset: 0x0001D348
		public IMemberForwarded ResolveMemberForwarded(uint codedToken)
		{
			uint token;
			if (!CodedToken.MemberForwarded.Decode(codedToken, out token))
			{
				return null;
			}
			uint rid = MDToken.ToRID(token);
			Table table = MDToken.ToTable(token);
			IMemberForwarded result;
			if (table != Table.Field)
			{
				if (table != Table.Method)
				{
					result = null;
				}
				else
				{
					result = this.ResolveMethod(rid);
				}
			}
			else
			{
				result = this.ResolveField(rid);
			}
			return result;
		}

		// Token: 0x06000C5B RID: 3163 RVA: 0x0001F198 File Offset: 0x0001D398
		public IImplementation ResolveImplementation(uint codedToken)
		{
			uint token;
			if (!CodedToken.Implementation.Decode(codedToken, out token))
			{
				return null;
			}
			uint rid = MDToken.ToRID(token);
			switch (MDToken.ToTable(token))
			{
			case Table.AssemblyRef:
				return this.ResolveAssemblyRef(rid);
			case Table.File:
				return this.ResolveFile(rid);
			case Table.ExportedType:
				return this.ResolveExportedType(rid);
			}
			return null;
		}

		// Token: 0x06000C5C RID: 3164 RVA: 0x0001F204 File Offset: 0x0001D404
		public ICustomAttributeType ResolveCustomAttributeType(uint codedToken)
		{
			return this.ResolveCustomAttributeType(codedToken, default(GenericParamContext));
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x0001F224 File Offset: 0x0001D424
		public ICustomAttributeType ResolveCustomAttributeType(uint codedToken, GenericParamContext gpContext)
		{
			uint token;
			if (!CodedToken.CustomAttributeType.Decode(codedToken, out token))
			{
				return null;
			}
			uint rid = MDToken.ToRID(token);
			Table table = MDToken.ToTable(token);
			ICustomAttributeType result;
			if (table != Table.Method)
			{
				if (table != Table.MemberRef)
				{
					result = null;
				}
				else
				{
					result = this.ResolveMemberRef(rid, gpContext);
				}
			}
			else
			{
				result = this.ResolveMethod(rid);
			}
			return result;
		}

		// Token: 0x06000C5E RID: 3166 RVA: 0x0001F274 File Offset: 0x0001D474
		public IResolutionScope ResolveResolutionScope(uint codedToken)
		{
			uint token;
			if (!CodedToken.ResolutionScope.Decode(codedToken, out token))
			{
				return null;
			}
			uint rid = MDToken.ToRID(token);
			Table table = MDToken.ToTable(token);
			if (table <= Table.TypeRef)
			{
				if (table == Table.Module)
				{
					return this.ResolveModule(rid);
				}
				if (table == Table.TypeRef)
				{
					return this.ResolveTypeRef(rid);
				}
			}
			else
			{
				if (table == Table.ModuleRef)
				{
					return this.ResolveModuleRef(rid);
				}
				if (table == Table.AssemblyRef)
				{
					return this.ResolveAssemblyRef(rid);
				}
			}
			return null;
		}

		// Token: 0x06000C5F RID: 3167 RVA: 0x0001F2E4 File Offset: 0x0001D4E4
		public ITypeOrMethodDef ResolveTypeOrMethodDef(uint codedToken)
		{
			uint token;
			if (!CodedToken.TypeOrMethodDef.Decode(codedToken, out token))
			{
				return null;
			}
			uint rid = MDToken.ToRID(token);
			Table table = MDToken.ToTable(token);
			ITypeOrMethodDef result;
			if (table != Table.TypeDef)
			{
				if (table != Table.Method)
				{
					result = null;
				}
				else
				{
					result = this.ResolveMethod(rid);
				}
			}
			else
			{
				result = this.ResolveTypeDef(rid);
			}
			return result;
		}

		// Token: 0x06000C60 RID: 3168 RVA: 0x0001F334 File Offset: 0x0001D534
		public CallingConventionSig ReadSignature(uint sig)
		{
			return SignatureReader.ReadSig(this, sig, default(GenericParamContext));
		}

		// Token: 0x06000C61 RID: 3169 RVA: 0x0001F351 File Offset: 0x0001D551
		public CallingConventionSig ReadSignature(uint sig, GenericParamContext gpContext)
		{
			return SignatureReader.ReadSig(this, sig, gpContext);
		}

		// Token: 0x06000C62 RID: 3170 RVA: 0x0001F35C File Offset: 0x0001D55C
		public TypeSig ReadTypeSignature(uint sig)
		{
			return SignatureReader.ReadTypeSig(this, sig, default(GenericParamContext));
		}

		// Token: 0x06000C63 RID: 3171 RVA: 0x0001F379 File Offset: 0x0001D579
		public TypeSig ReadTypeSignature(uint sig, GenericParamContext gpContext)
		{
			return SignatureReader.ReadTypeSig(this, sig, gpContext);
		}

		// Token: 0x06000C64 RID: 3172 RVA: 0x0001F384 File Offset: 0x0001D584
		public TypeSig ReadTypeSignature(uint sig, out byte[] extraData)
		{
			return SignatureReader.ReadTypeSig(this, sig, default(GenericParamContext), out extraData);
		}

		// Token: 0x06000C65 RID: 3173 RVA: 0x0001F3A2 File Offset: 0x0001D5A2
		public TypeSig ReadTypeSignature(uint sig, GenericParamContext gpContext, out byte[] extraData)
		{
			return SignatureReader.ReadTypeSig(this, sig, gpContext, out extraData);
		}

		// Token: 0x06000C66 RID: 3174 RVA: 0x0001F3B0 File Offset: 0x0001D5B0
		internal MarshalType ReadMarshalType(Table table, uint rid, GenericParamContext gpContext)
		{
			RawFieldMarshalRow rawFieldMarshalRow;
			if (!this.TablesStream.TryReadFieldMarshalRow(this.Metadata.GetFieldMarshalRid(table, rid), out rawFieldMarshalRow))
			{
				return null;
			}
			return MarshalBlobReader.Read(this, rawFieldMarshalRow.NativeType, gpContext);
		}

		// Token: 0x06000C67 RID: 3175 RVA: 0x0001F3E8 File Offset: 0x0001D5E8
		public CilBody ReadCilBody(IList<Parameter> parameters, RVA rva)
		{
			return this.ReadCilBody(parameters, rva, default(GenericParamContext));
		}

		// Token: 0x06000C68 RID: 3176 RVA: 0x0001F408 File Offset: 0x0001D608
		public CilBody ReadCilBody(IList<Parameter> parameters, RVA rva, GenericParamContext gpContext)
		{
			if (rva == (RVA)0U)
			{
				return new CilBody();
			}
			DataReader reader = this.metadata.PEImage.CreateReader();
			reader.Position = (uint)this.metadata.PEImage.ToFileOffset(rva);
			return MethodBodyReader.CreateCilBody(this, reader, parameters, gpContext);
		}

		// Token: 0x06000C69 RID: 3177 RVA: 0x0001F450 File Offset: 0x0001D650
		internal TypeDef GetOwnerType(FieldDefMD field)
		{
			return this.ResolveTypeDef(this.Metadata.GetOwnerTypeOfField(field.OrigRid));
		}

		// Token: 0x06000C6A RID: 3178 RVA: 0x0001F469 File Offset: 0x0001D669
		internal TypeDef GetOwnerType(MethodDefMD method)
		{
			return this.ResolveTypeDef(this.Metadata.GetOwnerTypeOfMethod(method.OrigRid));
		}

		// Token: 0x06000C6B RID: 3179 RVA: 0x0001F482 File Offset: 0x0001D682
		internal TypeDef GetOwnerType(EventDefMD evt)
		{
			return this.ResolveTypeDef(this.Metadata.GetOwnerTypeOfEvent(evt.OrigRid));
		}

		// Token: 0x06000C6C RID: 3180 RVA: 0x0001F49B File Offset: 0x0001D69B
		internal TypeDef GetOwnerType(PropertyDefMD property)
		{
			return this.ResolveTypeDef(this.Metadata.GetOwnerTypeOfProperty(property.OrigRid));
		}

		// Token: 0x06000C6D RID: 3181 RVA: 0x0001F4B4 File Offset: 0x0001D6B4
		internal ITypeOrMethodDef GetOwner(GenericParamMD gp)
		{
			return this.ResolveTypeOrMethodDef(this.Metadata.GetOwnerOfGenericParam(gp.OrigRid));
		}

		// Token: 0x06000C6E RID: 3182 RVA: 0x0001F4CD File Offset: 0x0001D6CD
		internal GenericParam GetOwner(GenericParamConstraintMD gpc)
		{
			return this.ResolveGenericParam(this.Metadata.GetOwnerOfGenericParamConstraint(gpc.OrigRid));
		}

		// Token: 0x06000C6F RID: 3183 RVA: 0x0001F4E6 File Offset: 0x0001D6E6
		internal MethodDef GetOwner(ParamDefMD pd)
		{
			return this.ResolveMethod(this.Metadata.GetOwnerOfParam(pd.OrigRid));
		}

		// Token: 0x06000C70 RID: 3184 RVA: 0x0001F500 File Offset: 0x0001D700
		internal ModuleDefMD ReadModule(uint fileRid, AssemblyDef owner)
		{
			FileDef fileDef = this.ResolveFile(fileRid);
			if (fileDef == null)
			{
				return null;
			}
			if (!fileDef.ContainsMetadata)
			{
				return null;
			}
			string validFilename = ModuleDefMD.GetValidFilename(this.GetBaseDirectoryOfImage(), UTF8String.ToSystemString(fileDef.Name));
			if (validFilename == null)
			{
				return null;
			}
			ModuleDefMD moduleDefMD;
			try
			{
				moduleDefMD = ModuleDefMD.Load(validFilename, null);
			}
			catch
			{
				moduleDefMD = null;
			}
			if (moduleDefMD != null)
			{
				moduleDefMD.context = this.context;
				AssemblyDef assembly = moduleDefMD.Assembly;
				if (assembly != null && assembly != owner)
				{
					assembly.Modules.Remove(moduleDefMD);
				}
			}
			return moduleDefMD;
		}

		// Token: 0x06000C71 RID: 3185 RVA: 0x0001F58C File Offset: 0x0001D78C
		internal RidList GetModuleRidList()
		{
			if (this.moduleRidList == null)
			{
				this.InitializeModuleList();
			}
			return this.moduleRidList.Value;
		}

		// Token: 0x06000C72 RID: 3186 RVA: 0x0001F5A8 File Offset: 0x0001D7A8
		private void InitializeModuleList()
		{
			if (this.moduleRidList != null)
			{
				return;
			}
			uint rows = this.TablesStream.FileTable.Rows;
			List<uint> list = new List<uint>((int)rows);
			string baseDirectoryOfImage = this.GetBaseDirectoryOfImage();
			for (uint num = 1U; num <= rows; num += 1U)
			{
				FileDef fileDef = this.ResolveFile(num);
				if (fileDef != null && fileDef.ContainsMetadata && ModuleDefMD.GetValidFilename(baseDirectoryOfImage, UTF8String.ToSystemString(fileDef.Name)) != null)
				{
					list.Add(num);
				}
			}
			Interlocked.CompareExchange<StrongBox<RidList>>(ref this.moduleRidList, new StrongBox<RidList>(RidList.Create(list)), null);
		}

		// Token: 0x06000C73 RID: 3187 RVA: 0x0001F634 File Offset: 0x0001D834
		private static string GetValidFilename(string baseDir, string name)
		{
			if (baseDir == null)
			{
				return null;
			}
			string text;
			try
			{
				if (name.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
				{
					return null;
				}
				text = Path.Combine(baseDir, name);
				if (text != Path.GetFullPath(text))
				{
					return null;
				}
				if (!File.Exists(text))
				{
					return null;
				}
			}
			catch
			{
				return null;
			}
			return text;
		}

		// Token: 0x06000C74 RID: 3188 RVA: 0x0001F69C File Offset: 0x0001D89C
		private string GetBaseDirectoryOfImage()
		{
			string location = base.Location;
			if (string.IsNullOrEmpty(location))
			{
				return null;
			}
			try
			{
				return Path.GetDirectoryName(location);
			}
			catch (IOException)
			{
			}
			catch (ArgumentException)
			{
			}
			return null;
		}

		// Token: 0x06000C75 RID: 3189 RVA: 0x0001F6EC File Offset: 0x0001D8EC
		private Resource CreateResource(uint rid)
		{
			RawManifestResourceRow rawManifestResourceRow;
			if (!this.TablesStream.TryReadManifestResourceRow(rid, out rawManifestResourceRow))
			{
				return new EmbeddedResource(UTF8String.Empty, Array2.Empty<byte>(), (ManifestResourceAttributes)0U)
				{
					Rid = rid
				};
			}
			MDToken mdtoken;
			if (!CodedToken.Implementation.Decode(rawManifestResourceRow.Implementation, out mdtoken))
			{
				return new EmbeddedResource(UTF8String.Empty, Array2.Empty<byte>(), (ManifestResourceAttributes)0U)
				{
					Rid = rid
				};
			}
			ManifestResource manifestResource = this.ResolveManifestResource(rid);
			if (manifestResource == null)
			{
				return new EmbeddedResource(UTF8String.Empty, Array2.Empty<byte>(), (ManifestResourceAttributes)0U)
				{
					Rid = rid
				};
			}
			if (mdtoken.Rid == 0U)
			{
				DataReaderFactory dataReaderFactory;
				uint offset;
				uint length;
				if (this.TryCreateResourceStream(manifestResource.Offset, out dataReaderFactory, out offset, out length))
				{
					return new EmbeddedResource(manifestResource.Name, dataReaderFactory, offset, length, manifestResource.Flags)
					{
						Rid = rid,
						Offset = new uint?(manifestResource.Offset)
					};
				}
				return new EmbeddedResource(manifestResource.Name, Array2.Empty<byte>(), manifestResource.Flags)
				{
					Rid = rid,
					Offset = new uint?(manifestResource.Offset)
				};
			}
			else
			{
				FileDef fileDef = manifestResource.Implementation as FileDef;
				if (fileDef != null)
				{
					return new LinkedResource(manifestResource.Name, fileDef, manifestResource.Flags)
					{
						Rid = rid,
						Offset = new uint?(manifestResource.Offset)
					};
				}
				AssemblyRef assemblyRef = manifestResource.Implementation as AssemblyRef;
				if (assemblyRef != null)
				{
					return new AssemblyLinkedResource(manifestResource.Name, assemblyRef, manifestResource.Flags)
					{
						Rid = rid,
						Offset = new uint?(manifestResource.Offset)
					};
				}
				return new EmbeddedResource(manifestResource.Name, Array2.Empty<byte>(), manifestResource.Flags)
				{
					Rid = rid,
					Offset = new uint?(manifestResource.Offset)
				};
			}
		}

		// Token: 0x06000C76 RID: 3190 RVA: 0x0001F894 File Offset: 0x0001DA94
		[HandleProcessCorruptedStateExceptions]
		[SecurityCritical]
		private bool TryCreateResourceStream(uint offset, out DataReaderFactory dataReaderFactory, out uint resourceOffset, out uint resourceLength)
		{
			dataReaderFactory = null;
			resourceOffset = 0U;
			resourceLength = 0U;
			try
			{
				IPEImage peimage = this.metadata.PEImage;
				ImageDataDirectory resources = this.metadata.ImageCor20Header.Resources;
				if (resources.VirtualAddress == (RVA)0U || resources.Size == 0U)
				{
					return false;
				}
				DataReader dataReader = peimage.CreateReader();
				uint num = (uint)peimage.ToFileOffset(resources.VirtualAddress);
				if (num == 0U || (ulong)num + (ulong)offset > (ulong)-1)
				{
					return false;
				}
				if ((ulong)offset + 4UL > (ulong)resources.Size)
				{
					return false;
				}
				if ((ulong)num + (ulong)offset + 4UL > (ulong)dataReader.Length)
				{
					return false;
				}
				dataReader.Position = num + offset;
				resourceLength = dataReader.ReadUInt32();
				resourceOffset = dataReader.Position;
				if (resourceLength == 0U || (ulong)dataReader.Position + (ulong)resourceLength > (ulong)dataReader.Length)
				{
					return false;
				}
				if ((ulong)dataReader.Position - (ulong)num + (ulong)resourceLength - 1UL >= (ulong)resources.Size)
				{
					return false;
				}
				if (peimage.MayHaveInvalidAddresses)
				{
					DataReader dataReader2 = peimage.CreateReader((FileOffset)dataReader.Position, resourceLength);
					while (dataReader2.Position < dataReader2.Length)
					{
						dataReader2.ReadByte();
						dataReader2.Position += Math.Min(dataReader2.BytesLeft, 4096U);
					}
					dataReader2.Position = dataReader2.Length - 1U;
					dataReader2.ReadByte();
				}
				dataReaderFactory = peimage.DataReaderFactory;
				return true;
			}
			catch (IOException)
			{
			}
			catch (AccessViolationException)
			{
			}
			return false;
		}

		// Token: 0x06000C77 RID: 3191 RVA: 0x0001FA54 File Offset: 0x0001DC54
		public CustomAttribute ReadCustomAttribute(uint caRid)
		{
			return this.ReadCustomAttribute(caRid, default(GenericParamContext));
		}

		// Token: 0x06000C78 RID: 3192 RVA: 0x0001FA74 File Offset: 0x0001DC74
		public CustomAttribute ReadCustomAttribute(uint caRid, GenericParamContext gpContext)
		{
			RawCustomAttributeRow rawCustomAttributeRow;
			if (!this.TablesStream.TryReadCustomAttributeRow(caRid, out rawCustomAttributeRow))
			{
				return null;
			}
			return CustomAttributeReader.Read(this, this.ResolveCustomAttributeType(rawCustomAttributeRow.Type, gpContext), rawCustomAttributeRow.Value, gpContext);
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x0001FAB0 File Offset: 0x0001DCB0
		public byte[] ReadDataAt(RVA rva, int size)
		{
			if (size < 0)
			{
				return null;
			}
			DataReader dataReader = this.Metadata.PEImage.CreateReader(rva, (uint)size);
			if ((ulong)dataReader.Length < (ulong)((long)size))
			{
				return null;
			}
			return dataReader.ReadBytes(size);
		}

		// Token: 0x06000C7A RID: 3194 RVA: 0x0001FAEC File Offset: 0x0001DCEC
		public RVA GetNativeEntryPoint()
		{
			dnlib.DotNet.MD.ImageCor20Header imageCor20Header = this.Metadata.ImageCor20Header;
			if ((imageCor20Header.Flags & ComImageFlags.NativeEntryPoint) == (ComImageFlags)0U)
			{
				return (RVA)0U;
			}
			return (RVA)imageCor20Header.EntryPointToken_or_RVA;
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x0001FB18 File Offset: 0x0001DD18
		public IManagedEntryPoint GetManagedEntryPoint()
		{
			dnlib.DotNet.MD.ImageCor20Header imageCor20Header = this.Metadata.ImageCor20Header;
			if ((imageCor20Header.Flags & ComImageFlags.NativeEntryPoint) != (ComImageFlags)0U)
			{
				return null;
			}
			return base.ResolveToken(imageCor20Header.EntryPointToken_or_RVA) as IManagedEntryPoint;
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x0001FB4F File Offset: 0x0001DD4F
		internal FieldDefMD ReadField(uint rid)
		{
			return new FieldDefMD(this, rid);
		}

		// Token: 0x06000C7D RID: 3197 RVA: 0x0001FB58 File Offset: 0x0001DD58
		internal MethodDefMD ReadMethod(uint rid)
		{
			return new MethodDefMD(this, rid);
		}

		// Token: 0x06000C7E RID: 3198 RVA: 0x0001FB61 File Offset: 0x0001DD61
		internal EventDefMD ReadEvent(uint rid)
		{
			return new EventDefMD(this, rid);
		}

		// Token: 0x06000C7F RID: 3199 RVA: 0x0001FB6A File Offset: 0x0001DD6A
		internal PropertyDefMD ReadProperty(uint rid)
		{
			return new PropertyDefMD(this, rid);
		}

		// Token: 0x06000C80 RID: 3200 RVA: 0x0001FB73 File Offset: 0x0001DD73
		internal ParamDefMD ReadParam(uint rid)
		{
			return new ParamDefMD(this, rid);
		}

		// Token: 0x06000C81 RID: 3201 RVA: 0x0001FB7C File Offset: 0x0001DD7C
		internal GenericParamMD ReadGenericParam(uint rid)
		{
			return new GenericParamMD(this, rid);
		}

		// Token: 0x06000C82 RID: 3202 RVA: 0x0001FB88 File Offset: 0x0001DD88
		internal GenericParamConstraintMD ReadGenericParamConstraint(uint rid)
		{
			return new GenericParamConstraintMD(this, rid, default(GenericParamContext));
		}

		// Token: 0x06000C83 RID: 3203 RVA: 0x0001FBA5 File Offset: 0x0001DDA5
		internal GenericParamConstraintMD ReadGenericParamConstraint(uint rid, GenericParamContext gpContext)
		{
			return new GenericParamConstraintMD(this, rid, gpContext);
		}

		// Token: 0x06000C84 RID: 3204 RVA: 0x0001FBB0 File Offset: 0x0001DDB0
		internal dnlib.DotNet.Emit.MethodBody ReadMethodBody(MethodDefMD method, RVA rva, MethodImplAttributes implAttrs, GenericParamContext gpContext)
		{
			IMethodDecrypter methodDecrypter = this.methodDecrypter;
			dnlib.DotNet.Emit.MethodBody methodBody;
			if (methodDecrypter != null && methodDecrypter.GetMethodBody(method.OrigRid, rva, method.Parameters, gpContext, out methodBody))
			{
				CilBody cilBody = methodBody as CilBody;
				if (cilBody != null)
				{
					return this.InitializeBodyFromPdb(method, cilBody);
				}
				return methodBody;
			}
			else
			{
				if (rva == (RVA)0U)
				{
					return null;
				}
				MethodImplAttributes methodImplAttributes = implAttrs & MethodImplAttributes.CodeTypeMask;
				if (methodImplAttributes == MethodImplAttributes.IL)
				{
					return this.InitializeBodyFromPdb(method, this.ReadCilBody(method.Parameters, rva, gpContext));
				}
				if (methodImplAttributes == MethodImplAttributes.Native)
				{
					return new NativeMethodBody(rva);
				}
				return null;
			}
		}

		// Token: 0x06000C85 RID: 3205 RVA: 0x0001FC24 File Offset: 0x0001DE24
		private CilBody InitializeBodyFromPdb(MethodDefMD method, CilBody body)
		{
			PdbState pdbState = this.pdbState;
			if (pdbState != null)
			{
				pdbState.InitializeMethodBody(this, method, body);
			}
			return body;
		}

		// Token: 0x06000C86 RID: 3206 RVA: 0x0001FC48 File Offset: 0x0001DE48
		internal void InitializeCustomDebugInfos(MethodDefMD method, CilBody body, IList<PdbCustomDebugInfo> customDebugInfos)
		{
			if (body == null)
			{
				return;
			}
			PdbState pdbState = this.pdbState;
			if (pdbState != null)
			{
				pdbState.InitializeCustomDebugInfos(method, body, customDebugInfos);
			}
		}

		// Token: 0x06000C87 RID: 3207 RVA: 0x0001FC6C File Offset: 0x0001DE6C
		public string ReadUserString(uint token)
		{
			IStringDecrypter stringDecrypter = this.stringDecrypter;
			if (stringDecrypter != null)
			{
				string text = stringDecrypter.ReadUserString(token);
				if (text != null)
				{
					return text;
				}
			}
			return this.USStream.ReadNoNull(token & 16777215U);
		}

		// Token: 0x06000C88 RID: 3208 RVA: 0x0001FCA2 File Offset: 0x0001DEA2
		internal MethodExportInfo GetExportInfo(uint methodRid)
		{
			if (this.methodExportInfoProvider == null)
			{
				this.InitializeMethodExportInfoProvider();
			}
			return this.methodExportInfoProvider.GetMethodExportInfo(100663296U + methodRid);
		}

		// Token: 0x06000C89 RID: 3209 RVA: 0x0001FCC4 File Offset: 0x0001DEC4
		private void InitializeMethodExportInfoProvider()
		{
			Interlocked.CompareExchange<MethodExportInfoProvider>(ref this.methodExportInfoProvider, new MethodExportInfoProvider(this), null);
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x0001FCD9 File Offset: 0x0001DED9
		public void NativeWrite(string filename)
		{
			this.NativeWrite(filename, null);
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x0001FCE3 File Offset: 0x0001DEE3
		public void NativeWrite(string filename, NativeModuleWriterOptions options)
		{
			new NativeModuleWriter(this, options ?? new NativeModuleWriterOptions(this, true)).Write(filename);
		}

		// Token: 0x06000C8C RID: 3212 RVA: 0x0001FCFD File Offset: 0x0001DEFD
		public void NativeWrite(Stream dest)
		{
			this.NativeWrite(dest, null);
		}

		// Token: 0x06000C8D RID: 3213 RVA: 0x0001FD07 File Offset: 0x0001DF07
		public void NativeWrite(Stream dest, NativeModuleWriterOptions options)
		{
			new NativeModuleWriter(this, options ?? new NativeModuleWriterOptions(this, true)).Write(dest);
		}

		// Token: 0x06000C8E RID: 3214 RVA: 0x0001FD24 File Offset: 0x0001DF24
		public byte[] ReadBlob(uint token)
		{
			uint rid = MDToken.ToRID(token);
			Table table = MDToken.ToTable(token);
			RawFileRow rawFileRow;
			if (table <= Table.TypeSpec)
			{
				switch (table)
				{
				case Table.Field:
				{
					RawFieldRow rawFieldRow;
					if (this.TablesStream.TryReadFieldRow(rid, out rawFieldRow))
					{
						return this.BlobStream.Read(rawFieldRow.Signature);
					}
					break;
				}
				case Table.MethodPtr:
				case Table.ParamPtr:
				case Table.Param:
				case Table.InterfaceImpl:
				case Table.ClassLayout:
				case Table.FieldLayout:
					break;
				case Table.Method:
				{
					RawMethodRow rawMethodRow;
					if (this.TablesStream.TryReadMethodRow(rid, out rawMethodRow))
					{
						return this.BlobStream.Read(rawMethodRow.Signature);
					}
					break;
				}
				case Table.MemberRef:
				{
					RawMemberRefRow rawMemberRefRow;
					if (this.TablesStream.TryReadMemberRefRow(rid, out rawMemberRefRow))
					{
						return this.BlobStream.Read(rawMemberRefRow.Signature);
					}
					break;
				}
				case Table.Constant:
				{
					RawConstantRow rawConstantRow;
					if (this.TablesStream.TryReadConstantRow(rid, out rawConstantRow))
					{
						return this.BlobStream.Read(rawConstantRow.Value);
					}
					break;
				}
				case Table.CustomAttribute:
				{
					RawCustomAttributeRow rawCustomAttributeRow;
					if (this.TablesStream.TryReadCustomAttributeRow(rid, out rawCustomAttributeRow))
					{
						return this.BlobStream.Read(rawCustomAttributeRow.Value);
					}
					break;
				}
				case Table.FieldMarshal:
				{
					RawFieldMarshalRow rawFieldMarshalRow;
					if (this.TablesStream.TryReadFieldMarshalRow(rid, out rawFieldMarshalRow))
					{
						return this.BlobStream.Read(rawFieldMarshalRow.NativeType);
					}
					break;
				}
				case Table.DeclSecurity:
				{
					RawDeclSecurityRow rawDeclSecurityRow;
					if (this.TablesStream.TryReadDeclSecurityRow(rid, out rawDeclSecurityRow))
					{
						return this.BlobStream.Read(rawDeclSecurityRow.PermissionSet);
					}
					break;
				}
				case Table.StandAloneSig:
				{
					RawStandAloneSigRow rawStandAloneSigRow;
					if (this.TablesStream.TryReadStandAloneSigRow(rid, out rawStandAloneSigRow))
					{
						return this.BlobStream.Read(rawStandAloneSigRow.Signature);
					}
					break;
				}
				default:
				{
					RawPropertyRow rawPropertyRow;
					if (table != Table.Property)
					{
						if (table == Table.TypeSpec)
						{
							RawTypeSpecRow rawTypeSpecRow;
							if (this.TablesStream.TryReadTypeSpecRow(rid, out rawTypeSpecRow))
							{
								return this.BlobStream.Read(rawTypeSpecRow.Signature);
							}
						}
					}
					else if (this.TablesStream.TryReadPropertyRow(rid, out rawPropertyRow))
					{
						return this.BlobStream.Read(rawPropertyRow.Type);
					}
					break;
				}
				}
			}
			else if (table <= Table.AssemblyRef)
			{
				RawAssemblyRow rawAssemblyRow;
				if (table != Table.Assembly)
				{
					if (table == Table.AssemblyRef)
					{
						RawAssemblyRefRow rawAssemblyRefRow;
						if (this.TablesStream.TryReadAssemblyRefRow(rid, out rawAssemblyRefRow))
						{
							return this.BlobStream.Read(rawAssemblyRefRow.PublicKeyOrToken);
						}
					}
				}
				else if (this.TablesStream.TryReadAssemblyRow(rid, out rawAssemblyRow))
				{
					return this.BlobStream.Read(rawAssemblyRow.PublicKey);
				}
			}
			else if (table != Table.File)
			{
				if (table == Table.MethodSpec)
				{
					RawMethodSpecRow rawMethodSpecRow;
					if (this.TablesStream.TryReadMethodSpecRow(rid, out rawMethodSpecRow))
					{
						return this.BlobStream.Read(rawMethodSpecRow.Instantiation);
					}
				}
			}
			else if (this.TablesStream.TryReadFileRow(rid, out rawFileRow))
			{
				return this.BlobStream.Read(rawFileRow.HashValue);
			}
			return null;
		}

		// Token: 0x040003A4 RID: 932
		private MetadataBase metadata;

		// Token: 0x040003A5 RID: 933
		private IMethodDecrypter methodDecrypter;

		// Token: 0x040003A6 RID: 934
		private IStringDecrypter stringDecrypter;

		// Token: 0x040003A7 RID: 935
		private StrongBox<RidList> moduleRidList;

		// Token: 0x040003A8 RID: 936
		private SimpleLazyList<ModuleDefMD2> listModuleDefMD;

		// Token: 0x040003A9 RID: 937
		private SimpleLazyList<TypeRefMD> listTypeRefMD;

		// Token: 0x040003AA RID: 938
		private SimpleLazyList<TypeDefMD> listTypeDefMD;

		// Token: 0x040003AB RID: 939
		private SimpleLazyList<FieldDefMD> listFieldDefMD;

		// Token: 0x040003AC RID: 940
		private SimpleLazyList<MethodDefMD> listMethodDefMD;

		// Token: 0x040003AD RID: 941
		private SimpleLazyList<ParamDefMD> listParamDefMD;

		// Token: 0x040003AE RID: 942
		private SimpleLazyList2<InterfaceImplMD> listInterfaceImplMD;

		// Token: 0x040003AF RID: 943
		private SimpleLazyList2<MemberRefMD> listMemberRefMD;

		// Token: 0x040003B0 RID: 944
		private SimpleLazyList<ConstantMD> listConstantMD;

		// Token: 0x040003B1 RID: 945
		private SimpleLazyList<DeclSecurityMD> listDeclSecurityMD;

		// Token: 0x040003B2 RID: 946
		private SimpleLazyList<ClassLayoutMD> listClassLayoutMD;

		// Token: 0x040003B3 RID: 947
		private SimpleLazyList2<StandAloneSigMD> listStandAloneSigMD;

		// Token: 0x040003B4 RID: 948
		private SimpleLazyList<EventDefMD> listEventDefMD;

		// Token: 0x040003B5 RID: 949
		private SimpleLazyList<PropertyDefMD> listPropertyDefMD;

		// Token: 0x040003B6 RID: 950
		private SimpleLazyList<ModuleRefMD> listModuleRefMD;

		// Token: 0x040003B7 RID: 951
		private SimpleLazyList2<TypeSpecMD> listTypeSpecMD;

		// Token: 0x040003B8 RID: 952
		private SimpleLazyList<ImplMapMD> listImplMapMD;

		// Token: 0x040003B9 RID: 953
		private SimpleLazyList<AssemblyDefMD> listAssemblyDefMD;

		// Token: 0x040003BA RID: 954
		private SimpleLazyList<AssemblyRefMD> listAssemblyRefMD;

		// Token: 0x040003BB RID: 955
		private SimpleLazyList<FileDefMD> listFileDefMD;

		// Token: 0x040003BC RID: 956
		private SimpleLazyList<ExportedTypeMD> listExportedTypeMD;

		// Token: 0x040003BD RID: 957
		private SimpleLazyList<ManifestResourceMD> listManifestResourceMD;

		// Token: 0x040003BE RID: 958
		private SimpleLazyList<GenericParamMD> listGenericParamMD;

		// Token: 0x040003BF RID: 959
		private SimpleLazyList2<MethodSpecMD> listMethodSpecMD;

		// Token: 0x040003C0 RID: 960
		private SimpleLazyList2<GenericParamConstraintMD> listGenericParamConstraintMD;

		// Token: 0x040003C1 RID: 961
		private static readonly Dictionary<string, int> preferredCorLibs = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
		{
			{
				"mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089",
				100
			},
			{
				"mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089",
				90
			},
			{
				"mscorlib, Version=1.0.5000.0, Culture=neutral, PublicKeyToken=b77a5c561934e089",
				60
			},
			{
				"mscorlib, Version=1.0.3300.0, Culture=neutral, PublicKeyToken=b77a5c561934e089",
				50
			},
			{
				"mscorlib, Version=5.0.5.0, Culture=neutral, PublicKeyToken=7cec85d7bea7798e",
				80
			},
			{
				"mscorlib, Version=2.0.5.0, Culture=neutral, PublicKeyToken=7cec85d7bea7798e",
				70
			},
			{
				"mscorlib, Version=3.5.0.0, Culture=neutral, PublicKeyToken=e92a8b81eba7ceb7",
				60
			},
			{
				"mscorlib, Version=3.5.0.0, Culture=neutral, PublicKeyToken=969db8053d3322ac",
				60
			},
			{
				"mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=969db8053d3322ac",
				50
			}
		};

		// Token: 0x040003C2 RID: 962
		private static readonly string[] corlibs = new string[]
		{
			"System.Private.CoreLib",
			"System.Runtime",
			"netstandard",
			"mscorlib"
		};

		// Token: 0x040003C3 RID: 963
		private static readonly UTF8String systemRuntimeName = new UTF8String("System.Runtime");

		// Token: 0x040003C4 RID: 964
		private static readonly UTF8String corefxName = new UTF8String("corefx");

		// Token: 0x040003C5 RID: 965
		private static readonly PublicKeyToken contractsPublicKeyToken = new PublicKeyToken("b03f5f7f11d50a3a");

		// Token: 0x040003C6 RID: 966
		private MethodExportInfoProvider methodExportInfoProvider;
	}
}
