using System;

namespace dnlib.DotNet
{
	// Token: 0x020000CE RID: 206
	public interface IVariable
	{
		// Token: 0x1700032E RID: 814
		// (get) Token: 0x060008E2 RID: 2274
		TypeSig Type { get; }

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x060008E3 RID: 2275
		int Index { get; }

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x060008E4 RID: 2276
		// (set) Token: 0x060008E5 RID: 2277
		string Name { get; set; }
	}
}
