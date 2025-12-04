using System;

namespace System
{
	// Token: 0x02000004 RID: 4
	internal static class Array2
	{
		// Token: 0x06000003 RID: 3 RVA: 0x00002060 File Offset: 0x00000260
		public static T[] Empty<T>()
		{
			return Array2.EmptyClass<T>.Empty;
		}

		// Token: 0x020002C9 RID: 713
		private static class EmptyClass<T>
		{
			// Token: 0x04000F9E RID: 3998
			public static readonly T[] Empty = new T[0];
		}
	}
}
