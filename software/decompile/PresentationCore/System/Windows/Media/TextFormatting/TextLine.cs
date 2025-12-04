using System;
using System.Collections.Generic;
using MS.Internal.FontCache;
using MS.Internal.PresentationCore;
using MS.Internal.TextFormatting;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x02000204 RID: 516
	public abstract class TextLine : ITextMetrics, IDisposable
	{
		// Token: 0x060018E5 RID: 6373 RVA: 0x000D000C File Offset: 0x000CE60C
		protected TextLine(double pixelsPerDip)
		{
			this._pixelsPerDip = pixelsPerDip;
		}

		// Token: 0x060018E6 RID: 6374 RVA: 0x000D0027 File Offset: 0x000CE627
		protected TextLine()
		{
		}

		// Token: 0x060018E7 RID: 6375
		public abstract void Dispose();

		// Token: 0x060018E8 RID: 6376
		public abstract void Draw(DrawingContext drawingContext, Point origin, InvertAxes inversion);

		// Token: 0x060018E9 RID: 6377
		public abstract TextLine Collapse(params TextCollapsingProperties[] collapsingPropertiesList);

		// Token: 0x060018EA RID: 6378
		public abstract IList<TextCollapsedRange> GetTextCollapsedRanges();

		// Token: 0x060018EB RID: 6379
		public abstract CharacterHit GetCharacterHitFromDistance(double distance);

		// Token: 0x060018EC RID: 6380
		public abstract double GetDistanceFromCharacterHit(CharacterHit characterHit);

		// Token: 0x060018ED RID: 6381
		public abstract CharacterHit GetNextCaretCharacterHit(CharacterHit characterHit);

		// Token: 0x060018EE RID: 6382
		public abstract CharacterHit GetPreviousCaretCharacterHit(CharacterHit characterHit);

		// Token: 0x060018EF RID: 6383
		public abstract CharacterHit GetBackspaceCaretCharacterHit(CharacterHit characterHit);

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x060018F0 RID: 6384 RVA: 0x000D003B File Offset: 0x000CE63B
		// (set) Token: 0x060018F1 RID: 6385 RVA: 0x000D0043 File Offset: 0x000CE643
		public double PixelsPerDip
		{
			get
			{
				return this._pixelsPerDip;
			}
			set
			{
				this._pixelsPerDip = value;
			}
		}

		// Token: 0x060018F2 RID: 6386 RVA: 0x000D004C File Offset: 0x000CE64C
		[FriendAccessAllowed]
		internal bool IsAtCaretCharacterHit(CharacterHit characterHit, int cpFirst)
		{
			if (characterHit.TrailingLength == 0)
			{
				CharacterHit nextCaretCharacterHit = this.GetNextCaretCharacterHit(characterHit);
				if (nextCaretCharacterHit == characterHit)
				{
					nextCaretCharacterHit = new CharacterHit(cpFirst + this.Length - 1, 1);
				}
				return this.GetPreviousCaretCharacterHit(nextCaretCharacterHit) == characterHit;
			}
			CharacterHit previousCaretCharacterHit = this.GetPreviousCaretCharacterHit(characterHit);
			return this.GetNextCaretCharacterHit(previousCaretCharacterHit) == characterHit;
		}

		// Token: 0x060018F3 RID: 6387
		public abstract IList<TextBounds> GetTextBounds(int firstTextSourceCharacterIndex, int textLength);

		// Token: 0x060018F4 RID: 6388
		public abstract IList<TextSpan<TextRun>> GetTextRunSpans();

		// Token: 0x060018F5 RID: 6389
		public abstract IEnumerable<IndexedGlyphRun> GetIndexedGlyphRuns();

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x060018F6 RID: 6390
		public abstract bool HasOverflowed { get; }

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x060018F7 RID: 6391
		public abstract bool HasCollapsed { get; }

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x060018F8 RID: 6392 RVA: 0x000864F4 File Offset: 0x00084AF4
		public virtual bool IsTruncated
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060018F9 RID: 6393
		public abstract TextLineBreak GetTextLineBreak();

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x060018FA RID: 6394
		public abstract int Length { get; }

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x060018FB RID: 6395
		public abstract int TrailingWhitespaceLength { get; }

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x060018FC RID: 6396
		public abstract int DependentLength { get; }

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x060018FD RID: 6397
		public abstract int NewlineLength { get; }

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x060018FE RID: 6398
		public abstract double Start { get; }

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x060018FF RID: 6399
		public abstract double Width { get; }

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06001900 RID: 6400
		public abstract double WidthIncludingTrailingWhitespace { get; }

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06001901 RID: 6401
		public abstract double Height { get; }

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06001902 RID: 6402
		public abstract double TextHeight { get; }

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06001903 RID: 6403
		public abstract double Extent { get; }

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06001904 RID: 6404
		public abstract double Baseline { get; }

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06001905 RID: 6405
		public abstract double TextBaseline { get; }

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06001906 RID: 6406
		public abstract double MarkerBaseline { get; }

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06001907 RID: 6407
		public abstract double MarkerHeight { get; }

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06001908 RID: 6408
		public abstract double OverhangLeading { get; }

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06001909 RID: 6409
		public abstract double OverhangTrailing { get; }

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x0600190A RID: 6410
		public abstract double OverhangAfter { get; }

		// Token: 0x04000F79 RID: 3961
		private double _pixelsPerDip = (double)Util.PixelsPerDip;
	}
}
