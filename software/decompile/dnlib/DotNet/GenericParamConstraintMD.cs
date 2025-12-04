using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet
{
	// Token: 0x02000093 RID: 147
	internal sealed class GenericParamConstraintMD : GenericParamConstraint, IMDTokenProviderMD, IMDTokenProvider, IContainsGenericParameter2
	{
		// Token: 0x1700028F RID: 655
		// (get) Token: 0x060007B7 RID: 1975 RVA: 0x0001579F File Offset: 0x0001399F
		public uint OrigRid
		{
			get
			{
				return this.origRid;
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x060007B8 RID: 1976 RVA: 0x000157A7 File Offset: 0x000139A7
		bool IContainsGenericParameter2.ContainsGenericParameter
		{
			get
			{
				return TypeHelper.ContainsGenericParameter(this);
			}
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x000157B0 File Offset: 0x000139B0
		protected override void InitializeCustomAttributes()
		{
			RidList list = this.readerModule.Metadata.GetCustomAttributeRidList(Table.GenericParamConstraint, this.origRid);
			CustomAttributeCollection value = new CustomAttributeCollection(list.Count, list, (object list2, int index) => this.readerModule.ReadCustomAttribute(list[index]));
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, value, null);
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x00015820 File Offset: 0x00013A20
		protected override void InitializeCustomDebugInfos()
		{
			List<PdbCustomDebugInfo> list = new List<PdbCustomDebugInfo>();
			this.readerModule.InitializeCustomDebugInfos(new MDToken(base.MDToken.Table, this.origRid), this.gpContext, list);
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, list, null);
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x0001586C File Offset: 0x00013A6C
		public GenericParamConstraintMD(ModuleDefMD readerModule, uint rid, GenericParamContext gpContext)
		{
			this.origRid = rid;
			this.rid = rid;
			this.readerModule = readerModule;
			this.gpContext = gpContext;
			RawGenericParamConstraintRow rawGenericParamConstraintRow;
			readerModule.TablesStream.TryReadGenericParamConstraintRow(this.origRid, out rawGenericParamConstraintRow);
			this.constraint = readerModule.ResolveTypeDefOrRef(rawGenericParamConstraintRow.Constraint, gpContext);
			this.owner = readerModule.GetOwner(this);
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x000158CF File Offset: 0x00013ACF
		internal GenericParamConstraintMD InitializeAll()
		{
			MemberMDInitializer.Initialize(base.Owner);
			MemberMDInitializer.Initialize(base.Constraint);
			MemberMDInitializer.Initialize<CustomAttribute>(base.CustomAttributes);
			return this;
		}

		// Token: 0x040002A0 RID: 672
		private readonly ModuleDefMD readerModule;

		// Token: 0x040002A1 RID: 673
		private readonly uint origRid;

		// Token: 0x040002A2 RID: 674
		private readonly GenericParamContext gpContext;
	}
}
