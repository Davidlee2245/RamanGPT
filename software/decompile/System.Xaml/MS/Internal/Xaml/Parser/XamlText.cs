using System;
using System.Diagnostics;
using System.Text;
using System.Xaml;

namespace MS.Internal.Xaml.Parser
{
	// Token: 0x020000D6 RID: 214
	[DebuggerDisplay("{Text}")]
	internal class XamlText
	{
		// Token: 0x06000985 RID: 2437 RVA: 0x0003A2DC File Offset: 0x000390DC
		public XamlText(bool spacePreserve)
		{
			this._sb = new StringBuilder();
			this._isSpacePreserve = spacePreserve;
			this._isWhiteSpaceOnly = true;
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000986 RID: 2438 RVA: 0x0003A2FD File Offset: 0x000390FD
		public bool IsEmpty
		{
			get
			{
				return this._sb.Length == 0;
			}
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000987 RID: 2439 RVA: 0x0003A30D File Offset: 0x0003910D
		public string Text
		{
			get
			{
				return this._sb.ToString();
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000988 RID: 2440 RVA: 0x0003A31C File Offset: 0x0003911C
		public string AttributeText
		{
			get
			{
				string text = this.Text;
				if (text.StartsWith("{}", false, TypeConverterHelper.InvariantEnglishUS))
				{
					return text.Remove(0, "{}".Length);
				}
				return text;
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000989 RID: 2441 RVA: 0x0003A356 File Offset: 0x00039156
		public bool IsSpacePreserved
		{
			get
			{
				return this._isSpacePreserve;
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x0600098A RID: 2442 RVA: 0x0003A35E File Offset: 0x0003915E
		public bool IsWhiteSpaceOnly
		{
			get
			{
				return this._isWhiteSpaceOnly;
			}
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x0003A368 File Offset: 0x00039168
		public void Paste(string text, bool trimLeadingWhitespace, bool convertCRLFtoLF = true)
		{
			bool flag = XamlText.IsWhitespace(text);
			if (this._isSpacePreserve)
			{
				if (convertCRLFtoLF)
				{
					text = text.Replace("\r", "");
				}
				this._sb.Append(text);
			}
			else if (flag)
			{
				if (this.IsEmpty && !trimLeadingWhitespace)
				{
					this._sb.Append(' ');
				}
			}
			else
			{
				bool flag2 = XamlText.IsWhitespaceChar(text[0]);
				bool flag3 = XamlText.IsWhitespaceChar(text[text.Length - 1]);
				bool flag4 = false;
				string value = XamlText.CollapseWhitespace(text);
				if (this._sb.Length > 0)
				{
					if (this._isWhiteSpaceOnly)
					{
						this._sb = new StringBuilder();
					}
					else if (XamlText.IsWhitespaceChar(this._sb[this._sb.Length - 1]))
					{
						flag4 = true;
					}
				}
				if (flag2 && !trimLeadingWhitespace && !flag4)
				{
					this._sb.Append(' ');
				}
				this._sb.Append(value);
				if (flag3)
				{
					this._sb.Append(' ');
				}
			}
			this._isWhiteSpaceOnly = (this._isWhiteSpaceOnly && flag);
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x0600098C RID: 2444 RVA: 0x0003A484 File Offset: 0x00039284
		public bool LooksLikeAMarkupExtension
		{
			get
			{
				int length = this._sb.Length;
				return length > 0 && this._sb[0] == '{' && (length <= 1 || this._sb[1] != '}');
			}
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x0003A4CC File Offset: 0x000392CC
		private static bool IsWhitespace(string text)
		{
			for (int i = 0; i < text.Length; i++)
			{
				if (!XamlText.IsWhitespaceChar(text[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x0003A4FB File Offset: 0x000392FB
		private static bool IsWhitespaceChar(char ch)
		{
			return ch == ' ' || ch == '\t' || ch == '\n' || ch == '\r';
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x0003A514 File Offset: 0x00039314
		private static string CollapseWhitespace(string text)
		{
			StringBuilder stringBuilder = new StringBuilder(text.Length);
			int i = 0;
			while (i < text.Length)
			{
				char c = text[i];
				if (!XamlText.IsWhitespaceChar(c))
				{
					stringBuilder.Append(c);
					i++;
				}
				else
				{
					int num = i;
					while (++num < text.Length && XamlText.IsWhitespaceChar(text[num]))
					{
					}
					if (i != 0 && num != text.Length)
					{
						bool flag = false;
						if (c == '\n' && num - i == 2 && text[i - 1] >= 'ᄀ' && XamlText.HasSurroundingEastAsianChars(i, num, text))
						{
							flag = true;
						}
						if (!flag)
						{
							stringBuilder.Append(' ');
						}
					}
					i = num;
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x0003A5C9 File Offset: 0x000393C9
		public static string TrimLeadingWhitespace(string source)
		{
			return source.TrimStart(new char[]
			{
				' ',
				'\t',
				'\n'
			});
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x0003A5E2 File Offset: 0x000393E2
		public static string TrimTrailingWhitespace(string source)
		{
			return source.TrimEnd(new char[]
			{
				' ',
				'\t',
				'\n'
			});
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x0003A5FC File Offset: 0x000393FC
		private static bool HasSurroundingEastAsianChars(int start, int end, string text)
		{
			int unicodeScalarValue;
			if (start - 2 < 0)
			{
				unicodeScalarValue = (int)text[0];
			}
			else
			{
				unicodeScalarValue = XamlText.ComputeUnicodeScalarValue(start - 1, start - 2, text);
			}
			if (XamlText.IsEastAsianCodePoint(unicodeScalarValue))
			{
				int unicodeScalarValue2;
				if (end + 1 >= text.Length)
				{
					unicodeScalarValue2 = (int)text[end];
				}
				else
				{
					unicodeScalarValue2 = XamlText.ComputeUnicodeScalarValue(end, end, text);
				}
				if (XamlText.IsEastAsianCodePoint(unicodeScalarValue2))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x0003A658 File Offset: 0x00039458
		private static int ComputeUnicodeScalarValue(int takeOneIdx, int takeTwoIdx, string text)
		{
			int result = 0;
			bool flag = false;
			char c = text[takeTwoIdx];
			if (char.IsHighSurrogate(c))
			{
				char c2 = text[takeTwoIdx + 1];
				if (char.IsLowSurrogate(c2))
				{
					flag = true;
					result = (int)(((int)(c & 'Ͽ') << 10 | (c2 & 'Ͽ')) + 'က');
				}
			}
			if (!flag)
			{
				result = (int)text[takeOneIdx];
			}
			return result;
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x0003A6B4 File Offset: 0x000394B4
		private static bool IsEastAsianCodePoint(int unicodeScalarValue)
		{
			for (int i = 0; i < XamlText.EastAsianCodePointRanges.Length; i++)
			{
				if (unicodeScalarValue >= XamlText.EastAsianCodePointRanges[i].Min && unicodeScalarValue <= XamlText.EastAsianCodePointRanges[i].Max)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0400048F RID: 1167
		private const char SPACE = ' ';

		// Token: 0x04000490 RID: 1168
		private const char NEWLINE = '\n';

		// Token: 0x04000491 RID: 1169
		private const char RETURN = '\r';

		// Token: 0x04000492 RID: 1170
		private const char TAB = '\t';

		// Token: 0x04000493 RID: 1171
		private const char OPENCURLIE = '{';

		// Token: 0x04000494 RID: 1172
		private const char CLOSECURLIE = '}';

		// Token: 0x04000495 RID: 1173
		private const string ME_ESCAPE = "{}";

		// Token: 0x04000496 RID: 1174
		private const string RETURN_STRING = "\r";

		// Token: 0x04000497 RID: 1175
		private StringBuilder _sb;

		// Token: 0x04000498 RID: 1176
		private readonly bool _isSpacePreserve;

		// Token: 0x04000499 RID: 1177
		private bool _isWhiteSpaceOnly;

		// Token: 0x0400049A RID: 1178
		private static XamlText.CodePointRange[] EastAsianCodePointRanges = new XamlText.CodePointRange[]
		{
			new XamlText.CodePointRange(4352, 4607),
			new XamlText.CodePointRange(11904, 12245),
			new XamlText.CodePointRange(12272, 12283),
			new XamlText.CodePointRange(12352, 12703),
			new XamlText.CodePointRange(12784, 42191),
			new XamlText.CodePointRange(44032, 55203),
			new XamlText.CodePointRange(63744, 64255),
			new XamlText.CodePointRange(65280, 65519),
			new XamlText.CodePointRange(131072, 173782),
			new XamlText.CodePointRange(194560, 195101)
		};

		// Token: 0x02000158 RID: 344
		private struct CodePointRange
		{
			// Token: 0x06000E3E RID: 3646 RVA: 0x0004972F File Offset: 0x0004852F
			public CodePointRange(int min, int max)
			{
				this.Min = min;
				this.Max = max;
			}

			// Token: 0x0400066C RID: 1644
			public readonly int Min;

			// Token: 0x0400066D RID: 1645
			public readonly int Max;
		}
	}
}
