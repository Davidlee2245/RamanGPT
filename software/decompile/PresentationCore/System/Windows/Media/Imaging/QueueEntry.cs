using System;
using System.Collections.Generic;
using System.IO;
using System.Net;

namespace System.Windows.Media.Imaging
{
	// Token: 0x0200087A RID: 2170
	internal class QueueEntry
	{
		// Token: 0x04002F84 RID: 12164
		internal List<WeakReference> decoders;

		// Token: 0x04002F85 RID: 12165
		internal Uri inputUri;

		// Token: 0x04002F86 RID: 12166
		internal Stream inputStream;

		// Token: 0x04002F87 RID: 12167
		internal Stream outputStream;

		// Token: 0x04002F88 RID: 12168
		internal string streamPath;

		// Token: 0x04002F89 RID: 12169
		internal byte[] readBuffer;

		// Token: 0x04002F8A RID: 12170
		internal long contentLength;

		// Token: 0x04002F8B RID: 12171
		internal string contentType;

		// Token: 0x04002F8C RID: 12172
		internal int lastPercent;

		// Token: 0x04002F8D RID: 12173
		internal WebRequest webRequest;
	}
}
