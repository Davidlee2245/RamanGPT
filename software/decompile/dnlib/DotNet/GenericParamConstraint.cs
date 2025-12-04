using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet
{
	// Token: 0x02000091 RID: 145
	public abstract class GenericParamConstraint : IHasCustomAttribute, ICodedToken, IMDTokenProvider, IHasCustomDebugInformation, IContainsGenericParameter
	{
		// Token: 0x17000284 RID: 644
		// (get) Token: 0x060007A4 RID: 1956 RVA: 0x000156BA File Offset: 0x000138BA
		public MDToken MDToken
		{
			get
			{
				return new MDToken(Table.GenericParamConstraint, this.rid);
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x060007A5 RID: 1957 RVA: 0x000156C9 File Offset: 0x000138C9
		// (set) Token: 0x060007A6 RID: 1958 RVA: 0x000156D1 File Offset: 0x000138D1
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

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x060007A7 RID: 1959 RVA: 0x000156DA File Offset: 0x000138DA
		public int HasCustomAttributeTag
		{
			get
			{
				return 20;
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x060007A8 RID: 1960 RVA: 0x000156DE File Offset: 0x000138DE
		// (set) Token: 0x060007A9 RID: 1961 RVA: 0x000156E6 File Offset: 0x000138E6
		public GenericParam Owner
		{
			get
			{
				return this.owner;
			}
			internal set
			{
				this.owner = value;
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x060007AA RID: 1962 RVA: 0x000156EF File Offset: 0x000138EF
		// (set) Token: 0x060007AB RID: 1963 RVA: 0x000156F7 File Offset: 0x000138F7
		public ITypeDefOrRef Constraint
		{
			get
			{
				return this.constraint;
			}
			set
			{
				this.constraint = value;
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x060007AC RID: 1964 RVA: 0x00015700 File Offset: 0x00013900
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

		// Token: 0x060007AD RID: 1965 RVA: 0x00015716 File Offset: 0x00013916
		protected virtual void InitializeCustomAttributes()
		{
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, new CustomAttributeCollection(), null);
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x060007AE RID: 1966 RVA: 0x0001572A File Offset: 0x0001392A
		public bool HasCustomAttributes
		{
			get
			{
				return this.CustomAttributes.Count > 0;
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x060007AF RID: 1967 RVA: 0x0001573A File Offset: 0x0001393A
		public int HasCustomDebugInformationTag
		{
			get
			{
				return 20;
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x060007B0 RID: 1968 RVA: 0x0001573E File Offset: 0x0001393E
		public bool HasCustomDebugInfos
		{
			get
			{
				return this.CustomDebugInfos.Count > 0;
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x060007B1 RID: 1969 RVA: 0x0001574E File Offset: 0x0001394E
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

		// Token: 0x060007B2 RID: 1970 RVA: 0x00015764 File Offset: 0x00013964
		protected virtual void InitializeCustomDebugInfos()
		{
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, new List<PdbCustomDebugInfo>(), null);
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x060007B3 RID: 1971 RVA: 0x00015778 File Offset: 0x00013978
		bool IContainsGenericParameter.ContainsGenericParameter
		{
			get
			{
				return TypeHelper.ContainsGenericParameter(this);
			}
		}

		// Token: 0x0400029B RID: 667
		protected uint rid;

		// Token: 0x0400029C RID: 668
		protected GenericParam owner;

		// Token: 0x0400029D RID: 669
		protected ITypeDefOrRef constraint;

		// Token: 0x0400029E RID: 670
		protected CustomAttributeCollection customAttributes;

		// Token: 0x0400029F RID: 671
		protected IList<PdbCustomDebugInfo> customDebugInfos;
	}
}
