using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;
using dnSpy.Contracts.Hex.Formatting;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Hex.Formatting
{
	// Token: 0x0200039B RID: 923
	internal sealed class HexLinePartsTextSource : TextSource
	{
		// Token: 0x17000937 RID: 2359
		// (get) Token: 0x06001F77 RID: 8055 RVA: 0x0007B481 File Offset: 0x00079681
		public int Length
		{
			get
			{
				return this.linePartsCollection.Length;
			}
		}

		// Token: 0x06001F78 RID: 8056 RVA: 0x0007B48E File Offset: 0x0007968E
		public HexLinePartsTextSource(HexLinePartsCollection linePartsCollection)
		{
			if (linePartsCollection == null)
			{
				throw new ArgumentNullException("linePartsCollection");
			}
			this.linePartsCollection = linePartsCollection;
			this.text = linePartsCollection.Text;
		}

		// Token: 0x06001F79 RID: 8057 RVA: 0x0007B4B8 File Offset: 0x000796B8
		public override TextSpan<CultureSpecificCharacterBufferRange> GetPrecedingText(int textSourceCharacterIndexLimit)
		{
			return new TextSpan<CultureSpecificCharacterBufferRange>(0, new CultureSpecificCharacterBufferRange(CultureInfo.CurrentUICulture, new CharacterBufferRange(string.Empty, 0, 0)));
		}

		// Token: 0x06001F7A RID: 8058 RVA: 0x0007B4D6 File Offset: 0x000796D6
		public override int GetTextEffectCharacterIndexFromTextSourceCharacterIndex(int textSourceCharacterIndex)
		{
			return textSourceCharacterIndex;
		}

		// Token: 0x06001F7B RID: 8059 RVA: 0x0007B4DC File Offset: 0x000796DC
		public override TextRun GetTextRun(int textSourceCharacterIndex)
		{
			HexLinePart? linePart = this.linePartsCollection.GetLinePartFromColumn(textSourceCharacterIndex, ref this.linePartIndex);
			if (linePart == null)
			{
				return HexLinePartsTextSource.endOfLine;
			}
			HexLinePart part = linePart.Value;
			if (part.AdornmentElement != null)
			{
				return new HexLinePartsTextSource.AdornmentTextRun(part);
			}
			int offs = textSourceCharacterIndex - part.Column;
			int length = part.ColumnLength - offs;
			if (length > this.maxLengthLeft)
			{
				length = this.maxLengthLeft;
			}
			if (length == 0)
			{
				return HexLinePartsTextSource.endOfLine;
			}
			this.maxLengthLeft -= length;
			return new TextCharacters(this.text, part.Span.Start + offs, length, part.TextRunProperties);
		}

		// Token: 0x17000938 RID: 2360
		// (get) Token: 0x06001F7C RID: 8060 RVA: 0x0007B57F File Offset: 0x0007977F
		public TextEndOfLine EndOfLine
		{
			get
			{
				return HexLinePartsTextSource.endOfLine;
			}
		}

		// Token: 0x06001F7D RID: 8061 RVA: 0x0007B586 File Offset: 0x00079786
		public int ConvertColumnToLinePosition(int column)
		{
			return this.linePartsCollection.ConvertColumnToLinePosition(column);
		}

		// Token: 0x06001F7E RID: 8062 RVA: 0x0007B594 File Offset: 0x00079794
		public int GetColumnOfFirstNonWhitespace()
		{
			int column = 0;
			foreach (HexLinePart part in this.linePartsCollection.LineParts)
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

		// Token: 0x06001F7F RID: 8063 RVA: 0x0007B654 File Offset: 0x00079854
		public void SetMaxLineLength(int maxLineLength)
		{
			this.maxLengthLeft = maxLineLength;
		}

		// Token: 0x04000B9F RID: 2975
		private readonly HexLinePartsCollection linePartsCollection;

		// Token: 0x04000BA0 RID: 2976
		private readonly string text;

		// Token: 0x04000BA1 RID: 2977
		private int maxLengthLeft;

		// Token: 0x04000BA2 RID: 2978
		private int linePartIndex;

		// Token: 0x04000BA3 RID: 2979
		private static readonly TextEndOfLine endOfLine = new TextEndOfLine(1);

		// Token: 0x02000A4D RID: 2637
		private sealed class AdornmentTextRun : TextEmbeddedObject
		{
			// Token: 0x1700116F RID: 4463
			// (get) Token: 0x060042C4 RID: 17092 RVA: 0x000F9B44 File Offset: 0x000F7D44
			public override CharacterBufferReference CharacterBufferReference
			{
				get
				{
					return new CharacterBufferReference(" ", 1);
				}
			}

			// Token: 0x17001170 RID: 4464
			// (get) Token: 0x060042C5 RID: 17093 RVA: 0x000F9B51 File Offset: 0x000F7D51
			public override LineBreakCondition BreakBefore { get; }

			// Token: 0x17001171 RID: 4465
			// (get) Token: 0x060042C6 RID: 17094 RVA: 0x000F9B59 File Offset: 0x000F7D59
			public override LineBreakCondition BreakAfter { get; }

			// Token: 0x17001172 RID: 4466
			// (get) Token: 0x060042C7 RID: 17095 RVA: 0x000F9B61 File Offset: 0x000F7D61
			public override bool HasFixedSize { get; }

			// Token: 0x17001173 RID: 4467
			// (get) Token: 0x060042C8 RID: 17096 RVA: 0x000F9B69 File Offset: 0x000F7D69
			public override int Length { get; }

			// Token: 0x17001174 RID: 4468
			// (get) Token: 0x060042C9 RID: 17097 RVA: 0x000F9B71 File Offset: 0x000F7D71
			public override TextRunProperties Properties { get; }

			// Token: 0x060042CA RID: 17098 RVA: 0x000F9B7C File Offset: 0x000F7D7C
			public AdornmentTextRun(HexLinePart linePart)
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

			// Token: 0x060042CB RID: 17099 RVA: 0x000F9BF7 File Offset: 0x000F7DF7
			public override void Draw(DrawingContext drawingContext, Point origin, bool rightToLeft, bool sideways)
			{
			}

			// Token: 0x060042CC RID: 17100 RVA: 0x000F9BF9 File Offset: 0x000F7DF9
			public override Rect ComputeBoundingBox(bool rightToLeft, bool sideways)
			{
				return new Rect(0.0, 0.0, this.adornmentElement.Width, this.adornmentElement.TextHeight);
			}

			// Token: 0x060042CD RID: 17101 RVA: 0x000F9C28 File Offset: 0x000F7E28
			public override TextEmbeddedObjectMetrics Format(double remainingParagraphWidth)
			{
				return new TextEmbeddedObjectMetrics(this.adornmentElement.Width, this.adornmentElement.TextHeight, this.adornmentElement.Baseline);
			}

			// Token: 0x04001CF8 RID: 7416
			private readonly HexAdornmentElement adornmentElement;
		}
	}
}
