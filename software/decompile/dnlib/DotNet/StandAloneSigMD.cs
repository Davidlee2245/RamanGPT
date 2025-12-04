using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet
{
	// Token: 0x02000127 RID: 295
	internal sealed class StandAloneSigMD : StandAloneSig, IMDTokenProviderMD, IMDTokenProvider, IContainsGenericParameter2
	{
		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x06000FD7 RID: 4055 RVA: 0x0002AFF6 File Offset: 0x000291F6
		public uint OrigRid
		{
			get
			{
				return this.origRid;
			}
		}

		// Token: 0x06000FD8 RID: 4056 RVA: 0x0002B000 File Offset: 0x00029200
		protected override void InitializeCustomAttributes()
		{
			RidList list = this.readerModule.Metadata.GetCustomAttributeRidList(Table.StandAloneSig, this.origRid);
			CustomAttributeCollection value = new CustomAttributeCollection(list.Count, list, (object list2, int index) => this.readerModule.ReadCustomAttribute(list[index]));
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, value, null);
		}

		// Token: 0x06000FD9 RID: 4057 RVA: 0x0002B070 File Offset: 0x00029270
		protected override void InitializeCustomDebugInfos()
		{
			List<PdbCustomDebugInfo> list = new List<PdbCustomDebugInfo>();
			this.readerModule.InitializeCustomDebugInfos(new MDToken(base.MDToken.Table, this.origRid), this.gpContext, list);
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, list, null);
		}

		// Token: 0x06000FDA RID: 4058 RVA: 0x0002B0BC File Offset: 0x000292BC
		public StandAloneSigMD(ModuleDefMD readerModule, uint rid, GenericParamContext gpContext)
		{
			this.origRid = rid;
			this.rid = rid;
			this.readerModule = readerModule;
			this.gpContext = gpContext;
			RawStandAloneSigRow rawStandAloneSigRow;
			readerModule.TablesStream.TryReadStandAloneSigRow(this.origRid, out rawStandAloneSigRow);
			this.signature = readerModule.ReadSignature(rawStandAloneSigRow.Signature, gpContext);
		}

		// Token: 0x040004EC RID: 1260
		private readonly ModuleDefMD readerModule;

		// Token: 0x040004ED RID: 1261
		private readonly uint origRid;

		// Token: 0x040004EE RID: 1262
		private readonly GenericParamContext gpContext;
	}
}
