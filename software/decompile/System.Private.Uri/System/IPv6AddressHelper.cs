using System;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x0200000D RID: 13
	internal static class IPv6AddressHelper
	{
		// Token: 0x0600001C RID: 28 RVA: 0x00004BA4 File Offset: 0x00003DA4
		internal unsafe static string ParseCanonicalName(string str, int start, ref bool isLoopback, ref string scopeId)
		{
			Span<ushort> span = new Span<ushort>(stackalloc byte[(UIntPtr)16], 8);
			Span<ushort> span2 = span;
			span2.Clear();
			IPv6AddressHelper.Parse(str, span2, start, ref scopeId);
			isLoopback = IPv6AddressHelper.IsLoopback(span2);
			ValueTuple<int, int> valueTuple = IPv6AddressHelper.FindCompressionRange(span2);
			int item = valueTuple.Item1;
			int item2 = valueTuple.Item2;
			bool flag = IPv6AddressHelper.ShouldHaveIpv4Embedded(span2);
			Span<char> span3 = new Span<char>(stackalloc byte[(UIntPtr)96], 48);
			Span<char> span4 = span3;
			*span4[0] = '[';
			int num = 1;
			for (int i = 0; i < 8; i++)
			{
				if (flag && i == 6)
				{
					*span4[num++] = ':';
					int num2;
					bool flag2 = (*span2[i] >> 8).TryFormat(span4.Slice(num), out num2, default(ReadOnlySpan<char>), null);
					num += num2;
					*span4[num++] = '.';
					flag2 = ((int)(*span2[i] & 255)).TryFormat(span4.Slice(num), out num2, default(ReadOnlySpan<char>), null);
					num += num2;
					*span4[num++] = '.';
					flag2 = (*span2[i + 1] >> 8).TryFormat(span4.Slice(num), out num2, default(ReadOnlySpan<char>), null);
					num += num2;
					*span4[num++] = '.';
					flag2 = ((int)(*span2[i + 1] & 255)).TryFormat(span4.Slice(num), out num2, default(ReadOnlySpan<char>), null);
					num += num2;
					break;
				}
				if (item == i)
				{
					*span4[num++] = ':';
				}
				if (item <= i && item2 == 8)
				{
					*span4[num++] = ':';
					break;
				}
				if (item > i || i >= item2)
				{
					if (i != 0)
					{
						*span4[num++] = ':';
					}
					int num2;
					bool flag2 = span2[i].TryFormat(span4.Slice(num), out num2, "x", null);
					num += num2;
				}
			}
			*span4[num++] = ']';
			return new string(span4.Slice(0, num));
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00004E14 File Offset: 0x00004014
		private unsafe static bool IsLoopback(ReadOnlySpan<ushort> numbers)
		{
			return *numbers[0] == 0 && *numbers[1] == 0 && *numbers[2] == 0 && *numbers[3] == 0 && *numbers[4] == 0 && ((*numbers[5] == 0 && *numbers[6] == 0 && *numbers[7] == 1) || (*numbers[6] == 32512 && *numbers[7] == 1 && (*numbers[5] == 0 || *numbers[5] == ushort.MaxValue)));
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00004EC0 File Offset: 0x000040C0
		private unsafe static bool InternalIsValid(char* name, int start, ref int end, bool validateStrictAddress)
		{
			int num = 0;
			int num2 = 0;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = true;
			int start2 = 1;
			if (name[start] == ':' && (start + 1 >= end || name[start + 1] != ':'))
			{
				return false;
			}
			int i;
			for (i = start; i < end; i++)
			{
				if (flag3 ? (name[i] >= '0' && name[i] <= '9') : Uri.IsHexDigit(name[i]))
				{
					num2++;
					flag4 = false;
				}
				else
				{
					if (num2 > 4)
					{
						return false;
					}
					if (num2 != 0)
					{
						num++;
						start2 = i - num2;
					}
					char c = name[i];
					if (c <= '.')
					{
						if (c == '%')
						{
							while (++i != end)
							{
								if (name[i] == ']')
								{
									goto IL_EE;
								}
								if (name[i] == '/')
								{
									goto IL_11C;
								}
							}
							return false;
						}
						if (c != '.')
						{
							return false;
						}
						if (flag2)
						{
							return false;
						}
						i = end;
						if (!IPv4AddressHelper.IsValid(name, start2, ref i, true, false, false))
						{
							return false;
						}
						num++;
						flag2 = true;
						i--;
						goto IL_15E;
					}
					else
					{
						if (c == '/')
						{
							goto IL_11C;
						}
						if (c != ':')
						{
							if (c != ']')
							{
								return false;
							}
						}
						else
						{
							if (i <= 0 || name[i - 1] != ':')
							{
								flag4 = true;
								goto IL_15E;
							}
							if (flag)
							{
								return false;
							}
							flag = true;
							flag4 = false;
							goto IL_15E;
						}
					}
					IL_EE:
					start = i;
					i = end;
					goto IL_160;
					IL_15E:
					num2 = 0;
					goto IL_160;
					IL_11C:
					if (validateStrictAddress)
					{
						return false;
					}
					if (num == 0 || flag3)
					{
						return false;
					}
					flag3 = true;
					flag4 = true;
					goto IL_15E;
				}
				IL_160:;
			}
			if (flag3 && (num2 < 1 || num2 > 2))
			{
				return false;
			}
			int num3 = 8 + (flag3 ? 1 : 0);
			if (flag4 || num2 > 4 || !(flag ? (num < num3) : (num == num3)))
			{
				return false;
			}
			if (i == end + 1)
			{
				end = start + 1;
				return true;
			}
			return false;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00005081 File Offset: 0x00004281
		internal unsafe static bool IsValid(char* name, int start, ref int end)
		{
			return IPv6AddressHelper.InternalIsValid(name, start, ref end, false);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x0000508C File Offset: 0x0000428C
		[return: TupleElementNames(new string[]
		{
			"longestSequenceStart",
			"longestSequenceLength"
		})]
		internal unsafe static ValueTuple<int, int> FindCompressionRange(ReadOnlySpan<ushort> numbers)
		{
			int num = 0;
			int num2 = -1;
			int num3 = 0;
			for (int i = 0; i < numbers.Length; i++)
			{
				if (*numbers[i] == 0)
				{
					num3++;
					if (num3 > num)
					{
						num = num3;
						num2 = i - num3 + 1;
					}
				}
				else
				{
					num3 = 0;
				}
			}
			if (num <= 1)
			{
				return new ValueTuple<int, int>(-1, -1);
			}
			return new ValueTuple<int, int>(num2, num2 + num);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000050E8 File Offset: 0x000042E8
		internal unsafe static bool ShouldHaveIpv4Embedded(ReadOnlySpan<ushort> numbers)
		{
			if (*numbers[0] == 0 && *numbers[1] == 0 && *numbers[2] == 0 && *numbers[3] == 0 && *numbers[6] != 0)
			{
				if (*numbers[4] == 0 && (*numbers[5] == 0 || *numbers[5] == 65535))
				{
					return true;
				}
				if (*numbers[4] == 65535 && *numbers[5] == 0)
				{
					return true;
				}
			}
			return *numbers[4] == 0 && *numbers[5] == 24318;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00005190 File Offset: 0x00004390
		internal unsafe static void Parse(ReadOnlySpan<char> address, Span<ushort> numbers, int start, ref string scopeId)
		{
			int num = 0;
			int num2 = 0;
			int num3 = -1;
			bool flag = true;
			int num4 = 0;
			if (*address[start] == 91)
			{
				start++;
			}
			int i = start;
			while (i < address.Length && *address[i] != 93)
			{
				char c = (char)(*address[i]);
				if (c != '%')
				{
					if (c != '/')
					{
						if (c != ':')
						{
							num = num * 16 + Uri.FromHex((char)(*address[i++]));
						}
						else
						{
							*numbers[num2++] = (ushort)num;
							num = 0;
							i++;
							if (*address[i] == 58)
							{
								num3 = num2;
								i++;
							}
							else if (num3 < 0 && num2 < 6)
							{
								continue;
							}
							int num5 = i;
							while (num5 < address.Length && *address[num5] != 93 && *address[num5] != 58 && *address[num5] != 37 && *address[num5] != 47)
							{
								if (num5 >= i + 4)
								{
									break;
								}
								if (*address[num5] == 46)
								{
									while (num5 < address.Length && *address[num5] != 93 && *address[num5] != 47 && *address[num5] != 37)
									{
										num5++;
									}
									num = IPv4AddressHelper.ParseHostNumber(address, i, num5);
									*numbers[num2++] = (ushort)(num >> 16);
									*numbers[num2++] = (ushort)num;
									i = num5;
									num = 0;
									flag = false;
									break;
								}
								num5++;
							}
						}
					}
					else
					{
						if (flag)
						{
							*numbers[num2++] = (ushort)num;
							flag = false;
						}
						i++;
						while (*address[i] != 93)
						{
							num4 = num4 * 10 + (int)(*address[i] - 48);
							i++;
						}
					}
				}
				else
				{
					if (flag)
					{
						*numbers[num2++] = (ushort)num;
						flag = false;
					}
					start = i;
					i++;
					while (i < address.Length && *address[i] != 93 && *address[i] != 47)
					{
						i++;
					}
					scopeId = new string(address.Slice(start, i - start));
					while (i < address.Length)
					{
						if (*address[i] == 93)
						{
							break;
						}
						i++;
					}
				}
			}
			if (flag)
			{
				*numbers[num2++] = (ushort)num;
			}
			if (num3 > 0)
			{
				int num6 = 7;
				int num7 = num2 - 1;
				if (num7 != num6)
				{
					for (int j = num2 - num3; j > 0; j--)
					{
						*numbers[num6--] = *numbers[num7];
						*numbers[num7--] = 0;
					}
				}
			}
		}
	}
}
