using System;
using System.Collections;

namespace System.IO.Packaging
{
	// Token: 0x02000111 RID: 273
	internal interface IDataTransform
	{
		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000908 RID: 2312
		bool IsReady { get; }

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000909 RID: 2313
		bool FixedSettings { get; }

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x0600090A RID: 2314
		object TransformIdentifier { get; }

		// Token: 0x0600090B RID: 2315
		Stream GetTransformedStream(Stream encodedDataStream, IDictionary transformContext);
	}
}
