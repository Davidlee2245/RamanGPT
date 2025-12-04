using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet
{
	// Token: 0x02000100 RID: 256
	internal sealed class ParamDefMD : ParamDef, IMDTokenProviderMD, IMDTokenProvider
	{
		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x06000D73 RID: 3443 RVA: 0x00022052 File Offset: 0x00020252
		public uint OrigRid
		{
			get
			{
				return this.origRid;
			}
		}

		// Token: 0x06000D74 RID: 3444 RVA: 0x0002205A File Offset: 0x0002025A
		protected override MarshalType GetMarshalType_NoLock()
		{
			return this.readerModule.ReadMarshalType(Table.Param, this.origRid, GenericParamContext.Create(this.declaringMethod));
		}

		// Token: 0x06000D75 RID: 3445 RVA: 0x00022079 File Offset: 0x00020279
		protected override Constant GetConstant_NoLock()
		{
			return this.readerModule.ResolveConstant(this.readerModule.Metadata.GetConstantRid(Table.Param, this.origRid));
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x000220A0 File Offset: 0x000202A0
		protected override void InitializeCustomAttributes()
		{
			RidList list = this.readerModule.Metadata.GetCustomAttributeRidList(Table.Param, this.origRid);
			CustomAttributeCollection value = new CustomAttributeCollection(list.Count, list, (object list2, int index) => this.readerModule.ReadCustomAttribute(list[index]));
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, value, null);
		}

		// Token: 0x06000D77 RID: 3447 RVA: 0x00022110 File Offset: 0x00020310
		protected override void InitializeCustomDebugInfos()
		{
			List<PdbCustomDebugInfo> list = new List<PdbCustomDebugInfo>();
			this.readerModule.InitializeCustomDebugInfos(new MDToken(base.MDToken.Table, this.origRid), GenericParamContext.Create(this.declaringMethod), list);
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, list, null);
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x00022164 File Offset: 0x00020364
		public ParamDefMD(ModuleDefMD readerModule, uint rid)
		{
			this.origRid = rid;
			this.rid = rid;
			this.readerModule = readerModule;
			RawParamRow rawParamRow;
			readerModule.TablesStream.TryReadParamRow(this.origRid, out rawParamRow);
			this.attributes = (int)rawParamRow.Flags;
			this.sequence = rawParamRow.Sequence;
			this.name = readerModule.StringsStream.ReadNoNull(rawParamRow.Name);
			this.declaringMethod = readerModule.GetOwner(this);
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x000221DC File Offset: 0x000203DC
		internal ParamDefMD InitializeAll()
		{
			MemberMDInitializer.Initialize(base.DeclaringMethod);
			MemberMDInitializer.Initialize(base.Attributes);
			MemberMDInitializer.Initialize(base.Sequence);
			MemberMDInitializer.Initialize(base.Name);
			MemberMDInitializer.Initialize(base.MarshalType);
			MemberMDInitializer.Initialize(base.Constant);
			MemberMDInitializer.Initialize<CustomAttribute>(base.CustomAttributes);
			return this;
		}

		// Token: 0x0400041F RID: 1055
		private readonly ModuleDefMD readerModule;

		// Token: 0x04000420 RID: 1056
		private readonly uint origRid;
	}
}
