using System;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x02000009 RID: 9
	internal static class DomainNameHelper
	{
		// Token: 0x06000009 RID: 9 RVA: 0x00004080 File Offset: 0x00003280
		internal static string ParseCanonicalName(string str, int start, int end, ref bool loopback)
		{
			string text = null;
			for (int i = end - 1; i >= start; i--)
			{
				if (str[i] >= 'A' && str[i] <= 'Z')
				{
					text = str.Substring(start, end - start).ToLowerInvariant();
					break;
				}
				if (str[i] == ':')
				{
					end = i;
				}
			}
			if (text == null)
			{
				text = str.Substring(start, end - start);
			}
			if (text == "localhost" || text == "loopback")
			{
				loopback = true;
				return "localhost";
			}
			return text;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00004108 File Offset: 0x00003308
		internal unsafe static bool IsValid(char* name, int pos, ref int returnedEnd, ref bool notCanonical, bool notImplicitFile)
		{
			char* ptr = name + pos;
			char* ptr2 = ptr;
			char* ptr3 = name + returnedEnd;
			while (ptr2 < ptr3)
			{
				char c = *ptr2;
				if (c > '\u007f')
				{
					return false;
				}
				if (c < 'a' && (c == '/' || c == '\\' || (notImplicitFile && (c == ':' || c == '?' || c == '#'))))
				{
					ptr3 = ptr2;
					break;
				}
				ptr2++;
			}
			if (ptr3 == ptr)
			{
				return false;
			}
			for (;;)
			{
				ptr2 = ptr;
				while (ptr2 < ptr3 && *ptr2 != '.')
				{
					ptr2++;
				}
				if (ptr == ptr2 || (long)(ptr2 - ptr) > 63L || !DomainNameHelper.IsASCIILetterOrDigit(*(ptr++), ref notCanonical))
				{
					break;
				}
				while (ptr < ptr2)
				{
					if (!DomainNameHelper.IsValidDomainLabelCharacter(*(ptr++), ref notCanonical))
					{
						return false;
					}
				}
				ptr++;
				if (ptr >= ptr3)
				{
					goto Block_14;
				}
			}
			return false;
			Block_14:
			returnedEnd = (int)((long)(ptr3 - name));
			return true;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000041C0 File Offset: 0x000033C0
		internal unsafe static bool IsValidByIri(char* name, int pos, ref int returnedEnd, ref bool notCanonical, bool notImplicitFile)
		{
			char* ptr = name + pos;
			char* ptr2 = ptr;
			char* ptr3 = name + returnedEnd;
			while (ptr2 < ptr3)
			{
				char c = *ptr2;
				if (c == '/' || c == '\\' || (notImplicitFile && (c == ':' || c == '?' || c == '#')))
				{
					ptr3 = ptr2;
					break;
				}
				ptr2++;
			}
			if (ptr3 == ptr)
			{
				return false;
			}
			for (;;)
			{
				ptr2 = ptr;
				int num = 0;
				bool flag = false;
				while (ptr2 < ptr3 && *ptr2 != '.' && *ptr2 != '。' && *ptr2 != '．' && *ptr2 != '｡')
				{
					num++;
					if (*ptr2 > 'ÿ')
					{
						num++;
					}
					if (*ptr2 >= '\u00a0')
					{
						flag = true;
					}
					ptr2++;
				}
				if (ptr == ptr2 || (flag ? (num + 4) : num) > 63 || (*(ptr++) < '\u00a0' && !DomainNameHelper.IsASCIILetterOrDigit(*(ptr - 1), ref notCanonical)))
				{
					break;
				}
				while (ptr < ptr2)
				{
					if (*(ptr++) < '\u00a0' && !DomainNameHelper.IsValidDomainLabelCharacter(*(ptr - 1), ref notCanonical))
					{
						return false;
					}
				}
				ptr++;
				if (ptr >= ptr3)
				{
					goto Block_20;
				}
			}
			return false;
			Block_20:
			returnedEnd = (int)((long)(ptr3 - name));
			return true;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000042CC File Offset: 0x000034CC
		internal static string IdnEquivalent(string hostname)
		{
			if (hostname.Length == 0)
			{
				return hostname;
			}
			bool flag = true;
			foreach (char c in hostname)
			{
				if (c > '\u007f')
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return hostname.ToLowerInvariant();
			}
			string unicode = UriHelper.StripBidiControlCharacters(hostname, hostname);
			string result;
			try
			{
				string ascii = DomainNameHelper.s_idnMapping.GetAscii(unicode);
				if (DomainNameHelper.ContainsCharactersUnsafeForNormalizedHost(ascii))
				{
					throw new UriFormatException(SR.net_uri_BadUnicodeHostForIdn);
				}
				result = ascii;
			}
			catch (ArgumentException)
			{
				throw new UriFormatException(SR.net_uri_BadUnicodeHostForIdn);
			}
			return result;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00004368 File Offset: 0x00003568
		private static bool IsIdnAce(string input, int index)
		{
			return input[index] == 'x' && input[index + 1] == 'n' && input[index + 2] == '-' && input[index + 3] == '-';
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000043A0 File Offset: 0x000035A0
		internal unsafe static string UnicodeEquivalent(char* hostname, int start, int end, ref bool allAscii, ref bool atLeastOneValidIdn)
		{
			allAscii = true;
			atLeastOneValidIdn = false;
			string result = null;
			if (end <= start)
			{
				return result;
			}
			string text = UriHelper.StripBidiControlCharacters(new ReadOnlySpan<char>((void*)(hostname + start), end - start), null);
			string text2 = null;
			int num = 0;
			int i = 0;
			int length = text.Length;
			bool flag = false;
			do
			{
				bool flag2 = true;
				bool flag3 = false;
				bool flag4 = false;
				flag = false;
				for (i = num; i < length; i++)
				{
					char c = text[i];
					if (!flag4)
					{
						flag4 = true;
						if (i + 3 < length && c == 'x' && DomainNameHelper.IsIdnAce(text, i))
						{
							flag3 = true;
						}
					}
					if (flag2 && c > '\u007f')
					{
						flag2 = false;
						allAscii = false;
					}
					if (c == '.' || c == '。' || c == '．' || c == '｡')
					{
						flag = true;
						break;
					}
				}
				if (!flag2)
				{
					string text3 = text.Substring(num, i - num);
					try
					{
						text3 = DomainNameHelper.s_idnMapping.GetAscii(text3);
					}
					catch (ArgumentException)
					{
						throw new UriFormatException(SR.net_uri_BadUnicodeHostForIdn);
					}
					text2 += DomainNameHelper.s_idnMapping.GetUnicode(text3);
					if (flag)
					{
						text2 += ".";
					}
				}
				else
				{
					bool flag5 = false;
					if (flag3)
					{
						try
						{
							text2 += DomainNameHelper.s_idnMapping.GetUnicode(text, num, i - num);
							if (flag)
							{
								text2 += ".";
							}
							flag5 = true;
							atLeastOneValidIdn = true;
						}
						catch (ArgumentException)
						{
						}
					}
					if (!flag5)
					{
						text2 += text.Substring(num, i - num).ToLowerInvariant();
						if (flag)
						{
							text2 += ".";
						}
					}
				}
				num = i + (flag ? 1 : 0);
			}
			while (num < length);
			return text2;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00004554 File Offset: 0x00003754
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static bool IsASCIILetterOrDigit(char character, ref bool notCanonical)
		{
			if (character - 'a' <= '\u0019' || character - '0' <= '\t')
			{
				return true;
			}
			if (character - 'A' <= '\u0019')
			{
				notCanonical = true;
				return true;
			}
			return false;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00004576 File Offset: 0x00003776
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static bool IsValidDomainLabelCharacter(char character, ref bool notCanonical)
		{
			if (character - 'a' <= '\u0019' || character - '0' <= '\t' || character == '-' || character == '_')
			{
				return true;
			}
			if (character - 'A' <= '\u0019')
			{
				notCanonical = true;
				return true;
			}
			return false;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000045A2 File Offset: 0x000037A2
		internal static bool ContainsCharactersUnsafeForNormalizedHost(string host)
		{
			return host.IndexOfAny(DomainNameHelper.s_UnsafeForNormalizedHost) != -1;
		}

		// Token: 0x04000007 RID: 7
		private static readonly IdnMapping s_idnMapping = new IdnMapping();

		// Token: 0x04000008 RID: 8
		private static readonly char[] s_UnsafeForNormalizedHost = new char[]
		{
			'\\',
			'/',
			'?',
			'@',
			'#',
			':',
			'[',
			']'
		};
	}
}
