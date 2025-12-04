using System;
using System.Windows;
using System.Windows.Input;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Formatting;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000440 RID: 1088
	internal sealed class HexMouseLocation
	{
		// Token: 0x17000AB8 RID: 2744
		// (get) Token: 0x0600246E RID: 9326 RVA: 0x00098AE3 File Offset: 0x00096CE3
		public HexViewLine HexViewLine { get; }

		// Token: 0x17000AB9 RID: 2745
		// (get) Token: 0x0600246F RID: 9327 RVA: 0x00098AEB File Offset: 0x00096CEB
		public int Position { get; }

		// Token: 0x17000ABA RID: 2746
		// (get) Token: 0x06002470 RID: 9328 RVA: 0x00098AF3 File Offset: 0x00096CF3
		public Point Point { get; }

		// Token: 0x06002471 RID: 9329 RVA: 0x00098AFB File Offset: 0x00096CFB
		private HexMouseLocation(HexViewLine hexViewLine, int position, Point point)
		{
			if (hexViewLine == null)
			{
				throw new ArgumentNullException("hexViewLine");
			}
			this.HexViewLine = hexViewLine;
			this.Position = position;
			this.Point = point;
		}

		// Token: 0x06002472 RID: 9330 RVA: 0x00098B28 File Offset: 0x00096D28
		private static Point GetTextPoint(WpfHexView wpfHexView, MouseEventArgs e)
		{
			Point pos = e.GetPosition(wpfHexView.VisualElement);
			return new Point(wpfHexView.ViewportLeft + pos.X, wpfHexView.ViewportTop + pos.Y);
		}

		// Token: 0x06002473 RID: 9331 RVA: 0x00098B64 File Offset: 0x00096D64
		public static HexMouseLocation Create(WpfHexView wpfHexView, MouseEventArgs e, bool insertionPosition)
		{
			Point point = HexMouseLocation.GetTextPoint(wpfHexView, e);
			HexViewLine line = wpfHexView.HexViewLines.GetHexViewLineContainingYCoordinate(point.Y);
			HexViewLine hexViewLine;
			if (line != null)
			{
				hexViewLine = line;
			}
			else if (point.Y <= wpfHexView.ViewportTop)
			{
				hexViewLine = wpfHexView.HexViewLines.FirstVisibleLine;
			}
			else
			{
				hexViewLine = wpfHexView.HexViewLines.LastVisibleLine;
			}
			int position;
			if (insertionPosition)
			{
				position = hexViewLine.GetInsertionLinePositionFromXCoordinate(point.X);
			}
			else
			{
				position = hexViewLine.GetVirtualLinePositionFromXCoordinate(point.X);
			}
			return new HexMouseLocation(hexViewLine, position, point);
		}

		// Token: 0x06002474 RID: 9332 RVA: 0x00098BE8 File Offset: 0x00096DE8
		public static HexMouseLocation TryCreateTextOnly(WpfHexView wpfHexView, MouseEventArgs e, bool fullLineHeight)
		{
			Point point = HexMouseLocation.GetTextPoint(wpfHexView, e);
			HexViewLine line = wpfHexView.HexViewLines.GetHexViewLineContainingYCoordinate(point.Y);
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
			int? position = line.GetLinePositionFromXCoordinate(point.X, true);
			if (position == null)
			{
				return null;
			}
			return new HexMouseLocation(line, position.Value, point);
		}

		// Token: 0x06002475 RID: 9333 RVA: 0x00098CC0 File Offset: 0x00096EC0
		public override string ToString()
		{
			HexBufferLine line = this.HexViewLine.BufferLine;
			int col = this.Position;
			return string.Format("({0},{1}) {2} {3}", new object[]
			{
				line.LineNumber + 1,
				col + 1,
				this.Position,
				this.HexViewLine.BufferSpan
			});
		}
	}
}
