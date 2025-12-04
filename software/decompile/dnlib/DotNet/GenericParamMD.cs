using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;
using dnlib.Utils;

namespace dnlib.DotNet
{
	// Token: 0x0200008F RID: 143
	internal sealed class GenericParamMD : GenericParam, IMDTokenProviderMD, IMDTokenProvider
	{
		// Token: 0x17000283 RID: 643
		// (get) Token: 0x0600079B RID: 1947 RVA: 0x000153FB File Offset: 0x000135FB
		public uint OrigRid
		{
			get
			{
				return this.origRid;
			}
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x00015404 File Offset: 0x00013604
		protected override void InitializeCustomAttributes()
		{
			RidList list = this.readerModule.Metadata.GetCustomAttributeRidList(Table.GenericParam, this.origRid);
			CustomAttributeCollection value = new CustomAttributeCollection(list.Count, list, (object list2, int index) => this.readerModule.ReadCustomAttribute(list[index]));
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, value, null);
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x00015474 File Offset: 0x00013674
		protected override void InitializeCustomDebugInfos()
		{
			List<PdbCustomDebugInfo> list = new List<PdbCustomDebugInfo>();
			this.readerModule.InitializeCustomDebugInfos(new MDToken(base.MDToken.Table, this.origRid), GenericParamMD.GetGenericParamContext(this.owner), list);
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, list, null);
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x000154C8 File Offset: 0x000136C8
		protected override void InitializeGenericParamConstraints()
		{
			RidList genericParamConstraintRidList = this.readerModule.Metadata.GetGenericParamConstraintRidList(this.origRid);
			LazyList<GenericParamConstraint, RidList> value = new LazyList<GenericParamConstraint, RidList>(genericParamConstraintRidList.Count, this, genericParamConstraintRidList, (RidList list2, int index) => this.readerModule.ResolveGenericParamConstraint(list2[index], GenericParamMD.GetGenericParamContext(this.owner)));
			Interlocked.CompareExchange<LazyList<GenericParamConstraint>>(ref this.genericParamConstraints, value, null);
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x00015518 File Offset: 0x00013718
		private static GenericParamContext GetGenericParamContext(ITypeOrMethodDef tmOwner)
		{
			MethodDef methodDef = tmOwner as MethodDef;
			if (methodDef != null)
			{
				return GenericParamContext.Create(methodDef);
			}
			return new GenericParamContext(tmOwner as TypeDef);
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x00015544 File Offset: 0x00013744
		public GenericParamMD(ModuleDefMD readerModule, uint rid)
		{
			this.origRid = rid;
			this.rid = rid;
			this.readerModule = readerModule;
			RawGenericParamRow rawGenericParamRow;
			readerModule.TablesStream.TryReadGenericParamRow(this.origRid, out rawGenericParamRow);
			this.number = rawGenericParamRow.Number;
			this.attributes = (int)rawGenericParamRow.Flags;
			this.name = readerModule.StringsStream.ReadNoNull(rawGenericParamRow.Name);
			this.owner = readerModule.GetOwner(this);
			if (rawGenericParamRow.Kind != 0U)
			{
				this.kind = readerModule.ResolveTypeDefOrRef(rawGenericParamRow.Kind, GenericParamMD.GetGenericParamContext(this.owner));
			}
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x000155E4 File Offset: 0x000137E4
		internal GenericParamMD InitializeAll()
		{
			MemberMDInitializer.Initialize(base.Owner);
			MemberMDInitializer.Initialize(base.Number);
			MemberMDInitializer.Initialize(base.Flags);
			MemberMDInitializer.Initialize(base.Name);
			MemberMDInitializer.Initialize(base.Kind);
			MemberMDInitializer.Initialize<CustomAttribute>(base.CustomAttributes);
			MemberMDInitializer.Initialize<GenericParamConstraint>(base.GenericParamConstraints);
			return this;
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x0001564C File Offset: 0x0001384C
		internal override void OnLazyAdd2(int index, ref GenericParamConstraint value)
		{
			if (value.Owner != this)
			{
				value = this.readerModule.ForceUpdateRowId<GenericParamConstraintMD>(this.readerModule.ReadGenericParamConstraint(value.Rid, GenericParamMD.GetGenericParamContext(this.owner)).InitializeAll());
				value.Owner = this;
			}
		}

		// Token: 0x0400028F RID: 655
		private readonly ModuleDefMD readerModule;

		// Token: 0x04000290 RID: 656
		private readonly uint origRid;
	}
}
