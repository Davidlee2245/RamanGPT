using System;

namespace dnlib.IO
{
	// Token: 0x02000044 RID: 68
	public interface IFileSection
	{
		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600021C RID: 540
		FileOffset StartOffset { get; }

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600021D RID: 541
		FileOffset EndOffset { get; }
	}
}
