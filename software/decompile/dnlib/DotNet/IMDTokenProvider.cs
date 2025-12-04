using System;

namespace dnlib.DotNet
{
	// Token: 0x02000096 RID: 150
	public interface IMDTokenProvider
	{
		// Token: 0x17000292 RID: 658
		// (get) Token: 0x060007C4 RID: 1988
		MDToken MDToken { get; }

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x060007C5 RID: 1989
		// (set) Token: 0x060007C6 RID: 1990
		uint Rid { get; set; }
	}
}
