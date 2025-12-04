using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet
{
	// Token: 0x020000D1 RID: 209
	internal sealed class ManifestResourceMD : ManifestResource, IMDTokenProviderMD, IMDTokenProvider
	{
		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000903 RID: 2307 RVA: 0x0001804D File Offset: 0x0001624D
		public uint OrigRid
		{
			get
			{
				return this.origRid;
			}
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x00018058 File Offset: 0x00016258
		protected override void InitializeCustomAttributes()
		{
			RidList list = this.readerModule.Metadata.GetCustomAttributeRidList(Table.ManifestResource, this.origRid);
			CustomAttributeCollection value = new CustomAttributeCollection(list.Count, list, (object list2, int index) => this.readerModule.ReadCustomAttribute(list[index]));
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, value, null);
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x000180C8 File Offset: 0x000162C8
		protected override void InitializeCustomDebugInfos()
		{
			List<PdbCustomDebugInfo> list = new List<PdbCustomDebugInfo>();
			this.readerModule.InitializeCustomDebugInfos(new MDToken(base.MDToken.Table, this.origRid), default(GenericParamContext), list);
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, list, null);
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x00018118 File Offset: 0x00016318
		public ManifestResourceMD(ModuleDefMD readerModule, uint rid)
		{
			this.origRid = rid;
			this.rid = rid;
			this.readerModule = readerModule;
			RawManifestResourceRow rawManifestResourceRow;
			readerModule.TablesStream.TryReadManifestResourceRow(this.origRid, out rawManifestResourceRow);
			this.offset = rawManifestResourceRow.Offset;
			this.attributes = (int)rawManifestResourceRow.Flags;
			this.name = readerModule.StringsStream.ReadNoNull(rawManifestResourceRow.Name);
			this.implementation = readerModule.ResolveImplementation(rawManifestResourceRow.Implementation);
		}

		// Token: 0x040002D1 RID: 721
		private readonly ModuleDefMD readerModule;

		// Token: 0x040002D2 RID: 722
		private readonly uint origRid;
	}
}
