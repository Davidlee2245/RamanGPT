using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Windows.Media;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Classification;
using dnSpy.Contracts.Text.Formatting;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Hex.Formatting
{
	// Token: 0x02000397 RID: 919
	internal sealed class HexHtmlBuilder
	{
		// Token: 0x06001F5E RID: 8030 RVA: 0x0007A9F4 File Offset: 0x00078BF4
		public HexHtmlBuilder(IClassificationFormatMap classificationFormatMap, string delimiter, int tabSize)
		{
			if (tabSize < 1)
			{
				throw new ArgumentOutOfRangeException("tabSize");
			}
			if (classificationFormatMap == null)
			{
				throw new ArgumentNullException("classificationFormatMap");
			}
			this.classificationFormatMap = classificationFormatMap;
			if (delimiter == null)
			{
				throw new ArgumentNullException("delimiter");
			}
			this.delimiter = delimiter;
			this.htmlWriter = new HtmlClipboardFormatWriter
			{
				TabSize = tabSize
			};
			this.cssWriter = new StringBuilder();
		}

		// Token: 0x06001F5F RID: 8031 RVA: 0x0007AA60 File Offset: 0x00078C60
		public void Add(HexBufferLineFormatter bufferLines, HexClassifier classifier, NormalizedHexBufferSpanCollection spans, CancellationToken cancellationToken)
		{
			if (bufferLines == null)
			{
				throw new ArgumentNullException("bufferLines");
			}
			if (classifier == null)
			{
				throw new ArgumentNullException("classifier");
			}
			if (spans == null)
			{
				throw new ArgumentNullException("spans");
			}
			if (spans.Count != 0 && spans[0].Buffer != bufferLines.Buffer)
			{
				throw new ArgumentException();
			}
			List<HexClassificationSpan> classificationSpans = new List<HexClassificationSpan>();
			foreach (HexBufferSpan span in spans)
			{
				if (this.spansCount > 0)
				{
					this.htmlWriter.WriteRaw(this.delimiter);
				}
				this.spansCount++;
				HexBufferPoint pos = span.Start;
				do
				{
					classificationSpans.Clear();
					HexBufferLine line = bufferLines.GetLineFromPosition(pos);
					string text = line.GetText(span);
					HexClassificationContext context = new HexClassificationContext(line, line.TextSpan);
					classifier.GetClassificationSpans(classificationSpans, context, cancellationToken);
					int textPos = 0;
					foreach (HexClassificationSpan tagSpan in classificationSpans)
					{
						if (textPos < tagSpan.Span.Start)
						{
							this.WriteCss(this.classificationFormatMap.DefaultTextProperties);
							this.htmlWriter.WriteSpan(this.cssWriter.ToString(), text, textPos, tagSpan.Span.Start - textPos);
						}
						this.WriteCss(this.classificationFormatMap.GetTextProperties(tagSpan.ClassificationType));
						this.htmlWriter.WriteSpan(this.cssWriter.ToString(), text, tagSpan.Span.Start, tagSpan.Span.Length);
						textPos = tagSpan.Span.End;
					}
					if (textPos < text.Length)
					{
						this.WriteCss(this.classificationFormatMap.DefaultTextProperties);
						this.htmlWriter.WriteSpan(this.cssWriter.ToString(), text, textPos, text.Length - textPos);
					}
					this.htmlWriter.WriteRaw("<br/>");
					pos = line.BufferEnd;
				}
				while (!(pos >= span.End));
			}
		}

		// Token: 0x06001F60 RID: 8032 RVA: 0x0007ACDC File Offset: 0x00078EDC
		private void WriteCss(TextFormattingRunProperties props)
		{
			this.cssWriter.Clear();
			if (!props.ForegroundBrushEmpty)
			{
				this.WriteCssColor("color", props.ForegroundBrush);
			}
			if (!props.BoldEmpty && props.Bold)
			{
				this.cssWriter.Append("font-weight: bold; ");
			}
			if (!props.ItalicEmpty && props.Italic)
			{
				this.cssWriter.Append("font-style: italic; ");
			}
		}

		// Token: 0x06001F61 RID: 8033 RVA: 0x0007AD50 File Offset: 0x00078F50
		private void WriteCssColor(string name, Brush brush)
		{
			SolidColorBrush scb = brush as SolidColorBrush;
			if (scb != null)
			{
				this.cssWriter.Append(string.Format(name + ": rgb({0}, {1}, {2}); ", scb.Color.R, scb.Color.G, scb.Color.B));
			}
		}

		// Token: 0x06001F62 RID: 8034 RVA: 0x0007ADBC File Offset: 0x00078FBC
		public string Create()
		{
			return this.htmlWriter.ToString();
		}

		// Token: 0x04000B8E RID: 2958
		private readonly IClassificationFormatMap classificationFormatMap;

		// Token: 0x04000B8F RID: 2959
		private readonly string delimiter;

		// Token: 0x04000B90 RID: 2960
		private readonly HtmlClipboardFormatWriter htmlWriter;

		// Token: 0x04000B91 RID: 2961
		private readonly StringBuilder cssWriter;

		// Token: 0x04000B92 RID: 2962
		private int spansCount;
	}
}
