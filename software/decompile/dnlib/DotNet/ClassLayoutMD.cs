using System;
using dnlib.DotNet.MD;

namespace dnlib.DotNet
{
	// Token: 0x02000062 RID: 98
	internal sealed class ClassLayoutMD : ClassLayout, IMDTokenProviderMD, IMDTokenProvider
	{
		// Token: 0x17000164 RID: 356
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x0000BF87 File Offset: 0x0000A187
		public uint OrigRid
		{
			get
			{
				return this.origRid;
			}
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x0000BF90 File Offset: 0x0000A190
		public ClassLayoutMD(ModuleDefMD readerModule, uint rid)
		{
			this.origRid = rid;
			this.rid = rid;
			RawClassLayoutRow rawClassLayoutRow;
			readerModule.TablesStream.TryReadClassLayoutRow(this.origRid, out rawClassLayoutRow);
			this.classSize = rawClassLayoutRow.ClassSize;
			this.packingSize = rawClassLayoutRow.PackingSize;
		}

		// Token: 0x040001BB RID: 443
		private readonly uint origRid;
	}
}
