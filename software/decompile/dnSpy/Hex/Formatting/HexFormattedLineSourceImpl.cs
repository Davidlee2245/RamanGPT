using System;
using System.Collections.Generic;
using System.Windows.Media.TextFormatting;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Classification;
using dnSpy.Contracts.Hex.Formatting;
using dnSpy.Text.Formatting;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Hex.Formatting
{
	// Token: 0x02000396 RID: 918
	internal sealed class HexFormattedLineSourceImpl : HexFormattedLineSource
	{
		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x06001F51 RID: 8017 RVA: 0x0007A3F5 File Offset: 0x000785F5
		public override TextRunProperties DefaultTextProperties
		{
			get
			{
				return this.classificationFormatMap.DefaultTextProperties;
			}
		}

		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x06001F52 RID: 8018 RVA: 0x0007A402 File Offset: 0x00078602
		public override HexAndAdornmentSequencer HexAndAdornmentSequencer { get; }

		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x06001F53 RID: 8019 RVA: 0x0007A40A File Offset: 0x0007860A
		public override double BaseIndentation { get; }

		// Token: 0x1700092D RID: 2349
		// (get) Token: 0x06001F54 RID: 8020 RVA: 0x0007A412 File Offset: 0x00078612
		public override double ColumnWidth { get; }

		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x06001F55 RID: 8021 RVA: 0x0007A41A File Offset: 0x0007861A
		public override double LineHeight { get; }

		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x06001F56 RID: 8022 RVA: 0x0007A422 File Offset: 0x00078622
		public override double TextHeightAboveBaseline { get; }

		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x06001F57 RID: 8023 RVA: 0x0007A42A File Offset: 0x0007862A
		public override double TextHeightBelowBaseline { get; }

		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x06001F58 RID: 8024 RVA: 0x0007A432 File Offset: 0x00078632
		public override bool UseDisplayMode { get; }

		// Token: 0x06001F59 RID: 8025 RVA: 0x0007A43C File Offset: 0x0007863C
		public HexFormattedLineSourceImpl(ITextFormatterProvider textFormatterProvider, double baseIndent, bool useDisplayMode, HexClassifier aggregateClassifier, HexAndAdornmentSequencer sequencer, IClassificationFormatMap classificationFormatMap)
		{
			if (textFormatterProvider == null)
			{
				throw new ArgumentNullException("textFormatterProvider");
			}
			if (classificationFormatMap == null)
			{
				throw new ArgumentNullException("classificationFormatMap");
			}
			this.textFormatter = textFormatterProvider.Create(useDisplayMode);
			this.formattedTextCache = new FormattedTextCache(useDisplayMode);
			this.UseDisplayMode = useDisplayMode;
			this.BaseIndentation = baseIndent;
			this.ColumnWidth = this.formattedTextCache.GetColumnWidth(classificationFormatMap.DefaultTextProperties);
			this.LineHeight = 1.0 + this.formattedTextCache.GetLineHeight(classificationFormatMap.DefaultTextProperties);
			this.TextHeightAboveBaseline = this.formattedTextCache.GetTextHeightAboveBaseline(classificationFormatMap.DefaultTextProperties);
			this.TextHeightBelowBaseline = this.formattedTextCache.GetTextHeightBelowBaseline(classificationFormatMap.DefaultTextProperties);
			if (sequencer == null)
			{
				throw new ArgumentNullException("sequencer");
			}
			this.HexAndAdornmentSequencer = sequencer;
			if (aggregateClassifier == null)
			{
				throw new ArgumentNullException("aggregateClassifier");
			}
			this.aggregateClassifier = aggregateClassifier;
			this.classificationFormatMap = classificationFormatMap;
			this.defaultTextParagraphProperties = new TextFormattingParagraphProperties(classificationFormatMap.DefaultTextProperties, this.ColumnWidth * 4.0);
		}

		// Token: 0x06001F5A RID: 8026 RVA: 0x0007A558 File Offset: 0x00078758
		public override HexFormattedLine FormatLineInVisualBuffer(HexBufferLine line)
		{
			if (line == null)
			{
				throw new ArgumentNullException("line");
			}
			HexAndAdornmentCollection seqColl = this.HexAndAdornmentSequencer.CreateHexAndAdornmentCollection(line);
			HexLinePartsCollection linePartsCollection = this.CreateLinePartsCollection(seqColl, line);
			HexLinePartsTextSource textSource = new HexLinePartsTextSource(linePartsCollection);
			TextLineBreak previousLineBreak = null;
			double autoIndent = this.BaseIndentation;
			int column = 0;
			int linePartsIndex = 0;
			List<HexLinePart> lineParts = linePartsCollection.LineParts;
			textSource.SetMaxLineLength(5000);
			TextLine textLine = this.textFormatter.FormatLine(textSource, column, 0.0, this.defaultTextParagraphProperties, previousLineBreak);
			int startColumn = column;
			int length = textLine.GetLength(textSource.EndOfLine);
			column += length;
			int linePartsEnd = linePartsIndex;
			while (linePartsEnd < lineParts.Count)
			{
				HexLinePart part = lineParts[linePartsEnd];
				linePartsEnd++;
				if (column <= part.Column + part.ColumnLength)
				{
					break;
				}
			}
			linePartsEnd--;
			int start = textSource.ConvertColumnToLinePosition(startColumn);
			int endPos = textSource.ConvertColumnToLinePosition(column);
			if (column >= textSource.Length)
			{
				endPos = line.TextSpan.End;
				linePartsEnd = lineParts.Count - 1;
			}
			Span lineSpan = Span.FromBounds(start, endPos);
			return new HexFormattedLineImpl(linePartsCollection, linePartsIndex, linePartsEnd - linePartsIndex + 1, startColumn, column, line, lineSpan, textLine, autoIndent, this.ColumnWidth);
		}

		// Token: 0x06001F5B RID: 8027 RVA: 0x0007A68C File Offset: 0x0007888C
		private HexLinePartsCollection CreateLinePartsCollection(HexAndAdornmentCollection coll, HexBufferLine bufferLine)
		{
			Span lineExtent = bufferLine.TextSpan;
			if (coll.Count == 0)
			{
				return new HexLinePartsCollection(HexFormattedLineSourceImpl.emptyLineParts, lineExtent, bufferLine.Text);
			}
			List<HexLinePart> list = new List<HexLinePart>();
			int column = 0;
			int startOffs = lineExtent.Start;
			foreach (HexSequenceElement seqElem in coll)
			{
				if (seqElem.ShouldRenderText)
				{
					List<HexClassificationSpan> cspans = new List<HexClassificationSpan>();
					Span textSpan = bufferLine.TextSpan.Intersection(seqElem.Span) ?? new Span(bufferLine.TextSpan.End, 0);
					this.aggregateClassifier.GetClassificationSpans(cspans, new HexClassificationContext(bufferLine, textSpan));
					int lastOffs = seqElem.Span.Start;
					for (int i = 0; i < cspans.Count; i++)
					{
						HexClassificationSpan cspan = cspans[i];
						int otherSize = cspan.Span.Start - lastOffs;
						if (otherSize != 0)
						{
							list.Add(new HexLinePart(list.Count, column, new Span(lastOffs - startOffs, otherSize), this.DefaultTextProperties));
							column += otherSize;
						}
						this.Add(list, column, cspan, lineExtent);
						column += cspan.Span.Length;
						lastOffs = cspan.Span.End;
					}
					int lastSize = seqElem.Span.End - lastOffs;
					if (lastSize != 0)
					{
						list.Add(new HexLinePart(list.Count, column, new Span(lastOffs - startOffs, lastSize), this.DefaultTextProperties));
						column += lastSize;
					}
				}
				else
				{
					HexAdornmentElement adornmentElement = seqElem as HexAdornmentElement;
					if (adornmentElement != null)
					{
						Span span = seqElem.Span;
						list.Add(new HexLinePart(list.Count, column, new Span(span.Start - startOffs, span.Length), adornmentElement, this.DefaultTextProperties));
						column += list[list.Count - 1].ColumnLength;
					}
				}
			}
			return new HexLinePartsCollection(list, lineExtent, bufferLine.Text);
		}

		// Token: 0x06001F5C RID: 8028 RVA: 0x0007A8DC File Offset: 0x00078ADC
		private void Add(List<HexLinePart> list, int column, HexClassificationSpan cspan, Span lineExtent)
		{
			if (cspan.Span.Length == 0)
			{
				return;
			}
			int startOffs = lineExtent.Start;
			TextFormattingRunProperties props = this.classificationFormatMap.GetTextProperties(cspan.ClassificationType);
			if (list.Count > 0)
			{
				HexLinePart last = list[list.Count - 1];
				if (last.AdornmentElement == null && last.TextRunProperties == props && last.Span.End == cspan.Span.Start)
				{
					list[list.Count - 1] = new HexLinePart(list.Count - 1, last.Column, Span.FromBounds(last.Span.Start - startOffs, cspan.Span.End - startOffs), last.TextRunProperties);
					return;
				}
			}
			list.Add(new HexLinePart(list.Count, column, new Span(cspan.Span.Start - startOffs, cspan.Span.Length), props));
		}

		// Token: 0x04000B86 RID: 2950
		private const int TabSize = 4;

		// Token: 0x04000B87 RID: 2951
		private readonly HexClassifier aggregateClassifier;

		// Token: 0x04000B88 RID: 2952
		private readonly IClassificationFormatMap classificationFormatMap;

		// Token: 0x04000B89 RID: 2953
		private readonly FormattedTextCache formattedTextCache;

		// Token: 0x04000B8A RID: 2954
		private readonly TextFormatter textFormatter;

		// Token: 0x04000B8B RID: 2955
		private readonly TextParagraphProperties defaultTextParagraphProperties;

		// Token: 0x04000B8C RID: 2956
		private const int MAX_LINE_LENGTH = 5000;

		// Token: 0x04000B8D RID: 2957
		private static readonly List<HexLinePart> emptyLineParts = new List<HexLinePart>();
	}
}
