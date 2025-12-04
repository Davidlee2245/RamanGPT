using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet
{
	// Token: 0x020000EE RID: 238
	internal sealed class MethodSpecMD : MethodSpec, IMDTokenProviderMD, IMDTokenProvider, IContainsGenericParameter2
	{
		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06000B11 RID: 2833 RVA: 0x0001C1B8 File Offset: 0x0001A3B8
		public uint OrigRid
		{
			get
			{
				return this.origRid;
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06000B12 RID: 2834 RVA: 0x0001C1C0 File Offset: 0x0001A3C0
		bool IContainsGenericParameter2.ContainsGenericParameter
		{
			get
			{
				return TypeHelper.ContainsGenericParameter(this);
			}
		}

		// Token: 0x06000B13 RID: 2835 RVA: 0x0001C1C8 File Offset: 0x0001A3C8
		protected override void InitializeCustomAttributes()
		{
			RidList list = this.readerModule.Metadata.GetCustomAttributeRidList(Table.MethodSpec, this.origRid);
			CustomAttributeCollection value = new CustomAttributeCollection(list.Count, list, (object list2, int index) => this.readerModule.ReadCustomAttribute(list[index]));
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, value, null);
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x0001C238 File Offset: 0x0001A438
		protected override void InitializeCustomDebugInfos()
		{
			List<PdbCustomDebugInfo> list = new List<PdbCustomDebugInfo>();
			this.readerModule.InitializeCustomDebugInfos(new MDToken(base.MDToken.Table, this.origRid), this.gpContext, list);
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, list, null);
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x0001C284 File Offset: 0x0001A484
		public MethodSpecMD(ModuleDefMD readerModule, uint rid, GenericParamContext gpContext)
		{
			this.origRid = rid;
			this.rid = rid;
			this.readerModule = readerModule;
			this.gpContext = gpContext;
			RawMethodSpecRow rawMethodSpecRow;
			readerModule.TablesStream.TryReadMethodSpecRow(this.origRid, out rawMethodSpecRow);
			this.method = readerModule.ResolveMethodDefOrRef(rawMethodSpecRow.Method, gpContext);
			this.instantiation = readerModule.ReadSignature(rawMethodSpecRow.Instantiation, gpContext);
		}

		// Token: 0x04000369 RID: 873
		private readonly ModuleDefMD readerModule;

		// Token: 0x0400036A RID: 874
		private readonly uint origRid;

		// Token: 0x0400036B RID: 875
		private readonly GenericParamContext gpContext;
	}
}
