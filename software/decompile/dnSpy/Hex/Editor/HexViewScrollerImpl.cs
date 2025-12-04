using System;
using System.Collections.ObjectModel;
using System.Linq;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Formatting;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000456 RID: 1110
	internal sealed class HexViewScrollerImpl : HexViewScroller
	{
		// Token: 0x0600253D RID: 9533 RVA: 0x0009CABF File Offset: 0x0009ACBF
		public HexViewScrollerImpl(HexView hexView)
		{
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			this.hexView = hexView;
		}

		// Token: 0x0600253E RID: 9534 RVA: 0x0009CAE0 File Offset: 0x0009ACE0
		public override void EnsureSpanVisible(HexLineSpan lineSpan, EnsureSpanVisibleOptions options)
		{
			if (lineSpan.IsDefault)
			{
				throw new ArgumentException();
			}
			if (lineSpan.BufferSpan.Buffer != this.hexView.Buffer)
			{
				throw new ArgumentException();
			}
			this.EnsureSpanVisibleCore(lineSpan, options);
		}

		// Token: 0x0600253F RID: 9535 RVA: 0x0009CB26 File Offset: 0x0009AD26
		public override void EnsureSpanVisible(HexBufferSpan span, HexSpanSelectionFlags flags, EnsureSpanVisibleOptions options)
		{
			if (span.Buffer != this.hexView.Buffer)
			{
				throw new ArgumentException();
			}
			this.EnsureSpanVisibleCore(new HexLineSpan(span, flags), options);
		}

		// Token: 0x06002540 RID: 9536 RVA: 0x0009CB50 File Offset: 0x0009AD50
		public override void EnsureSpanVisible(HexBufferLine line, Span span, EnsureSpanVisibleOptions options)
		{
			if (line == null)
			{
				throw new ArgumentNullException("line");
			}
			if (line.Buffer != this.hexView.Buffer)
			{
				throw new ArgumentException();
			}
			this.EnsureSpanVisibleCore(new HexLineSpan(line, span), options);
		}

		// Token: 0x06002541 RID: 9537 RVA: 0x0009CB88 File Offset: 0x0009AD88
		private void EnsureSpanVisibleCore(HexLineSpan lineSpan, EnsureSpanVisibleOptions options)
		{
			if (lineSpan.BufferSpan.Buffer != this.hexView.Buffer)
			{
				throw new ArgumentException();
			}
			HexViewLineCollection hexViewLines = this.hexView.HexViewLines;
			if (hexViewLines == null || hexViewLines.Count == 0)
			{
				return;
			}
			this.EnsureSpanVisibleY(lineSpan.BufferSpan, options);
			this.EnsureSpanVisibleX(lineSpan, options);
		}

		// Token: 0x06002542 RID: 9538 RVA: 0x0009CBE8 File Offset: 0x0009ADE8
		private void EnsureSpanVisibleX(HexLineSpan lineSpan, EnsureSpanVisibleOptions options)
		{
			HexBufferSpan span = lineSpan.BufferSpan;
			if (this.hexView.ViewportWidth == 0.0)
			{
				return;
			}
			Collection<HexViewLine> lines = this.hexView.HexViewLines.GetHexViewLinesIntersectingSpan(span);
			if (lines.Count == 0)
			{
				return;
			}
			HexBufferSpan? ispan = span.Intersection(this.hexView.HexViewLines.FormattedSpan);
			if (ispan == null)
			{
				return;
			}
			span = ispan.Value;
			double left = double.PositiveInfinity;
			double right = double.NegativeInfinity;
			for (int i = 0; i < lines.Count; i++)
			{
				HexViewLine line = lines[i];
				HexBufferSpan? intersection = line.BufferSpan.Intersection(span);
				if (intersection != null)
				{
					foreach (TextBounds b in (lineSpan.IsTextSpan ? line.GetNormalizedTextBounds(lineSpan.TextSpan.Value) : line.GetNormalizedTextBounds(intersection.Value, lineSpan.SelectionFlags.Value)))
					{
						if (left > b.Left)
						{
							left = b.Left;
						}
						if (right < b.Right)
						{
							right = b.Right;
						}
					}
				}
			}
			if (double.IsInfinity(left) || double.IsInfinity(right))
			{
				return;
			}
			if (left > right)
			{
				right = left;
			}
			double width = right - left;
			double availWidth = Math.Max(0.0, this.hexView.ViewportWidth - width);
			double extraScroll;
			if (availWidth >= 4.0)
			{
				extraScroll = 4.0;
			}
			else
			{
				extraScroll = availWidth / 2.0;
			}
			if (this.hexView.ViewportLeft > right || right > this.hexView.ViewportRight)
			{
				if (right > this.hexView.ViewportRight)
				{
					this.hexView.ViewportLeft = right + extraScroll - this.hexView.ViewportWidth;
					return;
				}
				double newLeft = left - extraScroll;
				if (newLeft + this.hexView.ViewportWidth < right)
				{
					newLeft = right - this.hexView.ViewportWidth;
				}
				this.hexView.ViewportLeft = newLeft;
			}
		}

		// Token: 0x06002543 RID: 9539 RVA: 0x0009CE38 File Offset: 0x0009B038
		private void EnsureSpanVisibleY(HexBufferSpan span, EnsureSpanVisibleOptions options)
		{
			bool showStart = (options & EnsureSpanVisibleOptions.ShowStart) > EnsureSpanVisibleOptions.None;
			bool minimumScroll = (options & EnsureSpanVisibleOptions.MinimumScroll) > EnsureSpanVisibleOptions.None;
			bool alwaysCenter = (options & EnsureSpanVisibleOptions.AlwaysCenter) > EnsureSpanVisibleOptions.None;
			HexBufferSpan visibleSpan = this.VisibleSpan;
			bool spanIsInView = span.Start >= visibleSpan.Start && span.End <= visibleSpan.End;
			if (!spanIsInView)
			{
				this.ShowSpan(span, options);
				alwaysCenter = true;
				visibleSpan = this.VisibleSpan;
				spanIsInView = (span.Start >= visibleSpan.Start && span.End <= visibleSpan.End);
			}
			if (spanIsInView)
			{
				Collection<HexViewLine> lines = this.hexView.HexViewLines.GetHexViewLinesIntersectingSpan(span);
				if (lines.Count == 0)
				{
					return;
				}
				HexViewLine first = lines[0];
				HexViewLine last = lines[lines.Count - 1];
				if (lines.Count > 1 && last.BufferStart == span.End)
				{
					last = lines[lines.Count - 2];
				}
				HexBufferSpan firstSpan = first.BufferSpan;
				HexBufferSpan lastSpan = last.BufferSpan;
				bool allLinesFullyVisible = first.VisibilityState == VisibilityState.FullyVisible && last.VisibilityState == VisibilityState.FullyVisible;
				if (alwaysCenter || (!allLinesFullyVisible && !minimumScroll))
				{
					double height = last.Bottom - first.Top;
					double verticalDistance = (this.hexView.ViewportHeight - height) / 2.0;
					this.hexView.DisplayHexLineContainingBufferPosition(first.BufferStart, verticalDistance, ViewRelativePosition.Top);
					return;
				}
				if (first.VisibilityState != VisibilityState.FullyVisible)
				{
					if (first != last || !minimumScroll || first.VisibilityState != VisibilityState.PartiallyVisible)
					{
						this.hexView.DisplayHexLineContainingBufferPosition(first.BufferStart, 0.0, ViewRelativePosition.Top);
					}
					else if (first.Bottom > this.hexView.ViewportBottom)
					{
						this.hexView.DisplayHexLineContainingBufferPosition(first.BufferStart, 0.0, ViewRelativePosition.Bottom);
					}
					else
					{
						this.hexView.DisplayHexLineContainingBufferPosition(first.BufferStart, 0.0, ViewRelativePosition.Top);
					}
				}
				else if (last.VisibilityState != VisibilityState.FullyVisible)
				{
					this.hexView.DisplayHexLineContainingBufferPosition(last.BufferStart, 0.0, ViewRelativePosition.Bottom);
				}
				if (showStart)
				{
					HexViewLine line = this.hexView.HexViewLines.GetHexViewLineContainingBufferPosition(firstSpan.Start);
					if (line == null || line.VisibilityState != VisibilityState.FullyVisible)
					{
						this.ShowSpan(span, options);
						return;
					}
				}
				else
				{
					HexViewLine line2 = this.hexView.HexViewLines.GetHexViewLineContainingBufferPosition(lastSpan.Start);
					if (line2 == null || line2.VisibilityState != VisibilityState.FullyVisible)
					{
						this.ShowSpan(span, options);
					}
				}
			}
		}

		// Token: 0x06002544 RID: 9540 RVA: 0x0009D0D0 File Offset: 0x0009B2D0
		private void ShowSpan(HexBufferSpan bufferSpan, EnsureSpanVisibleOptions options)
		{
			if ((options & EnsureSpanVisibleOptions.ShowStart) != EnsureSpanVisibleOptions.None)
			{
				this.hexView.DisplayHexLineContainingBufferPosition(bufferSpan.Start, 0.0, ViewRelativePosition.Top);
				return;
			}
			HexBufferPoint end = bufferSpan.End;
			if (end > this.hexView.BufferLines.BufferStart)
			{
				end -= 1;
			}
			this.hexView.DisplayHexLineContainingBufferPosition(end, 0.0, ViewRelativePosition.Bottom);
		}

		// Token: 0x17000AD3 RID: 2771
		// (get) Token: 0x06002545 RID: 9541 RVA: 0x0009D142 File Offset: 0x0009B342
		private HexBufferSpan VisibleSpan
		{
			get
			{
				return new HexBufferSpan(this.hexView.HexViewLines.FirstVisibleLine.BufferStart, this.hexView.HexViewLines.LastVisibleLine.BufferEnd);
			}
		}

		// Token: 0x06002546 RID: 9542 RVA: 0x0009D173 File Offset: 0x0009B373
		public override void ScrollViewportHorizontallyByPixels(double distanceToScroll)
		{
			this.hexView.ViewportLeft += distanceToScroll;
		}

		// Token: 0x06002547 RID: 9543 RVA: 0x0009D188 File Offset: 0x0009B388
		public override void ScrollViewportVerticallyByPixels(double distanceToScroll)
		{
			HexViewLineCollection lines = this.hexView.HexViewLines;
			if (lines == null)
			{
				return;
			}
			HexViewLine line = (distanceToScroll >= 0.0) ? lines.FirstVisibleLine : lines.LastVisibleLine;
			this.hexView.DisplayHexLineContainingBufferPosition(line.BufferStart, line.Top - this.hexView.ViewportTop + distanceToScroll, ViewRelativePosition.Top);
		}

		// Token: 0x06002548 RID: 9544 RVA: 0x0009D1E8 File Offset: 0x0009B3E8
		public override void ScrollViewportVerticallyByLines(ScrollDirection direction, int count)
		{
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (direction == ScrollDirection.Up)
			{
				double pixels = 0.0;
				HexViewLine line = this.hexView.HexViewLines.FirstVisibleLine;
				for (int i = 0; i < count; i++)
				{
					if (i == 0)
					{
						if (line.VisibilityState == VisibilityState.PartiallyVisible)
						{
							pixels += this.hexView.ViewportTop - line.Top;
						}
						if (line.BufferStart > this.hexView.BufferLines.BufferStart)
						{
							line = this.hexView.GetHexViewLineContainingBufferPosition(line.BufferStart - 1);
							pixels += line.Height;
						}
					}
					else if (line.VisibilityState == VisibilityState.Unattached)
					{
						HexBufferPoint lineStart = line.BufferStart;
						this.hexView.DisplayHexLineContainingBufferPosition(lineStart, 0.0, ViewRelativePosition.Top);
						line = this.hexView.GetHexViewLineContainingBufferPosition(lineStart);
						pixels = 0.0;
					}
					else
					{
						pixels += line.Height;
					}
					if (line.BufferStart <= this.hexView.BufferLines.BufferStart)
					{
						break;
					}
					line = this.hexView.GetHexViewLineContainingBufferPosition(line.BufferStart - 1);
				}
				if (pixels != 0.0)
				{
					this.ScrollViewportVerticallyByPixels(pixels);
					return;
				}
			}
			else
			{
				double pixels2 = 0.0;
				HexViewLine line2 = this.hexView.HexViewLines.FirstVisibleLine;
				int j = 0;
				while (j < count && !line2.IsLastDocumentLine())
				{
					if (j == 0)
					{
						if (line2.VisibilityState == VisibilityState.FullyVisible)
						{
							pixels2 += line2.Height;
						}
						else
						{
							pixels2 += line2.Bottom - this.hexView.ViewportTop;
							line2 = this.hexView.GetHexViewLineContainingBufferPosition(line2.BufferEnd);
							pixels2 += line2.Height;
						}
					}
					else if (line2.VisibilityState == VisibilityState.Unattached)
					{
						HexBufferPoint lineStart2 = line2.BufferStart;
						this.hexView.DisplayHexLineContainingBufferPosition(lineStart2, 0.0, ViewRelativePosition.Top);
						line2 = this.hexView.GetHexViewLineContainingBufferPosition(lineStart2);
						pixels2 = 0.0;
					}
					else
					{
						pixels2 += line2.Height;
					}
					if (line2.IsLastDocumentLine())
					{
						break;
					}
					line2 = this.hexView.GetHexViewLineContainingBufferPosition(line2.BufferEnd);
					j++;
				}
				if (pixels2 != 0.0)
				{
					this.ScrollViewportVerticallyByPixels(-pixels2);
				}
			}
		}

		// Token: 0x06002549 RID: 9545 RVA: 0x0009D454 File Offset: 0x0009B654
		public override bool ScrollViewportVerticallyByPage(ScrollDirection direction)
		{
			bool hasFullyVisibleLines = this.hexView.HexViewLines.Any((HexViewLine a) => a.VisibilityState == VisibilityState.FullyVisible);
			if (direction == ScrollDirection.Up)
			{
				HexViewLine firstVisibleLine = this.hexView.HexViewLines.FirstVisibleLine;
				if (firstVisibleLine.Height > this.hexView.ViewportHeight)
				{
					this.ScrollViewportVerticallyByPixels(this.hexView.ViewportHeight);
					return hasFullyVisibleLines;
				}
				double top;
				if (firstVisibleLine.VisibilityState == VisibilityState.FullyVisible)
				{
					if (firstVisibleLine.IsFirstDocumentLine())
					{
						return hasFullyVisibleLines;
					}
					top = firstVisibleLine.Top;
				}
				else
				{
					top = firstVisibleLine.Bottom;
				}
				HexViewLine line = firstVisibleLine;
				double lineTop = line.Top;
				HexBufferPoint prevLineStart = line.BufferStart;
				while (lineTop + this.hexView.ViewportHeight >= top)
				{
					prevLineStart = line.BufferStart;
					if (line.IsFirstDocumentLine())
					{
						break;
					}
					line = this.hexView.GetHexViewLineContainingBufferPosition(line.BufferStart - 1);
					if (line.VisibilityState == VisibilityState.Unattached)
					{
						HexBufferPoint lineStart = line.BufferStart;
						this.hexView.DisplayHexLineContainingBufferPosition(lineStart, 0.0, ViewRelativePosition.Bottom);
						line = this.hexView.GetHexViewLineContainingBufferPosition(lineStart);
					}
					lineTop -= line.Height;
				}
				this.hexView.DisplayHexLineContainingBufferPosition(prevLineStart, 0.0, ViewRelativePosition.Top);
			}
			else
			{
				double pixels = this.hexView.ViewportHeight;
				HexViewLine lastVisibleLine = this.hexView.HexViewLines.LastVisibleLine;
				if (lastVisibleLine.Height <= this.hexView.ViewportHeight)
				{
					if (lastVisibleLine.VisibilityState == VisibilityState.FullyVisible)
					{
						if (lastVisibleLine.IsLastDocumentLine())
						{
							this.hexView.DisplayHexLineContainingBufferPosition(lastVisibleLine.BufferStart, 0.0, ViewRelativePosition.Top);
							return hasFullyVisibleLines;
						}
					}
					else
					{
						pixels -= this.hexView.ViewportBottom - lastVisibleLine.Top;
					}
				}
				this.ScrollViewportVerticallyByPixels(-pixels);
			}
			return hasFullyVisibleLines;
		}

		// Token: 0x04000E70 RID: 3696
		private readonly HexView hexView;
	}
}
