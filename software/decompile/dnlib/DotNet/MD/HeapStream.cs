using System;
using dnlib.IO;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000260 RID: 608
	public abstract class HeapStream : DotNetStream
	{
		// Token: 0x06001D7C RID: 7548 RVA: 0x00059CA9 File Offset: 0x00057EA9
		protected HeapStream()
		{
		}

		// Token: 0x06001D7D RID: 7549 RVA: 0x00059CB1 File Offset: 0x00057EB1
		protected HeapStream(DataReaderFactory mdReaderFactory, uint metadataBaseOffset, StreamHeader streamHeader) : base(mdReaderFactory, metadataBaseOffset, streamHeader)
		{
		}
	}
}
