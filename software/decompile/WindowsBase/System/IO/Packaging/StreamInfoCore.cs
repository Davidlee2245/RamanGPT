using System;
using MS.Internal.IO.Packaging.CompoundFile;

namespace System.IO.Packaging
{
	// Token: 0x02000117 RID: 279
	internal class StreamInfoCore
	{
		// Token: 0x06000958 RID: 2392 RVA: 0x00045EC7 File Offset: 0x000444C7
		internal StreamInfoCore(string nameStream, string label) : this(nameStream, label, null)
		{
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x00045ED2 File Offset: 0x000444D2
		internal StreamInfoCore(string nameStream, string label, IStream s)
		{
			this.streamName = nameStream;
			this.dataSpaceLabel = label;
			this.safeIStream = s;
			this.exposedStream = null;
		}

		// Token: 0x040010DD RID: 4317
		internal string streamName;

		// Token: 0x040010DE RID: 4318
		internal IStream safeIStream;

		// Token: 0x040010DF RID: 4319
		internal string dataSpaceLabel;

		// Token: 0x040010E0 RID: 4320
		internal object exposedStream;
	}
}
