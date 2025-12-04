using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet
{
	// Token: 0x02000125 RID: 293
	public abstract class StandAloneSig : IHasCustomAttribute, ICodedToken, IMDTokenProvider, IHasCustomDebugInformation, IContainsGenericParameter
	{
		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06000FC1 RID: 4033 RVA: 0x0002AEE7 File Offset: 0x000290E7
		public MDToken MDToken
		{
			get
			{
				return new MDToken(Table.StandAloneSig, this.rid);
			}
		}

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x06000FC2 RID: 4034 RVA: 0x0002AEF6 File Offset: 0x000290F6
		// (set) Token: 0x06000FC3 RID: 4035 RVA: 0x0002AEFE File Offset: 0x000290FE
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

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06000FC4 RID: 4036 RVA: 0x0002AF07 File Offset: 0x00029107
		public int HasCustomAttributeTag
		{
			get
			{
				return 11;
			}
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06000FC5 RID: 4037 RVA: 0x0002AF0B File Offset: 0x0002910B
		// (set) Token: 0x06000FC6 RID: 4038 RVA: 0x0002AF13 File Offset: 0x00029113
		public CallingConventionSig Signature
		{
			get
			{
				return this.signature;
			}
			set
			{
				this.signature = value;
			}
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06000FC7 RID: 4039 RVA: 0x0002AF1C File Offset: 0x0002911C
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

		// Token: 0x06000FC8 RID: 4040 RVA: 0x0002AF32 File Offset: 0x00029132
		protected virtual void InitializeCustomAttributes()
		{
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, new CustomAttributeCollection(), null);
		}

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06000FC9 RID: 4041 RVA: 0x0002AF46 File Offset: 0x00029146
		public bool HasCustomAttributes
		{
			get
			{
				return this.CustomAttributes.Count > 0;
			}
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06000FCA RID: 4042 RVA: 0x0002AF56 File Offset: 0x00029156
		public int HasCustomDebugInformationTag
		{
			get
			{
				return 11;
			}
		}

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06000FCB RID: 4043 RVA: 0x0002AF5A File Offset: 0x0002915A
		public bool HasCustomDebugInfos
		{
			get
			{
				return this.CustomDebugInfos.Count > 0;
			}
		}

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x06000FCC RID: 4044 RVA: 0x0002AF6A File Offset: 0x0002916A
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

		// Token: 0x06000FCD RID: 4045 RVA: 0x0002AF80 File Offset: 0x00029180
		protected virtual void InitializeCustomDebugInfos()
		{
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, new List<PdbCustomDebugInfo>(), null);
		}

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x06000FCE RID: 4046 RVA: 0x0002AF94 File Offset: 0x00029194
		// (set) Token: 0x06000FCF RID: 4047 RVA: 0x0002AFA1 File Offset: 0x000291A1
		public MethodSig MethodSig
		{
			get
			{
				return this.signature as MethodSig;
			}
			set
			{
				this.signature = value;
			}
		}

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x06000FD0 RID: 4048 RVA: 0x0002AFAA File Offset: 0x000291AA
		// (set) Token: 0x06000FD1 RID: 4049 RVA: 0x0002AFB7 File Offset: 0x000291B7
		public LocalSig LocalSig
		{
			get
			{
				return this.signature as LocalSig;
			}
			set
			{
				this.signature = value;
			}
		}

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06000FD2 RID: 4050 RVA: 0x0002AFC0 File Offset: 0x000291C0
		public bool ContainsGenericParameter
		{
			get
			{
				return TypeHelper.ContainsGenericParameter(this);
			}
		}

		// Token: 0x040004E8 RID: 1256
		protected uint rid;

		// Token: 0x040004E9 RID: 1257
		protected CallingConventionSig signature;

		// Token: 0x040004EA RID: 1258
		protected CustomAttributeCollection customAttributes;

		// Token: 0x040004EB RID: 1259
		protected IList<PdbCustomDebugInfo> customDebugInfos;
	}
}
