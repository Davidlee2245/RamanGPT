using System;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000133 RID: 307
	public static class OptionsHelpers
	{
		// Token: 0x060009E9 RID: 2537 RVA: 0x0002DCD9 File Offset: 0x0002BED9
		public static int FilterTabSize(int tabSize)
		{
			return OptionsHelpers.FilterSize(tabSize, OptionsHelpers.MinimumTabSize, OptionsHelpers.MaximumTabSize);
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x0002DCEB File Offset: 0x0002BEEB
		public static int FilterIndentSize(int indentSize)
		{
			return OptionsHelpers.FilterSize(indentSize, OptionsHelpers.MinimumIndentSize, OptionsHelpers.MaximumIndentSize);
		}

		// Token: 0x060009EB RID: 2539 RVA: 0x0002DCFD File Offset: 0x0002BEFD
		private static int FilterSize(int size, int minSize, int maxSize)
		{
			if (size < minSize)
			{
				return minSize;
			}
			if (size > maxSize)
			{
				return maxSize;
			}
			return size;
		}

		// Token: 0x04000352 RID: 850
		public static readonly int MinimumTabSize = 1;

		// Token: 0x04000353 RID: 851
		public static readonly int MaximumTabSize = 60;

		// Token: 0x04000354 RID: 852
		public static readonly int MinimumIndentSize = 1;

		// Token: 0x04000355 RID: 853
		public static readonly int MaximumIndentSize = 60;
	}
}
