using System;

namespace MS.Internal.Hashing.WindowsBase
{
	// Token: 0x020000B0 RID: 176
	internal static class HashHelper
	{
		// Token: 0x060005BB RID: 1467 RVA: 0x00037E88 File Offset: 0x00036488
		static HashHelper()
		{
			HashHelper.Initialize();
			Type[] types = new Type[0];
			BaseHashHelper.RegisterTypes(typeof(HashHelper).Assembly, types);
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x00037EB6 File Offset: 0x000364B6
		internal static bool HasReliableHashCode(object item)
		{
			return BaseHashHelper.HasReliableHashCode(item);
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x0002771B File Offset: 0x00025D1B
		internal static void Initialize()
		{
		}
	}
}
