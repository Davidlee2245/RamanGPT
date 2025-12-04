using System;

namespace System.Xaml.MS.Impl
{
	// Token: 0x02000066 RID: 102
	internal static class KS
	{
		// Token: 0x060004CF RID: 1231 RVA: 0x0002ABE7 File Offset: 0x000299E7
		public static bool Eq(string a, string b)
		{
			return string.Equals(a, b, StringComparison.Ordinal);
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x0002ABF1 File Offset: 0x000299F1
		public static int IndexOf(string src, string chars)
		{
			return src.IndexOf(chars, StringComparison.Ordinal);
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x0002ABFB File Offset: 0x000299FB
		public static bool EndsWith(string src, string target)
		{
			return src.EndsWith(target, StringComparison.Ordinal);
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x0002AC05 File Offset: 0x00029A05
		public static bool StartsWith(string src, string target)
		{
			return src.StartsWith(target, StringComparison.Ordinal);
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x0002AC0F File Offset: 0x00029A0F
		public static string Fmt(string formatString, params object[] otherArgs)
		{
			return string.Format(TypeConverterHelper.InvariantEnglishUS, formatString, otherArgs);
		}
	}
}
