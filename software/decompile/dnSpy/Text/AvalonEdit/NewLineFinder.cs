using System;
using dnSpy.Contracts.Text;

namespace dnSpy.Text.AvalonEdit
{
	// Token: 0x020001CF RID: 463
	internal static class NewLineFinder
	{
		// Token: 0x06000F66 RID: 3942 RVA: 0x00045864 File Offset: 0x00043A64
		internal static SimpleSegment NextNewLine(ITextSource text, int offset)
		{
			int textLength = text.TextLength;
			int pos = text.IndexOfAny(LineConstants.newLineChars, offset, textLength - offset);
			if (pos < 0)
			{
				return SimpleSegment.Invalid;
			}
			if (text.GetCharAt(pos) == '\r' && pos + 1 < textLength && text.GetCharAt(pos + 1) == '\n')
			{
				return new SimpleSegment(pos, 2);
			}
			return new SimpleSegment(pos, 1);
		}

		// Token: 0x040006A4 RID: 1700
		internal static readonly string[] NewlineStrings = new string[]
		{
			"\r\n",
			"\r",
			"\n",
			"\u0085",
			"\u2028",
			"\u2029"
		};
	}
}
