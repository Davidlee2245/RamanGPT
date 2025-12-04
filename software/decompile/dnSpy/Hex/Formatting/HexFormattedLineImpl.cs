using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Formatting;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Hex.Formatting
{
	// Token: 0x02000395 RID: 917
	internal sealed class HexFormattedLineImpl : HexFormattedLine
	{
		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x06001F14 RID: 7956 RVA: 0x00079045 File Offset: 0x00077245
		public override HexBufferLine BufferLine
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("HexFormattedLineImpl");
				}
				return this.bufferLine;
			}
		}

		// Token: 0x1700090F RID: 2319
		// (get) Token: 0x06001F15 RID: 7957 RVA: 0x00079060 File Offset: 0x00077260
		public override double Bottom
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("HexFormattedLineImpl");
				}
				return this.Top + this.Height;
			}
		}

		// Token: 0x17000910 RID: 2320
		// (get) Token: 0x06001F16 RID: 7958 RVA: 0x00079082 File Offset: 0x00077282
		public override double Height
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("HexFormattedLineImpl");
				}
				return this.scaledHeight;
			}
		}

		// Token: 0x17000911 RID: 2321
		// (get) Token: 0x06001F17 RID: 7959 RVA: 0x0007909D File Offset: 0x0007729D
		public override double Left
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("HexFormattedLineImpl");
				}
				return this.TextLeft;
			}
		}

		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x06001F18 RID: 7960 RVA: 0x000790B8 File Offset: 0x000772B8
		public override double Right
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("HexFormattedLineImpl");
				}
				return this.Left + this.Width;
			}
		}

		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x06001F19 RID: 7961 RVA: 0x000790DA File Offset: 0x000772DA
		public override double Top
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("HexFormattedLineImpl");
				}
				return this.top;
			}
		}

		// Token: 0x17000914 RID: 2324
		// (get) Token: 0x06001F1A RID: 7962 RVA: 0x000790F5 File Offset: 0x000772F5
		public override double Width
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("HexFormattedLineImpl");
				}
				return this.width;
			}
		}

		// Token: 0x17000915 RID: 2325
		// (get) Token: 0x06001F1B RID: 7963 RVA: 0x00079110 File Offset: 0x00077310
		public override double TextBottom
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("HexFormattedLineImpl");
				}
				return this.Top + this.scaledTopSpace + this.TextHeight;
			}
		}

		// Token: 0x17000916 RID: 2326
		// (get) Token: 0x06001F1C RID: 7964 RVA: 0x00079139 File Offset: 0x00077339
		public override double TextTop
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("HexFormattedLineImpl");
				}
				return this.Top + this.scaledTopSpace;
			}
		}

		// Token: 0x17000917 RID: 2327
		// (get) Token: 0x06001F1D RID: 7965 RVA: 0x0007915B File Offset: 0x0007735B
		public override double TextHeight
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("HexFormattedLineImpl");
				}
				return this.scaledTextHeight;
			}
		}

		// Token: 0x17000918 RID: 2328
		// (get) Token: 0x06001F1E RID: 7966 RVA: 0x00079176 File Offset: 0x00077376
		public override double TextWidth
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("HexFormattedLineImpl");
				}
				return this.textWidth;
			}
		}

		// Token: 0x17000919 RID: 2329
		// (get) Token: 0x06001F1F RID: 7967 RVA: 0x00079191 File Offset: 0x00077391
		public override double TextLeft
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("HexFormattedLineImpl");
				}
				return this.textLeft;
			}
		}

		// Token: 0x1700091A RID: 2330
		// (get) Token: 0x06001F20 RID: 7968 RVA: 0x000791AC File Offset: 0x000773AC
		public override double TextRight
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("HexFormattedLineImpl");
				}
				return this.TextLeft + this.TextWidth;
			}
		}

		// Token: 0x1700091B RID: 2331
		// (get) Token: 0x06001F21 RID: 7969 RVA: 0x000791CE File Offset: 0x000773CE
		public override double VirtualSpaceWidth
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("HexFormattedLineImpl");
				}
				return this.virtualSpaceWidth;
			}
		}

		// Token: 0x1700091C RID: 2332
		// (get) Token: 0x06001F22 RID: 7970 RVA: 0x000791E9 File Offset: 0x000773E9
		public override double Baseline
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("HexFormattedLineImpl");
				}
				return this.realBaseline * this.lineTransform.VerticalScale;
			}
		}

		// Token: 0x1700091D RID: 2333
		// (get) Token: 0x06001F23 RID: 7971 RVA: 0x00079210 File Offset: 0x00077410
		public override double DeltaY
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("HexFormattedLineImpl");
				}
				return this.deltaY;
			}
		}

		// Token: 0x1700091E RID: 2334
		// (get) Token: 0x06001F24 RID: 7972 RVA: 0x0007922B File Offset: 0x0007742B
		public override double EndOfLineWidth
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("HexFormattedLineImpl");
				}
				return this.endOfLineWidth;
			}
		}

		// Token: 0x1700091F RID: 2335
		// (get) Token: 0x06001F25 RID: 7973 RVA: 0x00079246 File Offset: 0x00077446
		public override TextViewLineChange Change
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("HexFormattedLineImpl");
				}
				return this.change;
			}
		}

		// Token: 0x17000920 RID: 2336
		// (get) Token: 0x06001F26 RID: 7974 RVA: 0x00079261 File Offset: 0x00077461
		public override object IdentityTag
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000921 RID: 2337
		// (get) Token: 0x06001F27 RID: 7975 RVA: 0x00079264 File Offset: 0x00077464
		public override bool IsValid
		{
			get
			{
				return this.isValid;
			}
		}

		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x06001F28 RID: 7976 RVA: 0x0007926C File Offset: 0x0007746C
		public override LineTransform LineTransform
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("HexFormattedLineImpl");
				}
				return this.lineTransform;
			}
		}

		// Token: 0x17000923 RID: 2339
		// (get) Token: 0x06001F29 RID: 7977 RVA: 0x00079287 File Offset: 0x00077487
		public override LineTransform DefaultLineTransform
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("HexFormattedLineImpl");
				}
				return new LineTransform(0.0, 1.0, 1.0, this.Right);
			}
		}

		// Token: 0x17000924 RID: 2340
		// (get) Token: 0x06001F2A RID: 7978 RVA: 0x000792C2 File Offset: 0x000774C2
		public override ReadOnlyCollection<TextLine> TextLines
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("HexFormattedLineImpl");
				}
				return this.textLines;
			}
		}

		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x06001F2B RID: 7979 RVA: 0x000792DD File Offset: 0x000774DD
		public override VisibilityState VisibilityState
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("HexFormattedLineImpl");
				}
				return this.visibilityState;
			}
		}

		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x06001F2C RID: 7980 RVA: 0x000792F8 File Offset: 0x000774F8
		public override Rect VisibleArea
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("HexFormattedLineImpl");
				}
				return this.visibleArea;
			}
		}

		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x06001F2D RID: 7981 RVA: 0x00079314 File Offset: 0x00077514
		public override bool HasAdornments
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("HexFormattedLineImpl");
				}
				using (List<HexLinePart>.Enumerator enumerator = this.linePartsCollection.LineParts.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.AdornmentElement != null)
						{
							return true;
						}
					}
				}
				return false;
			}
		}

		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x06001F2E RID: 7982 RVA: 0x00079388 File Offset: 0x00077588
		private bool IsLastVisualLine { get; }

		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x06001F2F RID: 7983 RVA: 0x00079390 File Offset: 0x00077590
		private TextLine TextLine
		{
			get
			{
				return this.textLines[0];
			}
		}

		// Token: 0x06001F30 RID: 7984 RVA: 0x000793A0 File Offset: 0x000775A0
		public HexFormattedLineImpl(HexLinePartsCollection linePartsCollection, int linePartsIndex, int linePartsLength, int startColumn, int endColumn, HexBufferLine bufferLine, Span lineSpan, TextLine textLine, double indentation, double virtualSpaceWidth)
		{
			if (linePartsCollection == null)
			{
				throw new ArgumentNullException("linePartsCollection");
			}
			if (linePartsIndex < 0)
			{
				throw new ArgumentOutOfRangeException("linePartsIndex");
			}
			if (linePartsLength < 0)
			{
				throw new ArgumentOutOfRangeException("linePartsLength");
			}
			if (linePartsIndex + linePartsLength > linePartsCollection.LineParts.Count)
			{
				throw new ArgumentOutOfRangeException("linePartsLength");
			}
			if (textLine == null)
			{
				throw new ArgumentNullException("textLine");
			}
			if (bufferLine == null)
			{
				throw new ArgumentNullException("bufferLine");
			}
			this.bufferLine = bufferLine;
			this.isValid = true;
			this.linePartsIndex = linePartsIndex;
			this.linePartsLength = linePartsLength;
			this.linePartsCollection = linePartsCollection;
			this.startColumn = startColumn;
			this.endColumn = endColumn;
			this.textLines = new ReadOnlyCollection<TextLine>(new TextLine[]
			{
				textLine
			});
			this.realTopSpace = 0.0;
			this.realBottomSpace = 0.0;
			this.realBaseline = this.TextLine.Baseline;
			double baseLineHeight = this.TextLine.TextHeight - this.TextLine.Baseline;
			List<HexLinePart> lineParts = linePartsCollection.LineParts;
			for (int i = 0; i < linePartsLength; i++)
			{
				HexAdornmentElement adornmentElement = lineParts[linePartsIndex + i].AdornmentElement;
				if (adornmentElement != null)
				{
					double adornmentBaseLineHeight = adornmentElement.TextHeight - adornmentElement.Baseline;
					if (adornmentBaseLineHeight > baseLineHeight)
					{
						baseLineHeight = adornmentBaseLineHeight;
					}
					if (adornmentElement.Baseline > this.realBaseline)
					{
						this.realBaseline = adornmentElement.Baseline;
					}
					if (adornmentElement.TopSpace > this.realTopSpace)
					{
						this.realTopSpace = adornmentElement.TopSpace;
					}
					if (adornmentElement.BottomSpace > this.realBottomSpace)
					{
						this.realBottomSpace = adornmentElement.BottomSpace;
					}
				}
			}
			this.realTextHeight = Math.Ceiling(baseLineHeight + this.realBaseline);
			this.IsLastVisualLine = (bufferLine.LineNumber + 1 == bufferLine.LineProvider.LineCount);
			this.virtualSpaceWidth = virtualSpaceWidth;
			this.textLeft = indentation;
			this.textWidth = this.TextLine.WidthIncludingTrailingWhitespace;
			this.lineExtent = lineSpan;
			this.endOfLineWidth = Math.Floor(this.realTextHeight * 0.5833333333333334);
			this.width = this.textWidth;
			this.change = TextViewLineChange.NewOrReformatted;
			this.SetLineTransform(this.DefaultLineTransform);
		}

		// Token: 0x06001F31 RID: 7985 RVA: 0x000795D4 File Offset: 0x000777D4
		private VisibilityState CalculateVisibilityState()
		{
			if (this.Top + 0.01 >= this.visibleArea.Bottom)
			{
				return VisibilityState.Hidden;
			}
			if (this.Bottom - 0.01 <= this.visibleArea.Top)
			{
				return VisibilityState.Hidden;
			}
			if (this.visibleArea.Top <= this.Top + 0.01 && this.Bottom - 0.01 <= this.visibleArea.Bottom)
			{
				return VisibilityState.FullyVisible;
			}
			return VisibilityState.PartiallyVisible;
		}

		// Token: 0x06001F32 RID: 7986 RVA: 0x0007965C File Offset: 0x0007785C
		public override bool ContainsBufferPosition(HexBufferPoint bufferPosition)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("HexFormattedLineImpl");
			}
			if (bufferPosition.Buffer != base.Buffer)
			{
				throw new ArgumentException();
			}
			if (!(base.BufferStart <= bufferPosition))
			{
				return false;
			}
			if (this.IsLastVisualLine)
			{
				return bufferPosition <= base.BufferEnd;
			}
			return bufferPosition < base.BufferEnd;
		}

		// Token: 0x06001F33 RID: 7987 RVA: 0x000796C4 File Offset: 0x000778C4
		public override bool IntersectsBufferSpan(HexBufferSpan bufferSpan)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("HexFormattedLineImpl");
			}
			if (bufferSpan.Buffer != base.Buffer)
			{
				throw new ArgumentException();
			}
			return !(base.BufferStart > bufferSpan.End) && (bufferSpan.Start < base.BufferEnd || (this.IsLastVisualLine && bufferSpan.Start == base.BufferEnd));
		}

		// Token: 0x06001F34 RID: 7988 RVA: 0x00079744 File Offset: 0x00077944
		public override Microsoft.VisualStudio.Text.Formatting.TextBounds? GetAdornmentBounds(object identityTag)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("HexFormattedLineImpl");
			}
			if (identityTag == null)
			{
				throw new ArgumentNullException("identityTag");
			}
			List<HexLinePart> lineParts = this.linePartsCollection.LineParts;
			int linePartsIndexLocal = this.linePartsIndex;
			int linePartsLengthLocal = this.linePartsLength;
			for (int i = 0; i < linePartsLengthLocal; i++)
			{
				HexLinePart part = lineParts[linePartsIndexLocal + i];
				HexAdornmentElement adornment = part.AdornmentElement;
				if (adornment != null && identityTag.Equals(adornment.IdentityTag))
				{
					return new Microsoft.VisualStudio.Text.Formatting.TextBounds?(this.GetTextBounds(part.Column));
				}
			}
			return null;
		}

		// Token: 0x06001F35 RID: 7989 RVA: 0x000797DC File Offset: 0x000779DC
		public override ReadOnlyCollection<object> GetAdornmentTags(object providerTag)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("HexFormattedLineImpl");
			}
			if (providerTag == null)
			{
				throw new ArgumentNullException("providerTag");
			}
			List<HexLinePart> lineParts = this.linePartsCollection.LineParts;
			int linePartsIndexLocal = this.linePartsIndex;
			int linePartsLengthLocal = this.linePartsLength;
			List<object> list = null;
			for (int i = 0; i < linePartsLengthLocal; i++)
			{
				HexAdornmentElement adornment = lineParts[linePartsIndexLocal + i].AdornmentElement;
				if (adornment != null && providerTag.Equals(adornment.ProviderTag))
				{
					if (list == null)
					{
						list = new List<object>();
					}
					list.Add(adornment.IdentityTag);
				}
			}
			if (list == null)
			{
				return HexFormattedLineImpl.emptyReadOnlyCollection;
			}
			return new ReadOnlyCollection<object>(list);
		}

		// Token: 0x06001F36 RID: 7990 RVA: 0x0007987F File Offset: 0x00077A7F
		public override int? GetLinePositionFromXCoordinate(double xCoordinate)
		{
			return this.GetLinePositionFromXCoordinate(xCoordinate, false);
		}

		// Token: 0x06001F37 RID: 7991 RVA: 0x0007988C File Offset: 0x00077A8C
		public override int? GetLinePositionFromXCoordinate(double xCoordinate, bool textOnly)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("HexFormattedLineImpl");
			}
			if (xCoordinate < this.TextLeft)
			{
				return null;
			}
			if (xCoordinate >= this.TextLeft + this.Width)
			{
				return null;
			}
			if (xCoordinate >= this.TextRight)
			{
				return new int?(base.TextSpan.End);
			}
			double extra = this.TextLeft;
			int column = this.TextLine.GetCharacterHitFromDistance(xCoordinate - extra).FirstCharacterIndex;
			return this.linePartsCollection.ConvertColumnToLinePosition(column, !textOnly);
		}

		// Token: 0x06001F38 RID: 7992 RVA: 0x00079928 File Offset: 0x00077B28
		public override int GetVirtualLinePositionFromXCoordinate(double xCoordinate)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("HexFormattedLineImpl");
			}
			int? pos = this.GetLinePositionFromXCoordinate(xCoordinate);
			if (pos != null)
			{
				return pos.Value;
			}
			if (xCoordinate <= this.TextLeft)
			{
				return base.TextSpan.Start;
			}
			if (xCoordinate >= this.TextRight)
			{
				return base.TextSpan.End + (int)Math.Round((xCoordinate - this.TextRight) / this.VirtualSpaceWidth);
			}
			return base.TextSpan.End;
		}

		// Token: 0x06001F39 RID: 7993 RVA: 0x000799B8 File Offset: 0x00077BB8
		public override int GetInsertionLinePositionFromXCoordinate(double xCoordinate)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("HexFormattedLineImpl");
			}
			int? pos = this.GetLinePositionFromXCoordinate(xCoordinate);
			if (pos != null)
			{
				if (pos.Value < base.TextSpan.End)
				{
					Microsoft.VisualStudio.Text.Formatting.TextBounds bounds = this.GetExtendedCharacterBounds(pos.Value);
					if (xCoordinate < (bounds.Left + bounds.Right) / 2.0 == bounds.IsRightToLeft)
					{
						pos = new int?(this.GetTextElementSpan(pos.Value).End);
					}
				}
				return pos.Value;
			}
			if (xCoordinate <= this.TextLeft)
			{
				return base.TextSpan.Start;
			}
			if (xCoordinate >= this.TextRight)
			{
				return base.TextSpan.End + (int)Math.Round((xCoordinate - this.TextRight) / this.VirtualSpaceWidth);
			}
			return base.TextSpan.End;
		}

		// Token: 0x06001F3A RID: 7994 RVA: 0x00079AAC File Offset: 0x00077CAC
		public override Microsoft.VisualStudio.Text.Formatting.TextBounds GetExtendedCharacterBounds(int linePosition)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("HexFormattedLineImpl");
			}
			if (linePosition < 0)
			{
				throw new ArgumentOutOfRangeException("linePosition");
			}
			int virtualSpaces = linePosition - base.TextSpan.End;
			if (virtualSpaces > 0)
			{
				return new Microsoft.VisualStudio.Text.Formatting.TextBounds(this.TextRight + (double)virtualSpaces * this.VirtualSpaceWidth, this.Top, this.VirtualSpaceWidth, this.Height, this.TextTop, this.TextHeight);
			}
			Span span = this.GetTextElementSpan(linePosition);
			HexLinePart? part = this.linePartsCollection.GetLinePartFromLinePosition(span.Start);
			if (part == null)
			{
				return this.GetCharacterBounds(linePosition);
			}
			if (part.Value.AdornmentElement == null)
			{
				return this.GetCharacterBounds(linePosition);
			}
			return this.GetTextBounds(part.Value.Column);
		}

		// Token: 0x06001F3B RID: 7995 RVA: 0x00079B78 File Offset: 0x00077D78
		public override Microsoft.VisualStudio.Text.Formatting.TextBounds GetCharacterBounds(int linePosition)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("HexFormattedLineImpl");
			}
			if (linePosition < 0)
			{
				throw new ArgumentOutOfRangeException("linePosition");
			}
			int virtualSpaces = linePosition - base.TextSpan.End;
			if (virtualSpaces > 0)
			{
				return new Microsoft.VisualStudio.Text.Formatting.TextBounds(this.TextRight + (double)virtualSpaces * this.VirtualSpaceWidth, this.Top, this.VirtualSpaceWidth, this.Height, this.TextTop, this.TextHeight);
			}
			if (virtualSpaces == 0)
			{
				return new Microsoft.VisualStudio.Text.Formatting.TextBounds(this.TextRight, this.Top, this.EndOfLineWidth, this.Height, this.TextTop, this.TextHeight);
			}
			return this.GetFirstTextBounds(this.GetTextElementSpan(linePosition).Start);
		}

		// Token: 0x06001F3C RID: 7996 RVA: 0x00079C32 File Offset: 0x00077E32
		private int GetFirstColumn(int position)
		{
			return this.FilterColumn(this.linePartsCollection.ConvertLinePositionToColumn(position));
		}

		// Token: 0x06001F3D RID: 7997 RVA: 0x00079C48 File Offset: 0x00077E48
		private int GetLastColumn(int position)
		{
			int column = this.FilterColumn(this.linePartsCollection.ConvertLinePositionToColumn(position));
			HexLinePart? part = this.linePartsCollection.GetLinePartFromColumn(column);
			if (part != null)
			{
				List<HexLinePart> lineParts = this.linePartsCollection.LineParts;
				int lineIndex = position - this.linePartsCollection.Span.Start;
				int i = part.Value.Index + 1;
				while (i < lineParts.Count && lineParts[i].BelongsTo(lineIndex))
				{
					i++;
					column++;
				}
			}
			return this.FilterColumn(column);
		}

		// Token: 0x06001F3E RID: 7998 RVA: 0x00079CE2 File Offset: 0x00077EE2
		private int FilterColumn(int column)
		{
			if (column < this.startColumn)
			{
				return this.startColumn;
			}
			if (column > this.endColumn)
			{
				return this.endColumn;
			}
			return column;
		}

		// Token: 0x06001F3F RID: 7999 RVA: 0x00079D05 File Offset: 0x00077F05
		private Microsoft.VisualStudio.Text.Formatting.TextBounds GetFirstTextBounds(int position)
		{
			return this.GetTextBounds(this.GetFirstColumn(position));
		}

		// Token: 0x06001F40 RID: 8000 RVA: 0x00079D14 File Offset: 0x00077F14
		private Microsoft.VisualStudio.Text.Formatting.TextBounds GetLastTextBounds(int position)
		{
			return this.GetTextBounds(this.GetLastColumn(position));
		}

		// Token: 0x06001F41 RID: 8001 RVA: 0x00079D24 File Offset: 0x00077F24
		private Microsoft.VisualStudio.Text.Formatting.TextBounds GetTextBounds(int column)
		{
			column = this.FilterColumn(column);
			double start = this.TextLine.GetDistanceFromCharacterHit(new CharacterHit(column, 0));
			double end = this.TextLine.GetDistanceFromCharacterHit(new CharacterHit(column, 1));
			return new Microsoft.VisualStudio.Text.Formatting.TextBounds(this.TextLeft + start, this.Top, end - start, this.Height, this.TextTop, this.TextHeight);
		}

		// Token: 0x06001F42 RID: 8002 RVA: 0x00079D88 File Offset: 0x00077F88
		public override TextRunProperties GetCharacterFormatting(int linePosition)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("HexFormattedLineImpl");
			}
			if (linePosition < 0)
			{
				throw new ArgumentOutOfRangeException("linePosition");
			}
			int column = this.GetFirstColumn(linePosition);
			TextSpan<TextRun> lastTextSpan = null;
			foreach (TextSpan<TextRun> textSpan in this.TextLine.GetTextRunSpans())
			{
				lastTextSpan = textSpan;
				if (column < textSpan.Length)
				{
					return textSpan.Value.Properties;
				}
				column -= textSpan.Length;
			}
			if ((column != 0 && !this.IsLastVisualLine) || lastTextSpan == null)
			{
				return null;
			}
			return lastTextSpan.Value.Properties;
		}

		// Token: 0x06001F43 RID: 8003 RVA: 0x00079E40 File Offset: 0x00078040
		public override Collection<Microsoft.VisualStudio.Text.Formatting.TextBounds> GetNormalizedTextBounds(Span lineSpan)
		{
			List<Microsoft.VisualStudio.Text.Formatting.TextBounds> list = new List<Microsoft.VisualStudio.Text.Formatting.TextBounds>();
			Microsoft.VisualStudio.Text.Formatting.TextBounds? bounds = this.TryGetNormalizedTextBounds(lineSpan);
			if (bounds != null)
			{
				list.Add(bounds.Value);
			}
			return new Collection<Microsoft.VisualStudio.Text.Formatting.TextBounds>(list);
		}

		// Token: 0x06001F44 RID: 8004 RVA: 0x00079E78 File Offset: 0x00078078
		private Microsoft.VisualStudio.Text.Formatting.TextBounds? TryGetNormalizedTextBounds(Span lineSpan)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("HexFormattedLineImpl");
			}
			Span? span = this.lineExtent.Intersection(lineSpan);
			if (span == null)
			{
				return null;
			}
			Microsoft.VisualStudio.Text.Formatting.TextBounds startBounds = this.GetFirstTextBounds(span.Value.Start);
			Microsoft.VisualStudio.Text.Formatting.TextBounds endBounds = this.GetLastTextBounds(span.Value.End);
			if (span.Value.End > base.TextSpan.End)
			{
				endBounds = new Microsoft.VisualStudio.Text.Formatting.TextBounds(endBounds.Trailing + this.EndOfLineWidth, endBounds.Top, 0.0, endBounds.Height, endBounds.TextTop, endBounds.TextHeight);
			}
			return new Microsoft.VisualStudio.Text.Formatting.TextBounds?(new Microsoft.VisualStudio.Text.Formatting.TextBounds(startBounds.Left, startBounds.Top, endBounds.Left - startBounds.Left, startBounds.Height, startBounds.TextTop, startBounds.TextHeight));
		}

		// Token: 0x06001F45 RID: 8005 RVA: 0x00079F80 File Offset: 0x00078180
		public override Collection<Microsoft.VisualStudio.Text.Formatting.TextBounds> GetNormalizedTextBounds(HexBufferSpan bufferPosition, HexSpanSelectionFlags flags)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("HexFormattedLineImpl");
			}
			HexBufferSpan? pos = base.BufferSpan.Intersection(bufferPosition);
			List<Microsoft.VisualStudio.Text.Formatting.TextBounds> list = new List<Microsoft.VisualStudio.Text.Formatting.TextBounds>();
			if (pos == null)
			{
				return new Collection<Microsoft.VisualStudio.Text.Formatting.TextBounds>(list);
			}
			foreach (TextAndHexSpan info in this.bufferLine.GetSpans(pos.Value, flags))
			{
				Microsoft.VisualStudio.Text.Formatting.TextBounds? valuesSpan = this.TryGetNormalizedTextBounds(info.TextSpan);
				if (valuesSpan != null)
				{
					list.Add(valuesSpan.Value);
				}
			}
			return new Collection<Microsoft.VisualStudio.Text.Formatting.TextBounds>(list);
		}

		// Token: 0x06001F46 RID: 8006 RVA: 0x0007A038 File Offset: 0x00078238
		public override Span GetTextElementSpan(int linePosition)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("HexFormattedLineImpl");
			}
			if (linePosition < 0)
			{
				throw new ArgumentOutOfRangeException("linePosition");
			}
			int column = this.GetFirstColumn(linePosition);
			int lastColumn = this.GetLastColumn(linePosition);
			CharacterHit charHit = this.TextLine.GetNextCaretCharacterHit(new CharacterHit(column, 0));
			CharacterHit lastCharHit = this.TextLine.GetNextCaretCharacterHit(new CharacterHit(lastColumn, 0));
			int start = this.linePartsCollection.ConvertColumnToLinePosition(charHit.FirstCharacterIndex);
			int end = this.linePartsCollection.ConvertColumnToLinePosition(lastCharHit.FirstCharacterIndex + lastCharHit.TrailingLength);
			if (start <= end)
			{
				return Span.FromBounds(start, end);
			}
			return Span.FromBounds(end, end);
		}

		// Token: 0x06001F47 RID: 8007 RVA: 0x0007A0E8 File Offset: 0x000782E8
		public override Visual GetOrCreateVisual()
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("HexFormattedLineImpl");
			}
			if (this.drawingVisual == null)
			{
				this.drawingVisual = new DrawingVisual();
				double x = this.Left;
				DrawingContext dc = this.drawingVisual.RenderOpen();
				foreach (TextLine line in this.textLines)
				{
					line.Draw(dc, new Point(x, this.realBaseline - line.Baseline), InvertAxes.None);
					x += line.WidthIncludingTrailingWhitespace;
				}
				dc.Close();
				this.UpdateVisualTransform();
			}
			return this.drawingVisual;
		}

		// Token: 0x06001F48 RID: 8008 RVA: 0x0007A1A0 File Offset: 0x000783A0
		public override void RemoveVisual()
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("HexFormattedLineImpl");
			}
			this.drawingVisual = null;
		}

		// Token: 0x06001F49 RID: 8009 RVA: 0x0007A1BC File Offset: 0x000783BC
		public override void SetChange(TextViewLineChange change)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("HexFormattedLineImpl");
			}
			this.change = change;
		}

		// Token: 0x06001F4A RID: 8010 RVA: 0x0007A1D8 File Offset: 0x000783D8
		private void UpdateVisualTransform()
		{
			if (this.drawingVisual == null)
			{
				return;
			}
			MatrixTransform t = new MatrixTransform(1.0, 0.0, 0.0, this.lineTransform.VerticalScale, 0.0, this.TextTop);
			t.Freeze();
			this.drawingVisual.Transform = t;
		}

		// Token: 0x06001F4B RID: 8011 RVA: 0x0007A23B File Offset: 0x0007843B
		public override void SetDeltaY(double deltaY)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("HexFormattedLineImpl");
			}
			this.deltaY = deltaY;
		}

		// Token: 0x06001F4C RID: 8012 RVA: 0x0007A258 File Offset: 0x00078458
		public override void SetLineTransform(LineTransform transform)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("HexFormattedLineImpl");
			}
			double oldScaledTopSpace = this.scaledTopSpace;
			bool flag = this.lineTransform.VerticalScale != transform.VerticalScale;
			this.lineTransform = transform;
			this.scaledTopSpace = Math.Ceiling(Math.Max(transform.TopSpace, this.realTopSpace) * transform.VerticalScale);
			this.scaledTextHeight = Math.Ceiling(this.realTextHeight * transform.VerticalScale);
			this.scaledHeight = this.scaledTextHeight + this.scaledTopSpace + Math.Ceiling(Math.Max(transform.BottomSpace, this.realBottomSpace) * transform.VerticalScale);
			if (flag || this.scaledTopSpace != oldScaledTopSpace)
			{
				this.UpdateVisualTransform();
			}
		}

		// Token: 0x06001F4D RID: 8013 RVA: 0x0007A31F File Offset: 0x0007851F
		public override void SetTop(double top)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("HexFormattedLineImpl");
			}
			if (this.top != top)
			{
				this.top = top;
				this.UpdateVisualTransform();
			}
		}

		// Token: 0x06001F4E RID: 8014 RVA: 0x0007A34A File Offset: 0x0007854A
		public override void SetVisibleArea(Rect visibleArea)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("HexFormattedLineImpl");
			}
			this.visibleArea = visibleArea;
			this.visibilityState = this.CalculateVisibilityState();
		}

		// Token: 0x06001F4F RID: 8015 RVA: 0x0007A374 File Offset: 0x00078574
		protected override void DisposeCore()
		{
			this.isValid = false;
			foreach (TextLine textLine in this.textLines)
			{
				textLine.Dispose();
			}
			this.bufferLine = null;
			this.linePartsCollection = null;
			this.textLines = null;
			this.drawingVisual = null;
		}

		// Token: 0x04000B5E RID: 2910
		private readonly int endColumn;

		// Token: 0x04000B5F RID: 2911
		private readonly int startColumn;

		// Token: 0x04000B60 RID: 2912
		private readonly int linePartsIndex;

		// Token: 0x04000B61 RID: 2913
		private readonly int linePartsLength;

		// Token: 0x04000B62 RID: 2914
		private double top;

		// Token: 0x04000B63 RID: 2915
		private readonly double width;

		// Token: 0x04000B64 RID: 2916
		private readonly double textLeft;

		// Token: 0x04000B65 RID: 2917
		private readonly double textWidth;

		// Token: 0x04000B66 RID: 2918
		private readonly double virtualSpaceWidth;

		// Token: 0x04000B67 RID: 2919
		private double deltaY;

		// Token: 0x04000B68 RID: 2920
		private readonly double endOfLineWidth;

		// Token: 0x04000B69 RID: 2921
		private TextViewLineChange change;

		// Token: 0x04000B6A RID: 2922
		private Rect visibleArea;

		// Token: 0x04000B6B RID: 2923
		private Span lineExtent;

		// Token: 0x04000B6C RID: 2924
		private VisibilityState visibilityState;

		// Token: 0x04000B6D RID: 2925
		private LineTransform lineTransform;

		// Token: 0x04000B6E RID: 2926
		private ReadOnlyCollection<TextLine> textLines;

		// Token: 0x04000B6F RID: 2927
		private HexLinePartsCollection linePartsCollection;

		// Token: 0x04000B70 RID: 2928
		private double realTopSpace;

		// Token: 0x04000B71 RID: 2929
		private double scaledTopSpace;

		// Token: 0x04000B72 RID: 2930
		private double realBottomSpace;

		// Token: 0x04000B73 RID: 2931
		private double realTextHeight;

		// Token: 0x04000B74 RID: 2932
		private double scaledTextHeight;

		// Token: 0x04000B75 RID: 2933
		private double scaledHeight;

		// Token: 0x04000B76 RID: 2934
		private double realBaseline;

		// Token: 0x04000B77 RID: 2935
		private HexBufferLine bufferLine;

		// Token: 0x04000B78 RID: 2936
		private bool isValid;

		// Token: 0x04000B7A RID: 2938
		public const double DEFAULT_TOP_SPACE = 0.0;

		// Token: 0x04000B7B RID: 2939
		public const double DEFAULT_BOTTOM_SPACE = 1.0;

		// Token: 0x04000B7C RID: 2940
		public const double DEFAULT_VERTICAL_SCALE = 1.0;

		// Token: 0x04000B7D RID: 2941
		private static readonly ReadOnlyCollection<object> emptyReadOnlyCollection = new ReadOnlyCollection<object>(Array.Empty<object>());

		// Token: 0x04000B7E RID: 2942
		private DrawingVisual drawingVisual;
	}
}
