using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet
{
	// Token: 0x02000087 RID: 135
	internal sealed class FileDefMD : FileDef, IMDTokenProviderMD, IMDTokenProvider
	{
		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060006AB RID: 1707 RVA: 0x000103B5 File Offset: 0x0000E5B5
		public uint OrigRid
		{
			get
			{
				return this.origRid;
			}
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x000103C0 File Offset: 0x0000E5C0
		protected override void InitializeCustomAttributes()
		{
			RidList list = this.readerModule.Metadata.GetCustomAttributeRidList(Table.File, this.origRid);
			CustomAttributeCollection value = new CustomAttributeCollection(list.Count, list, (object list2, int index) => this.readerModule.ReadCustomAttribute(list[index]));
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, value, null);
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x00010430 File Offset: 0x0000E630
		protected override void InitializeCustomDebugInfos()
		{
			List<PdbCustomDebugInfo> list = new List<PdbCustomDebugInfo>();
			this.readerModule.InitializeCustomDebugInfos(new MDToken(base.MDToken.Table, this.origRid), default(GenericParamContext), list);
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, list, null);
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x00010480 File Offset: 0x0000E680
		public FileDefMD(ModuleDefMD readerModule, uint rid)
		{
			this.origRid = rid;
			this.rid = rid;
			this.readerModule = readerModule;
			RawFileRow rawFileRow;
			readerModule.TablesStream.TryReadFileRow(this.origRid, out rawFileRow);
			this.attributes = (int)rawFileRow.Flags;
			this.name = readerModule.StringsStream.ReadNoNull(rawFileRow.Name);
			this.hashValue = readerModule.BlobStream.Read(rawFileRow.HashValue);
		}

		// Token: 0x04000273 RID: 627
		private readonly ModuleDefMD readerModule;

		// Token: 0x04000274 RID: 628
		private readonly uint origRid;
	}
}
