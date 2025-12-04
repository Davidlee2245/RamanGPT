using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Media.TextFormatting;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Formatting
{
	// Token: 0x020000A4 RID: 164
	internal sealed class FormattedLineSource : IFormattedLineSource
	{
		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000628 RID: 1576 RVA: 0x0001BAA6 File Offset: 0x00019CA6
		public ITextSnapshot SourceTextSnapshot { get; }

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000629 RID: 1577 RVA: 0x0001BAAE File Offset: 0x00019CAE
		public ITextSnapshot TopTextSnapshot { get; }

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x0600062A RID: 1578 RVA: 0x0001BAB6 File Offset: 0x00019CB6
		public bool UseDisplayMode { get; }

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x0600062B RID: 1579 RVA: 0x0001BABE File Offset: 0x00019CBE
		public int TabSize { get; }

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x0600062C RID: 1580 RVA: 0x0001BAC6 File Offset: 0x00019CC6
		public double BaseIndentation { get; }

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x0001BACE File Offset: 0x00019CCE
		public double WordWrapWidth { get; }

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x0600062E RID: 1582 RVA: 0x0001BAD6 File Offset: 0x00019CD6
		public double MaxAutoIndent { get; }

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x0001BADE File Offset: 0x00019CDE
		public double ColumnWidth { get; }

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000630 RID: 1584 RVA: 0x0001BAE6 File Offset: 0x00019CE6
		public double LineHeight { get; }

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x0001BAEE File Offset: 0x00019CEE
		public double TextHeightAboveBaseline { get; }

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000632 RID: 1586 RVA: 0x0001BAF6 File Offset: 0x00019CF6
		public double TextHeightBelowBaseline { get; }

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x0001BAFE File Offset: 0x00019CFE
		public ITextAndAdornmentSequencer TextAndAdornmentSequencer { get; }

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x0001BB06 File Offset: 0x00019D06
		public TextRunProperties DefaultTextProperties
		{
			get
			{
				return this.classificationFormatMap.DefaultTextProperties;
			}
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x0001BB14 File Offset: 0x00019D14
		public FormattedLineSource(ITextFormatterProvider textFormatterProvider, ITextParagraphPropertiesFactoryService textParagraphPropertiesFactoryService, ITextSnapshot sourceTextSnapshot, ITextSnapshot visualBufferSnapshot, int tabSize, double baseIndent, double wordWrapWidth, double maxAutoIndent, bool useDisplayMode, IClassifier aggregateClassifier, ITextAndAdornmentSequencer sequencer, IClassificationFormatMap classificationFormatMap, bool isViewWrapEnabled)
		{
			if (textFormatterProvider == null)
			{
				throw new ArgumentNullException("textFormatterProvider");
			}
			if (sourceTextSnapshot == null)
			{
				throw new ArgumentNullException("sourceTextSnapshot");
			}
			if (visualBufferSnapshot == null)
			{
				throw new ArgumentNullException("visualBufferSnapshot");
			}
			if (classificationFormatMap == null)
			{
				throw new ArgumentNullException("classificationFormatMap");
			}
			if (tabSize <= 0)
			{
				throw new ArgumentOutOfRangeException("tabSize");
			}
			if (sourceTextSnapshot != visualBufferSnapshot)
			{
				throw new NotSupportedException("Text snapshot must be identical to visual snapshot");
			}
			this.textFormatter = textFormatterProvider.Create(useDisplayMode);
			this.formattedTextCache = new FormattedTextCache(useDisplayMode);
			this.textParagraphPropertiesFactoryService = textParagraphPropertiesFactoryService;
			this.SourceTextSnapshot = sourceTextSnapshot;
			this.TopTextSnapshot = visualBufferSnapshot;
			this.UseDisplayMode = useDisplayMode;
			this.TabSize = tabSize;
			this.BaseIndentation = baseIndent;
			this.WordWrapWidth = wordWrapWidth;
			this.MaxAutoIndent = Math.Round(maxAutoIndent);
			this.ColumnWidth = this.formattedTextCache.GetColumnWidth(classificationFormatMap.DefaultTextProperties);
			this.wrapGlyphWidth = (isViewWrapEnabled ? (1.5 * this.ColumnWidth) : 0.0);
			this.LineHeight = 1.0 + this.formattedTextCache.GetLineHeight(classificationFormatMap.DefaultTextProperties);
			this.TextHeightAboveBaseline = this.formattedTextCache.GetTextHeightAboveBaseline(classificationFormatMap.DefaultTextProperties);
			this.TextHeightBelowBaseline = this.formattedTextCache.GetTextHeightBelowBaseline(classificationFormatMap.DefaultTextProperties);
			if (sequencer == null)
			{
				throw new ArgumentNullException("sequencer");
			}
			this.TextAndAdornmentSequencer = sequencer;
			if (aggregateClassifier == null)
			{
				throw new ArgumentNullException("aggregateClassifier");
			}
			this.aggregateClassifier = aggregateClassifier;
			this.classificationFormatMap = classificationFormatMap;
			this.defaultTextParagraphProperties = new TextFormattingParagraphProperties(classificationFormatMap.DefaultTextProperties, this.ColumnWidth * (double)this.TabSize);
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x0001BCC4 File Offset: 0x00019EC4
		private ITextSnapshotLine GetBufferLine(ITextAndAdornmentCollection coll)
		{
			return coll[0].Span.GetSpans(this.SourceTextSnapshot)[0].Start.GetContainingLine();
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x0001BD00 File Offset: 0x00019F00
		public Collection<IFormattedLine> FormatLineInVisualBuffer(ITextSnapshotLine visualLine)
		{
			if (visualLine == null)
			{
				throw new ArgumentNullException("visualLine");
			}
			if (visualLine.Snapshot != this.TopTextSnapshot)
			{
				throw new ArgumentException();
			}
			ITextAndAdornmentCollection seqColl = this.TextAndAdornmentSequencer.CreateTextAndAdornmentCollection(visualLine, visualLine.Snapshot);
			ITextSnapshotLine bufferLine = this.GetBufferLine(seqColl);
			LinePartsCollection linePartsCollection = this.CreateLinePartsCollection(seqColl, bufferLine.ExtentIncludingLineBreak);
			LinePartsTextSource textSource = new LinePartsTextSource(linePartsCollection);
			Collection<IFormattedLine> lines = new Collection<IFormattedLine>();
			TextLineBreak previousLineBreak = null;
			double autoIndent = this.BaseIndentation;
			int column = 0;
			int linePartsIndex = 0;
			List<LinePart> lineParts = linePartsCollection.LineParts;
			int lineSegment = 0;
			for (;;)
			{
				ITextParagraphPropertiesFactoryService textParagraphPropertiesFactoryService = this.textParagraphPropertiesFactoryService;
				TextParagraphProperties paragraphProperties = ((textParagraphPropertiesFactoryService != null) ? textParagraphPropertiesFactoryService.Create(this, this.classificationFormatMap.DefaultTextProperties, this.TextAndAdornmentSequencer.BufferGraph.CreateMappingSpan(bufferLine.Extent, SpanTrackingMode.EdgeNegative), this.TextAndAdornmentSequencer.BufferGraph.CreateMappingPoint(textSource.ConvertColumnToBufferPosition(column), PointTrackingMode.Negative), lineSegment) : null) ?? this.defaultTextParagraphProperties;
				double paragraphWidth = (this.WordWrapWidth == 0.0) ? 0.0 : Math.Max(1.0, this.WordWrapWidth - autoIndent - this.wrapGlyphWidth);
				textSource.SetMaxLineLength(5000);
				TextLine textLine = this.textFormatter.FormatLine(textSource, column, paragraphWidth, paragraphProperties, previousLineBreak);
				int startColumn = column;
				int length = textLine.GetLength(textSource.EndOfLine);
				column += length;
				int linePartsEnd = linePartsIndex;
				while (linePartsEnd < lineParts.Count)
				{
					LinePart part = lineParts[linePartsEnd];
					linePartsEnd++;
					if (column <= part.Column + part.ColumnLength)
					{
						break;
					}
				}
				linePartsEnd--;
				SnapshotPoint startPos = textSource.ConvertColumnToBufferPosition(startColumn);
				SnapshotPoint endPos = textSource.ConvertColumnToBufferPosition(column);
				if (column >= textSource.Length)
				{
					endPos = bufferLine.ExtentIncludingLineBreak.End;
					linePartsEnd = lineParts.Count - 1;
				}
				SnapshotSpan lineSpan = new SnapshotSpan(startPos, endPos);
				WpfTextViewLine wpfLine = new WpfTextViewLine(this.TextAndAdornmentSequencer.BufferGraph, linePartsCollection, linePartsIndex, linePartsEnd - linePartsIndex + 1, startColumn, column, bufferLine, lineSpan, visualLine.Snapshot, textLine, autoIndent, this.ColumnWidth);
				lines.Add(wpfLine);
				if (column >= textSource.Length)
				{
					return lines;
				}
				if (startColumn == column)
				{
					break;
				}
				for (linePartsIndex = linePartsEnd; linePartsIndex < lineParts.Count; linePartsIndex++)
				{
					LinePart part2 = lineParts[linePartsIndex];
					if (column < part2.Column + part2.ColumnLength)
					{
						break;
					}
				}
				if (lineSegment == 0)
				{
					autoIndent = 0.0;
					int firstCharColumn = textSource.GetColumnOfFirstNonWhitespace();
					if (firstCharColumn < column)
					{
						autoIndent += textLine.GetDistanceFromCharacterHit(new CharacterHit(firstCharColumn, 0));
					}
					autoIndent += (double)(this.TabSize / 2) * this.ColumnWidth;
					if (autoIndent > this.MaxAutoIndent)
					{
						autoIndent = this.MaxAutoIndent;
					}
					autoIndent += this.BaseIndentation;
				}
				previousLineBreak = textLine.GetTextLineBreak();
				lineSegment++;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x0001BFD8 File Offset: 0x0001A1D8
		private LinePartsCollection CreateLinePartsCollection(ITextAndAdornmentCollection coll, SnapshotSpan lineExtent)
		{
			if (coll.Count == 0)
			{
				return new LinePartsCollection(FormattedLineSource.emptyLineParts, lineExtent);
			}
			List<LinePart> list = new List<LinePart>();
			int column = 0;
			int startOffs = lineExtent.Start.Position;
			foreach (ISequenceElement seqElem in coll)
			{
				NormalizedSnapshotSpanCollection seqSpans = seqElem.Span.GetSpans(this.SourceTextSnapshot);
				if (seqElem.ShouldRenderText)
				{
					using (IEnumerator<SnapshotSpan> enumerator2 = seqSpans.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							SnapshotSpan span = enumerator2.Current;
							IList<ClassificationSpan> cspans = this.aggregateClassifier.GetClassificationSpans(span);
							int lastOffs = span.Start.Position;
							for (int i = 0; i < cspans.Count; i++)
							{
								ClassificationSpan cspan = cspans[i];
								int otherSize = cspan.Span.Start.Position - lastOffs;
								if (otherSize != 0)
								{
									list.Add(new LinePart(list.Count, column, new Span(lastOffs - startOffs, otherSize), this.DefaultTextProperties));
									column += otherSize;
								}
								this.Add(list, column, cspan, lineExtent);
								column += cspan.Span.Length;
								lastOffs = cspan.Span.End.Position;
							}
							int lastSize = span.End.Position - lastOffs;
							if (lastSize != 0)
							{
								list.Add(new LinePart(list.Count, column, new Span(lastOffs - startOffs, lastSize), this.DefaultTextProperties));
								column += lastSize;
							}
						}
						continue;
					}
				}
				IAdornmentElement adornmentElement = seqElem as IAdornmentElement;
				if (adornmentElement != null && seqSpans.Count == 1)
				{
					Span span2 = seqSpans[0].Span;
					list.Add(new LinePart(list.Count, column, new Span(span2.Start - startOffs, span2.Length), adornmentElement, this.DefaultTextProperties));
					column += list[list.Count - 1].ColumnLength;
				}
			}
			return new LinePartsCollection(list, lineExtent);
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x0001C248 File Offset: 0x0001A448
		private void Add(List<LinePart> list, int column, ClassificationSpan cspan, SnapshotSpan lineExtent)
		{
			if (cspan.Span.Length == 0)
			{
				return;
			}
			int startOffs = lineExtent.Start.Position;
			TextFormattingRunProperties props = this.classificationFormatMap.GetTextProperties(cspan.ClassificationType);
			if (list.Count > 0)
			{
				LinePart last = list[list.Count - 1];
				if (last.AdornmentElement == null && last.TextRunProperties == props && last.Span.End == cspan.Span.Start)
				{
					list[list.Count - 1] = new LinePart(list.Count - 1, last.Column, Span.FromBounds(last.Span.Start - startOffs, cspan.Span.End - startOffs), last.TextRunProperties);
					return;
				}
			}
			list.Add(new LinePart(list.Count, column, new Span(cspan.Span.Span.Start - startOffs, cspan.Span.Span.Length), props));
		}

		// Token: 0x040001E4 RID: 484
		private readonly ITextParagraphPropertiesFactoryService textParagraphPropertiesFactoryService;

		// Token: 0x040001E5 RID: 485
		private readonly IClassifier aggregateClassifier;

		// Token: 0x040001E6 RID: 486
		private readonly IClassificationFormatMap classificationFormatMap;

		// Token: 0x040001E7 RID: 487
		private readonly FormattedTextCache formattedTextCache;

		// Token: 0x040001E8 RID: 488
		private readonly TextFormatter textFormatter;

		// Token: 0x040001E9 RID: 489
		private readonly TextParagraphProperties defaultTextParagraphProperties;

		// Token: 0x040001EA RID: 490
		private readonly double wrapGlyphWidth;

		// Token: 0x040001EB RID: 491
		private const int MAX_LINE_LENGTH = 5000;

		// Token: 0x040001EC RID: 492
		private static readonly List<LinePart> emptyLineParts = new List<LinePart>();
	}
}
