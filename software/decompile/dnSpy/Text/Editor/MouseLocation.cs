using System;
using System.Windows;
using System.Windows.Input;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200012E RID: 302
	internal sealed class MouseLocation
	{
		// Token: 0x17000287 RID: 647
		// (get) Token: 0x060009B8 RID: 2488 RVA: 0x0002C89B File Offset: 0x0002AA9B
		public ITextViewLine TextViewLine { get; }

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x060009B9 RID: 2489 RVA: 0x0002C8A3 File Offset: 0x0002AAA3
		public VirtualSnapshotPoint Position { get; }

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x060009BA RID: 2490 RVA: 0x0002C8AB File Offset: 0x0002AAAB
		public PositionAffinity Affinity { get; }

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x060009BB RID: 2491 RVA: 0x0002C8B3 File Offset: 0x0002AAB3
		public Point Point { get; }

		// Token: 0x060009BC RID: 2492 RVA: 0x0002C8BC File Offset: 0x0002AABC
		private MouseLocation(ITextViewLine textViewLine, VirtualSnapshotPoint position, Point point)
		{
			if (textViewLine == null)
			{
				throw new ArgumentNullException("textViewLine");
			}
			this.TextViewLine = textViewLine;
			this.Position = position;
			this.Affinity = ((textViewLine.IsLastTextViewLineForSnapshotLine || position.Position != textViewLine.End) ? 1 : 0);
			this.Point = point;
		}

		// Token: 0x060009BD RID: 2493 RVA: 0x0002C91C File Offset: 0x0002AB1C
		private static Point GetTextPoint(IWpfTextView wpfTextView, MouseEventArgs e)
		{
			Point pos = e.GetPosition(wpfTextView.VisualElement);
			return new Point(wpfTextView.ViewportLeft + pos.X, wpfTextView.ViewportTop + pos.Y);
		}

		// Token: 0x060009BE RID: 2494 RVA: 0x0002C958 File Offset: 0x0002AB58
		public static MouseLocation Create(IWpfTextView wpfTextView, MouseEventArgs e, bool insertionPosition)
		{
			Point point = MouseLocation.GetTextPoint(wpfTextView, e);
			ITextViewLine line = wpfTextView.TextViewLines.GetTextViewLineContainingYCoordinate(point.Y);
			ITextViewLine textViewLine;
			if (line != null)
			{
				textViewLine = line;
			}
			else if (point.Y <= wpfTextView.ViewportTop)
			{
				textViewLine = wpfTextView.TextViewLines.FirstVisibleLine;
			}
			else
			{
				textViewLine = wpfTextView.TextViewLines.LastVisibleLine;
			}
			VirtualSnapshotPoint position;
			if (insertionPosition)
			{
				position = textViewLine.GetInsertionBufferPositionFromXCoordinate(point.X);
			}
			else
			{
				position = textViewLine.GetVirtualBufferPositionFromXCoordinate(point.X);
			}
			return new MouseLocation(textViewLine, position, point);
		}

		// Token: 0x060009BF RID: 2495 RVA: 0x0002C9DC File Offset: 0x0002ABDC
		public static MouseLocation TryCreateTextOnly(IWpfTextView wpfTextView, MouseEventArgs e, bool fullLineHeight)
		{
			Point point = MouseLocation.GetTextPoint(wpfTextView, e);
			ITextViewLine line = wpfTextView.TextViewLines.GetTextViewLineContainingYCoordinate(point.Y);
			if (line == null)
			{
				return null;
			}
			if (fullLineHeight)
			{
				if (line.Top > point.Y || point.Y >= line.Bottom)
				{
					return null;
				}
				if (line.Left > point.X || point.X >= line.Right)
				{
					return null;
				}
			}
			else
			{
				if (line.TextTop > point.Y || point.Y >= line.TextBottom)
				{
					return null;
				}
				if (line.TextLeft > point.X || point.X >= line.TextRight)
				{
					return null;
				}
			}
			SnapshotPoint? position = line.GetBufferPositionFromXCoordinate(point.X, true);
			if (position == null)
			{
				return null;
			}
			return new MouseLocation(line, new VirtualSnapshotPoint(position.Value), point);
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x0002CABC File Offset: 0x0002ACBC
		public override string ToString()
		{
			ITextSnapshotLine line = this.Position.Position.GetContainingLine();
			int col = this.Position.Position - line.Start + this.Position.VirtualSpaces;
			if (this.Affinity == PositionAffinity.Predecessor)
			{
				return string.Format("|({0},{1}) {2} {3}", new object[]
				{
					line.LineNumber + 1,
					col + 1,
					this.Position,
					this.TextViewLine.Extent
				});
			}
			return string.Format("({0},{1})| {2} {3}", new object[]
			{
				line.LineNumber + 1,
				col + 1,
				this.Position,
				this.TextViewLine.Extent
			});
		}
	}
}
