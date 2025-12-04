using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet
{
	// Token: 0x02000054 RID: 84
	public abstract class AssemblyRef : IHasCustomAttribute, ICodedToken, IMDTokenProvider, IImplementation, IFullName, IResolutionScope, IHasCustomDebugInformation, IAssembly, IScope
	{
		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000382 RID: 898 RVA: 0x00009F2C File Offset: 0x0000812C
		public MDToken MDToken
		{
			get
			{
				return new MDToken(Table.AssemblyRef, this.rid);
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000383 RID: 899 RVA: 0x00009F3B File Offset: 0x0000813B
		// (set) Token: 0x06000384 RID: 900 RVA: 0x00009F43 File Offset: 0x00008143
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

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000385 RID: 901 RVA: 0x00009F4C File Offset: 0x0000814C
		public int HasCustomAttributeTag
		{
			get
			{
				return 15;
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000386 RID: 902 RVA: 0x00009F50 File Offset: 0x00008150
		public int ImplementationTag
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000387 RID: 903 RVA: 0x00009F53 File Offset: 0x00008153
		public int ResolutionScopeTag
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000388 RID: 904 RVA: 0x00009F56 File Offset: 0x00008156
		public ScopeType ScopeType
		{
			get
			{
				return ScopeType.AssemblyRef;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000389 RID: 905 RVA: 0x00009F59 File Offset: 0x00008159
		public string ScopeName
		{
			get
			{
				return this.FullName;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x0600038A RID: 906 RVA: 0x00009F61 File Offset: 0x00008161
		// (set) Token: 0x0600038B RID: 907 RVA: 0x00009F69 File Offset: 0x00008169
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

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x0600038C RID: 908 RVA: 0x00009F81 File Offset: 0x00008181
		// (set) Token: 0x0600038D RID: 909 RVA: 0x00009F89 File Offset: 0x00008189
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

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x0600038E RID: 910 RVA: 0x00009F92 File Offset: 0x00008192
		// (set) Token: 0x0600038F RID: 911 RVA: 0x00009F9A File Offset: 0x0000819A
		public PublicKeyBase PublicKeyOrToken
		{
			get
			{
				return this.publicKeyOrToken;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.publicKeyOrToken = value;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000390 RID: 912 RVA: 0x00009FB2 File Offset: 0x000081B2
		// (set) Token: 0x06000391 RID: 913 RVA: 0x00009FBA File Offset: 0x000081BA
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

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000392 RID: 914 RVA: 0x00009FC3 File Offset: 0x000081C3
		// (set) Token: 0x06000393 RID: 915 RVA: 0x00009FCB File Offset: 0x000081CB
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

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000394 RID: 916 RVA: 0x00009FD4 File Offset: 0x000081D4
		// (set) Token: 0x06000395 RID: 917 RVA: 0x00009FDC File Offset: 0x000081DC
		public byte[] Hash
		{
			get
			{
				return this.hashValue;
			}
			set
			{
				this.hashValue = value;
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000396 RID: 918 RVA: 0x00009FE5 File Offset: 0x000081E5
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

		// Token: 0x06000397 RID: 919 RVA: 0x00009FFB File Offset: 0x000081FB
		protected virtual void InitializeCustomAttributes()
		{
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, new CustomAttributeCollection(), null);
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000398 RID: 920 RVA: 0x0000A00F File Offset: 0x0000820F
		public bool HasCustomAttributes
		{
			get
			{
				return this.CustomAttributes.Count > 0;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000399 RID: 921 RVA: 0x0000A01F File Offset: 0x0000821F
		public int HasCustomDebugInformationTag
		{
			get
			{
				return 15;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600039A RID: 922 RVA: 0x0000A023 File Offset: 0x00008223
		public bool HasCustomDebugInfos
		{
			get
			{
				return this.CustomDebugInfos.Count > 0;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600039B RID: 923 RVA: 0x0000A033 File Offset: 0x00008233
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

		// Token: 0x0600039C RID: 924 RVA: 0x0000A049 File Offset: 0x00008249
		protected virtual void InitializeCustomDebugInfos()
		{
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, new List<PdbCustomDebugInfo>(), null);
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600039D RID: 925 RVA: 0x0000A05D File Offset: 0x0000825D
		public string FullName
		{
			get
			{
				return this.FullNameToken;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600039E RID: 926 RVA: 0x0000A065 File Offset: 0x00008265
		public string RealFullName
		{
			get
			{
				return Utils.GetAssemblyNameString(this.name, this.version, this.culture, this.publicKeyOrToken, this.Attributes);
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600039F RID: 927 RVA: 0x0000A08A File Offset: 0x0000828A
		public string FullNameToken
		{
			get
			{
				return Utils.GetAssemblyNameString(this.name, this.version, this.culture, PublicKeyBase.ToPublicKeyToken(this.publicKeyOrToken), this.Attributes);
			}
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x0000A0B4 File Offset: 0x000082B4
		private void ModifyAttributes(AssemblyAttributes andMask, AssemblyAttributes orMask)
		{
			this.attributes = ((this.attributes & (int)andMask) | (int)orMask);
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0000A0C6 File Offset: 0x000082C6
		private void ModifyAttributes(bool set, AssemblyAttributes flags)
		{
			if (set)
			{
				this.attributes |= (int)flags;
				return;
			}
			this.attributes &= (int)(~(int)flags);
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x0000A0E9 File Offset: 0x000082E9
		// (set) Token: 0x060003A3 RID: 931 RVA: 0x0000A0F6 File Offset: 0x000082F6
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

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060003A4 RID: 932 RVA: 0x0000A100 File Offset: 0x00008300
		// (set) Token: 0x060003A5 RID: 933 RVA: 0x0000A10B File Offset: 0x0000830B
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

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060003A6 RID: 934 RVA: 0x0000A119 File Offset: 0x00008319
		// (set) Token: 0x060003A7 RID: 935 RVA: 0x0000A127 File Offset: 0x00008327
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

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x0000A13B File Offset: 0x0000833B
		public bool IsProcessorArchitectureNone
		{
			get
			{
				return (this.attributes & 112) == 0;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x0000A149 File Offset: 0x00008349
		public bool IsProcessorArchitectureMSIL
		{
			get
			{
				return (this.attributes & 112) == 16;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060003AA RID: 938 RVA: 0x0000A158 File Offset: 0x00008358
		public bool IsProcessorArchitectureX86
		{
			get
			{
				return (this.attributes & 112) == 32;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060003AB RID: 939 RVA: 0x0000A167 File Offset: 0x00008367
		public bool IsProcessorArchitectureIA64
		{
			get
			{
				return (this.attributes & 112) == 48;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060003AC RID: 940 RVA: 0x0000A176 File Offset: 0x00008376
		public bool IsProcessorArchitectureX64
		{
			get
			{
				return (this.attributes & 112) == 64;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060003AD RID: 941 RVA: 0x0000A185 File Offset: 0x00008385
		public bool IsProcessorArchitectureARM
		{
			get
			{
				return (this.attributes & 112) == 80;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060003AE RID: 942 RVA: 0x0000A194 File Offset: 0x00008394
		public bool IsProcessorArchitectureNoPlatform
		{
			get
			{
				return (this.attributes & 112) == 112;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x060003AF RID: 943 RVA: 0x0000A1A3 File Offset: 0x000083A3
		// (set) Token: 0x060003B0 RID: 944 RVA: 0x0000A1B4 File Offset: 0x000083B4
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

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x0000A1C2 File Offset: 0x000083C2
		// (set) Token: 0x060003B2 RID: 946 RVA: 0x0000A1D3 File Offset: 0x000083D3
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

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060003B3 RID: 947 RVA: 0x0000A1E1 File Offset: 0x000083E1
		// (set) Token: 0x060003B4 RID: 948 RVA: 0x0000A1F2 File Offset: 0x000083F2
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

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x0000A200 File Offset: 0x00008400
		// (set) Token: 0x060003B6 RID: 950 RVA: 0x0000A211 File Offset: 0x00008411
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

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x0000A21F File Offset: 0x0000841F
		// (set) Token: 0x060003B8 RID: 952 RVA: 0x0000A22D File Offset: 0x0000842D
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

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x0000A241 File Offset: 0x00008441
		public bool IsContentTypeDefault
		{
			get
			{
				return (this.attributes & 3584) == 0;
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060003BA RID: 954 RVA: 0x0000A252 File Offset: 0x00008452
		public bool IsContentTypeWindowsRuntime
		{
			get
			{
				return (this.attributes & 3584) == 512;
			}
		}

		// Token: 0x060003BB RID: 955 RVA: 0x0000A267 File Offset: 0x00008467
		public override string ToString()
		{
			return this.FullName;
		}

		// Token: 0x04000180 RID: 384
		public static readonly AssemblyRef CurrentAssembly = new AssemblyRefUser("<<<CURRENT_ASSEMBLY>>>");

		// Token: 0x04000181 RID: 385
		protected uint rid;

		// Token: 0x04000182 RID: 386
		protected Version version;

		// Token: 0x04000183 RID: 387
		protected int attributes;

		// Token: 0x04000184 RID: 388
		protected PublicKeyBase publicKeyOrToken;

		// Token: 0x04000185 RID: 389
		protected UTF8String name;

		// Token: 0x04000186 RID: 390
		protected UTF8String culture;

		// Token: 0x04000187 RID: 391
		protected byte[] hashValue;

		// Token: 0x04000188 RID: 392
		protected CustomAttributeCollection customAttributes;

		// Token: 0x04000189 RID: 393
		protected IList<PdbCustomDebugInfo> customDebugInfos;
	}
}
