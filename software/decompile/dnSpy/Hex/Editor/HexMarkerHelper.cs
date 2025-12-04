using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200043D RID: 1085
	internal static class HexMarkerHelper
	{
		// Token: 0x06002456 RID: 9302 RVA: 0x00097D68 File Offset: 0x00095F68
		public static bool IsMultiLineSpan(HexView hexView, HexBufferSpan bufferSpan)
		{
			HexPosition lineNumberFromPosition = hexView.BufferLines.GetLineNumberFromPosition(bufferSpan.Start);
			HexPosition lineNum2 = hexView.BufferLines.GetLineNumberFromPosition(bufferSpan.End);
			return lineNumberFromPosition != lineNum2;
		}

		// Token: 0x06002457 RID: 9303 RVA: 0x00097DA0 File Offset: 0x00095FA0
		public static void AddGeometries(WpfHexView hexView, Collection<TextBounds> textBounds, bool isLineGeometry, bool clipToViewport, Thickness padding, double minWidth, ref PathGeometry geo, ref bool createOutlinedPath)
		{
			foreach (TextBounds bounds in textBounds)
			{
				double left = bounds.Left - padding.Left;
				double right = bounds.Right + padding.Right;
				double top;
				double bottom;
				if (isLineGeometry)
				{
					top = bounds.Top - padding.Top;
					bottom = bounds.Bottom + padding.Bottom;
				}
				else
				{
					top = bounds.TextTop - padding.Top;
					bottom = bounds.TextBottom + padding.Bottom;
				}
				if (right - left < minWidth)
				{
					right = left + minWidth;
				}
				if (clipToViewport)
				{
					left = Math.Max(left, hexView.ViewportLeft);
					right = Math.Min(right, hexView.ViewportRight);
				}
				if (right > left && bottom > top)
				{
					double width = Math.Min(right - left, 1000000.0);
					double height = Math.Min(bottom - top, 1000000.0);
					if (geo == null)
					{
						geo = new PathGeometry
						{
							FillRule = FillRule.Nonzero
						};
					}
					else
					{
						createOutlinedPath = true;
					}
					geo.AddGeometry(new RectangleGeometry(new Rect(left, top, width, height)));
				}
			}
		}

		// Token: 0x04000E21 RID: 3617
		public static readonly Thickness LineMarkerPadding = default(Thickness);

		// Token: 0x04000E22 RID: 3618
		public static readonly Thickness TextMarkerPadding = new Thickness(0.0, 0.0, 0.0, 1.0);
	}
}
