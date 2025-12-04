using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet
{
	// Token: 0x020000CF RID: 207
	[DebuggerDisplay("{Offset} {Name.String} {Implementation}")]
	public abstract class ManifestResource : IHasCustomAttribute, ICodedToken, IMDTokenProvider, IHasCustomDebugInformation
	{
		// Token: 0x17000331 RID: 817
		// (get) Token: 0x060008E6 RID: 2278 RVA: 0x00017EDE File Offset: 0x000160DE
		public MDToken MDToken
		{
			get
			{
				return new MDToken(Table.ManifestResource, this.rid);
			}
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x060008E7 RID: 2279 RVA: 0x00017EED File Offset: 0x000160ED
		// (set) Token: 0x060008E8 RID: 2280 RVA: 0x00017EF5 File Offset: 0x000160F5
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

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x060008E9 RID: 2281 RVA: 0x00017EFE File Offset: 0x000160FE
		public int HasCustomAttributeTag
		{
			get
			{
				return 18;
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x060008EA RID: 2282 RVA: 0x00017F02 File Offset: 0x00016102
		// (set) Token: 0x060008EB RID: 2283 RVA: 0x00017F0A File Offset: 0x0001610A
		public uint Offset
		{
			get
			{
				return this.offset;
			}
			set
			{
				this.offset = value;
			}
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x060008EC RID: 2284 RVA: 0x00017F13 File Offset: 0x00016113
		// (set) Token: 0x060008ED RID: 2285 RVA: 0x00017F1B File Offset: 0x0001611B
		public ManifestResourceAttributes Flags
		{
			get
			{
				return (ManifestResourceAttributes)this.attributes;
			}
			set
			{
				this.attributes = (int)value;
			}
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x060008EE RID: 2286 RVA: 0x00017F24 File Offset: 0x00016124
		// (set) Token: 0x060008EF RID: 2287 RVA: 0x00017F2C File Offset: 0x0001612C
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

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x060008F0 RID: 2288 RVA: 0x00017F35 File Offset: 0x00016135
		// (set) Token: 0x060008F1 RID: 2289 RVA: 0x00017F3D File Offset: 0x0001613D
		public IImplementation Implementation
		{
			get
			{
				return this.implementation;
			}
			set
			{
				this.implementation = value;
			}
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x060008F2 RID: 2290 RVA: 0x00017F46 File Offset: 0x00016146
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

		// Token: 0x060008F3 RID: 2291 RVA: 0x00017F5C File Offset: 0x0001615C
		protected virtual void InitializeCustomAttributes()
		{
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, new CustomAttributeCollection(), null);
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x060008F4 RID: 2292 RVA: 0x00017F70 File Offset: 0x00016170
		public bool HasCustomAttributes
		{
			get
			{
				return this.CustomAttributes.Count > 0;
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x060008F5 RID: 2293 RVA: 0x00017F80 File Offset: 0x00016180
		public int HasCustomDebugInformationTag
		{
			get
			{
				return 18;
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x060008F6 RID: 2294 RVA: 0x00017F84 File Offset: 0x00016184
		public bool HasCustomDebugInfos
		{
			get
			{
				return this.CustomDebugInfos.Count > 0;
			}
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x060008F7 RID: 2295 RVA: 0x00017F94 File Offset: 0x00016194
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

		// Token: 0x060008F8 RID: 2296 RVA: 0x00017FAA File Offset: 0x000161AA
		protected virtual void InitializeCustomDebugInfos()
		{
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, new List<PdbCustomDebugInfo>(), null);
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x00017FBE File Offset: 0x000161BE
		private void ModifyAttributes(ManifestResourceAttributes andMask, ManifestResourceAttributes orMask)
		{
			this.attributes = ((this.attributes & (int)andMask) | (int)orMask);
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x060008FA RID: 2298 RVA: 0x00017FD0 File Offset: 0x000161D0
		// (set) Token: 0x060008FB RID: 2299 RVA: 0x00017FDA File Offset: 0x000161DA
		public ManifestResourceAttributes Visibility
		{
			get
			{
				return (ManifestResourceAttributes)(this.attributes & 7);
			}
			set
			{
				this.ModifyAttributes(~ManifestResourceAttributes.VisibilityMask, value & ManifestResourceAttributes.VisibilityMask);
			}
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x060008FC RID: 2300 RVA: 0x00017FE7 File Offset: 0x000161E7
		public bool IsPublic
		{
			get
			{
				return (this.attributes & 7) == 1;
			}
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x060008FD RID: 2301 RVA: 0x00017FF4 File Offset: 0x000161F4
		public bool IsPrivate
		{
			get
			{
				return (this.attributes & 7) == 2;
			}
		}

		// Token: 0x040002CA RID: 714
		protected uint rid;

		// Token: 0x040002CB RID: 715
		protected uint offset;

		// Token: 0x040002CC RID: 716
		protected int attributes;

		// Token: 0x040002CD RID: 717
		protected UTF8String name;

		// Token: 0x040002CE RID: 718
		protected IImplementation implementation;

		// Token: 0x040002CF RID: 719
		protected CustomAttributeCollection customAttributes;

		// Token: 0x040002D0 RID: 720
		protected IList<PdbCustomDebugInfo> customDebugInfos;
	}
}
