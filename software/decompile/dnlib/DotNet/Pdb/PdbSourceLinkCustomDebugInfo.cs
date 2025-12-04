using System;

namespace dnlib.DotNet.Pdb
{
	// Token: 0x020001DE RID: 478
	public sealed class PdbSourceLinkCustomDebugInfo : PdbCustomDebugInfo
	{
		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x060018EA RID: 6378 RVA: 0x0004DD1F File Offset: 0x0004BF1F
		public override PdbCustomDebugInfoKind Kind
		{
			get
			{
				return PdbCustomDebugInfoKind.SourceLink;
			}
		}

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x060018EB RID: 6379 RVA: 0x0004DD26 File Offset: 0x0004BF26
		public override Guid Guid
		{
			get
			{
				return CustomDebugInfoGuids.SourceLink;
			}
		}

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x060018EC RID: 6380 RVA: 0x0004DD2D File Offset: 0x0004BF2D
		// (set) Token: 0x060018ED RID: 6381 RVA: 0x0004DD35 File Offset: 0x0004BF35
		public byte[] FileBlob { get; set; }

		// Token: 0x060018EE RID: 6382 RVA: 0x0004DD3E File Offset: 0x0004BF3E
		public PdbSourceLinkCustomDebugInfo()
		{
		}

		// Token: 0x060018EF RID: 6383 RVA: 0x0004DD46 File Offset: 0x0004BF46
		public PdbSourceLinkCustomDebugInfo(byte[] fileBlob)
		{
			this.FileBlob = fileBlob;
		}
	}
}
