using System;
using dnlib.IO;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000263 RID: 611
	public sealed class GuidStream : HeapStream
	{
		// Token: 0x06001D99 RID: 7577 RVA: 0x0005BD2D File Offset: 0x00059F2D
		public GuidStream()
		{
		}

		// Token: 0x06001D9A RID: 7578 RVA: 0x0005BD35 File Offset: 0x00059F35
		public GuidStream(DataReaderFactory mdReaderFactory, uint metadataBaseOffset, StreamHeader streamHeader) : base(mdReaderFactory, metadataBaseOffset, streamHeader)
		{
		}

		// Token: 0x06001D9B RID: 7579 RVA: 0x0005BD40 File Offset: 0x00059F40
		public override bool IsValidIndex(uint index)
		{
			return index == 0U || (index <= 268435456U && base.IsValidOffset((index - 1U) * 16U, 16));
		}

		// Token: 0x06001D9C RID: 7580 RVA: 0x0005BD60 File Offset: 0x00059F60
		public Guid? Read(uint index)
		{
			if (index == 0U || !this.IsValidIndex(index))
			{
				return null;
			}
			DataReader dataReader = this.dataReader;
			dataReader.Position = (index - 1U) * 16U;
			return new Guid?(dataReader.ReadGuid());
		}
	}
}
