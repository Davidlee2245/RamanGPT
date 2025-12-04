using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;
using dnlib.DotNet.Writer;
using dnlib.Utils;

namespace dnlib.DotNet
{
	// Token: 0x0200004B RID: 75
	public abstract class AssemblyDef : IHasCustomAttribute, ICodedToken, IMDTokenProvider, IHasDeclSecurity, IFullName, IHasCustomDebugInformation, IAssembly, IListListener<ModuleDef>, ITypeDefFinder, IDnlibDef
	{
		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000251 RID: 593 RVA: 0x000069FC File Offset: 0x00004BFC
		public MDToken MDToken
		{
			get
			{
				return new MDToken(Table.Assembly, this.rid);
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000252 RID: 594 RVA: 0x00006A0B File Offset: 0x00004C0B
		// (set) Token: 0x06000253 RID: 595 RVA: 0x00006A13 File Offset: 0x00004C13
		public uint Rid
		{
			get
			{
				return this.rid;
			}
			set
			{
				this.rid = value;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000254 RID: 596 RVA: 0x00006A1C File Offset: 0x00004C1C
		public int HasCustomAttributeTag
		{
			get
			{
				return 14;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000255 RID: 597 RVA: 0x00006A20 File Offset: 0x00004C20
		public int HasDeclSecurityTag
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000256 RID: 598 RVA: 0x00006A23 File Offset: 0x00004C23
		// (set) Token: 0x06000257 RID: 599 RVA: 0x00006A2B File Offset: 0x00004C2B
		public AssemblyHashAlgorithm HashAlgorithm
		{
			get
			{
				return this.hashAlgorithm;
			}
			set
			{
				this.hashAlgorithm = value;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000258 RID: 600 RVA: 0x00006A34 File Offset: 0x00004C34
		// (set) Token: 0x06000259 RID: 601 RVA: 0x00006A3C File Offset: 0x00004C3C
		public Version Version
		{
			get
			{
				return this.version;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.version = value;
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x0600025A RID: 602 RVA: 0x00006A54 File Offset: 0x00004C54
		// (set) Token: 0x0600025B RID: 603 RVA: 0x00006A5C File Offset: 0x00004C5C
		public AssemblyAttributes Attributes
		{
			get
			{
				return (AssemblyAttributes)this.attributes;
			}
			set
			{
				this.attributes = (int)value;
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x0600025C RID: 604 RVA: 0x00006A65 File Offset: 0x00004C65
		// (set) Token: 0x0600025D RID: 605 RVA: 0x00006A6D File Offset: 0x00004C6D
		public PublicKey PublicKey
		{
			get
			{
				return this.publicKey;
			}
			set
			{
				this.publicKey = (value ?? new PublicKey());
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600025E RID: 606 RVA: 0x00006A7F File Offset: 0x00004C7F
		public PublicKeyToken PublicKeyToken
		{
			get
			{
				return this.publicKey.Token;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600025F RID: 607 RVA: 0x00006A8C File Offset: 0x00004C8C
		// (set) Token: 0x06000260 RID: 608 RVA: 0x00006A94 File Offset: 0x00004C94
		public UTF8String Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000261 RID: 609 RVA: 0x00006A9D File Offset: 0x00004C9D
		// (set) Token: 0x06000262 RID: 610 RVA: 0x00006AA5 File Offset: 0x00004CA5
		public UTF8String Culture
		{
			get
			{
				return this.culture;
			}
			set
			{
				this.culture = value;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000263 RID: 611 RVA: 0x00006AAE File Offset: 0x00004CAE
		public IList<DeclSecurity> DeclSecurities
		{
			get
			{
				if (this.declSecurities == null)
				{
					this.InitializeDeclSecurities();
				}
				return this.declSecurities;
			}
		}

		// Token: 0x06000264 RID: 612 RVA: 0x00006AC4 File Offset: 0x00004CC4
		protected virtual void InitializeDeclSecurities()
		{
			Interlocked.CompareExchange<IList<DeclSecurity>>(ref this.declSecurities, new List<DeclSecurity>(), null);
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000265 RID: 613 RVA: 0x00006AD8 File Offset: 0x00004CD8
		public PublicKeyBase PublicKeyOrToken
		{
			get
			{
				return this.publicKey;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000266 RID: 614 RVA: 0x00006AE0 File Offset: 0x00004CE0
		public string FullName
		{
			get
			{
				return this.GetFullNameWithPublicKeyToken();
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000267 RID: 615 RVA: 0x00006AE8 File Offset: 0x00004CE8
		public string FullNameToken
		{
			get
			{
				return this.GetFullNameWithPublicKeyToken();
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000268 RID: 616 RVA: 0x00006AF0 File Offset: 0x00004CF0
		public IList<ModuleDef> Modules
		{
			get
			{
				if (this.modules == null)
				{
					this.InitializeModules();
				}
				return this.modules;
			}
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00006B06 File Offset: 0x00004D06
		protected virtual void InitializeModules()
		{
			Interlocked.CompareExchange<LazyList<ModuleDef>>(ref this.modules, new LazyList<ModuleDef>(this), null);
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600026A RID: 618 RVA: 0x00006B1B File Offset: 0x00004D1B
		public CustomAttributeCollection CustomAttributes
		{
			get
			{
				if (this.customAttributes == null)
				{
					this.InitializeCustomAttributes();
				}
				return this.customAttributes;
			}
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00006B31 File Offset: 0x00004D31
		protected virtual void InitializeCustomAttributes()
		{
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, new CustomAttributeCollection(), null);
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600026C RID: 620 RVA: 0x00006B45 File Offset: 0x00004D45
		public bool HasCustomAttributes
		{
			get
			{
				return this.CustomAttributes.Count > 0;
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600026D RID: 621 RVA: 0x00006B55 File Offset: 0x00004D55
		public int HasCustomDebugInformationTag
		{
			get
			{
				return 14;
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x0600026E RID: 622 RVA: 0x00006B59 File Offset: 0x00004D59
		public bool HasCustomDebugInfos
		{
			get
			{
				return this.CustomDebugInfos.Count > 0;
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x0600026F RID: 623 RVA: 0x00006B69 File Offset: 0x00004D69
		public IList<PdbCustomDebugInfo> CustomDebugInfos
		{
			get
			{
				if (this.customDebugInfos == null)
				{
					this.InitializeCustomDebugInfos();
				}
				return this.customDebugInfos;
			}
		}

		// Token: 0x06000270 RID: 624 RVA: 0x00006B7F File Offset: 0x00004D7F
		protected virtual void InitializeCustomDebugInfos()
		{
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, new List<PdbCustomDebugInfo>(), null);
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000271 RID: 625 RVA: 0x00006B93 File Offset: 0x00004D93
		public bool HasDeclSecurities
		{
			get
			{
				return this.DeclSecurities.Count > 0;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000272 RID: 626 RVA: 0x00006BA3 File Offset: 0x00004DA3
		public bool HasModules
		{
			get
			{
				return this.Modules.Count > 0;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000273 RID: 627 RVA: 0x00006BB3 File Offset: 0x00004DB3
		public ModuleDef ManifestModule
		{
			get
			{
				if (this.Modules.Count != 0)
				{
					return this.Modules[0];
				}
				return null;
			}
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00006BD0 File Offset: 0x00004DD0
		private void ModifyAttributes(AssemblyAttributes andMask, AssemblyAttributes orMask)
		{
			this.attributes = ((this.attributes & (int)andMask) | (int)orMask);
		}

		// Token: 0x06000275 RID: 629 RVA: 0x00006BE2 File Offset: 0x00004DE2
		private void ModifyAttributes(bool set, AssemblyAttributes flags)
		{
			if (set)
			{
				this.attributes |= (int)flags;
				return;
			}
			this.attributes &= (int)(~(int)flags);
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000276 RID: 630 RVA: 0x00006C05 File Offset: 0x00004E05
		// (set) Token: 0x06000277 RID: 631 RVA: 0x00006C12 File Offset: 0x00004E12
		public bool HasPublicKey
		{
			get
			{
				return (this.attributes & 1) != 0;
			}
			set
			{
				this.ModifyAttributes(value, AssemblyAttributes.PublicKey);
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000278 RID: 632 RVA: 0x00006C1C File Offset: 0x00004E1C
		// (set) Token: 0x06000279 RID: 633 RVA: 0x00006C27 File Offset: 0x00004E27
		public AssemblyAttributes ProcessorArchitecture
		{
			get
			{
				return (AssemblyAttributes)(this.attributes & 112);
			}
			set
			{
				this.ModifyAttributes(~(AssemblyAttributes.PA_MSIL | AssemblyAttributes.PA_x86 | AssemblyAttributes.PA_AMD64), value & AssemblyAttributes.PA_NoPlatform);
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600027A RID: 634 RVA: 0x00006C35 File Offset: 0x00004E35
		// (set) Token: 0x0600027B RID: 635 RVA: 0x00006C43 File Offset: 0x00004E43
		public AssemblyAttributes ProcessorArchitectureFull
		{
			get
			{
				return (AssemblyAttributes)(this.attributes & 240);
			}
			set
			{
				this.ModifyAttributes(~(AssemblyAttributes.PA_MSIL | AssemblyAttributes.PA_x86 | AssemblyAttributes.PA_AMD64 | AssemblyAttributes.PA_Specified), value & AssemblyAttributes.PA_FullMask);
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x0600027C RID: 636 RVA: 0x00006C57 File Offset: 0x00004E57
		public bool IsProcessorArchitectureNone
		{
			get
			{
				return (this.attributes & 112) == 0;
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x0600027D RID: 637 RVA: 0x00006C65 File Offset: 0x00004E65
		public bool IsProcessorArchitectureMSIL
		{
			get
			{
				return (this.attributes & 112) == 16;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x0600027E RID: 638 RVA: 0x00006C74 File Offset: 0x00004E74
		public bool IsProcessorArchitectureX86
		{
			get
			{
				return (this.attributes & 112) == 32;
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x0600027F RID: 639 RVA: 0x00006C83 File Offset: 0x00004E83
		public bool IsProcessorArchitectureIA64
		{
			get
			{
				return (this.attributes & 112) == 48;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000280 RID: 640 RVA: 0x00006C92 File Offset: 0x00004E92
		public bool IsProcessorArchitectureX64
		{
			get
			{
				return (this.attributes & 112) == 64;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000281 RID: 641 RVA: 0x00006CA1 File Offset: 0x00004EA1
		public bool IsProcessorArchitectureARM
		{
			get
			{
				return (this.attributes & 112) == 80;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000282 RID: 642 RVA: 0x00006CB0 File Offset: 0x00004EB0
		public bool IsProcessorArchitectureNoPlatform
		{
			get
			{
				return (this.attributes & 112) == 112;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000283 RID: 643 RVA: 0x00006CBF File Offset: 0x00004EBF
		// (set) Token: 0x06000284 RID: 644 RVA: 0x00006CD0 File Offset: 0x00004ED0
		public bool IsProcessorArchitectureSpecified
		{
			get
			{
				return (this.attributes & 128) != 0;
			}
			set
			{
				this.ModifyAttributes(value, AssemblyAttributes.PA_Specified);
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000285 RID: 645 RVA: 0x00006CDE File Offset: 0x00004EDE
		// (set) Token: 0x06000286 RID: 646 RVA: 0x00006CEF File Offset: 0x00004EEF
		public bool EnableJITcompileTracking
		{
			get
			{
				return (this.attributes & 32768) != 0;
			}
			set
			{
				this.ModifyAttributes(value, AssemblyAttributes.EnableJITcompileTracking);
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000287 RID: 647 RVA: 0x00006CFD File Offset: 0x00004EFD
		// (set) Token: 0x06000288 RID: 648 RVA: 0x00006D0E File Offset: 0x00004F0E
		public bool DisableJITcompileOptimizer
		{
			get
			{
				return (this.attributes & 16384) != 0;
			}
			set
			{
				this.ModifyAttributes(value, AssemblyAttributes.DisableJITcompileOptimizer);
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000289 RID: 649 RVA: 0x00006D1C File Offset: 0x00004F1C
		// (set) Token: 0x0600028A RID: 650 RVA: 0x00006D2D File Offset: 0x00004F2D
		public bool IsRetargetable
		{
			get
			{
				return (this.attributes & 256) != 0;
			}
			set
			{
				this.ModifyAttributes(value, AssemblyAttributes.Retargetable);
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600028B RID: 651 RVA: 0x00006D3B File Offset: 0x00004F3B
		// (set) Token: 0x0600028C RID: 652 RVA: 0x00006D49 File Offset: 0x00004F49
		public AssemblyAttributes ContentType
		{
			get
			{
				return (AssemblyAttributes)(this.attributes & 3584);
			}
			set
			{
				this.ModifyAttributes((AssemblyAttributes)4294963711U, value & AssemblyAttributes.ContentType_Mask);
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600028D RID: 653 RVA: 0x00006D5D File Offset: 0x00004F5D
		public bool IsContentTypeDefault
		{
			get
			{
				return (this.attributes & 3584) == 0;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x0600028E RID: 654 RVA: 0x00006D6E File Offset: 0x00004F6E
		public bool IsContentTypeWindowsRuntime
		{
			get
			{
				return (this.attributes & 3584) == 512;
			}
		}

		// Token: 0x0600028F RID: 655 RVA: 0x00006D84 File Offset: 0x00004F84
		public ModuleDef FindModule(UTF8String name)
		{
			IList<ModuleDef> list = this.Modules;
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				ModuleDef moduleDef = list[i];
				if (moduleDef != null && UTF8String.CaseInsensitiveEquals(moduleDef.Name, name))
				{
					return moduleDef;
				}
			}
			return null;
		}

		// Token: 0x06000290 RID: 656 RVA: 0x00006DC7 File Offset: 0x00004FC7
		public static AssemblyDef Load(string fileName, ModuleContext context)
		{
			return AssemblyDef.Load(fileName, new ModuleCreationOptions(context));
		}

		// Token: 0x06000291 RID: 657 RVA: 0x00006DD8 File Offset: 0x00004FD8
		public static AssemblyDef Load(string fileName, ModuleCreationOptions options = null)
		{
			if (fileName == null)
			{
				throw new ArgumentNullException("fileName");
			}
			ModuleDef moduleDef = null;
			AssemblyDef result;
			try
			{
				moduleDef = ModuleDefMD.Load(fileName, options);
				AssemblyDef assembly = moduleDef.Assembly;
				if (assembly == null)
				{
					throw new BadImageFormatException(fileName + " is only a .NET module, not a .NET assembly. Use ModuleDef.Load().");
				}
				result = assembly;
			}
			catch
			{
				if (moduleDef != null)
				{
					moduleDef.Dispose();
				}
				throw;
			}
			return result;
		}

		// Token: 0x06000292 RID: 658 RVA: 0x00006E38 File Offset: 0x00005038
		public static AssemblyDef Load(byte[] data, ModuleContext context)
		{
			return AssemblyDef.Load(data, new ModuleCreationOptions(context));
		}

		// Token: 0x06000293 RID: 659 RVA: 0x00006E48 File Offset: 0x00005048
		public static AssemblyDef Load(byte[] data, ModuleCreationOptions options = null)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			ModuleDef moduleDef = null;
			AssemblyDef result;
			try
			{
				moduleDef = ModuleDefMD.Load(data, options);
				AssemblyDef assembly = moduleDef.Assembly;
				if (assembly == null)
				{
					throw new BadImageFormatException(moduleDef.ToString() + " is only a .NET module, not a .NET assembly. Use ModuleDef.Load().");
				}
				result = assembly;
			}
			catch
			{
				if (moduleDef != null)
				{
					moduleDef.Dispose();
				}
				throw;
			}
			return result;
		}

		// Token: 0x06000294 RID: 660 RVA: 0x00006EAC File Offset: 0x000050AC
		public static AssemblyDef Load(IntPtr addr, ModuleContext context)
		{
			return AssemblyDef.Load(addr, new ModuleCreationOptions(context));
		}

		// Token: 0x06000295 RID: 661 RVA: 0x00006EBC File Offset: 0x000050BC
		public static AssemblyDef Load(IntPtr addr, ModuleCreationOptions options = null)
		{
			if (addr == IntPtr.Zero)
			{
				throw new ArgumentNullException("addr");
			}
			ModuleDef moduleDef = null;
			AssemblyDef result;
			try
			{
				moduleDef = ModuleDefMD.Load(addr, options);
				AssemblyDef assembly = moduleDef.Assembly;
				if (assembly == null)
				{
					throw new BadImageFormatException(string.Format("{0} (addr: {1:X8}) is only a .NET module, not a .NET assembly. Use ModuleDef.Load().", moduleDef.ToString(), addr.ToInt64()));
				}
				result = assembly;
			}
			catch
			{
				if (moduleDef != null)
				{
					moduleDef.Dispose();
				}
				throw;
			}
			return result;
		}

		// Token: 0x06000296 RID: 662 RVA: 0x00006F38 File Offset: 0x00005138
		public static AssemblyDef Load(Stream stream, ModuleContext context)
		{
			return AssemblyDef.Load(stream, new ModuleCreationOptions(context));
		}

		// Token: 0x06000297 RID: 663 RVA: 0x00006F48 File Offset: 0x00005148
		public static AssemblyDef Load(Stream stream, ModuleCreationOptions options = null)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			ModuleDef moduleDef = null;
			AssemblyDef result;
			try
			{
				moduleDef = ModuleDefMD.Load(stream, options);
				AssemblyDef assembly = moduleDef.Assembly;
				if (assembly == null)
				{
					throw new BadImageFormatException(moduleDef.ToString() + " is only a .NET module, not a .NET assembly. Use ModuleDef.Load().");
				}
				result = assembly;
			}
			catch
			{
				if (moduleDef != null)
				{
					moduleDef.Dispose();
				}
				throw;
			}
			return result;
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00006FAC File Offset: 0x000051AC
		public string GetFullNameWithPublicKey()
		{
			return this.GetFullName(this.publicKey);
		}

		// Token: 0x06000299 RID: 665 RVA: 0x00006FBA File Offset: 0x000051BA
		public string GetFullNameWithPublicKeyToken()
		{
			return this.GetFullName(this.publicKey.Token);
		}

		// Token: 0x0600029A RID: 666 RVA: 0x00006FCD File Offset: 0x000051CD
		private string GetFullName(PublicKeyBase pkBase)
		{
			return Utils.GetAssemblyNameString(this.name, this.version, this.culture, pkBase, this.Attributes);
		}

		// Token: 0x0600029B RID: 667 RVA: 0x00006FF0 File Offset: 0x000051F0
		public TypeDef Find(string fullName, bool isReflectionName)
		{
			IList<ModuleDef> list = this.Modules;
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				ModuleDef moduleDef = list[i];
				if (moduleDef != null)
				{
					TypeDef typeDef = moduleDef.Find(fullName, isReflectionName);
					if (typeDef != null)
					{
						return typeDef;
					}
				}
			}
			return null;
		}

		// Token: 0x0600029C RID: 668 RVA: 0x00007034 File Offset: 0x00005234
		public TypeDef Find(TypeRef typeRef)
		{
			IList<ModuleDef> list = this.Modules;
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				ModuleDef moduleDef = list[i];
				if (moduleDef != null)
				{
					TypeDef typeDef = moduleDef.Find(typeRef);
					if (typeDef != null)
					{
						return typeDef;
					}
				}
			}
			return null;
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00007077 File Offset: 0x00005277
		public void Write(string filename, ModuleWriterOptions options = null)
		{
			this.ManifestModule.Write(filename, options);
		}

		// Token: 0x0600029E RID: 670 RVA: 0x00007086 File Offset: 0x00005286
		public void Write(Stream dest, ModuleWriterOptions options = null)
		{
			this.ManifestModule.Write(dest, options);
		}

		// Token: 0x0600029F RID: 671 RVA: 0x00007098 File Offset: 0x00005298
		public bool IsFriendAssemblyOf(AssemblyDef targetAsm)
		{
			if (targetAsm == null)
			{
				return false;
			}
			if (this == targetAsm)
			{
				return true;
			}
			if (PublicKeyBase.IsNullOrEmpty2(this.publicKey) != PublicKeyBase.IsNullOrEmpty2(targetAsm.PublicKey))
			{
				return false;
			}
			foreach (CustomAttribute customAttribute in targetAsm.CustomAttributes.FindAll("System.Runtime.CompilerServices.InternalsVisibleToAttribute"))
			{
				if (customAttribute.ConstructorArguments.Count == 1)
				{
					CAArgument caargument = (customAttribute.ConstructorArguments.Count == 0) ? default(CAArgument) : customAttribute.ConstructorArguments[0];
					if (caargument.Type.GetElementType() == ElementType.String)
					{
						UTF8String utf8String = caargument.Value as UTF8String;
						if (!UTF8String.IsNull(utf8String))
						{
							AssemblyNameInfo assemblyNameInfo = new AssemblyNameInfo(utf8String);
							if (!(assemblyNameInfo.Name != this.name))
							{
								if (!PublicKeyBase.IsNullOrEmpty2(this.publicKey))
								{
									if (!this.PublicKey.Equals(assemblyNameInfo.PublicKeyOrToken as PublicKey))
									{
										continue;
									}
								}
								else if (!PublicKeyBase.IsNullOrEmpty2(assemblyNameInfo.PublicKeyOrToken))
								{
									continue;
								}
								return true;
							}
						}
					}
				}
			}
			return false;
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x000071D0 File Offset: 0x000053D0
		public void UpdateOrCreateAssemblySignatureKeyAttribute(StrongNamePublicKey identityPubKey, StrongNameKey identityKey, StrongNamePublicKey signaturePubKey)
		{
			ModuleDef manifestModule = this.ManifestModule;
			if (manifestModule == null)
			{
				return;
			}
			CustomAttribute customAttribute = null;
			for (int i = 0; i < this.CustomAttributes.Count; i++)
			{
				CustomAttribute customAttribute2 = this.CustomAttributes[i];
				if (!(customAttribute2.TypeFullName != "System.Reflection.AssemblySignatureKeyAttribute"))
				{
					this.CustomAttributes.RemoveAt(i);
					i--;
					if (customAttribute == null)
					{
						customAttribute = customAttribute2;
					}
				}
			}
			if (this.IsValidAssemblySignatureKeyAttribute(customAttribute))
			{
				customAttribute.NamedArguments.Clear();
			}
			else
			{
				customAttribute = this.CreateAssemblySignatureKeyAttribute();
			}
			string s = StrongNameKey.CreateCounterSignatureAsString(identityPubKey, identityKey, signaturePubKey);
			customAttribute.ConstructorArguments[0] = new CAArgument(manifestModule.CorLibTypes.String, new UTF8String(signaturePubKey.ToString()));
			customAttribute.ConstructorArguments[1] = new CAArgument(manifestModule.CorLibTypes.String, new UTF8String(s));
			this.CustomAttributes.Add(customAttribute);
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x000072B4 File Offset: 0x000054B4
		private bool IsValidAssemblySignatureKeyAttribute(CustomAttribute ca)
		{
			if (Settings.IsThreadSafe)
			{
				return false;
			}
			if (ca == null)
			{
				return false;
			}
			ICustomAttributeType constructor = ca.Constructor;
			if (constructor == null)
			{
				return false;
			}
			MethodSig methodSig = constructor.MethodSig;
			return methodSig != null && methodSig.Params.Count == 2 && methodSig.Params[0].GetElementType() == ElementType.String && methodSig.Params[1].GetElementType() == ElementType.String && ca.ConstructorArguments.Count == 2;
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x00007334 File Offset: 0x00005534
		private CustomAttribute CreateAssemblySignatureKeyAttribute()
		{
			ModuleDef manifestModule = this.ManifestModule;
			TypeRefUser @class = manifestModule.UpdateRowId<TypeRefUser>(new TypeRefUser(manifestModule, "System.Reflection", "AssemblySignatureKeyAttribute", manifestModule.CorLibTypes.AssemblyRef));
			MethodSig sig = MethodSig.CreateInstance(manifestModule.CorLibTypes.Void, manifestModule.CorLibTypes.String, manifestModule.CorLibTypes.String);
			return new CustomAttribute(manifestModule.UpdateRowId<MemberRefUser>(new MemberRefUser(manifestModule, MethodDef.InstanceConstructorName, sig, @class)))
			{
				ConstructorArguments = 
				{
					new CAArgument(manifestModule.CorLibTypes.String, UTF8String.Empty),
					new CAArgument(manifestModule.CorLibTypes.String, UTF8String.Empty)
				}
			};
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x000073F3 File Offset: 0x000055F3
		public virtual bool TryGetOriginalTargetFrameworkAttribute(out string framework, out Version version, out string profile)
		{
			framework = null;
			version = null;
			profile = null;
			return false;
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x000073FF File Offset: 0x000055FF
		void IListListener<ModuleDef>.OnLazyAdd(int index, ref ModuleDef module)
		{
			ModuleDef moduleDef = module;
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x00007404 File Offset: 0x00005604
		void IListListener<ModuleDef>.OnAdd(int index, ModuleDef module)
		{
			if (module == null)
			{
				return;
			}
			if (module.Assembly != null)
			{
				throw new InvalidOperationException("Module already has an assembly. Remove it from that assembly before adding it to this assembly.");
			}
			module.Assembly = this;
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x00007424 File Offset: 0x00005624
		void IListListener<ModuleDef>.OnRemove(int index, ModuleDef module)
		{
			if (module != null)
			{
				module.Assembly = null;
			}
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x00007430 File Offset: 0x00005630
		void IListListener<ModuleDef>.OnResize(int index)
		{
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x00007434 File Offset: 0x00005634
		void IListListener<ModuleDef>.OnClear()
		{
			foreach (ModuleDef moduleDef in this.modules.GetEnumerable_NoLock())
			{
				if (moduleDef != null)
				{
					moduleDef.Assembly = null;
				}
			}
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0000748C File Offset: 0x0000568C
		public override string ToString()
		{
			return this.FullName;
		}

		// Token: 0x0400014C RID: 332
		protected uint rid;

		// Token: 0x0400014D RID: 333
		protected AssemblyHashAlgorithm hashAlgorithm;

		// Token: 0x0400014E RID: 334
		protected Version version;

		// Token: 0x0400014F RID: 335
		protected int attributes;

		// Token: 0x04000150 RID: 336
		protected PublicKey publicKey;

		// Token: 0x04000151 RID: 337
		protected UTF8String name;

		// Token: 0x04000152 RID: 338
		protected UTF8String culture;

		// Token: 0x04000153 RID: 339
		protected IList<DeclSecurity> declSecurities;

		// Token: 0x04000154 RID: 340
		protected LazyList<ModuleDef> modules;

		// Token: 0x04000155 RID: 341
		protected CustomAttributeCollection customAttributes;

		// Token: 0x04000156 RID: 342
		protected IList<PdbCustomDebugInfo> customDebugInfos;
	}
}
