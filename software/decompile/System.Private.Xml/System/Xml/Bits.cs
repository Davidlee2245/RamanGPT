using System;

namespace System.Xml
{
	// Token: 0x0200008A RID: 138
	internal static class Bits
	{
		// Token: 0x060008B2 RID: 2226 RVA: 0x00086F10 File Offset: 0x00085B10
		public static int Count(uint num)
		{
			num = (num & 1431655765U) + (num >> 1 & 1431655765U);
			num = (num & 858993459U) + (num >> 2 & 858993459U);
			num = (num & 252645135U) + (num >> 4 & 252645135U);
			num = (num & 16711935U) + (num >> 8 & 16711935U);
			num = (num & 65535U) + (num >> 16);
			return (int)num;
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x00086F78 File Offset: 0x00085B78
		public static bool ExactlyOne(uint num)
		{
			return num != 0U && (num & num - 1U) == 0U;
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x00086F87 File Offset: 0x00085B87
		public static uint ClearLeast(uint num)
		{
			return num & num - 1U;
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x00086F8E File Offset: 0x00085B8E
		public static int LeastPosition(uint num)
		{
			if (num == 0U)
			{
				return 0;
			}
			return Bits.Count(num ^ num - 1U);
		}
	}
}
