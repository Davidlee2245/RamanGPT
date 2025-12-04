using System;
using System.IO;

namespace MS.Internal.IO.Packaging
{
	// Token: 0x020000D0 RID: 208
	internal interface ITrackingMemoryStreamFactory
	{
		// Token: 0x0600068F RID: 1679
		MemoryStream Create();

		// Token: 0x06000690 RID: 1680
		MemoryStream Create(int capacity);

		// Token: 0x06000691 RID: 1681
		void ReportMemoryUsageDelta(int delta);
	}
}
