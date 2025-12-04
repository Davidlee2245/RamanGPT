using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace System
{
	// Token: 0x0200001E RID: 30
	internal static class UriHelper
	{
		// Token: 0x060000D7 RID: 215 RVA: 0x0000D590 File Offset: 0x0000C790
		internal unsafe static bool TestForSubPath(char* selfPtr, int selfLength, char* otherPtr, int otherLength, bool ignoreCase)
		{
			int i = 0;
			bool flag = true;
			while (i < selfLength)
			{
				if (i >= otherLength)
				{
					break;
				}
				char c = selfPtr[i];
				char c2 = otherPtr[i];
				if (c == '?' || c == '#')
				{
					return true;
				}
				if (c == '/')
				{
					if (c2 != '/')
					{
						return false;
					}
					if (!flag)
					{
						return false;
					}
					flag = true;
				}
				else
				{
					if (c2 == '?' || c2 == '#')
					{
						break;
					}
					if (!ignoreCase)
					{
						if (c != c2)
						{
							flag = false;
						}
					}
					else if (char.ToLowerInvariant(c) != char.ToLowerInvariant(c2))
					{
						flag = false;
					}
				}
				i++;
			}
			while (i < selfLength)
			{
				char c;
				if ((c = selfPtr[i]) == '?' || c == '#')
				{
					return true;
				}
				if (c == '/')
				{
					return false;
				}
				i++;
			}
			return true;
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x0000D62C File Offset: 0x0000C82C
		internal unsafe static string EscapeString(string stringToEscape, bool checkExistingEscaped, ReadOnlySpan<bool> unreserved, char forceEscape1 = '\0', char forceEscape2 = '\0')
		{
			if (stringToEscape == null)
			{
				throw new ArgumentNullException("stringToEscape");
			}
			if (stringToEscape.Length == 0)
			{
				return string.Empty;
			}
			ReadOnlySpan<bool> noEscape = default(Span<bool>);
			if ((forceEscape1 | forceEscape2) == '\0')
			{
				noEscape = unreserved;
			}
			else
			{
				Span<bool> span = new Span<bool>(stackalloc byte[(UIntPtr)128], 128);
				Span<bool> span2 = span;
				unreserved.CopyTo(span2);
				*span2[(int)forceEscape1] = false;
				*span2[(int)forceEscape2] = false;
				noEscape = span2;
			}
			int num = 0;
			char index;
			while (num < stringToEscape.Length && (index = stringToEscape[num]) <= '\u007f' && *noEscape[(int)index] != 0)
			{
				num++;
			}
			if (num == stringToEscape.Length)
			{
				return stringToEscape;
			}
			Span<char> initialBuffer = new Span<char>(stackalloc byte[(UIntPtr)512], 256);
			ValueStringBuilder valueStringBuilder = new ValueStringBuilder(initialBuffer);
			valueStringBuilder.Append(stringToEscape.AsSpan(0, num));
			UriHelper.EscapeStringToBuilder(stringToEscape.AsSpan(num), ref valueStringBuilder, noEscape, checkExistingEscaped);
			return valueStringBuilder.ToString();
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0000D72C File Offset: 0x0000C92C
		[return: NotNullIfNotNull("dest")]
		internal unsafe static char[] EscapeString(ReadOnlySpan<char> stringToEscape, char[] dest, ref int destPos, bool checkExistingEscaped, char forceEscape1 = '\0', char forceEscape2 = '\0')
		{
			ReadOnlySpan<bool> noEscape = default(Span<bool>);
			if ((forceEscape1 | forceEscape2) == '\0')
			{
				noEscape = UriHelper.UnreservedReservedTable;
			}
			else
			{
				Span<bool> span = new Span<bool>(stackalloc byte[(UIntPtr)128], 128);
				Span<bool> span2 = span;
				UriHelper.UnreservedReservedTable.CopyTo(span2);
				*span2[(int)forceEscape1] = false;
				*span2[(int)forceEscape2] = false;
				noEscape = span2;
			}
			int num = 0;
			char index;
			while (num < stringToEscape.Length && (index = (char)(*stringToEscape[num])) <= '\u007f' && *noEscape[(int)index] != 0)
			{
				num++;
			}
			if (num == stringToEscape.Length)
			{
				if (dest != null)
				{
					UriHelper.<EscapeString>g__EnsureCapacity|3_0(dest, destPos, stringToEscape.Length);
					stringToEscape.CopyTo(dest.AsSpan(destPos));
					destPos += stringToEscape.Length;
				}
				return dest;
			}
			Span<char> initialBuffer = new Span<char>(stackalloc byte[(UIntPtr)512], 256);
			ValueStringBuilder valueStringBuilder = new ValueStringBuilder(initialBuffer);
			valueStringBuilder.Append(stringToEscape.Slice(0, num));
			UriHelper.EscapeStringToBuilder(stringToEscape.Slice(num), ref valueStringBuilder, noEscape, checkExistingEscaped);
			UriHelper.<EscapeString>g__EnsureCapacity|3_0(dest, destPos, valueStringBuilder.Length);
			int num2;
			valueStringBuilder.TryCopyTo(dest.AsSpan(destPos), out num2);
			destPos += num2;
			return dest;
		}

		// Token: 0x060000DA RID: 218 RVA: 0x0000D86C File Offset: 0x0000CA6C
		private unsafe static void EscapeStringToBuilder(ReadOnlySpan<char> stringToEscape, ref ValueStringBuilder vsb, ReadOnlySpan<bool> noEscape, bool checkExistingEscaped)
		{
			Span<byte> span = new Span<byte>(stackalloc byte[(UIntPtr)4], 4);
			Span<byte> destination = span;
			SpanRuneEnumerator spanRuneEnumerator = stringToEscape.EnumerateRunes();
			while (spanRuneEnumerator.MoveNext())
			{
				Rune rune = spanRuneEnumerator.Current;
				if (!rune.IsAscii)
				{
					int length;
					rune.TryEncodeToUtf8(destination, out length);
					Span<byte> span2 = destination.Slice(0, length);
					for (int i = 0; i < span2.Length; i++)
					{
						byte value = *span2[i];
						vsb.Append('%');
						HexConverter.ToCharsBuffer(value, vsb.AppendSpan(2), 0, HexConverter.Casing.Upper);
					}
				}
				else
				{
					byte b = (byte)rune.Value;
					if (*noEscape[(int)b] != 0)
					{
						vsb.Append((char)b);
					}
					else
					{
						if (checkExistingEscaped && b == 37)
						{
							SpanRuneEnumerator spanRuneEnumerator2 = spanRuneEnumerator;
							if (spanRuneEnumerator2.MoveNext())
							{
								Rune rune2 = spanRuneEnumerator2.Current;
								if (rune2.IsAscii && UriHelper.IsHexDigit((char)rune2.Value) && spanRuneEnumerator2.MoveNext())
								{
									Rune rune3 = spanRuneEnumerator2.Current;
									if (rune3.IsAscii && UriHelper.IsHexDigit((char)rune3.Value))
									{
										vsb.Append('%');
										vsb.Append((char)rune2.Value);
										vsb.Append((char)rune3.Value);
										spanRuneEnumerator = spanRuneEnumerator2;
										continue;
									}
								}
							}
						}
						vsb.Append('%');
						HexConverter.ToCharsBuffer(b, vsb.AppendSpan(2), 0, HexConverter.Casing.Upper);
					}
				}
			}
		}

		// Token: 0x060000DB RID: 219 RVA: 0x0000D9D0 File Offset: 0x0000CBD0
		internal unsafe static char[] UnescapeString(string input, int start, int end, char[] dest, ref int destPosition, char rsvd1, char rsvd2, char rsvd3, UnescapeMode unescapeMode, UriParser syntax, bool isQuery)
		{
			char* ptr;
			if (input == null)
			{
				ptr = null;
			}
			else
			{
				fixed (char* pinnableReference = input.GetPinnableReference())
				{
					ptr = pinnableReference;
				}
			}
			char* pStr = ptr;
			return UriHelper.UnescapeString(pStr, start, end, dest, ref destPosition, rsvd1, rsvd2, rsvd3, unescapeMode, syntax, isQuery);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x0000DA08 File Offset: 0x0000CC08
		internal unsafe static char[] UnescapeString(char* pStr, int start, int end, char[] dest, ref int destPosition, char rsvd1, char rsvd2, char rsvd3, UnescapeMode unescapeMode, UriParser syntax, bool isQuery)
		{
			ValueStringBuilder valueStringBuilder = new ValueStringBuilder(dest.Length);
			valueStringBuilder.Append(dest.AsSpan(0, destPosition));
			UriHelper.UnescapeString(pStr, start, end, ref valueStringBuilder, rsvd1, rsvd2, rsvd3, unescapeMode, syntax, isQuery);
			if (valueStringBuilder.Length > dest.Length)
			{
				dest = valueStringBuilder.AsSpan().ToArray();
			}
			else
			{
				valueStringBuilder.AsSpan(destPosition).TryCopyTo(dest.AsSpan(destPosition));
			}
			destPosition = valueStringBuilder.Length;
			valueStringBuilder.Dispose();
			return dest;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000DA98 File Offset: 0x0000CC98
		internal unsafe static void UnescapeString(string input, int start, int end, ref ValueStringBuilder dest, char rsvd1, char rsvd2, char rsvd3, UnescapeMode unescapeMode, UriParser syntax, bool isQuery)
		{
			char* ptr;
			if (input == null)
			{
				ptr = null;
			}
			else
			{
				fixed (char* ptr2 = input.GetPinnableReference())
				{
					ptr = ptr2;
				}
			}
			char* pStr = ptr;
			UriHelper.UnescapeString(pStr, start, end, ref dest, rsvd1, rsvd2, rsvd3, unescapeMode, syntax, isQuery);
			char* ptr2 = null;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x0000DAD0 File Offset: 0x0000CCD0
		internal unsafe static void UnescapeString(char* pStr, int start, int end, ref ValueStringBuilder dest, char rsvd1, char rsvd2, char rsvd3, UnescapeMode unescapeMode, UriParser syntax, bool isQuery)
		{
			byte[] array = null;
			bool flag = false;
			int i = start;
			bool flag2 = Uri.IriParsingStatic(syntax) && (unescapeMode & UnescapeMode.EscapeUnescape) == UnescapeMode.EscapeUnescape;
			char[] array2 = null;
			if ((unescapeMode & UnescapeMode.EscapeUnescape) == UnescapeMode.CopyOnly)
			{
				while (start < end)
				{
					dest.Append(pStr[start++]);
				}
				return;
			}
			for (;;)
			{
				IL_3C:
				char c = '\0';
				while (i < end)
				{
					if ((c = pStr[i]) == '%')
					{
						if ((unescapeMode & UnescapeMode.Unescape) == UnescapeMode.CopyOnly)
						{
							flag = true;
						}
						else if (i + 2 < end)
						{
							c = UriHelper.DecodeHexChars((int)pStr[i + 1], (int)pStr[i + 2]);
							if (unescapeMode >= UnescapeMode.UnescapeAll)
							{
								if (c == '￿')
								{
									if (unescapeMode >= UnescapeMode.UnescapeAllOrThrow)
									{
										goto Block_9;
									}
									goto IL_19A;
								}
							}
							else if (c == '￿')
							{
								if ((unescapeMode & UnescapeMode.Escape) == UnescapeMode.CopyOnly)
								{
									goto IL_19A;
								}
								flag = true;
							}
							else
							{
								if (c == '%')
								{
									i += 2;
									goto IL_19A;
								}
								if (c == rsvd1 || c == rsvd2 || c == rsvd3)
								{
									i += 2;
									goto IL_19A;
								}
								if ((unescapeMode & UnescapeMode.V1ToStringFlag) == UnescapeMode.CopyOnly && UriHelper.IsNotSafeForUnescape(c))
								{
									i += 2;
									goto IL_19A;
								}
								if (flag2 && ((c <= '\u009f' && UriHelper.IsNotSafeForUnescape(c)) || (c > '\u009f' && !IriHelper.CheckIriUnicodeRange(c, isQuery))))
								{
									i += 2;
									goto IL_19A;
								}
							}
						}
						else if (unescapeMode >= UnescapeMode.UnescapeAll)
						{
							if (unescapeMode >= UnescapeMode.UnescapeAllOrThrow)
							{
								goto Block_21;
							}
							goto IL_19A;
						}
						else
						{
							flag = true;
						}
					}
					else
					{
						if ((unescapeMode & (UnescapeMode.Unescape | UnescapeMode.UnescapeAll)) == (UnescapeMode.Unescape | UnescapeMode.UnescapeAll) || (unescapeMode & UnescapeMode.Escape) == UnescapeMode.CopyOnly)
						{
							goto IL_19A;
						}
						if (c == rsvd1 || c == rsvd2 || c == rsvd3)
						{
							flag = true;
						}
						else
						{
							if ((unescapeMode & UnescapeMode.V1ToStringFlag) != UnescapeMode.CopyOnly || (c > '\u001f' && (c < '\u007f' || c > '\u009f')))
							{
								goto IL_19A;
							}
							flag = true;
						}
					}
					IL_1B9:
					while (start < i)
					{
						dest.Append(pStr[start++]);
					}
					if (i != end)
					{
						if (flag)
						{
							UriHelper.EscapeAsciiChar((byte)pStr[i], ref dest);
							flag = false;
							i = (start = i + 1);
							goto IL_3C;
						}
						if (c <= '\u007f')
						{
							dest.Append(c);
							i += 3;
							start = i;
							goto IL_3C;
						}
						int byteCount = 1;
						if (array == null)
						{
							array = new byte[end - i];
						}
						array[0] = (byte)c;
						i += 3;
						while (i < end && pStr[i] == '%' && i + 2 < end)
						{
							c = UriHelper.DecodeHexChars((int)pStr[i + 1], (int)pStr[i + 2]);
							if (c == '￿' || c < '\u0080')
							{
								break;
							}
							array[byteCount++] = (byte)c;
							i += 3;
						}
						if (array2 == null || array2.Length < array.Length)
						{
							array2 = new char[array.Length];
						}
						int chars = UriHelper.s_noFallbackCharUTF8.GetChars(array, 0, byteCount, array2, 0);
						start = i;
						UriHelper.MatchUTF8Sequence(ref dest, array2.AsSpan(0, chars), chars, array, byteCount, isQuery, flag2);
					}
					if (i == end)
					{
						return;
					}
					goto IL_3C;
					IL_19A:
					i++;
				}
				goto IL_1B9;
			}
			Block_9:
			throw new UriFormatException(SR.net_uri_BadString);
			Block_21:
			throw new UriFormatException(SR.net_uri_BadString);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0000DD94 File Offset: 0x0000CF94
		internal unsafe static void MatchUTF8Sequence(ref ValueStringBuilder dest, Span<char> unescapedChars, int charCount, byte[] bytes, int byteCount, bool isQuery, bool iriParsing)
		{
			Span<byte> span = new Span<byte>(stackalloc byte[(UIntPtr)4], 4);
			Span<byte> span2 = span;
			int i = 0;
			fixed (char* pinnableReference = unescapedChars.GetPinnableReference())
			{
				char* ptr = pinnableReference;
				for (int j = 0; j < charCount; j++)
				{
					bool flag = char.IsHighSurrogate(ptr[j]);
					Span<byte> bytes2 = span2;
					int bytes3 = Encoding.UTF8.GetBytes(unescapedChars.Slice(j, flag ? 2 : 1), bytes2);
					bytes2 = bytes2.Slice(0, bytes3);
					bool flag2 = false;
					if (iriParsing)
					{
						if (!flag)
						{
							flag2 = IriHelper.CheckIriUnicodeRange(*unescapedChars[j], isQuery);
						}
						else
						{
							bool flag3;
							flag2 = IriHelper.CheckIriUnicodeRange(*unescapedChars[j], *unescapedChars[j + 1], out flag3, isQuery);
						}
					}
					for (;;)
					{
						if (bytes[i] == *bytes2[0])
						{
							bool flag4 = true;
							int k;
							for (k = 0; k < bytes2.Length; k++)
							{
								if (bytes[i + k] != *bytes2[k])
								{
									flag4 = false;
									break;
								}
							}
							if (flag4)
							{
								break;
							}
							for (int l = 0; l < k; l++)
							{
								UriHelper.EscapeAsciiChar(bytes[i++], ref dest);
							}
						}
						else
						{
							UriHelper.EscapeAsciiChar(bytes[i++], ref dest);
						}
					}
					i += bytes2.Length;
					if (iriParsing)
					{
						if (!flag2)
						{
							for (int m = 0; m < bytes2.Length; m++)
							{
								UriHelper.EscapeAsciiChar(*bytes2[m], ref dest);
							}
						}
						else
						{
							dest.Append(ptr[j]);
							if (flag)
							{
								dest.Append(ptr[j + 1]);
							}
						}
					}
					else
					{
						dest.Append(ptr[j]);
						if (flag)
						{
							dest.Append(ptr[j + 1]);
						}
					}
					if (flag)
					{
						j++;
					}
				}
			}
			while (i < byteCount)
			{
				UriHelper.EscapeAsciiChar(bytes[i++], ref dest);
			}
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x0000DF71 File Offset: 0x0000D171
		internal static void EscapeAsciiChar(byte b, ref ValueStringBuilder to)
		{
			to.Append('%');
			HexConverter.ToCharsBuffer(b, to.AppendSpan(2), 0, HexConverter.Casing.Upper);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0000DF8C File Offset: 0x0000D18C
		internal static char DecodeHexChars(int first, int second)
		{
			int num = HexConverter.FromChar(first);
			int num2 = HexConverter.FromChar(second);
			if ((num | num2) == 255)
			{
				return char.MaxValue;
			}
			return (char)(num << 4 | num2);
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x0000DFBD File Offset: 0x0000D1BD
		internal static bool IsNotSafeForUnescape(char ch)
		{
			return ch <= '\u001f' || (ch >= '\u007f' && ch <= '\u009f') || ";/?:@&=+$,#[]!'()*%\\#".Contains(ch);
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x0000DFDE File Offset: 0x0000D1DE
		internal unsafe static ReadOnlySpan<bool> UnreservedReservedTable
		{
			get
			{
				return new ReadOnlySpan<bool>((void*)(&<PrivateImplementationDetails>.4F870629CD9556FC58FAE91822E7C3217B2110EB2F3E4AEBE8119507401450E3), 128);
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x0000DFEF File Offset: 0x0000D1EF
		internal unsafe static ReadOnlySpan<bool> UnreservedTable
		{
			get
			{
				return new ReadOnlySpan<bool>((void*)(&<PrivateImplementationDetails>.C6C0BAD952234AEB20935021EA00AC85125693BB8D6EB81661B5424F918F746F), 128);
			}
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x0000E000 File Offset: 0x0000D200
		internal static bool IsGenDelim(char ch)
		{
			return ch == ':' || ch == '/' || ch == '?' || ch == '#' || ch == '[' || ch == ']' || ch == '@';
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x0000E027 File Offset: 0x0000D227
		internal static bool IsLWS(char ch)
		{
			return ch <= ' ' && (ch == ' ' || ch == '\n' || ch == '\r' || ch == '\t');
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0000E046 File Offset: 0x0000D246
		internal static bool IsAsciiLetter(char character)
		{
			return ((ulong)(character - 'A') & 18446744073709551583UL) < 26UL;
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x0000E056 File Offset: 0x0000D256
		internal static bool IsAsciiLetterOrDigit(char character)
		{
			return ((ulong)(character - 'A') & 18446744073709551583UL) < 26UL || character - '0' < '\n';
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00006C9D File Offset: 0x00005E9D
		internal static bool IsHexDigit(char character)
		{
			return HexConverter.IsHexChar((int)character);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x0000E070 File Offset: 0x0000D270
		internal static bool IsBidiControlCharacter(char ch)
		{
			return ch == '‎' || ch == '‏' || ch == '‪' || ch == '‫' || ch == '‬' || ch == '‭' || ch == '‮';
		}

		// Token: 0x060000EB RID: 235 RVA: 0x0000E0AC File Offset: 0x0000D2AC
		internal unsafe static string StripBidiControlCharacters(ReadOnlySpan<char> strToClean, string backingString = null)
		{
			int num = 0;
			ReadOnlySpan<char> readOnlySpan = strToClean;
			for (int i = 0; i < readOnlySpan.Length; i++)
			{
				char c = (char)(*readOnlySpan[i]);
				if (c - '‎' <= ' ' && UriHelper.IsBidiControlCharacter(c))
				{
					num++;
				}
			}
			if (num == 0)
			{
				return backingString ?? new string(strToClean);
			}
			if (num == strToClean.Length)
			{
				return string.Empty;
			}
			fixed (char* reference = MemoryMarshal.GetReference<char>(strToClean))
			{
				char* value = reference;
				return string.Create<ValueTuple<IntPtr, int>>(strToClean.Length - num, new ValueTuple<IntPtr, int>((IntPtr)((void*)value), strToClean.Length), delegate(Span<char> buffer, [TupleElementNames(new string[]
				{
					"StrToClean",
					"Length"
				})] ValueTuple<IntPtr, int> state)
				{
					ReadOnlySpan<char> readOnlySpan2 = new ReadOnlySpan<char>((void*)state.Item1, state.Item2);
					int num2 = 0;
					ReadOnlySpan<char> readOnlySpan3 = readOnlySpan2;
					for (int j = 0; j < readOnlySpan3.Length; j++)
					{
						char c2 = (char)(*readOnlySpan3[j]);
						if (c2 - '‎' > ' ' || !UriHelper.IsBidiControlCharacter(c2))
						{
							*buffer[num2++] = c2;
						}
					}
				});
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x0000E19C File Offset: 0x0000D39C
		[CompilerGenerated]
		internal static void <EscapeString>g__EnsureCapacity|3_0(char[] dest, int destSize, int requiredSize)
		{
			if (dest == null || dest.Length - destSize < requiredSize)
			{
				Array.Resize<char>(ref dest, destSize + requiredSize + 120);
			}
		}

		// Token: 0x040000BF RID: 191
		internal static readonly Encoding s_noFallbackCharUTF8 = Encoding.GetEncoding(Encoding.UTF8.CodePage, new EncoderReplacementFallback(""), new DecoderReplacementFallback(""));

		// Token: 0x040000C0 RID: 192
		internal static readonly char[] s_WSchars = new char[]
		{
			' ',
			'\n',
			'\r',
			'\t'
		};
	}
}
