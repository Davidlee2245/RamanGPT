using System;
using MS.Internal;

// Token: 0x02000002 RID: 2
internal static class ModuleInitializer
{
	// Token: 0x06000002 RID: 2 RVA: 0x000844D4 File Offset: 0x00082AD4
	public static void Initialize()
	{
		NativeWPFDLLLoader.LoadDwrite();
	}
}
