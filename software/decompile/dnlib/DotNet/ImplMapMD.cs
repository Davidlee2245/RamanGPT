using System;
using dnlib.DotNet.MD;

namespace dnlib.DotNet
{
	// Token: 0x020000BF RID: 191
	internal sealed class ImplMapMD : ImplMap, IMDTokenProviderMD, IMDTokenProvider
	{
		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000872 RID: 2162 RVA: 0x00015D6B File Offset: 0x00013F6B
		public uint OrigRid
		{
			get
			{
				return this.origRid;
			}
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x00015D74 File Offset: 0x00013F74
		public ImplMapMD(ModuleDefMD readerModule, uint rid)
		{
			this.origRid = rid;
			this.rid = rid;
			RawImplMapRow rawImplMapRow;
			readerModule.TablesStream.TryReadImplMapRow(this.origRid, out rawImplMapRow);
			this.attributes = (int)rawImplMapRow.MappingFlags;
			this.name = readerModule.StringsStream.ReadNoNull(rawImplMapRow.ImportName);
			this.module = readerModule.ResolveModuleRef(rawImplMapRow.ImportScope);
		}

		// Token: 0x040002B7 RID: 695
		private readonly uint origRid;
	}
}
