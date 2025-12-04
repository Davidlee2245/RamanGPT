using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet
{
	// Token: 0x0200013B RID: 315
	internal sealed class TypeRefMD : TypeRef, IMDTokenProviderMD, IMDTokenProvider
	{
		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x060011CF RID: 4559 RVA: 0x00030739 File Offset: 0x0002E939
		public uint OrigRid
		{
			get
			{
				return this.origRid;
			}
		}

		// Token: 0x060011D0 RID: 4560 RVA: 0x00030741 File Offset: 0x0002E941
		protected override IResolutionScope GetResolutionScope_NoLock()
		{
			return this.readerModule.ResolveResolutionScope(this.resolutionScopeCodedToken);
		}

		// Token: 0x060011D1 RID: 4561 RVA: 0x00030754 File Offset: 0x0002E954
		protected override void InitializeCustomAttributes()
		{
			RidList list = this.readerModule.Metadata.GetCustomAttributeRidList(Table.TypeRef, this.origRid);
			CustomAttributeCollection value = new CustomAttributeCollection(list.Count, list, (object list2, int index) => this.readerModule.ReadCustomAttribute(list[index]));
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, value, null);
		}

		// Token: 0x060011D2 RID: 4562 RVA: 0x000307C4 File Offset: 0x0002E9C4
		protected override void InitializeCustomDebugInfos()
		{
			List<PdbCustomDebugInfo> list = new List<PdbCustomDebugInfo>();
			this.readerModule.InitializeCustomDebugInfos(new MDToken(base.MDToken.Table, this.origRid), default(GenericParamContext), list);
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, list, null);
		}

		// Token: 0x060011D3 RID: 4563 RVA: 0x00030814 File Offset: 0x0002EA14
		public TypeRefMD(ModuleDefMD readerModule, uint rid)
		{
			this.origRid = rid;
			this.rid = rid;
			this.readerModule = readerModule;
			this.module = readerModule;
			RawTypeRefRow rawTypeRefRow;
			readerModule.TablesStream.TryReadTypeRefRow(this.origRid, out rawTypeRefRow);
			this.name = readerModule.StringsStream.ReadNoNull(rawTypeRefRow.Name);
			this.@namespace = readerModule.StringsStream.ReadNoNull(rawTypeRefRow.Namespace);
			this.resolutionScopeCodedToken = rawTypeRefRow.ResolutionScope;
		}

		// Token: 0x0400055F RID: 1375
		private readonly ModuleDefMD readerModule;

		// Token: 0x04000560 RID: 1376
		private readonly uint origRid;

		// Token: 0x04000561 RID: 1377
		private readonly uint resolutionScopeCodedToken;
	}
}
