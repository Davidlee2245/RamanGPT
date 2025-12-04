using System;

namespace dnlib.DotNet.Pdb.Managed
{
	// Token: 0x02000224 RID: 548
	internal enum ModuleStreamType : uint
	{
		// Token: 0x040009E6 RID: 2534
		Symbols = 241U,
		// Token: 0x040009E7 RID: 2535
		Lines,
		// Token: 0x040009E8 RID: 2536
		StringTable,
		// Token: 0x040009E9 RID: 2537
		FileInfo,
		// Token: 0x040009EA RID: 2538
		FrameData,
		// Token: 0x040009EB RID: 2539
		InlineeLines,
		// Token: 0x040009EC RID: 2540
		CrossScopeImports,
		// Token: 0x040009ED RID: 2541
		CrossScopeExports,
		// Token: 0x040009EE RID: 2542
		ILLines,
		// Token: 0x040009EF RID: 2543
		FuncMDTokenMap,
		// Token: 0x040009F0 RID: 2544
		TypeMDTokenMap,
		// Token: 0x040009F1 RID: 2545
		MergedAssemblyInput
	}
}
