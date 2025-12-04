using System;
using dnlib.IO;

namespace dnlib.DotNet.MD
{
	// Token: 0x0200025E RID: 606
	public class CustomDotNetStream : DotNetStream
	{
		// Token: 0x06001D6A RID: 7530 RVA: 0x00059B01 File Offset: 0x00057D01
		public CustomDotNetStream()
		{
		}

		// Token: 0x06001D6B RID: 7531 RVA: 0x00059B09 File Offset: 0x00057D09
		public CustomDotNetStream(DataReaderFactory mdReaderFactory, uint metadataBaseOffset, StreamHeader streamHeader) : base(mdReaderFactory, metadataBaseOffset, streamHeader)
		{
		}
	}
}
