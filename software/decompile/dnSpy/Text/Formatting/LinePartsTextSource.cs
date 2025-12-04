using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;
using dnSpy.Contracts.DnSpy.Text.WPF;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Formatting
{
	// Token: 0x020000AD RID: 173
	internal sealed class LinePartsTextSource : TextSource
	{
		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x0001D047 File Offset: 0x0001B247
		public int Length
		{
			get
			{
				return this.linePartsCollection.Length;
			}
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x0001D054 File Offset: 0x0001B254
		public LinePartsTextSource(LinePartsCollection linePartsCollection)
		{
			if (linePartsCollection == null)
			{
				throw new ArgumentNullException("linePartsCollection");
			}
			this.linePartsCollection = linePartsCollection;
			this.text = linePartsCollection.Span.GetText();
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x0001D091 File Offset: 0x0001B291
		public override TextSpan<CultureSpecificCharacterBufferRange> GetPrecedingText(int textSourceCharacterIndexLimit)
		{
			return new TextSpan<CultureSpecificCharacterBufferRange>(0, new CultureSpecificCharacterBufferRange(CultureInfo.CurrentUICulture, new CharacterBufferRange(string.Empty, 0, 0)));
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x0001D0AF File Offset: 0x0001B2AF
		public override int GetTextEffectCharacterIndexFromTextSourceCharacterIndex(int textSourceCharacterIndex)
		{
			return textSourceCharacterIndex;
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x0001D0B4 File Offset: 0x0001B2B4
		public override TextRun GetTextRun(int textSourceCharacterIndex)
		{
			LinePart? linePart = this.linePartsCollection.GetLinePartFromColumn(textSourceCharacterIndex, ref this.linePartIndex);
			if (linePart == null)
			{
				return LinePartsTextSource.endOfLine;
			}
			LinePart part = linePart.Value;
			if (part.AdornmentElement != null)
			{
				return new LinePartsTextSource.AdornmentTextRun(ref part);
			}
			int offs = textSourceCharacterIndex - part.Column;
			int baseOffset = part.Span.Start + offs;
			int length = part.ColumnLength - offs;
			if (length > this.maxLengthLeft)
			{
				length = this.maxLengthLeft;
			}
			string text = this.text;
			for (int i = 0; i < length; i++)
			{
				uint cp = (uint)text[baseOffset + i];
				if (char.IsHighSurrogate((char)cp) && i + 1 < length)
				{
					uint lo = (uint)text[baseOffset + i + 1];
					if (char.IsLowSurrogate((char)lo))
					{
						cp = 65536U + (cp - 55296U << 10) + (lo - 56320U);
						i++;
					}
				}
				if (WpfUnicodeUtils.IsBadWpfFormatterChar(cp))
				{
					this.totalBadChars++;
					if (this.totalBadChars == 200)
					{
						this.maxLengthLeft = i;
						length = i;
						break;
					}
				}
			}
			if (length == 0)
			{
				return LinePartsTextSource.endOfLine;
			}
			this.maxLengthLeft -= length;
			return new TextCharacters(text, baseOffset, length, part.TextRunProperties);
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000669 RID: 1641 RVA: 0x0001D207 File Offset: 0x0001B407
		public TextEndOfLine EndOfLine
		{
			get
			{
				return LinePartsTextSource.endOfLine;
			}
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x0001D20E File Offset: 0x0001B40E
		public SnapshotPoint ConvertColumnToBufferPosition(int column)
		{
			return this.linePartsCollection.ConvertColumnToBufferPosition(column);
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x0001D21C File Offset: 0x0001B41C
		public int GetColumnOfFirstNonWhitespace()
		{
			int column = 0;
			foreach (LinePart part in this.linePartsCollection.LineParts)
			{
				if (part.AdornmentElement != null)
				{
					break;
				}
				int len = part.Span.Length;
				int start = part.Span.Start;
				int i = 0;
				while (i < len)
				{
					if (!char.IsWhiteSpace(this.text[start]))
					{
						return column + i;
					}
					i++;
					start++;
				}
				column += part.ColumnLength;
			}
			return column;
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x0001D2DC File Offset: 0x0001B4DC
		public void SetMaxLineLength(int maxLineLength)
		{
			this.maxLengthLeft = maxLineLength;
			this.totalBadChars = 0;
		}

		// Token: 0x04000202 RID: 514
		private readonly LinePartsCollection linePartsCollection;

		// Token: 0x04000203 RID: 515
		private readonly string text;

		// Token: 0x04000204 RID: 516
		private int maxLengthLeft;

		// Token: 0x04000205 RID: 517
		private int linePartIndex;

		// Token: 0x04000206 RID: 518
		private int totalBadChars;

		// Token: 0x04000207 RID: 519
		private static readonly TextEndOfLine endOfLine = new TextEndOfLine(1);

		// Token: 0x020007B6 RID: 1974
		private sealed class AdornmentTextRun : TextEmbeddedObject
		{
			// Token: 0x1700100D RID: 4109
			// (get) Token: 0x06003B06 RID: 15110 RVA: 0x000E49E7 File Offset: 0x000E2BE7
			public override CharacterBufferReference CharacterBufferReference
			{
				get
				{
					return new CharacterBufferReference(" ", 1);
				}
			}

			// Token: 0x1700100E RID: 4110
			// (get) Token: 0x06003B07 RID: 15111 RVA: 0x000E49F4 File Offset: 0x000E2BF4
			public override LineBreakCondition BreakBefore { get; }

			// Token: 0x1700100F RID: 4111
			// (get) Token: 0x06003B08 RID: 15112 RVA: 0x000E49FC File Offset: 0x000E2BFC
			public override LineBreakCondition BreakAfter { get; }

			// Token: 0x17001010 RID: 4112
			// (get) Token: 0x06003B09 RID: 15113 RVA: 0x000E4A04 File Offset: 0x000E2C04
			public override bool HasFixedSize { get; }

			// Token: 0x17001011 RID: 4113
			// (get) Token: 0x06003B0A RID: 15114 RVA: 0x000E4A0C File Offset: 0x000E2C0C
			public override int Length { get; }

			// Token: 0x17001012 RID: 4114
			// (get) Token: 0x06003B0B RID: 15115 RVA: 0x000E4A14 File Offset: 0x000E2C14
			public override TextRunProperties Properties { get; }

			// Token: 0x06003B0C RID: 15116 RVA: 0x000E4A1C File Offset: 0x000E2C1C
			public AdornmentTextRun(in LinePart linePart)
			{
				this.adornmentElement = linePart.AdornmentElement;
				if (linePart.Span.Length != 0 || this.adornmentElement.Affinity == PositionAffinity.Successor)
				{
					this.BreakBefore = 1;
					this.BreakAfter = 2;
				}
				else
				{
					this.BreakBefore = 2;
					this.BreakAfter = 1;
				}
				this.HasFixedSize = 1;
				this.Length = linePart.ColumnLength;
				this.Properties = linePart.TextRunProperties;
			}

			// Token: 0x06003B0D RID: 15117 RVA: 0x000E4A96 File Offset: 0x000E2C96
			public override void Draw(DrawingContext drawingContext, Point origin, bool rightToLeft, bool sideways)
			{
			}

			// Token: 0x06003B0E RID: 15118 RVA: 0x000E4A98 File Offset: 0x000E2C98
			public override Rect ComputeBoundingBox(bool rightToLeft, bool sideways)
			{
				return new Rect(0.0, 0.0, this.adornmentElement.Width, this.adornmentElement.TextHeight);
			}

			// Token: 0x06003B0F RID: 15119 RVA: 0x000E4AC7 File Offset: 0x000E2CC7
			public override TextEmbeddedObjectMetrics Format(double remainingParagraphWidth)
			{
				return new TextEmbeddedObjectMetrics(this.adornmentElement.Width, this.adornmentElement.TextHeight, this.adornmentElement.Baseline);
			}

			// Token: 0x040017DC RID: 6108
			private readonly IAdornmentElement adornmentElement;
		}
	}
}
