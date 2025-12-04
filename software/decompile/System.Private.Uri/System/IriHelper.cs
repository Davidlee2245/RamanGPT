using System;
using System.Text;

namespace System
{
	// Token: 0x0200000E RID: 14
	internal static class IriHelper
	{
		// Token: 0x06000023 RID: 35 RVA: 0x00005478 File Offset: 0x00004678
		internal static bool CheckIriUnicodeRange(char unicode, bool isQuery)
		{
			return (unicode >= '\u00a0' && unicode <= '퟿') || (unicode >= '豈' && unicode <= '﷏') || (unicode >= 'ﷰ' && unicode <= '￯') || (isQuery && unicode >= '' && unicode <= '');
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000054D0 File Offset: 0x000046D0
		internal static bool CheckIriUnicodeRange(char highSurr, char lowSurr, out bool isSurrogatePair, bool isQuery)
		{
			Rune rune;
			if (Rune.TryCreate(highSurr, lowSurr, out rune))
			{
				isSurrogatePair = true;
				return (rune.Value & 65535) < 65534 && rune.Value - 917504 >= 4096 && (isQuery || rune.Value < 983040);
			}
			isSurrogatePair = false;
			return false;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x0000552D File Offset: 0x0000472D
		internal static bool CheckIsReserved(char ch, UriComponents component)
		{
			if ((UriComponents.AbsoluteUri & component) == (UriComponents)0)
			{
				return component == (UriComponents)0 && UriHelper.IsGenDelim(ch);
			}
			return ";/?:@&=+$,#[]!'()*".Contains(ch);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x0000554C File Offset: 0x0000474C
		internal unsafe static string EscapeUnescapeIri(char* pInput, int start, int end, UriComponents component)
		{
			int initialCapacity = end - start;
			ValueStringBuilder valueStringBuilder = new ValueStringBuilder(initialCapacity);
			byte[] array = null;
			int i = start;
			Span<byte> span = new Span<byte>(stackalloc byte[(UIntPtr)4], 4);
			Span<byte> destination = span;
			while (i < end)
			{
				char c;
				if ((c = pInput[i]) == '%')
				{
					if (i + 2 < end)
					{
						c = UriHelper.DecodeHexChars((int)pInput[i + 1], (int)pInput[i + 2]);
						if (c == '￿' || c == '%' || IriHelper.CheckIsReserved(c, component) || UriHelper.IsNotSafeForUnescape(c))
						{
							valueStringBuilder.Append(pInput[i++]);
							valueStringBuilder.Append(pInput[i++]);
							valueStringBuilder.Append(pInput[i]);
						}
						else if (c <= '\u007f')
						{
							valueStringBuilder.Append(c);
							i += 2;
						}
						else
						{
							int num = i;
							int byteCount = 1;
							if (array == null)
							{
								array = new byte[end - i];
							}
							array[0] = (byte)c;
							i += 3;
							while (i < end && pInput[i] == '%' && i + 2 < end)
							{
								c = UriHelper.DecodeHexChars((int)pInput[i + 1], (int)pInput[i + 2]);
								if (c == '￿' || c < '\u0080')
								{
									break;
								}
								array[byteCount++] = (byte)c;
								i += 3;
							}
							i--;
							Encoding encoding = Encoding.GetEncoding(Encoding.UTF8.CodePage, new EncoderReplacementFallback(""), new DecoderReplacementFallback(""));
							char[] array2 = new char[array.Length];
							int chars = encoding.GetChars(array, 0, byteCount, array2, 0);
							if (chars != 0)
							{
								UriHelper.MatchUTF8Sequence(ref valueStringBuilder, array2, chars, array, byteCount, component == UriComponents.Query, true);
							}
							else
							{
								for (int j = num; j <= i; j++)
								{
									valueStringBuilder.Append(pInput[j]);
								}
							}
						}
					}
					else
					{
						valueStringBuilder.Append(pInput[i]);
					}
				}
				else if (c > '\u007f')
				{
					bool flag = false;
					char c2 = '\0';
					bool flag2;
					if (char.IsHighSurrogate(c) && i + 1 < end)
					{
						c2 = pInput[i + 1];
						flag2 = IriHelper.CheckIriUnicodeRange(c, c2, out flag, component == UriComponents.Query);
					}
					else
					{
						flag2 = IriHelper.CheckIriUnicodeRange(c, component == UriComponents.Query);
					}
					if (flag2)
					{
						valueStringBuilder.Append(c);
						if (flag)
						{
							valueStringBuilder.Append(c2);
						}
					}
					else
					{
						Rune replacementChar;
						if (flag)
						{
							replacementChar = new Rune(c, c2);
						}
						else if (!Rune.TryCreate(c, out replacementChar))
						{
							replacementChar = Rune.ReplacementChar;
						}
						int length = replacementChar.EncodeToUtf8(destination);
						Span<byte> span2 = destination.Slice(0, length);
						Span<byte> span3 = span2;
						for (int k = 0; k < span3.Length; k++)
						{
							byte b = *span3[k];
							UriHelper.EscapeAsciiChar(b, ref valueStringBuilder);
						}
					}
					if (flag)
					{
						i++;
					}
				}
				else
				{
					valueStringBuilder.Append(pInput[i]);
				}
				i++;
			}
			return valueStringBuilder.ToString();
		}
	}
}
