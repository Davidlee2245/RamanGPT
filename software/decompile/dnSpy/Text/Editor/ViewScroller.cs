using System;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000176 RID: 374
	internal sealed class ViewScroller : IViewScroller
	{
		// Token: 0x06000C32 RID: 3122 RVA: 0x00038267 File Offset: 0x00036467
		public ViewScroller(ITextView textView)
		{
			this.textView = textView;
		}

		// Token: 0x06000C33 RID: 3123 RVA: 0x00038276 File Offset: 0x00036476
		public void EnsureSpanVisible(SnapshotSpan span)
		{
			this.EnsureSpanVisible(new VirtualSnapshotSpan(span), EnsureSpanVisibleOptions.None);
		}

		// Token: 0x06000C34 RID: 3124 RVA: 0x00038285 File Offset: 0x00036485
		public void EnsureSpanVisible(SnapshotSpan span, EnsureSpanVisibleOptions options)
		{
			this.EnsureSpanVisible(new VirtualSnapshotSpan(span), options);
		}

		// Token: 0x06000C35 RID: 3125 RVA: 0x00038294 File Offset: 0x00036494
		public void EnsureSpanVisible(VirtualSnapshotSpan span, EnsureSpanVisibleOptions options)
		{
			if (span.Snapshot != this.textView.TextSnapshot)
			{
				throw new ArgumentException();
			}
			ITextViewLineCollection textViewLines = this.textView.TextViewLines;
			if (textViewLines == null || textViewLines.Count == 0)
			{
				return;
			}
			this.EnsureSpanVisibleY(span, options);
			this.EnsureSpanVisibleX(span, options);
		}

		// Token: 0x06000C36 RID: 3126 RVA: 0x000382E8 File Offset: 0x000364E8
		private void EnsureSpanVisibleX(VirtualSnapshotSpan span, EnsureSpanVisibleOptions options)
		{
			if ((this.textView.Options.WordWrapStyle() & WordWrapStyles.WordWrap) != WordWrapStyles.None)
			{
				return;
			}
			if (this.textView.ViewportWidth == 0.0)
			{
				return;
			}
			Collection<ITextViewLine> lines = this.textView.TextViewLines.GetTextViewLinesIntersectingSpan(span.SnapshotSpan);
			if (lines.Count == 0)
			{
				return;
			}
			VirtualSnapshotSpan? ispan = span.Intersection(new VirtualSnapshotSpan(this.textView.TextViewLines.FormattedSpan));
			if (ispan == null)
			{
				return;
			}
			span = ispan.Value;
			double left = double.PositiveInfinity;
			double right = double.NegativeInfinity;
			for (int i = 0; i < lines.Count; i++)
			{
				ITextViewLine line = lines[i];
				SnapshotSpan? lineSpan = line.ExtentIncludingLineBreak.Intersection(span.SnapshotSpan);
				if (lineSpan != null)
				{
					VirtualSnapshotPoint startPoint = new VirtualSnapshotPoint(lineSpan.Value.Start);
					VirtualSnapshotPoint endPoint = new VirtualSnapshotPoint(lineSpan.Value.End);
					if (startPoint.Position == span.Start.Position)
					{
						startPoint = span.Start;
					}
					if (endPoint.Position == span.End.Position)
					{
						endPoint = span.End;
					}
					TextBounds startBounds = line.GetExtendedCharacterBounds(startPoint);
					TextBounds endBounds = line.GetExtendedCharacterBounds(endPoint);
					if (left > startBounds.Left)
					{
						left = startBounds.Left;
					}
					if (right < startBounds.Right)
					{
						right = startBounds.Right;
					}
					if (left > endBounds.Left)
					{
						left = endBounds.Left;
					}
					if (right < endBounds.Right)
					{
						right = endBounds.Right;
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
			double availWidth = Math.Max(0.0, this.textView.ViewportWidth - width);
			double extraScroll;
			if (availWidth >= 4.0)
			{
				extraScroll = 4.0;
			}
			else
			{
				extraScroll = availWidth / 2.0;
			}
			if (this.textView.ViewportLeft > right || right > this.textView.ViewportRight)
			{
				if (right > this.textView.ViewportRight)
				{
					this.textView.ViewportLeft = right + extraScroll - this.textView.ViewportWidth;
					return;
				}
				double newLeft = left - extraScroll;
				if (newLeft + this.textView.ViewportWidth < right)
				{
					newLeft = right - this.textView.ViewportWidth;
				}
				this.textView.ViewportLeft = newLeft;
			}
		}

		// Token: 0x06000C37 RID: 3127 RVA: 0x00038588 File Offset: 0x00036788
		private void EnsureSpanVisibleY(VirtualSnapshotSpan span, EnsureSpanVisibleOptions options)
		{
			bool showStart = (options & EnsureSpanVisibleOptions.ShowStart) > EnsureSpanVisibleOptions.None;
			bool minimumScroll = (options & EnsureSpanVisibleOptions.MinimumScroll) > EnsureSpanVisibleOptions.None;
			bool alwaysCenter = (options & EnsureSpanVisibleOptions.AlwaysCenter) > EnsureSpanVisibleOptions.None;
			SnapshotSpan bufferSpan = span.SnapshotSpan;
			SnapshotSpan visibleSpan = this.VisibleSpan;
			bool spanIsInView = bufferSpan.Start >= visibleSpan.Start && bufferSpan.End <= visibleSpan.End;
			if (!spanIsInView)
			{
				this.ShowSpan(bufferSpan, options);
				alwaysCenter = true;
				visibleSpan = this.VisibleSpan;
				spanIsInView = (bufferSpan.Start >= visibleSpan.Start && bufferSpan.End <= visibleSpan.End);
			}
			if (spanIsInView)
			{
				Collection<ITextViewLine> lines = this.textView.TextViewLines.GetTextViewLinesIntersectingSpan(bufferSpan);
				if (lines.Count == 0)
				{
					return;
				}
				ITextViewLine first = lines[0];
				ITextViewLine last = lines[lines.Count - 1];
				SnapshotSpan firstSpan = first.ExtentIncludingLineBreak;
				SnapshotSpan lastSpan = last.ExtentIncludingLineBreak;
				bool allLinesFullyVisible = first.VisibilityState == VisibilityState.FullyVisible && last.VisibilityState == VisibilityState.FullyVisible;
				if (alwaysCenter || (!allLinesFullyVisible && !minimumScroll))
				{
					double height = last.Bottom - first.Top;
					double verticalDistance = (this.textView.ViewportHeight - height) / 2.0;
					this.textView.DisplayTextLineContainingBufferPosition(first.Start, verticalDistance, ViewRelativePosition.Top);
					return;
				}
				if (first.VisibilityState != VisibilityState.FullyVisible)
				{
					if (first != last || !minimumScroll || first.VisibilityState != VisibilityState.PartiallyVisible)
					{
						this.textView.DisplayTextLineContainingBufferPosition(first.Start, 0.0, ViewRelativePosition.Top);
					}
					else if (first.Bottom > this.textView.ViewportBottom)
					{
						this.textView.DisplayTextLineContainingBufferPosition(first.Start, 0.0, ViewRelativePosition.Bottom);
					}
					else
					{
						this.textView.DisplayTextLineContainingBufferPosition(first.Start, 0.0, ViewRelativePosition.Top);
					}
				}
				else if (last.VisibilityState != VisibilityState.FullyVisible)
				{
					this.textView.DisplayTextLineContainingBufferPosition(last.Start, 0.0, ViewRelativePosition.Bottom);
				}
				if (showStart)
				{
					ITextViewLine line = this.textView.TextViewLines.GetTextViewLineContainingBufferPosition(firstSpan.Start);
					if (line == null || line.VisibilityState != VisibilityState.FullyVisible)
					{
						this.ShowSpan(bufferSpan, options);
						return;
					}
				}
				else
				{
					ITextViewLine line2 = this.textView.TextViewLines.GetTextViewLineContainingBufferPosition(lastSpan.Start);
					if (line2 == null || line2.VisibilityState != VisibilityState.FullyVisible)
					{
						this.ShowSpan(bufferSpan, options);
					}
				}
			}
		}

		// Token: 0x06000C38 RID: 3128 RVA: 0x00038814 File Offset: 0x00036A14
		private void ShowSpan(SnapshotSpan bufferSpan, EnsureSpanVisibleOptions options)
		{
			if ((options & EnsureSpanVisibleOptions.ShowStart) != EnsureSpanVisibleOptions.None)
			{
				this.textView.DisplayTextLineContainingBufferPosition(bufferSpan.Start, 0.0, ViewRelativePosition.Top);
				return;
			}
			SnapshotPoint end = bufferSpan.End;
			if (end.Position != 0)
			{
				end -= 1;
			}
			this.textView.DisplayTextLineContainingBufferPosition(end, 0.0, ViewRelativePosition.Bottom);
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000C39 RID: 3129 RVA: 0x00038872 File Offset: 0x00036A72
		private SnapshotSpan VisibleSpan
		{
			get
			{
				return new SnapshotSpan(this.textView.TextViewLines.FirstVisibleLine.Start, this.textView.TextViewLines.LastVisibleLine.EndIncludingLineBreak);
			}
		}

		// Token: 0x06000C3A RID: 3130 RVA: 0x000388A3 File Offset: 0x00036AA3
		public void ScrollViewportHorizontallyByPixels(double distanceToScroll)
		{
			this.textView.ViewportLeft += distanceToScroll;
		}

		// Token: 0x06000C3B RID: 3131 RVA: 0x000388B8 File Offset: 0x00036AB8
		public void ScrollViewportVerticallyByPixels(double distanceToScroll)
		{
			ITextViewLineCollection lines = this.textView.TextViewLines;
			if (lines == null)
			{
				return;
			}
			ITextViewLine line = (distanceToScroll >= 0.0) ? lines.FirstVisibleLine : lines.LastVisibleLine;
			this.textView.DisplayTextLineContainingBufferPosition(line.Start, line.Top - this.textView.ViewportTop + distanceToScroll, ViewRelativePosition.Top);
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x00038916 File Offset: 0x00036B16
		public void ScrollViewportVerticallyByLine(ScrollDirection direction)
		{
			this.ScrollViewportVerticallyByLines(direction, 1);
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x00038920 File Offset: 0x00036B20
		public void ScrollViewportVerticallyByLines(ScrollDirection direction, int count)
		{
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (direction == ScrollDirection.Up)
			{
				double pixels = 0.0;
				ITextViewLine line = this.textView.TextViewLines.FirstVisibleLine;
				for (int i = 0; i < count; i++)
				{
					if (i == 0)
					{
						if (line.VisibilityState == VisibilityState.PartiallyVisible)
						{
							pixels += this.textView.ViewportTop - line.Top;
						}
						if (line.Start.Position != 0)
						{
							line = this.textView.GetTextViewLineContainingBufferPosition(line.Start - 1);
							pixels += line.Height;
						}
					}
					else if (line.VisibilityState == VisibilityState.Unattached)
					{
						SnapshotPoint lineStart = line.Start;
						this.textView.DisplayTextLineContainingBufferPosition(lineStart, 0.0, ViewRelativePosition.Top);
						line = this.textView.GetTextViewLineContainingBufferPosition(lineStart);
						pixels = 0.0;
					}
					else
					{
						pixels += line.Height;
					}
					if (line.Start.Position == 0)
					{
						break;
					}
					line = this.textView.GetTextViewLineContainingBufferPosition(line.Start - 1);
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
				ITextViewLine line2 = this.textView.TextViewLines.FirstVisibleLine;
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
							pixels2 += line2.Bottom - this.textView.ViewportTop;
							line2 = this.textView.GetTextViewLineContainingBufferPosition(line2.GetPointAfterLineBreak());
							pixels2 += line2.Height;
						}
					}
					else if (line2.VisibilityState == VisibilityState.Unattached)
					{
						SnapshotPoint lineStart2 = line2.Start;
						this.textView.DisplayTextLineContainingBufferPosition(lineStart2, 0.0, ViewRelativePosition.Top);
						line2 = this.textView.GetTextViewLineContainingBufferPosition(lineStart2);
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
					line2 = this.textView.GetTextViewLineContainingBufferPosition(line2.GetPointAfterLineBreak());
					j++;
				}
				if (pixels2 != 0.0)
				{
					this.ScrollViewportVerticallyByPixels(-pixels2);
				}
			}
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x00038B68 File Offset: 0x00036D68
		public bool ScrollViewportVerticallyByPage(ScrollDirection direction)
		{
			bool hasFullyVisibleLines = this.textView.TextViewLines.Any((ITextViewLine a) => a.VisibilityState == VisibilityState.FullyVisible);
			if (direction == ScrollDirection.Up)
			{
				ITextViewLine firstVisibleLine = this.textView.TextViewLines.FirstVisibleLine;
				if (firstVisibleLine.Height > this.textView.ViewportHeight)
				{
					this.ScrollViewportVerticallyByPixels(this.textView.ViewportHeight);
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
				ITextViewLine line = firstVisibleLine;
				double lineTop = line.Top;
				SnapshotPoint prevLineStart = line.Start;
				while (lineTop + this.textView.ViewportHeight >= top)
				{
					prevLineStart = line.Start;
					if (line.IsFirstDocumentLine())
					{
						break;
					}
					line = this.textView.GetTextViewLineContainingBufferPosition(line.Start - 1);
					if (line.VisibilityState == VisibilityState.Unattached)
					{
						SnapshotPoint lineStart = line.Start;
						this.textView.DisplayTextLineContainingBufferPosition(lineStart, 0.0, ViewRelativePosition.Bottom);
						line = this.textView.GetTextViewLineContainingBufferPosition(lineStart);
					}
					lineTop -= line.Height;
				}
				this.textView.DisplayTextLineContainingBufferPosition(prevLineStart, 0.0, ViewRelativePosition.Top);
			}
			else
			{
				double pixels = this.textView.ViewportHeight;
				ITextViewLine lastVisibleLine = this.textView.TextViewLines.LastVisibleLine;
				if (lastVisibleLine.Height <= this.textView.ViewportHeight)
				{
					if (lastVisibleLine.VisibilityState == VisibilityState.FullyVisible)
					{
						if (lastVisibleLine.IsLastDocumentLine())
						{
							this.textView.DisplayTextLineContainingBufferPosition(lastVisibleLine.Start, 0.0, ViewRelativePosition.Top);
							return hasFullyVisibleLines;
						}
					}
					else
					{
						pixels -= this.textView.ViewportBottom - lastVisibleLine.Top;
					}
				}
				this.ScrollViewportVerticallyByPixels(-pixels);
			}
			return hasFullyVisibleLines;
		}

		// Token: 0x0400043F RID: 1087
		private readonly ITextView textView;
	}
}
