using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Formatting;
using Microsoft.VisualStudio.Text.Projection;

namespace dnSpy.Text.Formatting
{
	// Token: 0x020000BB RID: 187
	internal sealed class WpfTextViewLine : IFormattedLine, IWpfTextViewLine, ITextViewLine, IDisposable, IDsTextViewLine
	{
		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x0600069D RID: 1693 RVA: 0x0001E0B9 File Offset: 0x0001C2B9
		public double Bottom
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLine");
				}
				return this.Top + this.Height;
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x0600069E RID: 1694 RVA: 0x0001E0DB File Offset: 0x0001C2DB
		public double Height
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLine");
				}
				return this.scaledHeight;
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x0600069F RID: 1695 RVA: 0x0001E0F6 File Offset: 0x0001C2F6
		public double Left
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLine");
				}
				return this.TextLeft;
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x060006A0 RID: 1696 RVA: 0x0001E111 File Offset: 0x0001C311
		public double Right
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLine");
				}
				return this.Left + this.Width;
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x060006A1 RID: 1697 RVA: 0x0001E133 File Offset: 0x0001C333
		public double Top
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLine");
				}
				return this.top;
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x060006A2 RID: 1698 RVA: 0x0001E14E File Offset: 0x0001C34E
		public double Width
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLine");
				}
				return this.width;
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060006A3 RID: 1699 RVA: 0x0001E169 File Offset: 0x0001C369
		public double TextBottom
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLine");
				}
				return this.Top + this.scaledTopSpace + this.TextHeight;
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060006A4 RID: 1700 RVA: 0x0001E192 File Offset: 0x0001C392
		public double TextTop
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLine");
				}
				return this.Top + this.scaledTopSpace;
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x060006A5 RID: 1701 RVA: 0x0001E1B4 File Offset: 0x0001C3B4
		public double TextHeight
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLine");
				}
				return this.scaledTextHeight;
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060006A6 RID: 1702 RVA: 0x0001E1CF File Offset: 0x0001C3CF
		public double TextWidth
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLine");
				}
				return this.textWidth;
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060006A7 RID: 1703 RVA: 0x0001E1EA File Offset: 0x0001C3EA
		public double TextLeft
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLine");
				}
				return this.textLeft;
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060006A8 RID: 1704 RVA: 0x0001E205 File Offset: 0x0001C405
		public double TextRight
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLine");
				}
				return this.TextLeft + this.TextWidth;
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060006A9 RID: 1705 RVA: 0x0001E227 File Offset: 0x0001C427
		public double VirtualSpaceWidth
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLine");
				}
				return this.virtualSpaceWidth;
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060006AA RID: 1706 RVA: 0x0001E242 File Offset: 0x0001C442
		public double Baseline
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLine");
				}
				return this.realBaseline * this.lineTransform.VerticalScale;
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060006AB RID: 1707 RVA: 0x0001E269 File Offset: 0x0001C469
		public double DeltaY
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLine");
				}
				return this.deltaY;
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060006AC RID: 1708 RVA: 0x0001E284 File Offset: 0x0001C484
		public double EndOfLineWidth
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLine");
				}
				return this.endOfLineWidth;
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060006AD RID: 1709 RVA: 0x0001E29F File Offset: 0x0001C49F
		public TextViewLineChange Change
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLine");
				}
				return this.change;
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060006AE RID: 1710 RVA: 0x0001E2BA File Offset: 0x0001C4BA
		public object IdentityTag
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060006AF RID: 1711 RVA: 0x0001E2BD File Offset: 0x0001C4BD
		public bool IsFirstTextViewLineForSnapshotLine
		{
			get
			{
				return this.isFirstTextViewLineForSnapshotLine;
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060006B0 RID: 1712 RVA: 0x0001E2C5 File Offset: 0x0001C4C5
		public bool IsLastTextViewLineForSnapshotLine
		{
			get
			{
				return this.isLastTextViewLineForSnapshotLine;
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060006B1 RID: 1713 RVA: 0x0001E2CD File Offset: 0x0001C4CD
		// (set) Token: 0x060006B2 RID: 1714 RVA: 0x0001E2D5 File Offset: 0x0001C4D5
		public bool IsValid { get; private set; }

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060006B3 RID: 1715 RVA: 0x0001E2E0 File Offset: 0x0001C4E0
		public int Length
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLine");
				}
				return this.ExtentIncludingLineBreak.Length - this.LineBreakLength;
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060006B4 RID: 1716 RVA: 0x0001E318 File Offset: 0x0001C518
		public int LengthIncludingLineBreak
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLine");
				}
				return this.ExtentIncludingLineBreak.Length;
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060006B5 RID: 1717 RVA: 0x0001E346 File Offset: 0x0001C546
		public int LineBreakLength
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLine");
				}
				return this.lineBreakLength;
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x0001E361 File Offset: 0x0001C561
		public LineTransform LineTransform
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLine");
				}
				return this.lineTransform;
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060006B7 RID: 1719 RVA: 0x0001E37C File Offset: 0x0001C57C
		public ITextSnapshot Snapshot
		{
			get
			{
				return this.extentIncludingLineBreak.Snapshot;
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x0001E389 File Offset: 0x0001C589
		public SnapshotPoint Start
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLine");
				}
				return this.extentIncludingLineBreak.Start;
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060006B9 RID: 1721 RVA: 0x0001E3A9 File Offset: 0x0001C5A9
		public SnapshotPoint End
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLine");
				}
				return this.extentIncludingLineBreak.End - this.lineBreakLength;
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060006BA RID: 1722 RVA: 0x0001E3D4 File Offset: 0x0001C5D4
		public SnapshotPoint EndIncludingLineBreak
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLine");
				}
				return this.extentIncludingLineBreak.End;
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060006BB RID: 1723 RVA: 0x0001E3F4 File Offset: 0x0001C5F4
		public SnapshotSpan Extent
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLine");
				}
				return new SnapshotSpan(this.extentIncludingLineBreak.Snapshot, this.extentIncludingLineBreak.Start.Position, this.extentIncludingLineBreak.Length - this.lineBreakLength);
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x060006BC RID: 1724 RVA: 0x0001E449 File Offset: 0x0001C649
		public IMappingSpan ExtentAsMappingSpan
		{
			get
			{
				if (this.Snapshot != this.visualSnapshot)
				{
					throw new NotSupportedException();
				}
				return this.bufferGraph.CreateMappingSpan(this.Extent, SpanTrackingMode.EdgeInclusive);
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x060006BD RID: 1725 RVA: 0x0001E471 File Offset: 0x0001C671
		public SnapshotSpan ExtentIncludingLineBreak
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLine");
				}
				return this.extentIncludingLineBreak;
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060006BE RID: 1726 RVA: 0x0001E48C File Offset: 0x0001C68C
		public IMappingSpan ExtentIncludingLineBreakAsMappingSpan
		{
			get
			{
				if (this.Snapshot != this.visualSnapshot)
				{
					throw new NotSupportedException();
				}
				return this.bufferGraph.CreateMappingSpan(this.ExtentIncludingLineBreak, SpanTrackingMode.EdgeInclusive);
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x060006BF RID: 1727 RVA: 0x0001E4B4 File Offset: 0x0001C6B4
		public LineTransform DefaultLineTransform
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLine");
				}
				return new LineTransform(0.0, 1.0, 1.0, this.Right);
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060006C0 RID: 1728 RVA: 0x0001E4EF File Offset: 0x0001C6EF
		public ReadOnlyCollection<TextLine> TextLines
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLine");
				}
				return this.textLines;
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060006C1 RID: 1729 RVA: 0x0001E50A File Offset: 0x0001C70A
		public VisibilityState VisibilityState
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLine");
				}
				return this.visibilityState;
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060006C2 RID: 1730 RVA: 0x0001E525 File Offset: 0x0001C725
		public Rect VisibleArea
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLine");
				}
				return this.visibleArea;
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060006C3 RID: 1731 RVA: 0x0001E540 File Offset: 0x0001C740
		public bool HasAdornments
		{
			get
			{
				if (!this.IsValid)
				{
					throw new ObjectDisposedException("WpfTextViewLine");
				}
				using (List<LinePart>.Enumerator enumerator = this.linePartsCollection.LineParts.GetEnumerator())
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

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060006C4 RID: 1732 RVA: 0x0001E5B4 File Offset: 0x0001C7B4
		private bool IsLastVisualLine { get; }

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060006C5 RID: 1733 RVA: 0x0001E5BC File Offset: 0x0001C7BC
		private TextLine TextLine
		{
			get
			{
				return this.textLines[0];
			}
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x0001E5CC File Offset: 0x0001C7CC
		public WpfTextViewLine(IBufferGraph bufferGraph, LinePartsCollection linePartsCollection, int linePartsIndex, int linePartsLength, int startColumn, int endColumn, ITextSnapshotLine bufferLine, SnapshotSpan span, ITextSnapshot visualSnapshot, TextLine textLine, double indentation, double virtualSpaceWidth)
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
			if (bufferLine == null)
			{
				throw new ArgumentNullException("bufferLine");
			}
			if (span.Snapshot != bufferLine.Snapshot)
			{
				throw new ArgumentException();
			}
			if (textLine == null)
			{
				throw new ArgumentNullException("textLine");
			}
			this.IsValid = true;
			this.linePartsIndex = linePartsIndex;
			this.linePartsLength = linePartsLength;
			if (bufferGraph == null)
			{
				throw new ArgumentNullException("bufferGraph");
			}
			this.bufferGraph = bufferGraph;
			this.linePartsCollection = linePartsCollection;
			this.startColumn = startColumn;
			this.endColumn = endColumn;
			if (visualSnapshot == null)
			{
				throw new ArgumentNullException("visualSnapshot");
			}
			this.visualSnapshot = visualSnapshot;
			this.textLines = new ReadOnlyCollection<TextLine>(new TextLine[]
			{
				textLine
			});
			this.realTopSpace = 0.0;
			this.realBottomSpace = 0.0;
			this.realBaseline = this.TextLine.Baseline;
			double baseLineHeight = this.TextLine.TextHeight - this.TextLine.Baseline;
			List<LinePart> lineParts = linePartsCollection.LineParts;
			for (int i = 0; i < linePartsLength; i++)
			{
				IAdornmentElement adornmentElement = lineParts[linePartsIndex + i].AdornmentElement;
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
			this.isFirstTextViewLineForSnapshotLine = (span.Start == bufferLine.Start);
			this.isLastTextViewLineForSnapshotLine = (span.End == bufferLine.EndIncludingLineBreak);
			this.IsLastVisualLine = (bufferLine.LineNumber + 1 == bufferLine.Snapshot.LineCount && this.IsLastTextViewLineForSnapshotLine);
			this.lineBreakLength = (this.isLastTextViewLineForSnapshotLine ? bufferLine.LineBreakLength : 0);
			this.virtualSpaceWidth = virtualSpaceWidth;
			this.textLeft = indentation;
			this.textWidth = this.TextLine.WidthIncludingTrailingWhitespace;
			this.extentIncludingLineBreak = span;
			this.endOfLineWidth = Math.Floor(this.realTextHeight * 0.5833333333333334);
			this.width = this.textWidth + ((this.lineBreakLength == 0) ? 0.0 : this.endOfLineWidth);
			this.change = TextViewLineChange.NewOrReformatted;
			this.SetLineTransform(this.DefaultLineTransform);
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x0001E8A0 File Offset: 0x0001CAA0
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

		// Token: 0x060006C8 RID: 1736 RVA: 0x0001E928 File Offset: 0x0001CB28
		public bool ContainsBufferPosition(SnapshotPoint bufferPosition)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfTextViewLine");
			}
			if (bufferPosition.Snapshot != this.Snapshot)
			{
				throw new ArgumentException();
			}
			if (this.ExtentIncludingLineBreak.Start > bufferPosition)
			{
				return false;
			}
			if (this.IsLastVisualLine)
			{
				return bufferPosition <= this.ExtentIncludingLineBreak.End;
			}
			return bufferPosition < this.ExtentIncludingLineBreak.End || (this.ExtentIncludingLineBreak.Length == 0 && this.ExtentIncludingLineBreak.Start == bufferPosition);
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x0001E9E0 File Offset: 0x0001CBE0
		public bool IntersectsBufferSpan(SnapshotSpan bufferSpan)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfTextViewLine");
			}
			if (bufferSpan.Snapshot != this.Snapshot)
			{
				throw new ArgumentException();
			}
			return !(this.Start > bufferSpan.End) && (bufferSpan.Start < this.EndIncludingLineBreak || (this.LineBreakLength == 0 && bufferSpan.Start == this.EndIncludingLineBreak && bufferSpan.Start == this.Snapshot.Length));
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x0001EA78 File Offset: 0x0001CC78
		public Microsoft.VisualStudio.Text.Formatting.TextBounds? GetAdornmentBounds(object identityTag)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfTextViewLine");
			}
			if (identityTag == null)
			{
				throw new ArgumentNullException("identityTag");
			}
			List<LinePart> lineParts = this.linePartsCollection.LineParts;
			int linePartsIndexLocal = this.linePartsIndex;
			int linePartsLengthLocal = this.linePartsLength;
			for (int i = 0; i < linePartsLengthLocal; i++)
			{
				LinePart part = lineParts[linePartsIndexLocal + i];
				IAdornmentElement adornment = part.AdornmentElement;
				if (adornment != null && identityTag.Equals(adornment.IdentityTag))
				{
					return new Microsoft.VisualStudio.Text.Formatting.TextBounds?(this.GetTextBounds(part.Column));
				}
			}
			return null;
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x0001EB10 File Offset: 0x0001CD10
		public ReadOnlyCollection<object> GetAdornmentTags(object providerTag)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfTextViewLine");
			}
			if (providerTag == null)
			{
				throw new ArgumentNullException("providerTag");
			}
			List<LinePart> lineParts = this.linePartsCollection.LineParts;
			int linePartsIndexLocal = this.linePartsIndex;
			int linePartsLengthLocal = this.linePartsLength;
			List<object> list = null;
			for (int i = 0; i < linePartsLengthLocal; i++)
			{
				IAdornmentElement adornment = lineParts[linePartsIndexLocal + i].AdornmentElement;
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
				return WpfTextViewLine.emptyReadOnlyCollection;
			}
			return new ReadOnlyCollection<object>(list);
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x0001EBB3 File Offset: 0x0001CDB3
		public SnapshotPoint? GetBufferPositionFromXCoordinate(double xCoordinate)
		{
			return this.GetBufferPositionFromXCoordinate(xCoordinate, false);
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x0001EBC0 File Offset: 0x0001CDC0
		public SnapshotPoint? GetBufferPositionFromXCoordinate(double xCoordinate, bool textOnly)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfTextViewLine");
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
				return new SnapshotPoint?(this.End);
			}
			double extra = this.TextLeft;
			int column = this.TextLine.GetCharacterHitFromDistance(xCoordinate - extra).FirstCharacterIndex;
			return this.linePartsCollection.ConvertColumnToBufferPosition(column, !textOnly);
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x0001EC50 File Offset: 0x0001CE50
		public VirtualSnapshotPoint GetVirtualBufferPositionFromXCoordinate(double xCoordinate)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfTextViewLine");
			}
			SnapshotPoint? pos = this.GetBufferPositionFromXCoordinate(xCoordinate);
			if (pos != null)
			{
				return new VirtualSnapshotPoint(pos.Value);
			}
			if (xCoordinate <= this.TextLeft)
			{
				return new VirtualSnapshotPoint(this.ExtentIncludingLineBreak.Start);
			}
			if (xCoordinate >= this.TextRight && this.IsLastTextViewLineForSnapshotLine)
			{
				return new VirtualSnapshotPoint(this.ExtentIncludingLineBreak.End - this.LineBreakLength, (int)Math.Round((xCoordinate - this.TextRight) / this.VirtualSpaceWidth));
			}
			return new VirtualSnapshotPoint(this.ExtentIncludingLineBreak.End - this.LineBreakLength);
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x0001ED10 File Offset: 0x0001CF10
		public VirtualSnapshotPoint GetInsertionBufferPositionFromXCoordinate(double xCoordinate)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfTextViewLine");
			}
			SnapshotPoint? pos = this.GetBufferPositionFromXCoordinate(xCoordinate);
			if (pos != null)
			{
				if (pos.Value < this.End)
				{
					Microsoft.VisualStudio.Text.Formatting.TextBounds bounds = this.GetExtendedCharacterBounds(pos.Value);
					if (xCoordinate < (bounds.Left + bounds.Right) / 2.0 == bounds.IsRightToLeft)
					{
						pos = new SnapshotPoint?(this.GetTextElementSpan(pos.Value).End);
					}
				}
				return new VirtualSnapshotPoint(pos.Value);
			}
			if (xCoordinate <= this.TextLeft)
			{
				return new VirtualSnapshotPoint(this.ExtentIncludingLineBreak.Start);
			}
			if (xCoordinate >= this.TextRight && this.IsLastTextViewLineForSnapshotLine)
			{
				return new VirtualSnapshotPoint(this.ExtentIncludingLineBreak.End - this.LineBreakLength, (int)Math.Round((xCoordinate - this.TextRight) / this.VirtualSpaceWidth));
			}
			return new VirtualSnapshotPoint(this.ExtentIncludingLineBreak.End - this.LineBreakLength);
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x0001EE31 File Offset: 0x0001D031
		public Microsoft.VisualStudio.Text.Formatting.TextBounds GetExtendedCharacterBounds(SnapshotPoint bufferPosition)
		{
			return this.GetExtendedCharacterBounds(new VirtualSnapshotPoint(bufferPosition));
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x0001EE40 File Offset: 0x0001D040
		public Microsoft.VisualStudio.Text.Formatting.TextBounds GetExtendedCharacterBounds(VirtualSnapshotPoint bufferPosition)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfTextViewLine");
			}
			if (bufferPosition.Position.Snapshot != this.Snapshot)
			{
				throw new ArgumentException();
			}
			if (bufferPosition.VirtualSpaces > 0)
			{
				if (this.IsLastTextViewLineForSnapshotLine)
				{
					return new Microsoft.VisualStudio.Text.Formatting.TextBounds(this.TextRight + (double)bufferPosition.VirtualSpaces * this.VirtualSpaceWidth, this.Top, this.VirtualSpaceWidth, this.Height, this.TextTop, this.TextHeight);
				}
				return new Microsoft.VisualStudio.Text.Formatting.TextBounds(this.TextRight, this.Top, this.EndOfLineWidth, this.Height, this.TextTop, this.TextHeight);
			}
			else
			{
				SnapshotSpan span = this.GetTextElementSpan(bufferPosition.Position);
				LinePart? part = this.linePartsCollection.GetLinePartFromBufferPosition(span.Start);
				if (part == null)
				{
					return this.GetCharacterBounds(bufferPosition);
				}
				if (part.Value.AdornmentElement == null)
				{
					return this.GetCharacterBounds(bufferPosition);
				}
				return this.GetTextBounds(part.Value.Column);
			}
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x0001EF4D File Offset: 0x0001D14D
		public Microsoft.VisualStudio.Text.Formatting.TextBounds GetCharacterBounds(SnapshotPoint bufferPosition)
		{
			return this.GetCharacterBounds(new VirtualSnapshotPoint(bufferPosition));
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x0001EF5C File Offset: 0x0001D15C
		public Microsoft.VisualStudio.Text.Formatting.TextBounds GetCharacterBounds(VirtualSnapshotPoint bufferPosition)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfTextViewLine");
			}
			if (bufferPosition.Position.Snapshot != this.Snapshot)
			{
				throw new ArgumentException();
			}
			if (bufferPosition.VirtualSpaces > 0)
			{
				if (this.IsLastTextViewLineForSnapshotLine)
				{
					return new Microsoft.VisualStudio.Text.Formatting.TextBounds(this.TextRight + (double)bufferPosition.VirtualSpaces * this.VirtualSpaceWidth, this.Top, this.VirtualSpaceWidth, this.Height, this.TextTop, this.TextHeight);
				}
				return new Microsoft.VisualStudio.Text.Formatting.TextBounds(this.TextRight, this.Top, this.EndOfLineWidth, this.Height, this.TextTop, this.TextHeight);
			}
			else
			{
				if (bufferPosition.Position >= this.End)
				{
					return new Microsoft.VisualStudio.Text.Formatting.TextBounds(this.TextRight, this.Top, this.EndOfLineWidth, this.Height, this.TextTop, this.TextHeight);
				}
				return this.GetFirstTextBounds(this.GetTextElementSpan(bufferPosition.Position).Start);
			}
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x0001F06D File Offset: 0x0001D26D
		private int GetFirstColumn(SnapshotPoint point)
		{
			if (point.Snapshot != this.Snapshot)
			{
				throw new ArgumentException();
			}
			return this.FilterColumn(this.linePartsCollection.ConvertBufferPositionToColumn(point));
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x0001F098 File Offset: 0x0001D298
		private int GetLastColumn(SnapshotPoint point)
		{
			if (point.Snapshot != this.Snapshot)
			{
				throw new ArgumentException();
			}
			int column = this.FilterColumn(this.linePartsCollection.ConvertBufferPositionToColumn(point));
			LinePart? part = this.linePartsCollection.GetLinePartFromColumn(column);
			if (part != null)
			{
				List<LinePart> lineParts = this.linePartsCollection.LineParts;
				int lineIndex = point - this.linePartsCollection.Span.Start;
				int i = part.Value.Index + 1;
				while (i < lineParts.Count && lineParts[i].BelongsTo(lineIndex))
				{
					i++;
					column++;
				}
			}
			return this.FilterColumn(column);
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x0001F14B File Offset: 0x0001D34B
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

		// Token: 0x060006D7 RID: 1751 RVA: 0x0001F16E File Offset: 0x0001D36E
		private Microsoft.VisualStudio.Text.Formatting.TextBounds GetFirstTextBounds(SnapshotPoint point)
		{
			return this.GetTextBounds(this.GetFirstColumn(point));
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x0001F17D File Offset: 0x0001D37D
		private Microsoft.VisualStudio.Text.Formatting.TextBounds GetLastTextBounds(SnapshotPoint point)
		{
			return this.GetTextBounds(this.GetLastColumn(point));
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x0001F18C File Offset: 0x0001D38C
		private Microsoft.VisualStudio.Text.Formatting.TextBounds GetTextBounds(int column)
		{
			column = this.FilterColumn(column);
			double start = this.TextLine.GetDistanceFromCharacterHit(new CharacterHit(column, 0));
			double end = this.TextLine.GetDistanceFromCharacterHit(new CharacterHit(column, 1));
			return new Microsoft.VisualStudio.Text.Formatting.TextBounds(this.TextLeft + start, this.Top, end - start, this.Height, this.TextTop, this.TextHeight);
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x0001F1F0 File Offset: 0x0001D3F0
		public TextRunProperties GetCharacterFormatting(SnapshotPoint bufferPosition)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfTextViewLine");
			}
			if (bufferPosition.Snapshot != this.Snapshot)
			{
				throw new ArgumentException();
			}
			if (!this.ContainsBufferPosition(bufferPosition))
			{
				throw new ArgumentOutOfRangeException("bufferPosition");
			}
			int column = this.GetFirstColumn(bufferPosition);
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
			if (((column != 0 || !this.IsLastTextViewLineForSnapshotLine) && !this.IsLastVisualLine) || lastTextSpan == null)
			{
				return null;
			}
			return lastTextSpan.Value.Properties;
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x0001F2CC File Offset: 0x0001D4CC
		public Collection<Microsoft.VisualStudio.Text.Formatting.TextBounds> GetNormalizedTextBounds(SnapshotSpan bufferSpan)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfTextViewLine");
			}
			if (bufferSpan.Snapshot != this.Snapshot)
			{
				throw new ArgumentException();
			}
			SnapshotSpan? span = this.ExtentIncludingLineBreak.Intersection(bufferSpan);
			List<Microsoft.VisualStudio.Text.Formatting.TextBounds> list = new List<Microsoft.VisualStudio.Text.Formatting.TextBounds>();
			if (span == null)
			{
				return new Collection<Microsoft.VisualStudio.Text.Formatting.TextBounds>(list);
			}
			Microsoft.VisualStudio.Text.Formatting.TextBounds startBounds = this.GetFirstTextBounds(span.Value.Start);
			Microsoft.VisualStudio.Text.Formatting.TextBounds endBounds = this.GetLastTextBounds(span.Value.End);
			if (span.Value.End > this.End)
			{
				endBounds = new Microsoft.VisualStudio.Text.Formatting.TextBounds(endBounds.Trailing + this.EndOfLineWidth, endBounds.Top, 0.0, endBounds.Height, endBounds.TextTop, endBounds.TextHeight);
			}
			list.Add(new Microsoft.VisualStudio.Text.Formatting.TextBounds(startBounds.Left, startBounds.Top, endBounds.Left - startBounds.Left, startBounds.Height, startBounds.TextTop, startBounds.TextHeight));
			return new Collection<Microsoft.VisualStudio.Text.Formatting.TextBounds>(list);
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x0001F3F0 File Offset: 0x0001D5F0
		public SnapshotSpan GetTextElementSpan(SnapshotPoint bufferPosition)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfTextViewLine");
			}
			if (bufferPosition.Snapshot != this.Snapshot)
			{
				throw new ArgumentException();
			}
			if (!this.ContainsBufferPosition(bufferPosition))
			{
				throw new ArgumentOutOfRangeException("bufferPosition");
			}
			if (bufferPosition >= this.ExtentIncludingLineBreak.End - this.LineBreakLength)
			{
				return new SnapshotSpan(this.ExtentIncludingLineBreak.End - this.LineBreakLength, this.LineBreakLength);
			}
			int column = this.GetFirstColumn(bufferPosition);
			int lastColumn = this.GetLastColumn(bufferPosition);
			CharacterHit charHit = this.TextLine.GetNextCaretCharacterHit(new CharacterHit(column, 0));
			CharacterHit lastCharHit = this.TextLine.GetNextCaretCharacterHit(new CharacterHit(lastColumn, 0));
			SnapshotPoint start = this.linePartsCollection.ConvertColumnToBufferPosition(charHit.FirstCharacterIndex);
			SnapshotPoint end = this.linePartsCollection.ConvertColumnToBufferPosition(lastCharHit.FirstCharacterIndex + lastCharHit.TrailingLength);
			if (start <= end)
			{
				return new SnapshotSpan(start, end);
			}
			return new SnapshotSpan(end, end);
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x0001F510 File Offset: 0x0001D710
		public Visual GetOrCreateVisual()
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfTextViewLine");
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

		// Token: 0x060006DE RID: 1758 RVA: 0x0001F5C8 File Offset: 0x0001D7C8
		public void RemoveVisual()
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfTextViewLine");
			}
			this.drawingVisual = null;
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x0001F5E4 File Offset: 0x0001D7E4
		public void SetChange(TextViewLineChange change)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfTextViewLine");
			}
			this.change = change;
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x0001F600 File Offset: 0x0001D800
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

		// Token: 0x060006E1 RID: 1761 RVA: 0x0001F663 File Offset: 0x0001D863
		public void SetDeltaY(double deltaY)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfTextViewLine");
			}
			this.deltaY = deltaY;
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x0001F680 File Offset: 0x0001D880
		public void SetLineTransform(LineTransform transform)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfTextViewLine");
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

		// Token: 0x060006E3 RID: 1763 RVA: 0x0001F748 File Offset: 0x0001D948
		public void SetSnapshot(ITextSnapshot visualSnapshot, ITextSnapshot editSnapshot)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfTextViewLine");
			}
			if (visualSnapshot == null)
			{
				throw new ArgumentNullException("visualSnapshot");
			}
			if (editSnapshot == null)
			{
				throw new ArgumentNullException("editSnapshot");
			}
			if (visualSnapshot != editSnapshot)
			{
				throw new NotSupportedException();
			}
			int length = this.extentIncludingLineBreak.Length;
			this.extentIncludingLineBreak = this.extentIncludingLineBreak.TranslateTo(editSnapshot, SpanTrackingMode.EdgeExclusive);
			if (length != this.extentIncludingLineBreak.Length)
			{
				throw new InvalidOperationException();
			}
			this.linePartsCollection.SetSnapshot(visualSnapshot, editSnapshot);
			this.visualSnapshot = visualSnapshot;
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x0001F7D3 File Offset: 0x0001D9D3
		public void SetTop(double top)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfTextViewLine");
			}
			if (this.top != top)
			{
				this.top = top;
				this.UpdateVisualTransform();
			}
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x0001F7FE File Offset: 0x0001D9FE
		public void SetVisibleArea(Rect visibleArea)
		{
			if (!this.IsValid)
			{
				throw new ObjectDisposedException("WpfTextViewLine");
			}
			this.visibleArea = visibleArea;
			this.visibilityState = this.CalculateVisibilityState();
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x0001F828 File Offset: 0x0001DA28
		public void Dispose()
		{
			this.IsValid = false;
			foreach (TextLine textLine in this.textLines)
			{
				textLine.Dispose();
			}
			this.bufferGraph = null;
			this.extentIncludingLineBreak = default(SnapshotSpan);
			this.visualSnapshot = null;
			this.linePartsCollection = null;
			this.textLines = null;
			this.drawingVisual = null;
		}

		// Token: 0x0400021E RID: 542
		private IBufferGraph bufferGraph;

		// Token: 0x0400021F RID: 543
		private readonly int endColumn;

		// Token: 0x04000220 RID: 544
		private readonly int startColumn;

		// Token: 0x04000221 RID: 545
		private readonly int linePartsIndex;

		// Token: 0x04000222 RID: 546
		private readonly int linePartsLength;

		// Token: 0x04000223 RID: 547
		private double top;

		// Token: 0x04000224 RID: 548
		private readonly double width;

		// Token: 0x04000225 RID: 549
		private readonly double textLeft;

		// Token: 0x04000226 RID: 550
		private readonly double textWidth;

		// Token: 0x04000227 RID: 551
		private readonly double virtualSpaceWidth;

		// Token: 0x04000228 RID: 552
		private double deltaY;

		// Token: 0x04000229 RID: 553
		private readonly double endOfLineWidth;

		// Token: 0x0400022A RID: 554
		private TextViewLineChange change;

		// Token: 0x0400022B RID: 555
		private Rect visibleArea;

		// Token: 0x0400022C RID: 556
		private SnapshotSpan extentIncludingLineBreak;

		// Token: 0x0400022D RID: 557
		private ITextSnapshot visualSnapshot;

		// Token: 0x0400022E RID: 558
		private readonly int lineBreakLength;

		// Token: 0x0400022F RID: 559
		private VisibilityState visibilityState;

		// Token: 0x04000230 RID: 560
		private readonly bool isFirstTextViewLineForSnapshotLine;

		// Token: 0x04000231 RID: 561
		private readonly bool isLastTextViewLineForSnapshotLine;

		// Token: 0x04000232 RID: 562
		private LineTransform lineTransform;

		// Token: 0x04000233 RID: 563
		private ReadOnlyCollection<TextLine> textLines;

		// Token: 0x04000234 RID: 564
		private LinePartsCollection linePartsCollection;

		// Token: 0x04000235 RID: 565
		private double realTopSpace;

		// Token: 0x04000236 RID: 566
		private double scaledTopSpace;

		// Token: 0x04000237 RID: 567
		private double realBottomSpace;

		// Token: 0x04000238 RID: 568
		private double realTextHeight;

		// Token: 0x04000239 RID: 569
		private double scaledTextHeight;

		// Token: 0x0400023A RID: 570
		private double scaledHeight;

		// Token: 0x0400023B RID: 571
		private double realBaseline;

		// Token: 0x0400023E RID: 574
		public const double DEFAULT_TOP_SPACE = 0.0;

		// Token: 0x0400023F RID: 575
		public const double DEFAULT_BOTTOM_SPACE = 1.0;

		// Token: 0x04000240 RID: 576
		public const double DEFAULT_VERTICAL_SCALE = 1.0;

		// Token: 0x04000241 RID: 577
		private static readonly ReadOnlyCollection<object> emptyReadOnlyCollection = new ReadOnlyCollection<object>(Array.Empty<object>());

		// Token: 0x04000242 RID: 578
		private DrawingVisual drawingVisual;
	}
}
