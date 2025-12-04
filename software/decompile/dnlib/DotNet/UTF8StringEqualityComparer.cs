using System;
using System.Collections.Generic;

namespace dnlib.DotNet
{
	// Token: 0x02000158 RID: 344
	public sealed class UTF8StringEqualityComparer : IEqualityComparer<UTF8String>
	{
		// Token: 0x060012A8 RID: 4776 RVA: 0x000314BB File Offset: 0x0002F6BB
		public bool Equals(UTF8String x, UTF8String y)
		{
			return UTF8String.Equals(x, y);
		}

		// Token: 0x060012A9 RID: 4777 RVA: 0x000314C4 File Offset: 0x0002F6C4
		public int GetHashCode(UTF8String obj)
		{
			return UTF8String.GetHashCode(obj);
		}

		// Token: 0x0400057D RID: 1405
		public static readonly UTF8StringEqualityComparer Instance = new UTF8StringEqualityComparer();
	}
}
