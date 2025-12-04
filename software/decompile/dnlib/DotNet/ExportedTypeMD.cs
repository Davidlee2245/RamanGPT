using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet
{
	// Token: 0x0200007F RID: 127
	internal sealed class ExportedTypeMD : ExportedType, IMDTokenProviderMD, IMDTokenProvider
	{
		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000604 RID: 1540 RVA: 0x0000F378 File Offset: 0x0000D578
		public uint OrigRid
		{
			get
			{
				return this.origRid;
			}
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x0000F380 File Offset: 0x0000D580
		protected override void InitializeCustomAttributes()
		{
			RidList list = this.readerModule.Metadata.GetCustomAttributeRidList(Table.ExportedType, this.origRid);
			CustomAttributeCollection value = new CustomAttributeCollection(list.Count, list, (object list2, int index) => this.readerModule.ReadCustomAttribute(list[index]));
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, value, null);
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x0000F3F0 File Offset: 0x0000D5F0
		protected override void InitializeCustomDebugInfos()
		{
			List<PdbCustomDebugInfo> list = new List<PdbCustomDebugInfo>();
			this.readerModule.InitializeCustomDebugInfos(new MDToken(base.MDToken.Table, this.origRid), default(GenericParamContext), list);
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, list, null);
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x0000F43F File Offset: 0x0000D63F
		protected override IImplementation GetImplementation_NoLock()
		{
			return this.readerModule.ResolveImplementation(this.implementationRid);
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x0000F454 File Offset: 0x0000D654
		public ExportedTypeMD(ModuleDefMD readerModule, uint rid)
		{
			this.origRid = rid;
			this.rid = rid;
			this.readerModule = readerModule;
			this.module = readerModule;
			RawExportedTypeRow rawExportedTypeRow;
			readerModule.TablesStream.TryReadExportedTypeRow(this.origRid, out rawExportedTypeRow);
			this.implementationRid = rawExportedTypeRow.Implementation;
			this.attributes = (int)rawExportedTypeRow.Flags;
			this.typeDefId = rawExportedTypeRow.TypeDefId;
			this.typeName = readerModule.StringsStream.ReadNoNull(rawExportedTypeRow.TypeName);
			this.typeNamespace = readerModule.StringsStream.ReadNoNull(rawExportedTypeRow.TypeNamespace);
		}

		// Token: 0x0400023C RID: 572
		private readonly ModuleDefMD readerModule;

		// Token: 0x0400023D RID: 573
		private readonly uint origRid;

		// Token: 0x0400023E RID: 574
		private readonly uint implementationRid;
	}
}
