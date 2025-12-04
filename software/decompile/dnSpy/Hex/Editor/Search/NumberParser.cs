using System;
using System.Globalization;

namespace dnSpy.Hex.Editor.Search
{
	// Token: 0x0200047F RID: 1151
	internal static class NumberParser
	{
		// Token: 0x06002691 RID: 9873 RVA: 0x000A28FC File Offset: 0x000A0AFC
		public static bool TryParseUnsigned(string s, ulong min, ulong max, out ulong value)
		{
			value = 0UL;
			s = s.Trim();
			bool isValid;
			if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase) || s.StartsWith("&H", StringComparison.OrdinalIgnoreCase))
			{
				string s2 = s.Substring(2);
				isValid = (s2.Trim() == s2 && ulong.TryParse(s2, NumberStyles.HexNumber, null, out value));
			}
			else
			{
				isValid = ulong.TryParse(s, NumberStyles.Integer, null, out value);
			}
			return isValid && value >= min && value <= max;
		}

		// Token: 0x06002692 RID: 9874 RVA: 0x000A2978 File Offset: 0x000A0B78
		public static bool TryParseSigned(string s, long min, long max, out long value)
		{
			value = 0L;
			s = s.Trim();
			bool isSigned = s.StartsWith("-", StringComparison.OrdinalIgnoreCase);
			if (isSigned)
			{
				s = s.Substring(1);
			}
			ulong value2 = 0UL;
			bool isValid;
			if (s.Trim() != s)
			{
				isValid = false;
			}
			else if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase) || s.StartsWith("&H", StringComparison.OrdinalIgnoreCase))
			{
				string s2 = s.Substring(2);
				isValid = (s2.Trim() == s2 && ulong.TryParse(s2, NumberStyles.HexNumber, null, out value2));
			}
			else
			{
				isValid = ulong.TryParse(s, NumberStyles.Integer, null, out value2);
			}
			if (!isValid)
			{
				return false;
			}
			if (isSigned)
			{
				if (value2 > 9223372036854775808UL)
				{
					return false;
				}
				value = (long)(-(long)value2);
			}
			else
			{
				if (value2 > 9223372036854775807UL)
				{
					return false;
				}
				value = (long)value2;
			}
			return value >= min && value <= max;
		}

		// Token: 0x06002693 RID: 9875 RVA: 0x000A2A4C File Offset: 0x000A0C4C
		public static byte[] TryParseByteArray(string text)
		{
			int byteLength = NumberParser.GetByteLength(text);
			if (byteLength < 0)
			{
				return null;
			}
			if (byteLength == 0)
			{
				return Array.Empty<byte>();
			}
			byte[] bytes = new byte[byteLength];
			int bytesIndex = 0;
			int i = 0;
			while (i < text.Length)
			{
				i = NumberParser.SkipWhitespace(text, i);
				if (i >= text.Length)
				{
					break;
				}
				int b = 0;
				int v = NumberParser.HexToBin(text[i++]);
				if (v < 0)
				{
					return null;
				}
				b |= v << 4;
				i = NumberParser.SkipWhitespace(text, i);
				if (i < text.Length)
				{
					v = NumberParser.HexToBin(text[i++]);
					if (v < 0)
					{
						return null;
					}
					b |= v;
				}
				bytes[bytesIndex] = (byte)b;
				bytesIndex++;
			}
			if (bytesIndex != bytes.Length)
			{
				return null;
			}
			return bytes;
		}

		// Token: 0x06002694 RID: 9876 RVA: 0x000A2AFF File Offset: 0x000A0CFF
		private static int SkipWhitespace(string pattern, int index)
		{
			while (index < pattern.Length && char.IsWhiteSpace(pattern[index]))
			{
				index++;
			}
			return index;
		}

		// Token: 0x06002695 RID: 9877 RVA: 0x000A2B20 File Offset: 0x000A0D20
		private static int GetByteLength(string pattern)
		{
			int nibbles = 0;
			foreach (char c in pattern)
			{
				if (!char.IsWhiteSpace(c))
				{
					if (NumberParser.HexToBin(c) < 0)
					{
						return -1;
					}
					nibbles++;
				}
			}
			return (nibbles + 1) / 2;
		}

		// Token: 0x06002696 RID: 9878 RVA: 0x000A2B66 File Offset: 0x000A0D66
		private static int HexToBin(char c)
		{
			if ('0' <= c && c <= '9')
			{
				return (int)(c - '0');
			}
			if ('a' <= c && c <= 'f')
			{
				return (int)(c - 'a' + '\n');
			}
			if ('A' <= c && c <= 'F')
			{
				return (int)(c - 'A' + '\n');
			}
			return -1;
		}
	}
}
