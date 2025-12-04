using System;

namespace dnlib.DotNet
{
	// Token: 0x0200009F RID: 159
	public interface IIsTypeOrMethod
	{
		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x060007EF RID: 2031
		bool IsType { get; }

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x060007F0 RID: 2032
		bool IsMethod { get; }
	}
}
