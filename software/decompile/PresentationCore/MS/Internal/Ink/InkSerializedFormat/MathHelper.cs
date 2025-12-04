using System;

namespace MS.Internal.Ink.InkSerializedFormat
{
	// Token: 0x02000355 RID: 853
	internal static class MathHelper
	{
		// Token: 0x06002416 RID: 9238 RVA: 0x000FED06 File Offset: 0x000FD306
		internal static int AbsNoThrow(int data)
		{
			if (data >= 0)
			{
				return data;
			}
			return -data;
		}

		// Token: 0x06002417 RID: 9239 RVA: 0x000FED10 File Offset: 0x000FD310
		internal static long AbsNoThrow(long data)
		{
			if (data >= 0L)
			{
				return data;
			}
			return -data;
		}
	}
}
