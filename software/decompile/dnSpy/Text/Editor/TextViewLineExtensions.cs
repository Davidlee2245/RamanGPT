using System;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000164 RID: 356
	internal static class TextViewLineExtensions
	{
		// Token: 0x06000BD1 RID: 3025 RVA: 0x00036E0E File Offset: 0x0003500E
		public static bool IsVisible(this ITextViewLine line)
		{
			if (line == null)
			{
				throw new ArgumentNullException("line");
			}
			return line.VisibilityState == VisibilityState.FullyVisible || line.VisibilityState == VisibilityState.PartiallyVisible;
		}

		// Token: 0x06000BD2 RID: 3026 RVA: 0x00036E34 File Offset: 0x00035034
		public static bool IsFirstDocumentLine(this ITextViewLine line)
		{
			if (line == null)
			{
				throw new ArgumentNullException("line");
			}
			return line.IsFirstTextViewLineForSnapshotLine && line.Start.Position == 0;
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x00036E6A File Offset: 0x0003506A
		public static bool IsLastDocumentLine(this ITextViewLine line)
		{
			if (line == null)
			{
				throw new ArgumentNullException("line");
			}
			return line.IsLastTextViewLineForSnapshotLine && line.LineBreakLength == 0;
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x00036E90 File Offset: 0x00035090
		public static SnapshotPoint GetPointAfterLineBreak(this ITextViewLine line)
		{
			if (line == null)
			{
				throw new ArgumentNullException("line");
			}
			SnapshotSpan span = line.ExtentIncludingLineBreak;
			if (span.Length != 0)
			{
				return span.End;
			}
			if (span.End == span.Snapshot.Length)
			{
				return span.End;
			}
			return span.End + 1;
		}
	}
}
