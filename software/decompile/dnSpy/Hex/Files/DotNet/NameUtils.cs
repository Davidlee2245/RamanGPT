using System;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003DF RID: 991
	internal static class NameUtils
	{
		// Token: 0x060021CA RID: 8650 RVA: 0x00088E07 File Offset: 0x00087007
		public static string FilterName(string name)
		{
			return NameUtils.FilterName(name, 512);
		}

		// Token: 0x060021CB RID: 8651 RVA: 0x00088E14 File Offset: 0x00087014
		private static string FilterName(string name, int maxLength)
		{
			int length = Math.Min(maxLength, name.Length);
			int i = 0;
			while (i < length && NameUtils.IsValidChar(name[i]))
			{
				i++;
			}
			if (i != length)
			{
				char[] chars = new char[length];
				for (i = 0; i < chars.Length; i++)
				{
					char c = name[i];
					if (NameUtils.IsValidChar(c))
					{
						chars[i] = c;
					}
					else
					{
						chars[i] = '?';
					}
				}
				return new string(chars);
			}
			if (name.Length == length)
			{
				return name;
			}
			return name.Substring(0, length);
		}

		// Token: 0x060021CC RID: 8652 RVA: 0x00088E96 File Offset: 0x00087096
		private static bool IsValidChar(char c)
		{
			return c >= ' ';
		}

		// Token: 0x04000D0E RID: 3342
		private const int MAX_NAME_LENGTH = 512;
	}
}
