using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet
{
	// Token: 0x020000F8 RID: 248
	public abstract class ModuleRef : IHasCustomAttribute, ICodedToken, IMDTokenProvider, IMemberRefParent, IFullName, IHasCustomDebugInformation, IResolutionScope, IModule, IScope, IOwnerModule
	{
		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06000D1A RID: 3354 RVA: 0x000219AB File Offset: 0x0001FBAB
		public MDToken MDToken
		{
			get
			{
				return new MDToken(Table.ModuleRef, this.rid);
			}
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06000D1B RID: 3355 RVA: 0x000219BA File Offset: 0x0001FBBA
		// (set) Token: 0x06000D1C RID: 3356 RVA: 0x000219C2 File Offset: 0x0001FBC2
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

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06000D1D RID: 3357 RVA: 0x000219CB File Offset: 0x0001FBCB
		public int HasCustomAttributeTag
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06000D1E RID: 3358 RVA: 0x000219CF File Offset: 0x0001FBCF
		public int MemberRefParentTag
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06000D1F RID: 3359 RVA: 0x000219D2 File Offset: 0x0001FBD2
		public int ResolutionScopeTag
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06000D20 RID: 3360 RVA: 0x000219D5 File Offset: 0x0001FBD5
		public ScopeType ScopeType
		{
			get
			{
				return ScopeType.ModuleRef;
			}
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06000D21 RID: 3361 RVA: 0x000219D8 File Offset: 0x0001FBD8
		public string ScopeName
		{
			get
			{
				return this.FullName;
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06000D22 RID: 3362 RVA: 0x000219E0 File Offset: 0x0001FBE0
		// (set) Token: 0x06000D23 RID: 3363 RVA: 0x000219E8 File Offset: 0x0001FBE8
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

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06000D24 RID: 3364 RVA: 0x000219F1 File Offset: 0x0001FBF1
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

		// Token: 0x06000D25 RID: 3365 RVA: 0x00021A07 File Offset: 0x0001FC07
		protected virtual void InitializeCustomAttributes()
		{
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, new CustomAttributeCollection(), null);
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06000D26 RID: 3366 RVA: 0x00021A1B File Offset: 0x0001FC1B
		public bool HasCustomAttributes
		{
			get
			{
				return this.CustomAttributes.Count > 0;
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06000D27 RID: 3367 RVA: 0x00021A2B File Offset: 0x0001FC2B
		public int HasCustomDebugInformationTag
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06000D28 RID: 3368 RVA: 0x00021A2F File Offset: 0x0001FC2F
		public bool HasCustomDebugInfos
		{
			get
			{
				return this.CustomDebugInfos.Count > 0;
			}
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06000D29 RID: 3369 RVA: 0x00021A3F File Offset: 0x0001FC3F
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

		// Token: 0x06000D2A RID: 3370 RVA: 0x00021A55 File Offset: 0x0001FC55
		protected virtual void InitializeCustomDebugInfos()
		{
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, new List<PdbCustomDebugInfo>(), null);
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06000D2B RID: 3371 RVA: 0x00021A69 File Offset: 0x0001FC69
		public ModuleDef Module
		{
			get
			{
				return this.module;
			}
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06000D2C RID: 3372 RVA: 0x00021A74 File Offset: 0x0001FC74
		public ModuleDef DefinitionModule
		{
			get
			{
				if (this.module == null)
				{
					return null;
				}
				UTF8String a = this.name;
				if (UTF8String.CaseInsensitiveEquals(a, this.module.Name))
				{
					return this.module;
				}
				AssemblyDef definitionAssembly = this.DefinitionAssembly;
				if (definitionAssembly == null)
				{
					return null;
				}
				return definitionAssembly.FindModule(a);
			}
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06000D2D RID: 3373 RVA: 0x00021ABE File Offset: 0x0001FCBE
		public AssemblyDef DefinitionAssembly
		{
			get
			{
				ModuleDef moduleDef = this.module;
				if (moduleDef == null)
				{
					return null;
				}
				return moduleDef.Assembly;
			}
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06000D2E RID: 3374 RVA: 0x00021AD1 File Offset: 0x0001FCD1
		public string FullName
		{
			get
			{
				return UTF8String.ToSystemStringOrEmpty(this.name);
			}
		}

		// Token: 0x06000D2F RID: 3375 RVA: 0x00021ADE File Offset: 0x0001FCDE
		public override string ToString()
		{
			return this.FullName;
		}

		// Token: 0x040003D0 RID: 976
		protected uint rid;

		// Token: 0x040003D1 RID: 977
		protected ModuleDef module;

		// Token: 0x040003D2 RID: 978
		protected UTF8String name;

		// Token: 0x040003D3 RID: 979
		protected CustomAttributeCollection customAttributes;

		// Token: 0x040003D4 RID: 980
		protected IList<PdbCustomDebugInfo> customDebugInfos;
	}
}
