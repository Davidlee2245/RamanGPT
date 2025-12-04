using System;
using System.Runtime.CompilerServices;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Contracts.Text.Editor.OptionsExtensionMethods;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000121 RID: 289
	internal sealed class LineCompressor : ILineTransformSource
	{
		// Token: 0x06000949 RID: 2377 RVA: 0x0002A2BC File Offset: 0x000284BC
		public LineCompressor(IWpfTextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			this.textView = textView;
			textView.Closed += this.TextView_Closed;
			textView.Options.OptionChanged += this.Options_OptionChanged;
			this.InitializeOptions(false);
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x0002A318 File Offset: 0x00028518
		private void InitializeOptions(bool refresh)
		{
			this.compressEmptyOrWhitespaceLines = this.textView.Options.IsCompressEmptyOrWhitespaceLinesEnabled();
			this.compressNonLetterLines = this.textView.Options.IsCompressNonLetterLinesEnabled();
			if (refresh)
			{
				IWpfTextViewLine line = this.textView.TextViewLines.FirstVisibleLine;
				this.textView.DisplayTextLineContainingBufferPosition(line.Start, line.Top - this.textView.ViewportTop, ViewRelativePosition.Top);
			}
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x0002A389 File Offset: 0x00028589
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == "ITextView/CompressEmptyOrWhitespaceLines" || e.OptionId == "ITextView/CompressNonLetterLines")
			{
				this.InitializeOptions(true);
			}
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x0002A3B8 File Offset: 0x000285B8
		public LineTransform GetLineTransform(ITextViewLine line, double yPosition, ViewRelativePosition placement)
		{
			if (!this.compressEmptyOrWhitespaceLines && !this.compressNonLetterLines)
			{
				return new LineTransform(0.0, 0.0, 1.0, 0.0);
			}
			if (!line.IsFirstTextViewLineForSnapshotLine && !line.IsLastTextViewLineForSnapshotLine)
			{
				return new LineTransform(0.0, 0.0, 1.0, 0.0);
			}
			switch (this.GetLineType(line))
			{
			case LineCompressor.LineKind.Normal:
				return new LineTransform(0.0, 0.0, 1.0, 0.0);
			case LineCompressor.LineKind.EmptyOrWhitespace:
				if (this.compressEmptyOrWhitespaceLines)
				{
					return new LineTransform(0.0, 0.0, 0.75, 0.0);
				}
				return new LineTransform(0.0, 0.0, 1.0, 0.0);
			case LineCompressor.LineKind.NoLettersDigits:
				if (this.compressNonLetterLines)
				{
					return new LineTransform(0.0, 0.0, 0.75, 0.0);
				}
				return new LineTransform(0.0, 0.0, 1.0, 0.0);
			default:
				throw new InvalidOperationException();
			}
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x0002A540 File Offset: 0x00028740
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private LineCompressor.LineKind GetLineType(ITextViewLine line)
		{
			IDsTextViewLine dsLine = line as IDsTextViewLine;
			if (dsLine != null && dsLine.HasAdornments)
			{
				return LineCompressor.LineKind.Normal;
			}
			if (line.Length == 0)
			{
				return LineCompressor.LineKind.EmptyOrWhitespace;
			}
			ITextSnapshot snapshot = line.Start.Snapshot;
			char c = snapshot[line.Start.Position + line.Length / 2];
			if (char.IsLetterOrDigit(c))
			{
				return LineCompressor.LineKind.Normal;
			}
			if (line.Length > 150)
			{
				return LineCompressor.LineKind.Normal;
			}
			int end = line.End.Position;
			bool isBlank = true;
			for (int pos = line.Start.Position; pos < end; pos++)
			{
				c = snapshot[pos];
				if (char.IsLetterOrDigit(c))
				{
					return LineCompressor.LineKind.Normal;
				}
				if (isBlank && !char.IsWhiteSpace(c))
				{
					isBlank = false;
				}
			}
			if (!isBlank)
			{
				return LineCompressor.LineKind.NoLettersDigits;
			}
			return LineCompressor.LineKind.EmptyOrWhitespace;
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x0002A60D File Offset: 0x0002880D
		private void TextView_Closed(object sender, EventArgs e)
		{
			this.textView.Closed -= this.TextView_Closed;
			this.textView.Options.OptionChanged -= this.Options_OptionChanged;
		}

		// Token: 0x0400030D RID: 781
		private readonly IWpfTextView textView;

		// Token: 0x0400030E RID: 782
		private bool compressEmptyOrWhitespaceLines;

		// Token: 0x0400030F RID: 783
		private bool compressNonLetterLines;

		// Token: 0x04000310 RID: 784
		private const double SCALE = 0.75;

		// Token: 0x04000311 RID: 785
		private const int MAX_LINE_LENGTH = 150;

		// Token: 0x020007EC RID: 2028
		private enum LineKind
		{
			// Token: 0x040018AB RID: 6315
			Normal,
			// Token: 0x040018AC RID: 6316
			EmptyOrWhitespace,
			// Token: 0x040018AD RID: 6317
			NoLettersDigits
		}
	}
}
