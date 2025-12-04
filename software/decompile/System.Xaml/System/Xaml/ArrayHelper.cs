using System;
using System.Collections.Generic;

namespace System.Xaml
{
	// Token: 0x02000027 RID: 39
	internal static class ArrayHelper
	{
		// Token: 0x06000149 RID: 329 RVA: 0x0001EF4C File Offset: 0x0001DD4C
		internal static S[] ConvertArrayType<R, S>(ICollection<R> src, Func<R, S> f)
		{
			if (src == null)
			{
				return null;
			}
			int count = src.Count;
			int num = 0;
			S[] array = new S[count];
			foreach (R arg in src)
			{
				array[num++] = f(arg);
			}
			return array;
		}

		// Token: 0x0600014A RID: 330 RVA: 0x0001EFB4 File Offset: 0x0001DDB4
		internal static void ForAll<R>(R[] src, Action<R> f)
		{
			foreach (R obj in src)
			{
				f(obj);
			}
		}

		// Token: 0x0600014B RID: 331 RVA: 0x0001EFE0 File Offset: 0x0001DDE0
		internal static List<T> ToList<T>(IEnumerable<T> src)
		{
			if (src == null)
			{
				return null;
			}
			return new List<T>(src);
		}
	}
}
