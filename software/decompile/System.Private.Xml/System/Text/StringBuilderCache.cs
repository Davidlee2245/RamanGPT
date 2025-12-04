using System;

namespace System.Text
{
	// Token: 0x02000662 RID: 1634
	internal static class StringBuilderCache
	{
		// Token: 0x0600440C RID: 17420 RVA: 0x001D9984 File Offset: 0x001D8584
		public static StringBuilder Acquire(int capacity = 16)
		{
			if (capacity <= 360)
			{
				StringBuilder stringBuilder = StringBuilderCache.t_cachedInstance;
				if (stringBuilder != null && capacity <= stringBuilder.Capacity)
				{
					StringBuilderCache.t_cachedInstance = null;
					stringBuilder.Clear();
					return stringBuilder;
				}
			}
			return new StringBuilder(capacity);
		}

		// Token: 0x0600440D RID: 17421 RVA: 0x001D99C0 File Offset: 0x001D85C0
		public static void Release(StringBuilder sb)
		{
			if (sb.Capacity <= 360)
			{
				StringBuilderCache.t_cachedInstance = sb;
			}
		}

		// Token: 0x0600440E RID: 17422 RVA: 0x001D99D8 File Offset: 0x001D85D8
		public static string GetStringAndRelease(StringBuilder sb)
		{
			string result = sb.ToString();
			StringBuilderCache.Release(sb);
			return result;
		}

		// Token: 0x040023E0 RID: 9184
		[ThreadStatic]
		private static StringBuilder t_cachedInstance;
	}
}
