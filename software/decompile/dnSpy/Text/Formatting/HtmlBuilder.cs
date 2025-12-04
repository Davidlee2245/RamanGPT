using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Windows.Media;
using dnSpy.Contracts.Text.Classification;
using dnSpy.Contracts.Text.Formatting;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Formatting
{
	// Token: 0x020000A7 RID: 167
	internal sealed class HtmlBuilder
	{
		// Token: 0x06000645 RID: 1605 RVA: 0x0001C548 File Offset: 0x0001A748
		public HtmlBuilder(IClassificationFormatMap classificationFormatMap, string delimiter, int tabSize)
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

		// Token: 0x06000646 RID: 1606 RVA: 0x0001C5B4 File Offset: 0x0001A7B4
		public void Add(ISynchronousClassifier classifier, NormalizedSnapshotSpanCollection spans, CancellationToken cancellationToken)
		{
			if (classifier == null)
			{
				throw new ArgumentNullException("classifier");
			}
			if (spans == null)
			{
				throw new ArgumentNullException("spans");
			}
			foreach (SnapshotSpan span in spans)
			{
				if (this.spansCount > 0)
				{
					this.htmlWriter.WriteRaw(this.delimiter);
				}
				this.spansCount++;
				IEnumerable<ClassificationSpan> classificationSpans = classifier.GetClassificationSpans(span, cancellationToken);
				string text = span.GetText();
				int pos = span.Start.Position;
				foreach (ClassificationSpan tagSpan in classificationSpans)
				{
					if (pos < tagSpan.Span.Start)
					{
						this.WriteCss(this.classificationFormatMap.DefaultTextProperties);
						this.htmlWriter.WriteSpan(this.cssWriter.ToString(), text, pos - span.Start.Position, tagSpan.Span.Start.Position - pos);
					}
					this.WriteCss(this.classificationFormatMap.GetTextProperties(tagSpan.ClassificationType));
					this.htmlWriter.WriteSpan(this.cssWriter.ToString(), text, tagSpan.Span.Start - span.Start.Position, tagSpan.Span.Length);
					pos = tagSpan.Span.End;
				}
				if (pos < span.End)
				{
					this.WriteCss(this.classificationFormatMap.DefaultTextProperties);
					this.htmlWriter.WriteSpan(this.cssWriter.ToString(), text, pos - span.Start.Position, span.End.Position - pos);
				}
			}
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x0001C7FC File Offset: 0x0001A9FC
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

		// Token: 0x06000648 RID: 1608 RVA: 0x0001C870 File Offset: 0x0001AA70
		private void WriteCssColor(string name, Brush brush)
		{
			SolidColorBrush scb = brush as SolidColorBrush;
			if (scb != null)
			{
				this.cssWriter.Append(string.Format(name + ": rgb({0}, {1}, {2}); ", scb.Color.R, scb.Color.G, scb.Color.B));
			}
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x0001C8DC File Offset: 0x0001AADC
		public string Create()
		{
			return this.htmlWriter.ToString();
		}

		// Token: 0x040001F1 RID: 497
		private readonly IClassificationFormatMap classificationFormatMap;

		// Token: 0x040001F2 RID: 498
		private readonly string delimiter;

		// Token: 0x040001F3 RID: 499
		private readonly HtmlClipboardFormatWriter htmlWriter;

		// Token: 0x040001F4 RID: 500
		private readonly StringBuilder cssWriter;

		// Token: 0x040001F5 RID: 501
		private int spansCount;
	}
}
