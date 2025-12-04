using System;
using dnSpy.Contracts.Hex.Formatting;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000454 RID: 1108
	internal static class HexViewLineExtensions
	{
		// Token: 0x06002536 RID: 9526 RVA: 0x0009C8DF File Offset: 0x0009AADF
		public static bool IsVisible(this HexViewLine line)
		{
			if (line == null)
			{
				throw new ArgumentNullException("line");
			}
			return line.VisibilityState == VisibilityState.FullyVisible || line.VisibilityState == VisibilityState.PartiallyVisible;
		}

		// Token: 0x06002537 RID: 9527 RVA: 0x0009C903 File Offset: 0x0009AB03
		public static bool IsFirstDocumentLine(this HexViewLine line)
		{
			if (line == null)
			{
				throw new ArgumentNullException("line");
			}
			return line.BufferLine.LineNumber == 0;
		}

		// Token: 0x06002538 RID: 9528 RVA: 0x0009C929 File Offset: 0x0009AB29
		public static bool IsLastDocumentLine(this HexViewLine line)
		{
			if (line == null)
			{
				throw new ArgumentNullException("line");
			}
			return line.BufferLine.LineNumber + 1 == line.BufferLine.LineProvider.LineCount;
		}
	}
}
