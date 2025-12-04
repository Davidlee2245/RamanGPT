using System;

namespace System
{
	// Token: 0x0200000C RID: 12
	internal static class IPv4AddressHelper
	{
		// Token: 0x06000015 RID: 21 RVA: 0x0000469C File Offset: 0x0000389C
		internal unsafe static string ParseCanonicalName(string str, int start, int end, ref bool isLoopback)
		{
			byte* ptr = stackalloc byte[(UIntPtr)4];
			isLoopback = IPv4AddressHelper.Parse(str, ptr, start, end);
			Span<char> span = new Span<char>(stackalloc byte[(UIntPtr)30], 15);
			Span<char> span2 = span;
			int num = 0;
			int num2;
			for (int i = 0; i < 3; i++)
			{
				ptr[i].TryFormat(span2.Slice(num), out num2, default(ReadOnlySpan<char>), null);
				int num3 = num + num2;
				*span2[num3] = '.';
				num = num3 + 1;
			}
			ptr[3].TryFormat(span2.Slice(num), out num2, default(ReadOnlySpan<char>), null);
			return new string(span2.Slice(0, num + num2));
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00004744 File Offset: 0x00003944
		private unsafe static bool Parse(string name, byte* numbers, int start, int end)
		{
			char* ptr;
			if (name == null)
			{
				ptr = null;
			}
			else
			{
				fixed (char* ptr2 = name.GetPinnableReference())
				{
					ptr = ptr2;
				}
			}
			char* name2 = ptr;
			int num = end;
			long num2 = IPv4AddressHelper.ParseNonCanonical(name2, start, ref num, true);
			*numbers = (byte)(num2 >> 24);
			numbers[1] = (byte)(num2 >> 16);
			numbers[2] = (byte)(num2 >> 8);
			numbers[3] = (byte)num2;
			char* ptr2 = null;
			return *numbers == 127;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00004798 File Offset: 0x00003998
		internal unsafe static int ParseHostNumber(ReadOnlySpan<char> str, int start, int end)
		{
			byte* ptr = stackalloc byte[(UIntPtr)4];
			IPv4AddressHelper.ParseCanonical(str, ptr, start, end);
			return ((int)(*ptr) << 24) + ((int)ptr[1] << 16) + ((int)ptr[2] << 8) + (int)ptr[3];
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000047CD File Offset: 0x000039CD
		internal unsafe static bool IsValid(char* name, int start, ref int end, bool allowIPv6, bool notImplicitFile, bool unknownScheme)
		{
			if (allowIPv6 || unknownScheme)
			{
				return IPv4AddressHelper.IsValidCanonical(name, start, ref end, allowIPv6, notImplicitFile);
			}
			return IPv4AddressHelper.ParseNonCanonical(name, start, ref end, notImplicitFile) != -1L;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000047F4 File Offset: 0x000039F4
		private unsafe static bool ParseCanonical(ReadOnlySpan<char> name, byte* numbers, int start, int end)
		{
			for (int i = 0; i < 4; i++)
			{
				int num = 0;
				char c;
				while (start < end && (c = (char)(*name[start])) != '.' && c != ':')
				{
					num = num * 10 + (int)c - 48;
					start++;
				}
				numbers[i] = (byte)num;
				start++;
			}
			return *numbers == 127;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x0000484C File Offset: 0x00003A4C
		internal unsafe static bool IsValidCanonical(char* name, int start, ref int end, bool allowIPv6, bool notImplicitFile)
		{
			int num = 0;
			int num2 = 0;
			bool flag = false;
			bool flag2 = false;
			while (start < end)
			{
				char c = name[start];
				if (allowIPv6)
				{
					if (c == ']' || c == '/')
					{
						break;
					}
					if (c == '%')
					{
						break;
					}
				}
				else if (c == '/' || c == '\\' || (notImplicitFile && (c == ':' || c == '?' || c == '#')))
				{
					break;
				}
				if (c <= '9' && c >= '0')
				{
					if (!flag && c == '0')
					{
						if (start + 1 < end && name[start + 1] == '0')
						{
							return false;
						}
						flag2 = true;
					}
					flag = true;
					num2 = num2 * 10 + (int)(name[start] - '0');
					if (num2 > 255)
					{
						return false;
					}
				}
				else
				{
					if (c != '.')
					{
						return false;
					}
					if (!flag || (num2 > 0 && flag2))
					{
						return false;
					}
					num++;
					flag = false;
					num2 = 0;
					flag2 = false;
				}
				start++;
			}
			bool flag3 = num == 3 && flag;
			if (flag3)
			{
				end = start;
			}
			return flag3;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00004944 File Offset: 0x00003B44
		internal unsafe static long ParseNonCanonical(char* name, int start, ref int end, bool notImplicitFile)
		{
			long* ptr = stackalloc long[(UIntPtr)32];
			long num = 0L;
			bool flag = false;
			int num2 = 0;
			int i;
			for (i = start; i < end; i++)
			{
				char c = name[i];
				num = 0L;
				int num3 = 10;
				if (c == '0')
				{
					num3 = 8;
					i++;
					flag = true;
					if (i < end)
					{
						c = name[i];
						if (c == 'x' || c == 'X')
						{
							num3 = 16;
							i++;
							flag = false;
						}
					}
				}
				while (i < end)
				{
					c = name[i];
					int num4;
					if ((num3 == 10 || num3 == 16) && '0' <= c && c <= '9')
					{
						num4 = (int)(c - '0');
					}
					else if (num3 == 8 && '0' <= c && c <= '7')
					{
						num4 = (int)(c - '0');
					}
					else if (num3 == 16 && 'a' <= c && c <= 'f')
					{
						num4 = (int)(c + '\n' - 'a');
					}
					else
					{
						if (num3 != 16 || 'A' > c || c > 'F')
						{
							break;
						}
						num4 = (int)(c + '\n' - 'A');
					}
					num = num * (long)num3 + (long)num4;
					if (num > (long)((ulong)-1))
					{
						return -1L;
					}
					flag = true;
					i++;
				}
				if (i >= end || name[i] != '.')
				{
					break;
				}
				if (num2 >= 3 || !flag || num > 255L)
				{
					return -1L;
				}
				ptr[num2] = num;
				num2++;
				flag = false;
			}
			if (!flag)
			{
				return -1L;
			}
			if (i < end)
			{
				char c;
				if ((c = name[i]) != '/' && c != '\\' && (!notImplicitFile || (c != ':' && c != '?' && c != '#')))
				{
					return -1L;
				}
				end = i;
			}
			ptr[num2] = num;
			switch (num2)
			{
			case 0:
				if (*ptr > (long)((ulong)-1))
				{
					return -1L;
				}
				return *ptr;
			case 1:
				if (ptr[1] > 16777215L)
				{
					return -1L;
				}
				return *ptr << 24 | (ptr[1] & 16777215L);
			case 2:
				if (ptr[2] > 65535L)
				{
					return -1L;
				}
				return *ptr << 24 | (ptr[1] & 255L) << 16 | (ptr[2] & 65535L);
			case 3:
				if (ptr[3] > 255L)
				{
					return -1L;
				}
				return *ptr << 24 | (ptr[1] & 255L) << 16 | (ptr[2] & 255L) << 8 | (ptr[3] & 255L);
			default:
				return -1L;
			}
		}
	}
}
