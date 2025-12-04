using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.Emit;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;
using dnlib.PE;
using dnlib.Utils;

namespace dnlib.DotNet
{
	// Token: 0x020000E5 RID: 229
	internal sealed class MethodDefMD : MethodDef, IMDTokenProviderMD, IMDTokenProvider
	{
		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06000AC1 RID: 2753 RVA: 0x0001B562 File Offset: 0x00019762
		public uint OrigRid
		{
			get
			{
				return this.origRid;
			}
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x0001B56C File Offset: 0x0001976C
		protected override void InitializeParamDefs()
		{
			RidList paramRidList = this.readerModule.Metadata.GetParamRidList(this.origRid);
			LazyList<ParamDef, RidList> value = new LazyList<ParamDef, RidList>(paramRidList.Count, this, paramRidList, (RidList list2, int index) => this.readerModule.ResolveParam(list2[index]));
			Interlocked.CompareExchange<LazyList<ParamDef>>(ref this.paramDefs, value, null);
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x0001B5BC File Offset: 0x000197BC
		protected override void InitializeGenericParameters()
		{
			RidList genericParamRidList = this.readerModule.Metadata.GetGenericParamRidList(Table.Method, this.origRid);
			LazyList<GenericParam, RidList> value = new LazyList<GenericParam, RidList>(genericParamRidList.Count, this, genericParamRidList, (RidList list2, int index) => this.readerModule.ResolveGenericParam(list2[index]));
			Interlocked.CompareExchange<LazyList<GenericParam>>(ref this.genericParameters, value, null);
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x0001B60C File Offset: 0x0001980C
		protected override void InitializeDeclSecurities()
		{
			RidList declSecurityRidList = this.readerModule.Metadata.GetDeclSecurityRidList(Table.Method, this.origRid);
			LazyList<DeclSecurity, RidList> value = new LazyList<DeclSecurity, RidList>(declSecurityRidList.Count, declSecurityRidList, (RidList list2, int index) => this.readerModule.ResolveDeclSecurity(list2[index]));
			Interlocked.CompareExchange<IList<DeclSecurity>>(ref this.declSecurities, value, null);
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x0001B659 File Offset: 0x00019859
		protected override ImplMap GetImplMap_NoLock()
		{
			return this.readerModule.ResolveImplMap(this.readerModule.Metadata.GetImplMapRid(Table.Method, this.origRid));
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x0001B67D File Offset: 0x0001987D
		protected override MethodBody GetMethodBody_NoLock()
		{
			return this.readerModule.ReadMethodBody(this, this.origRva, this.origImplAttributes, new GenericParamContext(this.declaringType2, this));
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x0001B6A4 File Offset: 0x000198A4
		protected override void InitializeCustomAttributes()
		{
			RidList list = this.readerModule.Metadata.GetCustomAttributeRidList(Table.Method, this.origRid);
			CustomAttributeCollection value = new CustomAttributeCollection(list.Count, list, (object list2, int index) => this.readerModule.ReadCustomAttribute(list[index]));
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, value, null);
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x0001B714 File Offset: 0x00019914
		protected override void InitializeCustomDebugInfos()
		{
			List<PdbCustomDebugInfo> list = new List<PdbCustomDebugInfo>();
			if (Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, list, null) == null)
			{
				CilBody body = base.Body;
				this.readerModule.InitializeCustomDebugInfos(this, body, list);
			}
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x0001B74C File Offset: 0x0001994C
		protected override void InitializeOverrides()
		{
			TypeDefMD typeDefMD = this.declaringType2 as TypeDefMD;
			IList<MethodOverride> list;
			if (typeDefMD != null)
			{
				list = typeDefMD.GetMethodOverrides(this, new GenericParamContext(this.declaringType2, this));
			}
			else
			{
				IList<MethodOverride> list2 = new List<MethodOverride>();
				list = list2;
			}
			IList<MethodOverride> value = list;
			Interlocked.CompareExchange<IList<MethodOverride>>(ref this.overrides, value, null);
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x0001B794 File Offset: 0x00019994
		protected override void InitializeSemanticsAttributes()
		{
			TypeDefMD typeDefMD = base.DeclaringType as TypeDefMD;
			if (typeDefMD != null)
			{
				typeDefMD.InitializeMethodSemanticsAttributes();
			}
			this.semAttrs |= MethodDef.SEMATTRS_INITD;
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x0001B7C8 File Offset: 0x000199C8
		public MethodDefMD(ModuleDefMD readerModule, uint rid)
		{
			this.origRid = rid;
			this.rid = rid;
			this.readerModule = readerModule;
			RawMethodRow rawMethodRow;
			readerModule.TablesStream.TryReadMethodRow(this.origRid, out rawMethodRow);
			this.rva = (RVA)rawMethodRow.RVA;
			this.implAttributes = (int)rawMethodRow.ImplFlags;
			this.attributes = (int)rawMethodRow.Flags;
			this.name = readerModule.StringsStream.ReadNoNull(rawMethodRow.Name);
			this.origRva = this.rva;
			this.origImplAttributes = (MethodImplAttributes)this.implAttributes;
			this.declaringType2 = readerModule.GetOwnerType(this);
			this.signature = readerModule.ReadSignature(rawMethodRow.Signature, new GenericParamContext(this.declaringType2, this));
			this.parameterList = new ParameterList(this, this.declaringType2);
			this.exportInfo = readerModule.GetExportInfo(rid);
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x0001B8A4 File Offset: 0x00019AA4
		internal MethodDefMD InitializeAll()
		{
			MemberMDInitializer.Initialize(base.RVA);
			MemberMDInitializer.Initialize(base.Attributes);
			MemberMDInitializer.Initialize(base.ImplAttributes);
			MemberMDInitializer.Initialize(base.Name);
			MemberMDInitializer.Initialize(base.Signature);
			MemberMDInitializer.Initialize(base.ImplMap);
			MemberMDInitializer.Initialize(base.MethodBody);
			MemberMDInitializer.Initialize(base.DeclaringType);
			MemberMDInitializer.Initialize<CustomAttribute>(base.CustomAttributes);
			MemberMDInitializer.Initialize<MethodOverride>(base.Overrides);
			MemberMDInitializer.Initialize<ParamDef>(base.ParamDefs);
			MemberMDInitializer.Initialize<GenericParam>(base.GenericParameters);
			MemberMDInitializer.Initialize<DeclSecurity>(base.DeclSecurities);
			return this;
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x0001B950 File Offset: 0x00019B50
		internal override void OnLazyAdd2(int index, ref GenericParam value)
		{
			if (value.Owner != this)
			{
				value = this.readerModule.ForceUpdateRowId<GenericParamMD>(this.readerModule.ReadGenericParam(value.Rid).InitializeAll());
				value.Owner = this;
			}
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x0001B988 File Offset: 0x00019B88
		internal override void OnLazyAdd2(int index, ref ParamDef value)
		{
			if (value.DeclaringMethod != this)
			{
				value = this.readerModule.ForceUpdateRowId<ParamDefMD>(this.readerModule.ReadParam(value.Rid).InitializeAll());
				value.DeclaringMethod = this;
			}
		}

		// Token: 0x0400033A RID: 826
		private readonly ModuleDefMD readerModule;

		// Token: 0x0400033B RID: 827
		private readonly uint origRid;

		// Token: 0x0400033C RID: 828
		private readonly RVA origRva;

		// Token: 0x0400033D RID: 829
		private readonly MethodImplAttributes origImplAttributes;
	}
}
