using System;
using System.IO;

namespace dnlib.DotNet.Writer
{
	// Token: 0x02000187 RID: 391
	internal sealed class DataWriterContext
	{
		// Token: 0x060014AC RID: 5292 RVA: 0x00039475 File Offset: 0x00037675
		public DataWriterContext()
		{
			this.OutStream = new MemoryStream();
			this.Writer = new DataWriter(this.OutStream);
		}

		// Token: 0x04000683 RID: 1667
		public readonly MemoryStream OutStream;

		// Token: 0x04000684 RID: 1668
		public readonly DataWriter Writer;
	}
}
