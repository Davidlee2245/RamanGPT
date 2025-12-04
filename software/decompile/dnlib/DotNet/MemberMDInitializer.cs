using System;
using System.Collections.Generic;

namespace dnlib.DotNet
{
	// Token: 0x020000DE RID: 222
	internal static class MemberMDInitializer
	{
		// Token: 0x060009B1 RID: 2481 RVA: 0x0001A040 File Offset: 0x00018240
		public static void Initialize<T>(IEnumerable<T> coll)
		{
			if (coll == null)
			{
				return;
			}
			foreach (T t in coll)
			{
			}
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x0001A088 File Offset: 0x00018288
		public static void Initialize(object o)
		{
		}
	}
}
