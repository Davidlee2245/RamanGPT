using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet
{
	// Token: 0x020000C5 RID: 197
	internal sealed class InterfaceImplMD : InterfaceImpl, IMDTokenProviderMD, IMDTokenProvider, IContainsGenericParameter2
	{
		// Token: 0x1700031F RID: 799
		// (get) Token: 0x060008CB RID: 2251 RVA: 0x00017DB9 File Offset: 0x00015FB9
		public uint OrigRid
		{
			get
			{
				return this.origRid;
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x060008CC RID: 2252 RVA: 0x00017DC1 File Offset: 0x00015FC1
		bool IContainsGenericParameter2.ContainsGenericParameter
		{
			get
			{
				return TypeHelper.ContainsGenericParameter(this);
			}
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x00017DCC File Offset: 0x00015FCC
		protected override void InitializeCustomAttributes()
		{
			RidList list = this.readerModule.Metadata.GetCustomAttributeRidList(Table.InterfaceImpl, this.origRid);
			CustomAttributeCollection value = new CustomAttributeCollection(list.Count, list, (object list2, int index) => this.readerModule.ReadCustomAttribute(list[index]));
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, value, null);
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x00017E3C File Offset: 0x0001603C
		protected override void InitializeCustomDebugInfos()
		{
			List<PdbCustomDebugInfo> list = new List<PdbCustomDebugInfo>();
			this.readerModule.InitializeCustomDebugInfos(new MDToken(base.MDToken.Table, this.origRid), this.gpContext, list);
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, list, null);
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x00017E88 File Offset: 0x00016088
		public InterfaceImplMD(ModuleDefMD readerModule, uint rid, GenericParamContext gpContext)
		{
			this.origRid = rid;
			this.rid = rid;
			this.readerModule = readerModule;
			this.gpContext = gpContext;
			RawInterfaceImplRow rawInterfaceImplRow;
			readerModule.TablesStream.TryReadInterfaceImplRow(this.origRid, out rawInterfaceImplRow);
			this.@interface = readerModule.ResolveTypeDefOrRef(rawInterfaceImplRow.Interface, gpContext);
		}

		// Token: 0x040002C7 RID: 711
		private readonly ModuleDefMD readerModule;

		// Token: 0x040002C8 RID: 712
		private readonly uint origRid;

		// Token: 0x040002C9 RID: 713
		private readonly GenericParamContext gpContext;
	}
}
