using System;
using System.Reflection;

namespace dnlib.DotNet
{
	// Token: 0x02000053 RID: 83
	public sealed class AssemblyNameInfo : IAssembly, IFullName
	{
		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000354 RID: 852 RVA: 0x00009B4B File Offset: 0x00007D4B
		// (set) Token: 0x06000355 RID: 853 RVA: 0x00009B53 File Offset: 0x00007D53
		public AssemblyHashAlgorithm HashAlgId
		{
			get
			{
				return this.hashAlgId;
			}
			set
			{
				this.hashAlgId = value;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000356 RID: 854 RVA: 0x00009B5C File Offset: 0x00007D5C
		// (set) Token: 0x06000357 RID: 855 RVA: 0x00009B64 File Offset: 0x00007D64
		public Version Version
		{
			get
			{
				return this.version;
			}
			set
			{
				this.version = value;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000358 RID: 856 RVA: 0x00009B6D File Offset: 0x00007D6D
		// (set) Token: 0x06000359 RID: 857 RVA: 0x00009B75 File Offset: 0x00007D75
		public AssemblyAttributes Attributes
		{
			get
			{
				return this.flags;
			}
			set
			{
				this.flags = value;
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x0600035A RID: 858 RVA: 0x00009B7E File Offset: 0x00007D7E
		// (set) Token: 0x0600035B RID: 859 RVA: 0x00009B86 File Offset: 0x00007D86
		public PublicKeyBase PublicKeyOrToken
		{
			get
			{
				return this.publicKeyOrToken;
			}
			set
			{
				this.publicKeyOrToken = value;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600035C RID: 860 RVA: 0x00009B8F File Offset: 0x00007D8F
		// (set) Token: 0x0600035D RID: 861 RVA: 0x00009B97 File Offset: 0x00007D97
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

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600035E RID: 862 RVA: 0x00009BA0 File Offset: 0x00007DA0
		// (set) Token: 0x0600035F RID: 863 RVA: 0x00009BA8 File Offset: 0x00007DA8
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

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000360 RID: 864 RVA: 0x00009BB1 File Offset: 0x00007DB1
		public string FullName
		{
			get
			{
				return this.FullNameToken;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000361 RID: 865 RVA: 0x00009BBC File Offset: 0x00007DBC
		public string FullNameToken
		{
			get
			{
				PublicKeyBase token = this.publicKeyOrToken;
				if (token is PublicKey)
				{
					token = (token as PublicKey).Token;
				}
				return Utils.GetAssemblyNameString(this.name, this.version, this.culture, token, this.flags);
			}
		}

		// Token: 0x06000362 RID: 866 RVA: 0x00009C02 File Offset: 0x00007E02
		private void ModifyAttributes(AssemblyAttributes andMask, AssemblyAttributes orMask)
		{
			this.Attributes = ((this.Attributes & andMask) | orMask);
		}

		// Token: 0x06000363 RID: 867 RVA: 0x00009C14 File Offset: 0x00007E14
		private void ModifyAttributes(bool set, AssemblyAttributes flags)
		{
			if (set)
			{
				this.Attributes |= flags;
				return;
			}
			this.Attributes &= ~flags;
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000364 RID: 868 RVA: 0x00009C37 File Offset: 0x00007E37
		// (set) Token: 0x06000365 RID: 869 RVA: 0x00009C44 File Offset: 0x00007E44
		public bool HasPublicKey
		{
			get
			{
				return (this.Attributes & AssemblyAttributes.PublicKey) > AssemblyAttributes.None;
			}
			set
			{
				this.ModifyAttributes(value, AssemblyAttributes.PublicKey);
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000366 RID: 870 RVA: 0x00009C4E File Offset: 0x00007E4E
		// (set) Token: 0x06000367 RID: 871 RVA: 0x00009C59 File Offset: 0x00007E59
		public AssemblyAttributes ProcessorArchitecture
		{
			get
			{
				return this.Attributes & AssemblyAttributes.PA_NoPlatform;
			}
			set
			{
				this.ModifyAttributes(~(AssemblyAttributes.PA_MSIL | AssemblyAttributes.PA_x86 | AssemblyAttributes.PA_AMD64), value & AssemblyAttributes.PA_NoPlatform);
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000368 RID: 872 RVA: 0x00009C67 File Offset: 0x00007E67
		// (set) Token: 0x06000369 RID: 873 RVA: 0x00009C75 File Offset: 0x00007E75
		public AssemblyAttributes ProcessorArchitectureFull
		{
			get
			{
				return this.Attributes & AssemblyAttributes.PA_FullMask;
			}
			set
			{
				this.ModifyAttributes(~(AssemblyAttributes.PA_MSIL | AssemblyAttributes.PA_x86 | AssemblyAttributes.PA_AMD64 | AssemblyAttributes.PA_Specified), value & AssemblyAttributes.PA_FullMask);
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x0600036A RID: 874 RVA: 0x00009C89 File Offset: 0x00007E89
		public bool IsProcessorArchitectureNone
		{
			get
			{
				return (this.Attributes & AssemblyAttributes.PA_NoPlatform) == AssemblyAttributes.None;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x0600036B RID: 875 RVA: 0x00009C97 File Offset: 0x00007E97
		public bool IsProcessorArchitectureMSIL
		{
			get
			{
				return (this.Attributes & AssemblyAttributes.PA_NoPlatform) == AssemblyAttributes.PA_MSIL;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x0600036C RID: 876 RVA: 0x00009CA6 File Offset: 0x00007EA6
		public bool IsProcessorArchitectureX86
		{
			get
			{
				return (this.Attributes & AssemblyAttributes.PA_NoPlatform) == AssemblyAttributes.PA_x86;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x0600036D RID: 877 RVA: 0x00009CB5 File Offset: 0x00007EB5
		public bool IsProcessorArchitectureIA64
		{
			get
			{
				return (this.Attributes & AssemblyAttributes.PA_NoPlatform) == AssemblyAttributes.PA_IA64;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600036E RID: 878 RVA: 0x00009CC4 File Offset: 0x00007EC4
		public bool IsProcessorArchitectureX64
		{
			get
			{
				return (this.Attributes & AssemblyAttributes.PA_NoPlatform) == AssemblyAttributes.PA_AMD64;
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600036F RID: 879 RVA: 0x00009CD3 File Offset: 0x00007ED3
		public bool IsProcessorArchitectureARM
		{
			get
			{
				return (this.Attributes & AssemblyAttributes.PA_NoPlatform) == AssemblyAttributes.PA_ARM;
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000370 RID: 880 RVA: 0x00009CE2 File Offset: 0x00007EE2
		public bool IsProcessorArchitectureNoPlatform
		{
			get
			{
				return (this.Attributes & AssemblyAttributes.PA_NoPlatform) == AssemblyAttributes.PA_NoPlatform;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000371 RID: 881 RVA: 0x00009CF1 File Offset: 0x00007EF1
		// (set) Token: 0x06000372 RID: 882 RVA: 0x00009D02 File Offset: 0x00007F02
		public bool IsProcessorArchitectureSpecified
		{
			get
			{
				return (this.Attributes & AssemblyAttributes.PA_Specified) > AssemblyAttributes.None;
			}
			set
			{
				this.ModifyAttributes(value, AssemblyAttributes.PA_Specified);
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000373 RID: 883 RVA: 0x00009D10 File Offset: 0x00007F10
		// (set) Token: 0x06000374 RID: 884 RVA: 0x00009D21 File Offset: 0x00007F21
		public bool EnableJITcompileTracking
		{
			get
			{
				return (this.Attributes & AssemblyAttributes.EnableJITcompileTracking) > AssemblyAttributes.None;
			}
			set
			{
				this.ModifyAttributes(value, AssemblyAttributes.EnableJITcompileTracking);
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000375 RID: 885 RVA: 0x00009D2F File Offset: 0x00007F2F
		// (set) Token: 0x06000376 RID: 886 RVA: 0x00009D40 File Offset: 0x00007F40
		public bool DisableJITcompileOptimizer
		{
			get
			{
				return (this.Attributes & AssemblyAttributes.DisableJITcompileOptimizer) > AssemblyAttributes.None;
			}
			set
			{
				this.ModifyAttributes(value, AssemblyAttributes.DisableJITcompileOptimizer);
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000377 RID: 887 RVA: 0x00009D4E File Offset: 0x00007F4E
		// (set) Token: 0x06000378 RID: 888 RVA: 0x00009D5F File Offset: 0x00007F5F
		public bool IsRetargetable
		{
			get
			{
				return (this.Attributes & AssemblyAttributes.Retargetable) > AssemblyAttributes.None;
			}
			set
			{
				this.ModifyAttributes(value, AssemblyAttributes.Retargetable);
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000379 RID: 889 RVA: 0x00009D6D File Offset: 0x00007F6D
		// (set) Token: 0x0600037A RID: 890 RVA: 0x00009D7B File Offset: 0x00007F7B
		public AssemblyAttributes ContentType
		{
			get
			{
				return this.Attributes & AssemblyAttributes.ContentType_Mask;
			}
			set
			{
				this.ModifyAttributes((AssemblyAttributes)4294963711U, value & AssemblyAttributes.ContentType_Mask);
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x0600037B RID: 891 RVA: 0x00009D8F File Offset: 0x00007F8F
		public bool IsContentTypeDefault
		{
			get
			{
				return (this.Attributes & AssemblyAttributes.ContentType_Mask) == AssemblyAttributes.None;
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x0600037C RID: 892 RVA: 0x00009DA0 File Offset: 0x00007FA0
		public bool IsContentTypeWindowsRuntime
		{
			get
			{
				return (this.Attributes & AssemblyAttributes.ContentType_Mask) == AssemblyAttributes.ContentType_WindowsRuntime;
			}
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00009DB5 File Offset: 0x00007FB5
		public AssemblyNameInfo()
		{
		}

		// Token: 0x0600037E RID: 894 RVA: 0x00009DBD File Offset: 0x00007FBD
		public AssemblyNameInfo(string asmFullName) : this(ReflectionTypeNameParser.ParseAssemblyRef(asmFullName))
		{
		}

		// Token: 0x0600037F RID: 895 RVA: 0x00009DCC File Offset: 0x00007FCC
		public AssemblyNameInfo(IAssembly asm)
		{
			if (asm == null)
			{
				return;
			}
			AssemblyDef assemblyDef = asm as AssemblyDef;
			this.hashAlgId = ((assemblyDef == null) ? AssemblyHashAlgorithm.None : assemblyDef.HashAlgorithm);
			this.version = (asm.Version ?? new Version(0, 0, 0, 0));
			this.flags = asm.Attributes;
			this.publicKeyOrToken = asm.PublicKeyOrToken;
			this.name = (UTF8String.IsNullOrEmpty(asm.Name) ? UTF8String.Empty : asm.Name);
			this.culture = (UTF8String.IsNullOrEmpty(asm.Culture) ? UTF8String.Empty : asm.Culture);
		}

		// Token: 0x06000380 RID: 896 RVA: 0x00009E70 File Offset: 0x00008070
		public AssemblyNameInfo(AssemblyName asmName)
		{
			if (asmName == null)
			{
				return;
			}
			this.hashAlgId = (AssemblyHashAlgorithm)asmName.HashAlgorithm;
			this.version = (asmName.Version ?? new Version(0, 0, 0, 0));
			this.flags = (AssemblyAttributes)asmName.Flags;
			this.publicKeyOrToken = (PublicKeyBase.CreatePublicKey(asmName.GetPublicKey()) ?? PublicKeyBase.CreatePublicKeyToken(asmName.GetPublicKeyToken()));
			this.name = (asmName.Name ?? string.Empty);
			this.culture = ((asmName.CultureInfo != null && asmName.CultureInfo.Name != null) ? asmName.CultureInfo.Name : string.Empty);
		}

		// Token: 0x06000381 RID: 897 RVA: 0x00009F24 File Offset: 0x00008124
		public override string ToString()
		{
			return this.FullName;
		}

		// Token: 0x0400017A RID: 378
		private AssemblyHashAlgorithm hashAlgId;

		// Token: 0x0400017B RID: 379
		private Version version;

		// Token: 0x0400017C RID: 380
		private AssemblyAttributes flags;

		// Token: 0x0400017D RID: 381
		private PublicKeyBase publicKeyOrToken;

		// Token: 0x0400017E RID: 382
		private UTF8String name;

		// Token: 0x0400017F RID: 383
		private UTF8String culture;
	}
}
