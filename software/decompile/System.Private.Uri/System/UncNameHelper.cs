using System;

namespace System
{
	// Token: 0x0200000F RID: 15
	internal static class UncNameHelper
	{
		// Token: 0x06000027 RID: 39 RVA: 0x00005834 File Offset: 0x00004A34
		public static string ParseCanonicalName(string str, int start, int end, ref bool loopback)
		{
			return DomainNameHelper.ParseCanonicalName(str, start, end, ref loopback);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00005840 File Offset: 0x00004A40
		public unsafe static bool IsValid(char* name, int start, ref int returnedEnd, bool notImplicitFile)
		{
			int num = returnedEnd;
			if (start == num)
			{
				return false;
			}
			bool flag = false;
			int i;
			for (i = start; i < num; i++)
			{
				if (name[i] == '/' || name[i] == '\\' || (notImplicitFile && (name[i] == ':' || name[i] == '?' || name[i] == '#')))
				{
					num = i;
					break;
				}
				if (name[i] == '.')
				{
					i++;
					break;
				}
				if (char.IsLetter(name[i]) || name[i] == '-' || name[i] == '_')
				{
					flag = true;
				}
				else if (name[i] < '0' || name[i] > '9')
				{
					return false;
				}
			}
			if (!flag)
			{
				return false;
			}
			while (i < num)
			{
				if (name[i] == '/' || name[i] == '\\' || (notImplicitFile && (name[i] == ':' || name[i] == '?' || name[i] == '#')))
				{
					num = i;
					break;
				}
				if (name[i] == '.')
				{
					if (!flag || (i - 1 >= start && name[i - 1] == '.'))
					{
						return false;
					}
					flag = false;
				}
				else if (name[i] == '-' || name[i] == '_')
				{
					if (!flag)
					{
						return false;
					}
				}
				else
				{
					if (!char.IsLetter(name[i]) && (name[i] < '0' || name[i] > '9'))
					{
						return false;
					}
					if (!flag)
					{
						flag = true;
					}
				}
				i++;
			}
			if (i - 1 >= start && name[i - 1] == '.')
			{
				flag = true;
			}
			if (!flag)
			{
				return false;
			}
			returnedEnd = num;
			return true;
		}
	}
}
