using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet
{
	// Token: 0x020000FA RID: 250
	internal sealed class ModuleRefMD : ModuleRef, IMDTokenProviderMD, IMDTokenProvider
	{
		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06000D33 RID: 3379 RVA: 0x00021B12 File Offset: 0x0001FD12
		public uint OrigRid
		{
			get
			{
				return this.origRid;
			}
		}

		// Token: 0x06000D34 RID: 3380 RVA: 0x00021B1C File Offset: 0x0001FD1C
		protected override void InitializeCustomAttributes()
		{
			RidList list = this.readerModule.Metadata.GetCustomAttributeRidList(Table.ModuleRef, this.origRid);
			CustomAttributeCollection value = new CustomAttributeCollection(list.Count, list, (object list2, int index) => this.readerModule.ReadCustomAttribute(list[index]));
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, value, null);
		}

		// Token: 0x06000D35 RID: 3381 RVA: 0x00021B8C File Offset: 0x0001FD8C
		protected override void InitializeCustomDebugInfos()
		{
			List<PdbCustomDebugInfo> list = new List<PdbCustomDebugInfo>();
			this.readerModule.InitializeCustomDebugInfos(new MDToken(base.MDToken.Table, this.origRid), default(GenericParamContext), list);
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, list, null);
		}

		// Token: 0x06000D36 RID: 3382 RVA: 0x00021BDC File Offset: 0x0001FDDC
		public ModuleRefMD(ModuleDefMD readerModule, uint rid)
		{
			this.origRid = rid;
			this.rid = rid;
			this.readerModule = readerModule;
			this.module = readerModule;
			RawModuleRefRow rawModuleRefRow;
			readerModule.TablesStream.TryReadModuleRefRow(this.origRid, out rawModuleRefRow);
			this.name = readerModule.StringsStream.ReadNoNull(rawModuleRefRow.Name);
		}

		// Token: 0x040003D5 RID: 981
		private readonly ModuleDefMD readerModule;

		// Token: 0x040003D6 RID: 982
		private readonly uint origRid;
	}
}
