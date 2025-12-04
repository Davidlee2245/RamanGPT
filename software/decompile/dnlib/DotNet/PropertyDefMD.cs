using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet
{
	// Token: 0x02000107 RID: 263
	internal sealed class PropertyDefMD : PropertyDef, IMDTokenProviderMD, IMDTokenProvider
	{
		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x06000DF2 RID: 3570 RVA: 0x00022FDA File Offset: 0x000211DA
		public uint OrigRid
		{
			get
			{
				return this.origRid;
			}
		}

		// Token: 0x06000DF3 RID: 3571 RVA: 0x00022FE2 File Offset: 0x000211E2
		protected override Constant GetConstant_NoLock()
		{
			return this.readerModule.ResolveConstant(this.readerModule.Metadata.GetConstantRid(Table.Property, this.origRid));
		}

		// Token: 0x06000DF4 RID: 3572 RVA: 0x00023008 File Offset: 0x00021208
		protected override void InitializeCustomAttributes()
		{
			RidList list = this.readerModule.Metadata.GetCustomAttributeRidList(Table.Property, this.origRid);
			CustomAttributeCollection value = new CustomAttributeCollection(list.Count, list, (object list2, int index) => this.readerModule.ReadCustomAttribute(list[index]));
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, value, null);
		}

		// Token: 0x06000DF5 RID: 3573 RVA: 0x00023078 File Offset: 0x00021278
		protected override void InitializeCustomDebugInfos()
		{
			List<PdbCustomDebugInfo> list = new List<PdbCustomDebugInfo>();
			this.readerModule.InitializeCustomDebugInfos(new MDToken(base.MDToken.Table, this.origRid), new GenericParamContext(this.declaringType2), list);
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, list, null);
		}

		// Token: 0x06000DF6 RID: 3574 RVA: 0x000230CC File Offset: 0x000212CC
		public PropertyDefMD(ModuleDefMD readerModule, uint rid)
		{
			this.origRid = rid;
			this.rid = rid;
			this.readerModule = readerModule;
			RawPropertyRow rawPropertyRow;
			readerModule.TablesStream.TryReadPropertyRow(this.origRid, out rawPropertyRow);
			this.attributes = (int)rawPropertyRow.PropFlags;
			this.name = readerModule.StringsStream.ReadNoNull(rawPropertyRow.Name);
			this.declaringType2 = readerModule.GetOwnerType(this);
			this.type = readerModule.ReadSignature(rawPropertyRow.Type, new GenericParamContext(this.declaringType2));
		}

		// Token: 0x06000DF7 RID: 3575 RVA: 0x00023158 File Offset: 0x00021358
		internal PropertyDefMD InitializeAll()
		{
			MemberMDInitializer.Initialize(base.Attributes);
			MemberMDInitializer.Initialize(base.Name);
			MemberMDInitializer.Initialize(base.Type);
			MemberMDInitializer.Initialize(base.Constant);
			MemberMDInitializer.Initialize<CustomAttribute>(base.CustomAttributes);
			MemberMDInitializer.Initialize(base.GetMethod);
			MemberMDInitializer.Initialize(base.SetMethod);
			MemberMDInitializer.Initialize<MethodDef>(base.OtherMethods);
			MemberMDInitializer.Initialize(base.DeclaringType);
			return this;
		}

		// Token: 0x06000DF8 RID: 3576 RVA: 0x000231D0 File Offset: 0x000213D0
		protected override void InitializePropertyMethods_NoLock()
		{
			if (this.otherMethods != null)
			{
				return;
			}
			TypeDefMD typeDefMD = this.declaringType2 as TypeDefMD;
			IList<MethodDef> getMethods;
			IList<MethodDef> setMethods;
			IList<MethodDef> otherMethods;
			if (typeDefMD == null)
			{
				getMethods = new List<MethodDef>();
				setMethods = new List<MethodDef>();
				otherMethods = new List<MethodDef>();
			}
			else
			{
				typeDefMD.InitializeProperty(this, out getMethods, out setMethods, out otherMethods);
			}
			this.getMethods = getMethods;
			this.setMethods = setMethods;
			this.otherMethods = otherMethods;
		}

		// Token: 0x04000456 RID: 1110
		private readonly ModuleDefMD readerModule;

		// Token: 0x04000457 RID: 1111
		private readonly uint origRid;
	}
}
