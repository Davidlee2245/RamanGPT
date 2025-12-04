using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet
{
	// Token: 0x020000C3 RID: 195
	[DebuggerDisplay("{Interface}")]
	public abstract class InterfaceImpl : IHasCustomAttribute, ICodedToken, IMDTokenProvider, IContainsGenericParameter, IHasCustomDebugInformation
	{
		// Token: 0x17000315 RID: 789
		// (get) Token: 0x060008BA RID: 2234 RVA: 0x00017CE7 File Offset: 0x00015EE7
		public MDToken MDToken
		{
			get
			{
				return new MDToken(Table.InterfaceImpl, this.rid);
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x060008BB RID: 2235 RVA: 0x00017CF6 File Offset: 0x00015EF6
		// (set) Token: 0x060008BC RID: 2236 RVA: 0x00017CFE File Offset: 0x00015EFE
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

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x060008BD RID: 2237 RVA: 0x00017D07 File Offset: 0x00015F07
		public int HasCustomAttributeTag
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x060008BE RID: 2238 RVA: 0x00017D0A File Offset: 0x00015F0A
		// (set) Token: 0x060008BF RID: 2239 RVA: 0x00017D12 File Offset: 0x00015F12
		public ITypeDefOrRef Interface
		{
			get
			{
				return this.@interface;
			}
			set
			{
				this.@interface = value;
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x060008C0 RID: 2240 RVA: 0x00017D1B File Offset: 0x00015F1B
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

		// Token: 0x060008C1 RID: 2241 RVA: 0x00017D31 File Offset: 0x00015F31
		protected virtual void InitializeCustomAttributes()
		{
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, new CustomAttributeCollection(), null);
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x060008C2 RID: 2242 RVA: 0x00017D45 File Offset: 0x00015F45
		public bool HasCustomAttributes
		{
			get
			{
				return this.CustomAttributes.Count > 0;
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x060008C3 RID: 2243 RVA: 0x00017D55 File Offset: 0x00015F55
		public int HasCustomDebugInformationTag
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x060008C4 RID: 2244 RVA: 0x00017D58 File Offset: 0x00015F58
		public bool HasCustomDebugInfos
		{
			get
			{
				return this.CustomDebugInfos.Count > 0;
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x060008C5 RID: 2245 RVA: 0x00017D68 File Offset: 0x00015F68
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

		// Token: 0x060008C6 RID: 2246 RVA: 0x00017D7E File Offset: 0x00015F7E
		protected virtual void InitializeCustomDebugInfos()
		{
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, new List<PdbCustomDebugInfo>(), null);
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x060008C7 RID: 2247 RVA: 0x00017D92 File Offset: 0x00015F92
		bool IContainsGenericParameter.ContainsGenericParameter
		{
			get
			{
				return TypeHelper.ContainsGenericParameter(this);
			}
		}

		// Token: 0x040002C3 RID: 707
		protected uint rid;

		// Token: 0x040002C4 RID: 708
		protected ITypeDefOrRef @interface;

		// Token: 0x040002C5 RID: 709
		protected CustomAttributeCollection customAttributes;

		// Token: 0x040002C6 RID: 710
		protected IList<PdbCustomDebugInfo> customDebugInfos;
	}
}
